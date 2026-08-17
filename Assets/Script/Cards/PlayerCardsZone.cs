using TMPro;
using UdonSharp;
using UnityEngine;

public enum ZoneOrientationEnum
{
    Horizontal,
    Vertical,
}

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class PlayerCardsZone : SlotObject
{
    const int MAX_CARDS_ROW = 8;

    [Header("Player Cards Zone")]
    [SerializeField] GameObject cubeToJoinTop;
    [SerializeField] GameObject cubeToJoin;
    [SerializeField] GameObject coloredCube; // other player join
    [SerializeField] GameObject myCube;
    [SerializeField] GameObject stateObjectIcon;
    [Space]
    [SerializeField] MeshRenderer hornMesh;
    [SerializeField] Material[] hornMaterials;
    [Space]
    [SerializeField] GameObject playCardObj;
    [SerializeField] TextMeshProUGUI playCardText;
    [SerializeField] TextMeshPro warningText;
    [Space]
    [SerializeField] Transform cardsContainer;
    [SerializeField] ZoneOrientationEnum zoneOrientation;

    GameController game;
    PlayerPlace playerPlace;
    CardList cardList;
    bool arrangeCardCalled;

    Quaternion cardRotate;

    /// <summary> disable (for all zones) when player join to game. </summary>
    public bool AllowedToJoinTop
    {
        get => cubeToJoinTop.activeSelf;
        set => Ext.SetActiveFast(cubeToJoinTop, value);
    }

    /// <summary> collider with interact action. </summary>
    public bool AllowedToJoin
    {
        get => cubeToJoin.activeSelf;
        set => Ext.SetActiveFast(cubeToJoin, value);
    }

    public bool MyZoneVisible
    {
        get => myCube.activeSelf;
        set => Ext.SetActiveFast(myCube, value);
    }

    public bool OtherPlayerZoneVisible
    {
        get => coloredCube.activeSelf;
        set => Ext.SetActiveFast(coloredCube, value);
    }

    public int CardsCount => cardList.Count;

    public CardList GetCardListToReadOnly => cardList;

    public PlayerPlace GetPlayerPlace => playerPlace;

    public void Init(GameController game, PlayerPlace playerPlace)
    {
        this.game = game;
        this.playerPlace = playerPlace;
        SlotPos = transform.position;
        cardRotate = Quaternion.Euler(90, playerPlace.transform.localRotation.eulerAngles.y, 0);
        MyInteractionText = "Join";
        cardList = game.ListManager.NewCardList();
        playCardObj.SetActive(false);
        hornMesh.material = hornMaterials[playerPlace.GetPlaceNumber - 1];
        FullReset();
    }

    public void FullReset()
    {
        AllowedToJoinTop = true;
        AllowedToJoin = true;
        OtherPlayerZoneVisible = false;
        MyZoneVisible = false;
        cardList.Clear();
    }

    public bool HasCard(Card card)
    {
        return cardList.Contains(card);
    }
    
    /// <param name="playSound"> Default true. </param>
    public void AddCard(Card card, bool playSound)
    {
        if (card == null)
        {
            game.Log("PlayerCardsZone.AddCard: Card is null!", LogType.Error);
            return;
        }
        //if (!playerPlace.HasPlayer) network event
        //{
        //    game.Log("PlayerCardsZone.AddCard: PlayerPlace has no player name!", LogType.Error);
        //    return;
        //}
        //if (cardList.Contains(card)) put card seld
        //{
        //    game.Log($"PlayerCardsZone.AddCard: PlayerPlace already has card ({card.ID}:{card.Title})!", LogType.Warning);
        //    return;
        //}

        card.Free();
        card.transform.localRotation = cardRotate;
        card.InsidePlayerPlace = playerPlace;
        ApplyStateForCard(card);
        cardList.Add(card);
        ArrangeCard();

        if (playSound)
            game.Sounds.PlaySlideCard(transform.position);
    }

    /// <summary>
    /// Remove card from hand (and set Card.InsidePlayerPlace to null).
    /// </summary>
    public void RemoveCard(Card card)
    {
        if (cardList.Remove(card, false))
            ArrangeCard();
        card.InsidePlayerPlace = null;
    }

    // see PlayerPlaceStateEnum
    public void ApplyState()
    {
        for (int i = 0; i < cardList.Count; i++)
            ApplyStateForCard(cardList[i]);

        Ext.SetActiveFast(stateObjectIcon, playerPlace.GetState != PlayerPlaceStateEnum.None);
    }

    // see PlayerPlaceStateEnum
    private void ApplyStateForCard(Card card)
    {
        bool isMyPlace = playerPlace.GetPlayerId == game.LocalPlayerService.Player.playerId;
        if (playerPlace.GetState == PlayerPlaceStateEnum.None)
        {
            card.HiddenCard = !isMyPlace;
            card.IsPickupable = isMyPlace;
        }
        else if (playerPlace.GetState == PlayerPlaceStateEnum.RevealCardsForAll)
        {
            card.HiddenCard = false;
            card.IsPickupable = true;
        }
        else if (playerPlace.GetState == PlayerPlaceStateEnum.RevealCardsForPlayer)
        {
            if (isMyPlace)
            {
                card.HiddenCard = false;
                card.IsPickupable = true;
            }
            else
            {
                var localPlace = game.PlayerService.FindPlayerPlace(game.LocalPlayerService.Player.playerId);
                card.HiddenCard = localPlace.GetPlaceNumber != playerPlace.GetSelectedPlaceNumber;
                card.IsPickupable = localPlace.GetPlaceNumber == playerPlace.GetSelectedPlaceNumber;
            }
        }
        else if (playerPlace.GetState == PlayerPlaceStateEnum.AllowTheft)
        {
            card.HiddenCard = !isMyPlace;
            card.IsPickupable = true;
        }
    }

    public void ArrangeCard()
    {
        if (!arrangeCardCalled)
        {
            arrangeCardCalled = true;
            SendCustomEventDelayedFrames(nameof(InternalArrangeCard), 2);
        }
    }

    /// <summary> private custom event. </summary>
    public void InternalArrangeCard()
    {
        arrangeCardCalled = false;
        Vector3 spotPos = cardsContainer.position;
        int maxY = (int)System.Math.Ceiling((float)cardList.Count / MAX_CARDS_ROW);
        int cardIndex = 0;

        float width = Mathf.Min(cardList.Count, MAX_CARDS_ROW) * Card.CARD_WIDTH;
        float height = maxY * Card.CARD_HEIGHT;
        Vector3 startPos = spotPos;

        if (zoneOrientation == ZoneOrientationEnum.Horizontal)
        {
            startPos.x = spotPos.x - (width / 2f);
            startPos.z = spotPos.z - (height / 2f);
        }
        else
        {
            startPos.x = spotPos.x - (height / 2f);
            startPos.z = spotPos.z - (width / 2f);
        }

        for (int y = 0; y < maxY; y++)
        {
            for (int x = 0; x < MAX_CARDS_ROW; x++)
            {
                Vector3 tpos = GetArrangeCardPos(x, y, in startPos);
                cardList[cardIndex].SetPosition(tpos, cardRotate);
                cardIndex++;
                if (cardIndex == cardList.Count)
                    break;
            }
        }
    }

    private Vector3 GetArrangeCardPos(int x, int y, in Vector3 startPos)
    {
        if (zoneOrientation == ZoneOrientationEnum.Horizontal)
            return new Vector3(
                x * Card.CARD_WIDTH + startPos.x,
                startPos.y,
                y * Card.CARD_HEIGHT + startPos.z);

        return new Vector3(
            y * Card.CARD_HEIGHT + startPos.x,
            startPos.y,
            x * Card.CARD_WIDTH + startPos.z);
    }

    public void ReadData(ref int index, ushort[] cardIdArr, byte[] cardSlotIdArr)
    {
        for (int i = 0; i < cardList.Count; i++)
        {
            var card = cardList[i];
            cardIdArr[index] = card.ID;
            cardSlotIdArr[index] = SlotID;
            index++;
        }
    }

    public void UpdateCardInteractState(bool canClick)
    {
        for (int i = 0; i < cardList.Count; i++)
            cardList[i].CanClicked(canClick);
    }

    /// <summary> Применить возможность активировать карту для всех карт. </summary>
    public void UpdateCardInteractState()
    {
        for (int i = 0; i < cardList.Count; i++)
        {
            var card = cardList[i];
            bool canPlay = game.GetStageService.CardCanBeClickedToPlay(card);
            card.CanClicked(canPlay);
        }
    }

    /// <summary> Set visible ui to play selected card. </summary>
    /// <param name="card"> Default null. </param>
    public void CanPlaySelectedCard(bool isCan, Card card)
    {
        if (isCan)
        {
            if (card != null)
            {
                game.Lang.GetCardLocal(card.ID, out string title, out string desc);
                playCardText.text = $"{game.Lang.Translate("play-card")}:\n{title}";
            }
            else
                playCardText.text = game.Lang.Translate("play-card");

            Ext.SetTextFast(warningText, ""); // текст перекрывает кнопку
        }
        playCardObj.SetActive(isCan);
    }

    // завершить разыгровку карты и stage 2
    public void CanApplySelectedCard()
    {
        playCardText.text = game.Lang.Translate("apply-play-card");
        playCardObj.SetActive(true);
    }

    public void WhenInteractToJoin()
    {
        game.PlayerService.JoinPlayerToGame(game.PlayerDataService.GetLocalPlayer(), playerPlace.GetPlaceNumber, true);
    }

    // bind
    public void PlayCardClick()
    {
        // play selected card
        game.AutoPlayCardService.PlaySelectedCard(playerPlace);
    }

}
