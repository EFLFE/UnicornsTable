using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardService : UdonSharpBehaviour
{
    float MAX_DIST_MAGNET_TO_SELECT_SLOT = 0.15f;

    [Header("Card Service")]
    [SerializeField] GameObject selectedCardFXPrefab;
    [SerializeField] GameObject dropPoint;
    [SerializeField] float dropPointRotateSpeed;
    [SerializeField] bool moveAllSelectedCardsOnDrop;

    GameController game;
    SlotObject slotToMove; // CurrentPickedUpCard

    // pair list
    CardList selectedCardList;
    GameObjectList selectedCardFXList;

    public int MaxSelectedCards;

    public bool HasSelectedCards => selectedCardList.Count != 0;
    public int SelectedCardsCount => selectedCardList.Count;
    public Card CurrentPickedUpCard { get; set; }
    public CardList ReadSelectedCards => selectedCardList;

    public void Init(GameController game)
    {
        this.game = game;
        selectedCardList = game.ListManager.NewCardList(CardCell.MAX_CARDS_IN_CELL);
        selectedCardFXList = game.ListManager.NewGameObjectList(CardCell.MAX_CARDS_IN_CELL);
        Ext.SetActiveFast(dropPoint, false);
        MaxSelectedCards = game.AutoPlayMode ? 0 : 99;
    }

    public void ManualUpdate()
    {
        Card[] allCards = game.GetAllCards;
        for (int i = 0; i < allCards.Length; i++)
        {
            allCards[i].ManualUpdate();
        }

        // update card fx pos
        for (int i = 0; i < selectedCardList.Count; i++)
        {
            Card card = selectedCardList[i];
            Vector3 cardPos = card.transform.position;
            var fxCardPos = new Vector3(cardPos.x, cardPos.y + 0.0003f, cardPos.z);
            Transform cardFxTran = selectedCardFXList[i].transform;

            if (cardFxTran.position != fxCardPos)
                cardFxTran.SetPositionAndRotation(
                    new Vector3(cardPos.x, cardPos.y + 0.0003f, cardPos.z),
                    card.transform.rotation);

            // TODO: FX object not scaled when pickup
        }

        // hold card to place near of any slot
        if (CurrentPickedUpCard != null)
        {
            if (game.SlotService.FindNearSlotObject(CurrentPickedUpCard.GetPos, maxDist: MAX_DIST_MAGNET_TO_SELECT_SLOT, out var slotObj))
            {
                // 1,2,3: Deck of cards
                // 4-11: Player places
                if (slotToMove == null || slotToMove.SlotID != slotObj.SlotID)
                {
                    // new slot
                    game.Sounds.PlayBlip(slotObj.SlotPos);
                }

                slotToMove = slotObj;

                dropPoint.transform.position = slotObj.SlotPos;
                dropPoint.transform.Rotate(0, dropPointRotateSpeed * Time.deltaTime, 0);
                Ext.SetActiveFast(dropPoint, true);
            }
            else
            {
                Ext.SetActiveFast(dropPoint, false);
                slotToMove = null;
            }
        }
        else
        {
            Ext.SetActiveFast(dropPoint, false);
            slotToMove = null;
        }

        if (Input.GetKeyDown(game.Config.PC_TakeCardToHand))
            TakeSelectedCards();
    }

    // перетаскивание карты руками
    // Card => WhenInteractDrop
    public void TryApplyCurrentPickedUpCard()
    {
        if (CurrentPickedUpCard == null || slotToMove == null)
            return;

        Ext.SetActiveFast(dropPoint, false);

        // нельзя перемещать другим игрокам руками и себе
        var zoneToMove = slotToMove.GetComponent<PlayerCardsZone>();
        if (zoneToMove != null && zoneToMove.GetPlayerPlace.GetPlayerId != game.LocalPlayerService.Player.playerId)
            return;

        if (CurrentPickedUpCard.InsidePlayerPlace != null)
        {
            // нельзя перемещать в зоны дпугих игроков
            if (zoneToMove != null && CurrentPickedUpCard.InsidePlayerPlace.GetPlayerId == zoneToMove.GetPlayerPlace.GetPlayerId)
                return;

            // а ещё нельзя брать карты чужого игрока и перетаскивать куда либо
            if (CurrentPickedUpCard.InsidePlayerPlace.GetPlayerId != game.LocalPlayerService.Player.playerId)
                return;
        }

        bool cardInsideZone = CurrentPickedUpCard.InsidePlayerPlace != null;

        // вот теперь можно
        SetCardSlot(CurrentPickedUpCard, slotToMove.SlotID, game.LocalPlayerId, false, !moveAllSelectedCardsOnDrop, true);

        if (cardInsideZone && CurrentPickedUpCard.InsideCell != null)
            PlayCardAnnonce(CurrentPickedUpCard);

        if (moveAllSelectedCardsOnDrop)
        {
            for (int i = 0; i < selectedCardList.Count; i++)
                SetCardSlot(selectedCardList[i], slotToMove.SlotID, game.LocalPlayerId, false, true, true);
        }

        DeselectAllCards();
    }

    /// <summary>
    /// Найти карту под фокусом и выделить её. PC only.
    /// </summary>
    public void SelectCardInFocus()
    {
        // нельзя выделять тому кто не в игре
        if (!game.PlayerService.IsLocalPlayerInGame)
            return;

        var card = game.MyInteraction.GetHoveredObject.GetComponent<Card>();
        if (card != null && !card.IsPickedUp)
            ToggleSelectedCard(card);
    }

    /// <summary>
    /// Положить выделенные карты повер клетки, на которой находится карта под фокусом.
    /// Или положить в колоду.
    /// </summary>
    public bool PutCardsOverCardOrDeck()
    {
        if (!game.PlayerService.IsLocalPlayerInGame || !HasSelectedCards)
            return false;

        var hoveredObj = game.MyInteraction.GetHoveredObject;
        if (hoveredObj == null)
            return false;

        Ext.ExtractMyInteractObject(hoveredObj, out Card card, out CardCell cell, out DeckOfCards deck, out PlayerCardsZone zone);

        if (card != null)
        {
            // put on card in cell
            if (!card.IsPickedUp && card.InsideCell != null)
            {
                byte slotID = card.InsideCell.SlotID;
                SetSelectedCardsSlot(slotID, false, true);
                return true;
            }
        }
        else if (deck != null)
        {
            // push in deck
            SetSelectedCardsSlot(deck.SlotID, false, true);
            return true;
        }
        else if (hoveredObj != null)
        {
            // push in deck
            SetSelectedCardsSlot(cell.SlotID, false, true);
            return true;
        }
        return false;
    }

    public void ToggleSelectedCard(Card card)
    {
        if (card != null)
        {
            if (card.IsSelected)
                DeselectCard(card);
            else
                SelectCard(card);
        }
    }

    public void SelectCard(Card card)
    {
        bool isBot = false;
        if (game.AutoPlayMode)
            isBot = game.GetStageService.TurnPlayerPlace.IsBot;

        if (!isBot && card.InsidePlayerPlace != null)
        {
            // нельяз выделять чужие карты из рук если тот не разрешил
            int localPlayerId = game.LocalPlayerService.Player.playerId;
            var localPlace = game.PlayerService.FindPlayerPlace(localPlayerId);
            if (localPlace == null)
                return;

            if (card.InsidePlayerPlace.GetPlayerId != localPlayerId && !card.InsidePlayerPlace.TheftAllowed(localPlace.GetPlaceNumber))
                return;

            //Debug.Log($"localPlace.GetPlayerId = {localPlace.GetPlayerId}; localPlace.ID={localPlace.GetPlaceNumber}; localPlayerId={localPlayerId};// card.InsidePlayerPlace.ID={card.InsidePlayerPlace.GetPlaceNumber};");
        }

        if (selectedCardList.Count >= MaxSelectedCards)
        {
            if (MaxSelectedCards > 1)
                return;
            // select only one: deselect current card
            DeselectAllCards();
        }

        selectedCardFXList.Add(Instantiate(selectedCardFXPrefab));
        selectedCardList.Add(card);
        card.IsSelected = true;
        game.Sounds.PlayToggleSelectedCard(card.GetPos);
        SelectedCardsChanged();
    }

    public void DeselectCard(Card card)
    {
        card.IsSelected = false;
        int index = selectedCardList.IndexOf(card);
        if (index == -1)
            return;

        Destroy(selectedCardFXList[index]);

        selectedCardList.RemoveAt(index, false);
        selectedCardFXList.RemoveAt(index, false);
        game.Sounds.PlayToggleSelectedCard(card.GetPos);
        SelectedCardsChanged();
    }

    public void DeselectAllCards()
    {
        if (selectedCardList.Count == 0)
            return;

        for (int i = 0; i < selectedCardList.Count; i++)
        {
            selectedCardList[i].IsSelected = false;
            Destroy(selectedCardFXList[i]);
        }
        selectedCardList.Clear();
        selectedCardFXList.Clear();
        SelectedCardsChanged();
    }

    private void SelectedCardsChanged()
    {
        //game.Log(" * * * SelectedCardsChanged " + selectedCardList.Count.ToString());
        game.GameUI.ShowSelectedCardsInfo();

        if (game.AutoPlayMode)
        {
            // can play a card?
            var turnPlayer = game.GetStageService.TurnPlayerPlace;

            if (turnPlayer != null && !turnPlayer.IsBot)
            {
                turnPlayer.GetPlayerCardsZone.CanPlaySelectedCard(false, null);

                if (
                    //game.GetStageService.GameStage == GameStageEnum.Stage2 && null in tts mode
                    selectedCardList.Count == 1
                    && game.AutoPlayCardService.CanPlayCard)
                {
                    // only card from my hand
                    var card = selectedCardList[0];
                    if (card.InsidePlayerPlace != null && card.InsidePlayerPlace == turnPlayer)
                    {
                        turnPlayer.GetPlayerCardsZone.CanPlaySelectedCard(true, card);
                        //game.Log(" * * * SelectedCardsChanged => Show card button");
                    }
                }
            }

            game.CardActionSet.Helper.WhenSelectedCardsChanged();
        }
    }

    public void FullReset()
    {
        DeselectAllCards();
    }

    /// <summary>
    /// Get card from deck by player. Return taked cards ID.
    /// </summary>
    /// <param name="playerId"> Who. </param>
    /// <param name="deckOfCards"> From deck. </param>
    /// <param name="cardId"> Specific card id or default <see cref="CT.TOP_CARD"/>. </param>
    /// <param name="takeCount"> Default 1. </param>
    /// <param name="sayOtherNetwork"> Default false. </param>
    /// <param name="allowToClick"> Default false. </param>
    public ushort[] TakeCardFromDeck(int playerId, DeckOfCards deckOfCards, ushort cardId,
        int takeCount, bool sayOtherNetwork, bool allowToClick)
    {
        if (takeCount < 1)
            return null;

        // local player want to take a card from deck
        PlayerPlace playerPlace = game.PlayerService.FindPlayerPlace(playerId);
        if (playerPlace == null)
        {
            game.Log($"TakeCardFromDeck: PlayerPlace not found by id '{playerId}'!", LogType.Warning);
            return null;
        }

        var takedCards = new ushort[takeCount];
        for (int i = 0; i < takeCount; i++)
        {
            var card = deckOfCards.TryTakeCard(cardId);
            if (card == null)
            {
                game.Log($"TakeCardFromDeck: Card id {cardId} not found!", LogType.Warning);
                return null;
            }

            playerPlace.GetPlayerCardsZone.AddCard(card, true);
            card.CanClicked(allowToClick);
            takedCards[i] = card.ID;
        }

        if (sayOtherNetwork)
            game.NetService.SayOtherTakeCardFromDeck(deckOfCards.GetDeckType, playerId, takedCards);

        return takedCards;
    }

    /// <summary> Get cards from deck by player. </summary>
    /// <param name="playerId"> Who. </param>
    /// <param name="deckOfCards"> From deck. </param>
    /// <param name="cardId"> Specific cards id array. </param>
    public void TakeSeveralCardsFromDeck(int playerId, DeckOfCards deckOfCards, ushort[] cardId)
    {
        if (cardId == null)
        {
            game.Log($"TakeSeveralCardsFromDeck: CardId array is null!", LogType.Error);
            return;
        }

        // local player want to take a card from deck
        PlayerPlace playerPlace = game.PlayerService.FindPlayerPlace(playerId);
        if (playerPlace == null)
        {
            game.Log($"TakeSeveralCardsFromDeck: PlayerPlace not found by id '{playerId}'!", LogType.Error);
            return;
        }

        for (int i = 0; i < cardId.Length; i++)
        {
            var card = deckOfCards.TryTakeCard(cardId[i]);
            playerPlace.GetPlayerCardsZone.AddCard(card, true);
        }
    }

    public void UpdateVisibleAllCards()
    {
        foreach (var card in game.GetAllCards)
        {
            if (card.InsidePlayerPlace == null)
                card.HiddenCard = false;
            else // show only my card
                card.HiddenCard = card.InsidePlayerPlace.GetPlayerId != game.LocalPlayerService.Player.playerId;
        }
    }

    /// <summary>
    /// Shuffle deck localy and send network for others.
    /// </summary>
    public void ShuffleDeck(DeckOfCards deckOfCards)
    {
        var seed = (ushort)Random.Range(0, ushort.MaxValue);
        var deck = (byte)deckOfCards.GetDeckType;

        deckOfCards.ShuffleCards(seed, true);

        game.NetService.SayOthersShuffleDeck(deck, seed, game.LocalPlayerId);
    }

    /// <summary> binded (card plus). </summary>
    public void TakeSelectedCards()
    {
        if (!game.PlayerService.IsLocalPlayerInGame || selectedCardList.Count == 0)
            return;

        // TODO: фильтровать карты которые в руках и хочу опять себе же положить

        ushort localPlayerId = game.LocalPlayerId;
        PlayerPlace playerPlace = game.PlayerService.FindPlayerPlace(localPlayerId);
        byte slot = playerPlace.GetPlayerCardsZone.SlotID;

        for (int i = 0; i < selectedCardList.Count; i++)
            SetCardSlot(selectedCardList[i], slot, localPlayerId, force: false, deselect: true, sayOthersNet: true);

        var cardsIds = new ushort[selectedCardList.Count];
        for (int i = 0; i < selectedCardList.Count; i++)
            cardsIds[i] = selectedCardList[i].ID;

        game.NetService.SayOthersSetCardsSlot(slot, localPlayerId, cardsIds);
    }

    /// <summary>
    /// Moving selected cards to any available spot on the table, removing them from their current position.
    /// </summary>
    /// <param name="force"> default false </param>
    /// <param name="sayOthersNet"> default True </param>
    public bool SetSelectedCardsSlot(byte slotID, bool force, bool sayOthersNet)
    {
        if (!game.PlayerService.IsLocalPlayerInGame)
            return false;

        if (selectedCardList.Count == 0)
        {
            //if (game.IsDebugMode)
            //    game.Log("SetSelectedCardsSlot: No selected cards.");
            return false;
        }

        ushort localPlayerId = game.LocalPlayerId;
        var cardInsideZone = selectedCardList[0].InsidePlayerPlace != null;

        for (int i = 0; i < selectedCardList.Count; i++)
            SetCardSlot(selectedCardList[i], slotID, localPlayerId, force, deselect: false, sayOthersNet: false);

        if (sayOthersNet && cardInsideZone && selectedCardList[0].InsideCell != null)
            PlayCardAnnonce(selectedCardList[0]);

        if (sayOthersNet)
        {
            var cardsIds = new ushort[selectedCardList.Count];
            for (int i = 0; i < selectedCardList.Count; i++)
                cardsIds[i] = selectedCardList[i].ID;

            game.NetService.SayOthersSetCardsSlot(slotID, localPlayerId, cardsIds);
        }

        DeselectAllCards();
        return true;
    }

    // Показать всем что за карту играет игрок
    private void PlayCardAnnonce(Card card)
    {
        game.PlayCardEffectService.ActivateCardEffect(card.Data.CardType, card.InsideCell.SlotPos);
        game.PlayCardEvent.Show(card, true);
    }

    /// <summary>
    /// Moving a card to any available spot on the table, removing it from its current position.
    /// </summary>
    /// <param name="force"> Skip move animation. default false </param>
    /// <param name="deselect"> default false </param>
    /// <param name="sayOthersNet"> default True </param>
    /// <returns></returns>
    public bool SetCardSlot(Card card, byte slotID, ushort whoPlayerId, bool force, bool deselect, bool sayOthersNet)
    {
        if (!game.SlotService.FindSlot(slotID, out var deck, out var place, out var cell))
        {
            game.Log($"SetCardSlot: Slot {slotID} not found!", LogType.Error);
            return false;
        }

        if (deck != null)
        {
            PushCardToCorrectDeck(deck, card, force);
        }
        else if (place != null)
        {
            place.GetPlayerCardsZone.AddCard(card, true);
        }
        else if (cell != null)
        {
            cell.PushCard(card);
        }
        else
        {
            game.Log($"SetCardSlot: Slot {slotID} not found!", LogType.Error);
            return false;
        }

        if (deselect)
            DeselectCard(card);

        if (sayOthersNet)
            game.NetService.SayOthersSetCardsSlot(slotID, whoPlayerId, new ushort[] { card.ID });

        return true;
    }

    public void TryPlaceCardOnCardVR()
    {
        if (game.PlayerService.IsLocalPlayerInGame && CurrentPickedUpCard != null && CurrentPickedUpCard.InsideCell != null)
        {
            game.CardService.SetSelectedCardsSlot(CurrentPickedUpCard.InsideCell.SlotID, false, true);
        }
    }

    /// <summary> Local only. </summary>
    public DeckOfCards PushCardToCorrectDeck(DeckOfCards deck, Card card, bool force)
    {
        game.Sounds.PlaySlideCard(deck.gameObject.transform.position);
        if (deck.GetDeckType == DeckOfCardsTypeEnum.Nursery && card.Data.CardType != CardTypeEnum.BabyUnicorn)
        {
            // только малышей можно кидать в питомник
            deck = game.DeckService.GetDiscardDeck;
            deck.PushCard(card, false);
            return deck;
        }

        if (card.Data.CardType == CardTypeEnum.BabyUnicorn && deck.GetDeckType != DeckOfCardsTypeEnum.Nursery)
        {
            // малышей всегда кидать в питомник
            deck = game.DeckService.GetNurseryDeck;
            deck.PushCard(card, false);
            return deck;
        }

        deck.PushCard(card, force);
        return deck;
    }

    /// <summary> Put card to deck (net call <see cref="NetService.SayOthersSetCardsSlot"/>). Local only. </summary>
    public void ReturnSelectedCardsToDeck(DeckOfCards deck)
    {
        if (selectedCardList.Count == 0)
        {
            game.Log("ReturnSelectedCardstoDeck: No selected cards.");
            return;
        }

        var cardsId = new ushort[selectedCardList.Count];
        for (int i = 0; i < selectedCardList.Count; i++)
        {
            var card = selectedCardList[i];
            cardsId[i] = card.ID;
            PushCardToCorrectDeck(deck, card, false);
        }

        DeselectAllCards();
        game.NetService.SayOthersSetCardsSlot(deck.SlotID, game.LocalPlayerId, cardsId);
    }

    /// <summary>
    /// For the discard pile only: Mix it with the draw pile. Passes the command to the owner.
    /// </summary>
    public void MixDisacrdDeckWithPlayableRequest()
    {
        var discardDeck = game.DeckService.GetDiscardDeck;
        if (discardDeck.CardsCount == 0)
            return;

        game.NetService.SayOwnerMixDisacrdDeckWithPlayable();
    }

    public void MixDisacrdDeckWithPlayableLocal()
    {
        game.Log("MixDisacrdDeckWithPlayableLocal");
        var discardDeck = game.DeckService.GetDiscardDeck;
        if (discardDeck.CardsCount == 0)
            return;

        var playDeck = game.DeckService.GetPlayableDeck;
        playDeck.MixWith(discardDeck);
    }

    public bool FindCardById(ushort cardID, out Card card)
    {
        card = null;
        if (cardID == CT.TOP_CARD)
            return false;
        foreach (var item in game.GetAllCards)
        {
            if (item.ID == cardID)
            {
                card = item;
                return true;
            }
        }
        return false;
    }

    /// <summary> Является ли тип карты частью стойла, в котором она должна лежть? </summary>
    public bool IsCardTypeForStable(CardTypeEnum cardType)
    {
        return cardType == CardTypeEnum.BabyUnicorn
            || cardType == CardTypeEnum.Upgrade
            || cardType == CardTypeEnum.MagicalUnicorn
            || cardType == CardTypeEnum.Downgrade
            || cardType == CardTypeEnum.BasicUnicorn;
    }

}
