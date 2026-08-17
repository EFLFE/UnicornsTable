using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon.Common;

/// <summary> Custom vrc pickup system. </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MyInteractService : UdonSharpBehaviour
{
    const float GET_CARD_DIST_FROM_HEAD = 0.3f;

    [SerializeField] LineRenderer interactLine;
    [SerializeField] float disableLineAfter = 1f;

    GameController game;

    MyInteractObject currentHoveredObj;
    MyInteractObject holdedObj;
    bool holdedObjOnRightHand;

    bool drawLineFromRightHand;
    float lineTime;
    RaycastHit[] raycastHits;

    public MyInteractObject GetHoveredObject => currentHoveredObj;
    public MyInteractObject GetHoldedObject => holdedObj;

    public void Init(GameController game)
    {
        this.game = game;
        raycastHits = new RaycastHit[8];
        interactLine.enabled = false;
        drawLineFromRightHand = true;
    }

    private void ShowLine()
    {
        if (game.LocalPlayerService.IsUserInVR && !interactLine.enabled)
            interactLine.enabled = true;
        lineTime = 0;
    }

    private void UpdateLine()
    {
        if (!interactLine.enabled)
            return;

        // TryRaycastFromRightHand: get end pos
        var plr = game.LocalPlayerService;
        Vector3 handPos = drawLineFromRightHand ? plr.RightHandPos : plr.LeftHandPos;
        Quaternion handRot = drawLineFromRightHand ? plr.RightHandRotate : plr.LeftHandRotate;

        const float maxDist = 2f;
        Vector3 dir = handRot * Quaternion.Euler(-90, 0, 0) * Vector3.forward;
        int hitIndex = Ext.Raycast(handPos, dir, raycastHits, maxDist);

        if (hitIndex != -1)
        {
            var raycastHit = raycastHits[hitIndex];
            var endRayPos = dir * raycastHit.distance + handPos;
            interactLine.SetPosition(1, endRayPos);
        }
        else
        {
            var endRayPos = dir * maxDist + handPos;
            interactLine.SetPosition(1, endRayPos);
        }

        interactLine.SetPosition(0, handPos);

        lineTime += Time.fixedDeltaTime;
        if (lineTime >= disableLineAfter)
            interactLine.enabled = false;
    }
    
    public void ManualUpdate()
    {
        UpdateLine();

        // только для тех кто в игре
        if (!game.PlayerService.IsLocalPlayerInGame)
            return;

        var plr = game.LocalPlayerService;
        MyInteractObject newHoveredObj = null;

        if (plr.IsUserInVR)
        {
            if (plr.RightInputTriggerWasPressed || plr.RightInputGrabWasPressed)
                drawLineFromRightHand = true;
            else if (plr.LeftInputTriggerWasPressed || plr.LeftInputGrabWasPressed)
                drawLineFromRightHand = false;
        }

        // сначала ищем карту рядом с рукой
        if (game.LocalPlayerService.IsUserInVR)
        {
            var nearCard = FindNearCardForHandVR();
            if (nearCard != null)
                newHoveredObj = nearCard.GetComponent<MyInteractObject>();
        }

        // иначе поиск выделенного объекта (если в руках ничего нет)
        if (newHoveredObj == null && holdedObj == null)
            newHoveredObj = ScanHoveredObject();

        if (newHoveredObj != null)
        {
            ShowLine();
            if (currentHoveredObj == null)
            {
                currentHoveredObj = newHoveredObj;
                currentHoveredObj.WhenInteractHover();
            }
            else if (currentHoveredObj != newHoveredObj)
            {
                currentHoveredObj.WhenInteractHoverLost();
                currentHoveredObj = newHoveredObj;
                currentHoveredObj.WhenInteractHover();
            }
        }
        else if (currentHoveredObj != null && !currentHoveredObj.IsPickedUp)
        {
            currentHoveredObj.WhenInteractHoverLost();
            currentHoveredObj = null;
        }

        // click on holded obj or in focus
        if (plr.RightInputTriggerWasPressed || plr.LeftInputTriggerWasPressed)
        {
            if (holdedObj != null)
            {
                if (holdedObj.AllowClick)
                    holdedObj.WhenInteractClick();
            }
            else if (currentHoveredObj != null && currentHoveredObj.AllowClick)
                currentHoveredObj.WhenInteractClick();
        }
        else if (plr.LeftInputGrabWasPressed || plr.RightInputGrabWasPressed || Input.GetMouseButtonDown(1))
        {
            if (holdedObj != null)
            {
                if (holdedObj.AllowClick)
                    holdedObj.WhenAltInteractClick();
            }
            else if (currentHoveredObj != null && currentHoveredObj.AllowClick)
                currentHoveredObj.WhenAltInteractClick();
        }

        // grab focused obj
        bool rightHold;
        if (plr.IsUserInVR)
            rightHold = plr.RightInputGrabWasPressed || plr.LeftInputGrabWasPressed;
        else
            rightHold = Input.GetMouseButtonDown(1);

        if (currentHoveredObj != null && rightHold)
        {
            if (!currentHoveredObj.IsPickedUp && currentHoveredObj.IsPickupable && currentHoveredObj.AllowPickup)
            {
                if (holdedObj != null)
                    holdedObj.WhenInteractDrop();
                holdedObj = currentHoveredObj;
                holdedObj.WhenInteractPickedUp();
                holdedObjOnRightHand = plr.IsUserInVR && plr.RightInputGrabWasPressed;
            }
        }

        if (holdedObj != null)
        {
            bool drop = !holdedObj.IsPickedUp;
            if (!drop)
            {
                if (plr.IsUserInVR)
                    drop = holdedObjOnRightHand ? !plr.RightInputGrabDown : !plr.LeftInputGrabDown;
                else
                    drop = !Input.GetMouseButton(1);
            }

            if (drop)
            {
                holdedObj.WhenInteractDrop();
                holdedObj = null;
            }
        }

        // rotate text for focused obj
        if (currentHoveredObj != null)
            currentHoveredObj.InternalUpdate(game);

        // move holded obj to hand
        if (holdedObj != null)
            MoveHoldedObjectToMe();
    }

    private Card FindNearCardForHandVR()
    {
        Card card = null;
        float minDist = CT.CARD_MAGNET_RADIUS;
        Vector3 rightHandPos = game.LocalPlayerService.RightHandPos;
        Vector3 leftHandPos = game.LocalPlayerService.LeftHandPos;

        // что бы не брутфорсить все карты, проверять сначала руки игроков и потом ячейки
        foreach (var place in game.GetPlayerPlaces)
        {
            var cardList = place.GetPlayerCardsZone.GetCardListToReadOnly;
            for (int i = 0; i < cardList.Count; i++)
            {
                var cardItem = cardList[i];
                float dist = Vector3.Distance(cardItem.GetPos, rightHandPos);
                if (dist < minDist)
                {
                    card = cardItem;
                    minDist = dist;
                }

                dist = Vector3.Distance(cardItem.GetPos, leftHandPos);
                if (dist < minDist)
                {
                    card = cardItem;
                    minDist = dist;
                }
            }
        }
        if (card != null)
            return card;

        // all cells
        foreach (var place in game.GetPlayerPlaces)
        {
            foreach (var cell in place.GetStable.GetAllCells)
            {
                if (cell.CardsCount == 0)
                    continue;

                float distToCell = Vector3.Distance(cell.SlotPos, leftHandPos);
                if (distToCell > CT.CARD_MAGNET_RADIUS)
                    break;

                distToCell = Vector3.Distance(cell.SlotPos, rightHandPos);
                if (distToCell > CT.CARD_MAGNET_RADIUS)
                    break;

                var cards = cell.GetCardsToReadOnly;
                for (int i = 0; i < cell.CardsCount; i++)
                {
                    var cardItem = cards[i];
                    float dist = Vector3.Distance(cardItem.GetPos, rightHandPos);
                    if (dist < minDist)
                    {
                        card = cardItem;
                        minDist = dist;
                    }

                    dist = Vector3.Distance(cardItem.GetPos, leftHandPos);
                    if (dist < minDist)
                    {
                        card = cardItem;
                        minDist = dist;
                    }
                }
            }
        }

        return card;
    }

    // понять что у нас под фокусом (глаз из пк или руки)
    private MyInteractObject ScanHoveredObject()
    {
        // сначала проверить что луч не пересекает UI
        const int uiLayer = 17;
        if (game.LocalPlayerService.IsUserInVR)
        {
            if (game.LocalPlayerService.TryRaycastFromHand(drawLineFromRightHand, out var hit, CT.LAYER_ALL, 50))
                if (hit.collider != null && hit.collider.gameObject.layer == uiLayer)
                    return null;
        }
        else
        {
            if (game.LocalPlayerService.TryRaycastFromHead(out var hit, CT.LAYER_ALL))
                if (hit.collider != null && hit.collider.gameObject.layer == uiLayer)
                    return null;
        }

        MyInteractObject obj = null;
        if (game.LocalPlayerService.IsUserInVR)
        {
            if (game.LocalPlayerService.TryRaycastFromHand(drawLineFromRightHand, out var hit, CT.LAYER_MY_INTERACT, 50))
            {
                obj = hit.collider.gameObject.GetComponent<MyInteractObject>();
                if (obj == null)
                    game.Log($"TryGetMyInteractObject: Missing 'MyInteractObject' in '{hit.collider.gameObject.name}'!", LogType.Error);
            }
        }
        else
        {
            if (game.LocalPlayerService.TryRaycastFromHead(out var hit, CT.LAYER_MY_INTERACT))
            {
                obj = hit.collider.gameObject.GetComponent<MyInteractObject>();
                if (obj == null)
                    game.Log($"TryGetMyInteractObject: Missing 'MyInteractObject' in '{hit.collider.gameObject.name}'!", LogType.Error);
            }
        }

        return obj;
    }

    private void MoveHoldedObjectToMe()
    {
        var plr = game.LocalPlayerService;
        Vector3 endPos;
        Quaternion endRot;
        // нужно держать карту не в руке (ибо там не видно содержимое) а перед глазами.
        // рука лишь смещает от изначальной позиции (+ позиции самого аватара)

        if (plr.IsUserInVR)
        {
            endPos = holdedObjOnRightHand ? plr.GetRightHandSphereAchor.position : plr.GetLeftHandSphereAchor.position;

            // rotate by face camera(Y)
            Vector3 headRot = game.LocalPlayerService.HeadRotate.eulerAngles;
            // and look to camera (X)
            Vector3 direction = (endPos - plr.AvatarPosAtEyes).normalized;
            Vector3 look = Quaternion.LookRotation(direction).eulerAngles;

            endRot = Quaternion.Euler(look.x, headRot.y, look.z);
        }
        else
        {
            Vector3 dir = plr.HeadRotate * Vector3.forward;
            endPos = plr.AvatarPosAtEyes + (GET_CARD_DIST_FROM_HEAD * dir);

            // look to camera
            Vector3 direction = (endPos - plr.AvatarPosAtEyes).normalized;
            endRot = Quaternion.LookRotation(direction);
        }

        endPos = Vector3.Lerp(holdedObj.transform.position, endPos, 0.4f);
        endRot = Quaternion.Lerp(holdedObj.transform.rotation, endRot, 0.4f);

        holdedObj.transform.SetPositionAndRotation(endPos, endRot);
    }

}
