using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class ArrowService : UdonSharpBehaviour
{
    [SerializeField] GameObject arrowNetDataPrefab;

    GameController game;
    ArrowList arrowList;
    ArrowNetDataList arrowNetDataList;

    byte nextNetArrowID;

    public Arrow LastClickedArrow;

    public void Init(GameController game)
    {
        this.game = game;
        arrowList = game.ListManager.NewArrowList();
        arrowNetDataList = game.ListManager.NewArrowNetDataList();
    }

    private Arrow GetFreeArrow()
    {
        for (int i = 0; i < arrowList.Count; i++)
        {
            var item = arrowList[i];
            if (!item.gameObject.activeSelf)
            {
                item.gameObject.SetActive(true);
                return item.GetComponent<Arrow>();
            }
        }

        var obj = Instantiate(game.GameAssets.ArrowPrefab);
        var arrow = obj.GetComponent<Arrow>();
        arrowList.Add(arrow);
        obj.SetActive(true);
        arrow.Init(this);
        return arrow;
    }

    public void HideAllArrows()
    {
        for (int i = 0; i < arrowList.Count; i++)
        {
            var item = arrowList[i];
            if (item.gameObject.activeSelf)
                item.gameObject.SetActive(false);
        }
    }

    public void HideArrow(Arrow arrow)
    {
        if (arrow == null)
            return;

        for (int i = 0; i < arrowList.Count; i++)
        {
            var item = arrowList[i];
            if (item == arrow)
            {
                item.gameObject.SetActive(false);
                return;
            }
        }
    }

    public void HideLastClickedArrow()
    {
        if (LastClickedArrow != null)
        {
            LastClickedArrow.gameObject.SetActive(false);
            LastClickedArrow = null;
        }
    }

    public void HideArrow(byte byNetID)
    {
        for (int i = 0; i < arrowList.Count; i++)
        {
            var item = arrowList[i];
            if (item.NetID == byNetID)
            {
                item.gameObject.SetActive(false);
                return;
            }
        }
    }

    public Arrow CreateArrow(Vector3 pos, Quaternion rotation, UdonSharpBehaviour targetObject, string nameOfMethod)
    {
        if (game.GetStageService.TurnPlayerPlace.IsBot)
            game.Log("CreateArrow for bot is not possible!", LogType.Warning);

        var arrow = GetFreeArrow();
        arrow.WPos = pos;
        arrow.transform.rotation = rotation;

        if (!string.IsNullOrEmpty(nameOfMethod))
            arrow.BindCustomEvent(targetObject, nameOfMethod);

        return arrow;
    }

    /// <summary> 
    /// Создать стрелку у конкрутного игрока. Вызывает метод у targetObject когда игрок нажал на стрелку.
    /// Если NetService.IsOwner - создаёт локально.
    /// </summary>
    /// <param name="nameOfMethod"> Default null. </param>
    public void CreateArrowRemote(ushort targetPlayerID, Vector3 pos, Quaternion rotation, UdonSharpBehaviour targetObject, string nameOfMethod)
    {
        if (game.NetService.IsOwner())
        {
            CreateArrow(pos, rotation, targetObject, nameOfMethod);
            return;
        }

        nextNetArrowID = (byte)((nextNetArrowID + 1) % byte.MaxValue);

        var arrowNetDataObj = Instantiate(arrowNetDataPrefab);
        var arrowNetData = arrowNetDataObj.GetComponent<ArrowNetData>();
        arrowNetData.Init(nextNetArrowID, targetObject, nameOfMethod);
        arrowNetDataList.Add(arrowNetData);

        if (targetPlayerID == game.LocalPlayerId)
        {
            NetOthers_CreateArrowRemote(targetPlayerID, nextNetArrowID, pos, rotation);
        }
        else
        {
            SendCustomNetworkEvent(
                NetworkEventTarget.Others, nameof(NetOthers_CreateArrowRemote),
                targetPlayerID, nextNetArrowID, pos, rotation);
        }
    }

    [NetworkCallable]
    public void NetOthers_CreateArrowRemote(ushort targetPlayerID, byte arrowID, Vector3 pos, Quaternion rotation)
    {
        if (targetPlayerID != game.LocalPlayerId)
            return;

        var arrow = CreateArrow(pos, rotation, this, nameof(WhenRemoteArrowClicked));
        arrow.NetID = arrowID;
    }

    [NetworkCallable]
    public void WhenRemoteArrowClicked(byte arrowID)
    {
        // отвечаем овнеру об клике и удаляем стрелку
        SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_RemoteArrowClicked), arrowID);
        HideArrow(arrowID);
    }

    [NetworkCallable]
    public void NetOwner_RemoteArrowClicked(byte arrowID)
    {
        for (int i = 0; i < arrowNetDataList.Count; i++)
        {
            var item = arrowNetDataList[i];
            if (item.NetID == arrowID)
            {
                item.TargetObject.SendCustomEvent(item.NameOfMethod);
                arrowNetDataList.RemoveAt(i, andDestroy: true);
                return;
            }
        }
        game.Log($"{nameof(NetOwner_RemoteArrowClicked)}: arrowID {arrowID} not found!", LogType.Warning);
    }
}
