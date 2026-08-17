using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Interfaces;

public enum SendCardType : byte
{
    SendPlayingCard,
}

public enum PlayerTarget : byte
{
    ActivePlayer,
    SelectedPlayers,
}

public enum SelectCardTarget : byte
{
    FromHand,
    FromStable,
}

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class CardActionSetHelper : UdonSharpBehaviour
{
    [SerializeField] GameObject playerActDataObject;
    [SerializeField] GameObject eventContextPrefab;

    GameController game;
    CardActionSet cardActionSet;

    PlayerPlace activePlayerPlace;
    EventContext activeEventContext;
    EventContextList eventContextList;

    int maxSelectedPlayers;
    int arrowClickWaiting;

    int cardsClickWaiting;
    string cardsClickCallback;

    // buffer for custom events
    DeckOfCardsTypeEnum bufferDeckType;
    PlayerTarget bufferPlayerTarget;
    int bufferCount;

    public void Init(GameController game, CardActionSet cardActionSet)
    {
        this.game = game;
        this.cardActionSet = cardActionSet;
        eventContextList = game.ListManager.NewEventContextList();
    }

    public void ResetData()
    {
        cardActionSet.ConditionResult = false;
        cardActionSet.PlayCardPlaceNumber = 0;
        maxSelectedPlayers = 0;
        arrowClickWaiting = 0;
        cardsClickWaiting = 0;
        cardsClickCallback = null;
    }

    public void FullReset()
    {
        ResetData();

        for (int i = 0; i < eventContextList.Count; i++)
            eventContextList[i].Unload();
        eventContextList.Clear(true, true);

        activePlayerPlace = null;
        activeEventContext = null;
    }

    public string DebugInfo()
    {
        if (activeEventContext == null)
            return "No active event context";
        return $"Event context: Card {activeEventContext.InitiatorCard.ID}";
    }

    public bool TrySetActiveCard(ushort cardID)
    {
        if (activeEventContext != null && activeEventContext.InitiatorCard.ID == cardID)
            return true;

        for (int i = 0; i < eventContextList.Count; i++)
        {
            EventContext item = eventContextList[i];
            if (item.InitiatorCard.ID == cardID)
            {
                // нельзя играть карту которая в деке
                activeEventContext = item;
                game.Log($"New active card: {cardID}", debug: true);

                if (item.IsCardInsideDeck())
                {
                    game.Log($"Failed to set active card: {cardID} inside deck!`1", LogType.Warning);
                    return false;
                }

                return true;
            }
        }

        // add new card
        if (game.CardService.FindCardById(cardID, out var newCard))
        {
            if (newCard.InsideDeck != null)
            {
                game.Log($"Failed to set active card: {cardID} inside deck!`2", LogType.Warning);
                return false;
            }

            var eventContextObj = Instantiate(eventContextPrefab, gameObject.transform);
            var eventContext = eventContextObj.GetComponent<EventContext>();
            eventContext.Init(game, newCard);
            eventContextList.Add(eventContext);
            activeEventContext = eventContext;
            game.Log($"New active card: {cardID}");
            return true;
        }

        game.Log($"Failed to set active card: {cardID}!", LogType.Warning);
        return false;
    }

    /// <summary> Set new active player. Return true is place has player. </summary>
    public bool TrySetActivePlayer(int playerPlaceNumber)
    {
        if (playerPlaceNumber < 1 || playerPlaceNumber > CT.MAX_PLAYERS)
            return false;

        if (activePlayerPlace != null && activePlayerPlace.GetPlaceNumber == playerPlaceNumber)
            return true;

        activePlayerPlace = game.GetPlayerPlaces[playerPlaceNumber - 1];
        game.Log($"New active player: {playerPlaceNumber}", debug: true);
        return activePlayerPlace.HasPlayer;
    }

    [System.Obsolete("TODO")]
    public Card FindUnicornToDestroy(PlayerPlace ignorePlace = null)
    {
        foreach (var item in game.GetPlayerPlaces)
        {
            if (!item.HasPlayer)
                continue;

            if (ignorePlace != null && ignorePlace.GetPlayerId == item.GetPlayerId)
                continue;

            foreach (var cell in item.GetStable.UnicornCells)
            {
                if (cell.CardsCount == 0)
                    continue;

                var card = cell.GetCardsToReadOnly[0];
                //if(card.Data.WhenMyUnicornWillBeDestroy)
            }
        }

        return null;
    }

    /// <summary> Создаёт стрелки у игроков для выбора. После выбора завершает событие. </summary>
    public void SelectPlayers(bool canSelectSelf, byte maxSelectedPlayers = 1)
    {
        this.maxSelectedPlayers = maxSelectedPlayers;
        activeEventContext.SelectedPlayers.Clear();
        int createdArrows = 0;

        if (game.GetStageService.IsBotTurn)
        {
            if (maxSelectedPlayers != 1)
                game.Log($"{nameof(SelectPlayers)}: maxSelectedPlayers > 1!", LogType.Warning);

            var place = GetRandomPlayerPlace(canSelectSelf);
            if (place == null)
                Complete();
            else
                WhenPlayerPlaceSelected(place.GetPlaceNumberByte);
        }
        else
        {
            ushort targetPlayerID = activeEventContext.GetPlayerId();
            if (targetPlayerID == 0)
            {
                game.Log($"{nameof(SelectPlayers)}: activeEventContext.GetPlayerId return 0!", LogType.Warning);
                Complete();
                return;
            }

            foreach (var place in game.GetPlayerPlaces)
            {
                if (place == null || !place.HasPlayer)
                    continue;

                if (!canSelectSelf && place.IsMyPlace)
                    continue;

                var tr = place.GetArrowSlot;
                game.ArrowService.CreateArrowRemote(
                    targetPlayerID, tr.position, tr.rotation, this, $"WhenPlayerPlaceSelected_{place.GetPlaceNumber}");

                createdArrows++;
            }

            if (createdArrows == 0)
            {
                game.Log($"{nameof(SelectPlayers)}: No players place found!", LogType.Warning);
                Complete();
            }
        }
    }

    public void WhenPlayerPlaceSelected(byte placeNumber)
    {
        if (!game.NetService.IsOwner())
            game.Log($"{nameof(WhenPlayerPlaceSelected)}: Called not from owner!", LogType.Error);

        if (placeNumber < 1 || placeNumber > 8)
        {
            game.Log($"{nameof(WhenPlayerPlaceSelected)}: Incorrect place number '{placeNumber}'!", LogType.Error);
            return;
        }

        var place = game.GetPlayerPlaces[placeNumber - 1];
        if (place.IsSelected)
        {
            game.Log($"{nameof(WhenPlayerPlaceSelected)} place {place.GetPlaceNumber} already selected!", LogType.Warning);
            return;
        }

        activeEventContext.SelectedPlayers.Add(place);
        place.IsSelected = true;

        // PlayerPlaces[placeNumber - 1].IsSelected = true;
        game.NetService.SayOthersPlayerPlaceSelected(placeNumber);

        if (activeEventContext.SelectedPlayers.Count >= maxSelectedPlayers)
        {
            game.ArrowService.HideAllArrows();
            Complete();
        }
        else
        {
            // hide clicked arrow and wait next click
            game.ArrowService.HideLastClickedArrow();
        }
    }

    #region binds for arrows (udon# moment)

    public void WhenPlayerPlaceSelected_1() => WhenPlayerPlaceSelected(1);
    public void WhenPlayerPlaceSelected_2() => WhenPlayerPlaceSelected(2);
    public void WhenPlayerPlaceSelected_3() => WhenPlayerPlaceSelected(3);
    public void WhenPlayerPlaceSelected_4() => WhenPlayerPlaceSelected(4);
    public void WhenPlayerPlaceSelected_5() => WhenPlayerPlaceSelected(5);
    public void WhenPlayerPlaceSelected_6() => WhenPlayerPlaceSelected(6);
    public void WhenPlayerPlaceSelected_7() => WhenPlayerPlaceSelected(7);
    public void WhenPlayerPlaceSelected_8() => WhenPlayerPlaceSelected(8);

    #endregion

    /// <summary> Выбрать карты у игрока (только одного). </summary>
    public void SelectCards(PlayerTarget playerTarget, SelectCardTarget selectCardTarget, CardTypeFilterEnum cardTypeFilter, byte count = 1)
    {
        PlayerPlace[] places = GetPlayerPlacesTarget(playerTarget);
        if (places == null || places.Length == 0)
        {
            game.Log("SelectCards: No player place!", LogType.Error);
            Complete();
            return;
        }

        var playerID = (ushort)places[0].GetPlayerId;
        byte playerTargetRaw = (byte)playerTarget;
        byte selectCardTargetRaw = (byte)selectCardTarget;
        byte cardTypeFilterRaw = (byte)cardTypeFilter;

        SendCustomNetworkEvent(
            NetworkEventTarget.All,
            nameof(NetAll_SelectCards),
            playerID,
            playerTargetRaw,
            selectCardTargetRaw,
            cardTypeFilterRaw,
            count);
    }

    [NetworkCallable]
    public void NetAll_SelectCards(ushort playerTargetID, byte playerTargetRaw, byte selectCardTargetRaw, byte cardTypeFilterRaw, byte count)
    {
        if (game.LocalPlayerId != playerTargetID)
            return;

        var playerTarget = (PlayerTarget)playerTargetRaw;
        var selectCardTarget = (SelectCardTarget)selectCardTargetRaw;
        var cardTypeFilter = (CardTypeFilterEnum)cardTypeFilterRaw;

        game.CardService.DeselectAllCards();
        var places = GetPlayerPlacesTarget(playerTarget);

        if (places == null || places.Length == 0)
        {
            SelectCardsCompleted();
            return;
        }

        PlayerPlace[] selectedPlayerPlace = GetPlayerPlacesTarget(playerTarget);

        if (selectedPlayerPlace == null || selectedPlayerPlace.Length == 0)
        {
            game.Log($"{nameof(SelectCards)}: No selected players!", LogType.Warning);
            SelectCardsCompleted();
            return;
        }

        var targetPlace = selectedPlayerPlace[0];
        if (targetPlace == null)
        {
            game.Log($"{nameof(SelectCards)}: Selected player is null!", LogType.Error);
            SelectCardsCompleted();
            return;
        }

        // А теперь надо заставить игрока выбрать карты удаленно
        if (selectCardTarget == SelectCardTarget.FromStable)
        {
            int totalCard = targetPlace.GetStable.GetTotalCards(includeSpellCell: false, includeStack: false);
            if (totalCard == 0)
            {
                SelectCardsCompleted();
                return;
            }

            cardsClickWaiting = Mathf.Min(totalCard, count);
            foreach (CardCell item in targetPlace.GetStable.GetAllCells)
                item.UpdateCardInteractState(canClick: item.GetCellType != CellType.Spell);

            if (cardsClickWaiting == 1)
                ShowTip(game.Lang.Translate("select_card_on_stable"));
            else
                ShowTip(game.Lang.Translate("select_%0_cards_on_stable").Replace("%0", cardsClickWaiting.ToString()));
        }
        else if (selectCardTarget == SelectCardTarget.FromHand)
        {
            if (targetPlace.GetPlayerCardsZone.CardsCount == 0)
            {
                SelectCardsCompleted();
                return;
            }

            cardsClickWaiting = Mathf.Min(targetPlace.GetPlayerCardsZone.CardsCount, count);
            targetPlace.GetPlayerCardsZone.UpdateCardInteractState(canClick: true);
        }

        game.CardService.MaxSelectedCards = cardsClickWaiting;
        cardsClickCallback = nameof(SelectCardsCompleted);

        if (cardsClickWaiting < 1)
            SelectCardsCompleted();
    }

    /// <summary> private event. </summary>
    public void SelectCardsCompleted()
    {
        var cardList = game.CardService.ReadSelectedCards;
        var data = new ushort[cardList.Count];

        for (int i = 0; i < cardList.Count; i++)
            data[i] = cardList[i].ID;

        SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_SelectCardsCompleted), data);
    }

    [NetworkCallable]
    public void NetOwner_SelectCardsCompleted(ushort[] selectedCards)
    {
        activeEventContext.SelectedCards.Clear();

        for (int i = 0; i < selectedCards.Length; i++)
        {
            if (game.CardService.FindCardById(selectedCards[i], out var card))
                activeEventContext.SelectedCards.Add(card);
        }

        Complete();
    }

    public void WhenSelectedCardsChanged()
    {
        if (cardsClickWaiting == 0 || string.IsNullOrEmpty(cardsClickCallback))
            return;

        if (game.CardService.SelectedCardsCount != cardsClickWaiting)
            return;

        SendCustomEvent(cardsClickCallback);
    }

    /// <summary> Insert events for selected players after current event. </summary>
    public void AddEventsForSelectedPlayers(string[] events)
    {
        if (events == null || events.Length == 0)
        {
            game.Log("AddEventsForSelectedPlayers: 'events' has no value!", LogType.Error);
            return;
        }

        int count = 0;
        string eventSet = "";
        const char separator = ',';
        var selectedPlayers = activeEventContext.SelectedPlayers;

        for (int i = 0; i < selectedPlayers.Count; i++)
        {
            if (selectedPlayers[i] == null)
                continue;

            // see AutoPlayCardService.NextEvent
            for (int q = 0; q < events.Length; q++)
                eventSet += $"{events[q].Trim()},{selectedPlayers[i].GetPlaceNumber},{activeEventContext.InitiatorCard.ID}{separator}";
            count++;
        }

        game.AutoPlayCardService.InsertEvent(
            eventSet.Split(separator, System.StringSplitOptions.RemoveEmptyEntries),
            InsertEventValueAtEnum.AfterCurrentEvent);

        if (count == 0)
            game.Log("AddEventsForSelectedPlayers: No selected players!", LogType.Error);
    }

    /// <summary> Переместить карты в новое стойло. </summary>
    public void SendCardsToStable(SendCardType sendCardType, PlayerTarget plrTarget, bool complete = false)
    {
        if (plrTarget == PlayerTarget.SelectedPlayers)
        {
            // отправить карты можно только одному игроку
            var playerPlace = activeEventContext.SelectedPlayers.FirstOrDefault();

            if (playerPlace == null || !playerPlace.HasPlayer)
            {
                game.Log($"{nameof(SendCardsToStable)}: No any player place (miss selected?)!", LogType.Error);
            }
            else if (sendCardType == SendCardType.SendPlayingCard)
            {
                SendCards(playerPlace, game.AutoPlayCardService.GetPlayingCard);
            }
            else
            {
                game.Log($"{nameof(SendCardsToStable)}: Undefined enum type SendCardType.{sendCardType}!", LogType.Error);
            }
        }
        else if (plrTarget == PlayerTarget.ActivePlayer)
        {
            SendCards(game.GetStageService.TurnPlayerPlace, game.AutoPlayCardService.GetPlayingCard);
        }
        else
        {
            game.Log($"{nameof(SendCardsToStable)}: Undefined enum type PlayerTarget.{plrTarget}!", LogType.Error);
        }

        if (complete)
            Complete();
    }

    private void SendCards(PlayerPlace playerPlace, Card card)
    {
        var slotID = game.SlotService.FindCorrectFreeCellSlotIdForCard(card, playerPlace);
        if (!game.CardService.SetCardSlot(card, slotID, (ushort)playerPlace.GetPlayerId,false,false,true))
        {
            // slot not found. Send to discard deck
            game.CardService.SetCardSlot(card, game.DeckService.GetDiscardDeck.SlotID, (ushort)playerPlace.GetPlayerId,false,false,true);
            return;
        }

        game.Sounds.PlayPutCard(card.GetPos);
        // TODO: check card effects
    }

    // TODO
    public void TakeCardFromStable(PlayerTarget target, byte count)
    {
        var places = GetPlayerPlacesTarget(target);
        if (places != null)
        {
            foreach (var placeItem in places)
            {
                if (placeItem == null)
                    break;
                game.Log("TODO: TakeCardFromStable", LogType.Error);
            }
        }
    }

    /// <summary> Взять карты из деки нажатием на указатель. Auto complete. </summary>
    public void TakeCardsFromDeck(DeckOfCardsTypeEnum deckType, PlayerTarget target, byte count)
    {
        bufferDeckType = deckType;
        bufferPlayerTarget = target;
        bufferCount = count;

        // создать указатель на деку что бы игрок явно понял как берёт карты
        arrowClickWaiting = 0;
        game.ArrowService.HideAllArrows();

        var places = GetPlayerPlacesTarget(target);
        if (places != null)
        {
            foreach (var placeItem in places)
            {
                if (placeItem == null)
                    break;

                var deck = game.DeckService.GetDeckOfCards(deckType);
                game.ArrowService.CreateArrow(deck.SlotPos, Quaternion.identity, this, nameof(WhenTakeCardsFromDeckLocal));
                arrowClickWaiting++;
                ShowTip(game.Lang.Translate("take_card_from_deck") + ": " + game.Lang.GetDeckOfCardsType(deckType));
            }
        }

        if (arrowClickWaiting == 0)
            Complete();
    }

    public void WhenTakeCardsFromDeckLocal()
    {
        var deck = game.DeckService.GetDeckOfCards(bufferDeckType);
        var places = GetPlayerPlacesTarget(bufferPlayerTarget);

        if (places != null)
        {
            foreach (var item in places)
            {
                if (item == null)
                    break;

                game.CardService.TakeCardFromDeck(
                    item.GetPlayerId,
                    deck,
                    CT.TOP_CARD,
                    bufferCount,
                    true, 
                    false);
            }
        }

        Complete();
    }

    /// <summary>
    /// Выбросить карты в сброс. Ждём когда игрок выберет нужное количество карт.
    /// </summary>
    public void DiscardCards(PlayerTarget target, byte cardCount)
    {
        PlayerPlace[] targetPlaces = GetPlayerPlacesTarget(target);
        if (targetPlaces != null)
        {
            if (SetMinOfPossibleMaxSelectedCards(targetPlaces[0], cardCount))
            {
                // wait to select
                cardsClickWaiting = game.CardService.MaxSelectedCards;
                cardsClickCallback = nameof(DiscardCardsCallback);
                targetPlaces[0].GetPlayerCardsZone.UpdateCardInteractState(true);
                ShowTip(game.Lang.Translate("disacrd_extra_cards_in_hand").Replace("%0", cardsClickWaiting.ToString()));
                return;
            }
        }
        Complete();
    }

    public void DiscardCardsCallback()
    {
        // нужные карты были выбранны
        game.CardService.ReturnSelectedCardsToDeck(game.DeckService.GetDiscardDeck);
        Complete();
    }

    // TODO: target player id?
    private void ShowTip(string text)
    {
        game.PlayerService.LocalPlayerPlace.SetWarnText(text);
    }

    /// <summary> Set GetStageService.RepeatStage2 to true and complete. </summary>
    public void RepeatStage2()
    {
        game.GetStageService.RepeatStage2 = true;
        Complete();
    }

    private bool SetMinOfPossibleMaxSelectedCards(PlayerPlace place, int cardCount)
    {
        game.CardService.MaxSelectedCards = Mathf.Min(cardCount, place.GetPlayerCardsZone.CardsCount);
        return game.CardService.MaxSelectedCards != 0;
    }

    /// <summary> Get players from PlayerTarget. Return null if no players. </summary>
    private PlayerPlace[] GetPlayerPlacesTarget(PlayerTarget target)
    {
        if (activeEventContext == null)
            game.Log($"{nameof(GetPlayerPlacesTarget)}: activeEventContext = null!", LogType.Error);

        if (target == PlayerTarget.ActivePlayer)
        {
            return new PlayerPlace[] { activeEventContext.GetPlayerPlace() };
        }

        if (bufferPlayerTarget == PlayerTarget.SelectedPlayers)
        {
            if (activeEventContext.SelectedPlayers.Count == 0)
                return new PlayerPlace[0];

            var data = new PlayerPlace[activeEventContext.SelectedPlayers.Count];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = activeEventContext.SelectedPlayers[i];
            }
            return data;
        }

        game.Log($"GetPlayerPlacesTarget: Undefined enum type PlayerTarget.{bufferPlayerTarget}!", LogType.Error);
        return null;
    }

    private PlayerPlace GetRandomPlayerPlace(bool canSelectSelf)
    {
        int rndPlace = Random.Range(0, CT.MAX_PLAYERS);
        for (int i = 0; i < CT.MAX_PLAYERS; i++)
        {
            var place = game.GetPlayerPlaces[rndPlace];
            if (place.HasPlayer)
            {
                if (place.IsMyPlace)
                {
                    game.Log($"My place {rndPlace}", LogType.Warning);
                    if (canSelectSelf)
                        return place;
                    continue;
                }
                game.Log($"NOT My place {rndPlace}", LogType.Warning);
                return place;
            }

            rndPlace++;
            if (rndPlace >= CT.MAX_PLAYERS - 1)
                rndPlace = 0;
        }
        game.Log($"{nameof(GetRandomPlayerPlace)}: PlayerPlace not found!", LogType.Warning);
        return null;
    }

    /// <summary> Завершить текущее событие и перейти к следующему. </summary>
    public void Complete()
    {
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_Complete));
    }

    [NetworkCallable]
    public void NetAll_Complete()
    {
        bool isOwner = game.NetService.IsOwner();
        if (isOwner)
            game.Log("Complete: " + game.AutoPlayCardService.GetCurrentEvent(), debug: true);

        if (game.GetStageService.GameStage != GameStageEnum.Stage2)
            game.Log($"Complete not in Stage 2 (got {game.GetStageService.GameStage})!", LogType.Warning);

        ResetData();
        game.ArrowService.HideAllArrows();
        game.CardService.DeselectAllCards();
        game.CardService.MaxSelectedCards = 0;
        game.GetStageService.TurnPlayerPlace.SetWarnText("");

        if (isOwner)
        {
            game.AutoPlayCardService.NextEvent();
        }
    }

}
