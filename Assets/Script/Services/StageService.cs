using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Enums;
using VRC.Udon.Common.Interfaces;

public enum GameStageEnum
{
    NotStarted,
    // TODO: Prepare (select baby unicorn)
    Stage1, // activate card or draw card
    Stage2, // play card
    Stage3, // discard cards
    EndGame,
}

// every stage manager
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class StageService : UdonSharpBehaviour
{
    [SerializeField] GameObject activePlayerPS; // todo: get from Assets

    GameController game;
    GameStageEnum localGameStage;

    public bool GameIsActive { get; private set; }

    public bool RepeatStage2;

    public GameStageEnum GameStage
    {
        get => localGameStage;
        set
        {
            if (game.IsDebugMode)
                game.Log($"New game stage: {Ext.GameStageEnumToString(localGameStage)} -> {Ext.GameStageEnumToString(value)}");

            localGameStage = value;
            game.PlayerService.UpdateAllCardInteractState();
            // TODO: SFX stage
        }
    }

    /// <summary> Current player place turn (can be null). Synced. </summary>
    public PlayerPlace TurnPlayerPlace { get; private set; }

    public bool IsMyTurn
        => TurnPlayerPlace != null
        && game.PlayerService.IsLocalPlayerInGame
        && game.PlayerService.LocalPlayerPlace.GetPlayerId == TurnPlayerPlace.GetPlayerId;

    public bool IsBotTurn
        => TurnPlayerPlace != null
        && TurnPlayerPlace.IsBot
        && game.NetService.IsOwner();

    public void Init(GameController game)
    {
        this.game = game;
    }

    public void FullReset()
    {
        if (!game.AutoPlayMode)
            return;
        GameStage = GameStageEnum.NotStarted;
        activePlayerPS.SetActive(false);
        TurnPlayerPlace = null;
        RepeatStage2 = false;
    }

    public void StartGame()
    {
        if (game == null)
        {
            game.Log("StageService.StartGame: GameController is null!", LogType.Error);
            return;
        }

        // pre check
        if (game.PlayerService.PlayersInGame == 0)
        {
            game.Log("StageService.StartGame: No players to start the game!", LogType.Warning);
            return;
        }

        if (GameIsActive)
        {
            game.Log($"StageService.StartGame: Game still active ({localGameStage})!", LogType.Warning);
            return;
        }

        // find first player
        PlayerPlace firstPlayer = null;
        foreach (var item in game.GetPlayerPlaces)
        {
            if (item != null && item.HasPlayer)
            {
                firstPlayer = item;
                break;
            }
        }

        if (firstPlayer == null)
        {
            game.Log("StageService.StartGame: No first players found!", LogType.Error);
            return;
        }

        game.GameOptionsUI.LockForTime();

        if (game.NetService.IsOwner())
            NetOwner_PrepareNewGame_1();
        else
            SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_PrepareNewGame_1));
    }

    [NetworkCallable]
    public void NetOwner_PrepareNewGame_1()
    {
        if (GameIsActive)
            return;

        GameIsActive = true;

        if (game.PlayerService.PlayersInGame == 1)
        {
            // add bot for single player
            foreach (var item in game.GetPlayerPlaces)
            {
                if (!item.HasPlayer)
                {
                    var bot = game.PlayerDataService.CreatePlayerDataAsBot();
                    game.PlayerService.JoinPlayerToGame(bot, item.GetPlaceNumber, false);
                    break;
                }
            }
            // wait join net for all
            if (game.IsLocalMode)
                PrepareNewGame_2();
            else
                SendCustomEventDelayedSeconds(nameof(PrepareNewGame_2), 1.5f, EventTiming.FixedUpdate);
        }
        else
        {
            PrepareNewGame_2();
        }
    }

    public void PrepareNewGame_2()
    {
        var seed = (ushort)Random.Range(0, ushort.MaxValue);

        // перемешать, раздать всем 5 игральных карт + 1 карта из питомника
        game.DeckService.GetPlayableDeck.ShuffleCards(seed, false);
        game.DeckService.GetNurseryDeck.ShuffleCards(seed, false);

        var peekPlayCards = new ushort[game.PlayerService.PlayersInGame * 5];
        game.DeckService.GetPlayableDeck.TryPeekCardsId(peekPlayCards, peekPlayCards.Length);

        var peekNurseryCards = new ushort[game.PlayerService.PlayersInGame];
        game.DeckService.GetNurseryDeck.TryPeekCardsId(peekNurseryCards, peekNurseryCards.Length);

        byte firstPlayerStart = 0;
        foreach (var item in game.GetPlayerPlaces)
        {
            if (item.HasPlayer)
            {
                firstPlayerStart = (byte)item.GetPlaceNumber;
                break;
            }
        }

        if (firstPlayerStart == 0)
        {
            game.Log("StageService.PrepareNewGame: firstPlayerStart not found!", LogType.Error);
            return;
        }

        game.NetService.SayAllStartNewGame(seed, peekPlayCards, peekNurseryCards, firstPlayerStart);
    }

    public void NetAll_StartNewGame(int seedInt, ushort[] peekPlayCards, ushort[] peekNurseryCards, byte firstPlayerStart)
    {
        ushort seed = (ushort)(seedInt % ushort.MaxValue);

        if (game.IsDebugMode)
            game.Log($"Start new game: seed={seed}; playCards={Ext.StringJoin(", ", peekPlayCards)}; nurseryCards={Ext.StringJoin(", ", peekNurseryCards)}");
        else
            game.Log("Start new game");

        GameIsActive = true;
        game.DeckService.GetPlayableDeck.ShuffleCards(seed, false);
        game.DeckService.GetPlayableDeck.ShuffleCards(seed, false);
        game.DeckService.GetNurseryDeck.ShuffleCards(seed, false);

        int playerIndex = -1;

        foreach (var item in game.GetPlayerPlaces)
        {
            if (item != null && item.HasPlayer)
            {
                playerIndex++;
                int startCardIndex = playerIndex * 5;
                Card card;

                for (int i = 0; i < 5; i++)
                {
                    card = game.DeckService.GetPlayableDeck.TryTakeCard(peekPlayCards[startCardIndex + i]);
                    if (card == null)
                        game.Log($"StartNewGame: Play Card id {startCardIndex + i} not found!", LogType.Error);
                    item.GetPlayerCardsZone.AddCard(card, false);
                }

                card = game.DeckService.GetNurseryDeck.TryTakeCard(peekNurseryCards[playerIndex]);
                if (card == null)
                    game.Log($"StartNewGame: Nursery id {startCardIndex} not found!", LogType.Error);

                item.GetStable.UnicornCells[0].PushCard(card, playSound: item.GetPlayerId == game.LocalPlayerId);
            }
        }

        ResetAndBlock();

        // Start first player
        if (game.NetService.IsOwner())
        {
            var firstPlayerPlace = game.GetPlayerPlaces[firstPlayerStart - 1];
            if (firstPlayerPlace.IsMyPlace)
                NextTurn(firstPlayerPlace);
        }

        game.GameOptionsUI.gameObject.SetActive(false);
    }

    private PlayerPlace GetNextPlayerPlace(PlayerPlace fromPlace)
    {
        int number = fromPlace.GetPlaceNumber - 1;
        for (int i = 0; i < 8; i++)
        {
            number = (number + 1) % 8;
            var place = game.GetPlayerPlaces[number];
            if (place.HasPlayer)
                return place;
        }
        game.Log("GetNextPlayerPlace: Place not found!", LogType.Error);
        return null;
    }

    [NetworkCallable]
    public void NetOwner_NextTurn()
    {
        SendCustomEventDelayedSeconds(nameof(NextTurn), 0.5f, EventTiming.FixedUpdate);
    }

    public void NextTurn()
    {
        ResetAndBlock();
        ClearHighLightPlace();
        NextTurn(GetNextPlayerPlace(TurnPlayerPlace));
    }

    private void NextTurn(PlayerPlace place)
    {
        if (place == null)
        {
            game.Log("NextTurn: Place is null!", LogType.Error);
            return;
        }

        game.Log($"Next turn: {place.GetPlayerName}");

        TurnPlayerPlace = place;
        //game.AutoPlayCardService.ActivePlayerPlace = place;
        game.CardService.MaxSelectedCards = 0;
        game.CardService.DeselectAllCards();
        game.CardActionSet.Helper.FullReset();

        bool isMyPlace = place.IsMyPlace;

        if (isMyPlace && !place.IsBot)
            game.Sounds.PlayNextTurn(true);

        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_SetTurnPlayerPlace), place.GetPlaceNumberByte);
        SendCustomEventDelayedSeconds(nameof(ActivateStage1), 1f, EventTiming.FixedUpdate);
    }

    // Все должны знать кто ходит
    [NetworkCallable]
    public void NetAll_SetTurnPlayerPlace(byte turnPlayerPlaceNumber)
    {
        TurnPlayerPlace = game.GetPlayerPlaces[turnPlayerPlaceNumber - 1];
        SetHighLightPlace(TurnPlayerPlace);
    }

    // start turn card events and draw card
    public void ActivateStage1(/*custom event*/)
    {
        GameStage = GameStageEnum.Stage1;

        game.AutoPlayCardService.FullReset();
        // TODO: show card that can be activate on this stage

        if (TurnPlayerPlace.IsBot)
            DrawCardOnStage1Event();
        else
            SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_ActivateStage1));
    }

    [NetworkCallable]
    public void NetAll_ActivateStage1()
    {
        if (!IsMyTurn)
            return;

        TurnPlayerPlace.SetWarnText(game.Lang.Translate("stage_1_info"));
        game.ArrowService.CreateArrow(game.DeckService.GetPlayableDeck.SlotPos, Quaternion.identity, this, nameof(DrawCardOnStage1Event));
    }

    public void DrawCardOnStage1Event(/*custom event*/)
    {
        game.Log("DrawCardOnStage1Event", debug: true);
        game.ArrowService.HideAllArrows();
        TurnPlayerPlace.SetWarnText("");
        game.CardService.TakeCardFromDeck(TurnPlayerPlace.GetPlayerId, game.DeckService.GetPlayableDeck, CT.TOP_CARD, 1, true, false);
        SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_ActivateStage2));
    }

    [NetworkCallable]
    public void NetOwner_ActivateStage2()
    {
        SendCustomEventDelayedSeconds(nameof(ActivateStage2), 0.5f, EventTiming.FixedUpdate);
    }

    // play card or draw card
    public void ActivateStage2(/*custom event*/)
    {
        // Owner
        GameStage = GameStageEnum.Stage2;

        if (TurnPlayerPlace.IsBot)
            BotMoveOnStage2();
        else
            SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_ActivateStage2));
    }

    [NetworkCallable]
    public void NetAll_ActivateStage2()
    {
        if (!IsMyTurn)
            return;

        game.ArrowService.CreateArrow(game.DeckService.GetPlayableDeck.SlotPos, Quaternion.identity, this, nameof(DrawCardOnStage2Event));
        TurnPlayerPlace.SetWarnText(game.Lang.Translate("stage_2_info"));

        // draw card before play card from hand option
        game.AutoPlayCardService.CanPlayCard = true;
        game.CardService.MaxSelectedCards = 1;
    }

    // сделать ход случайной доступной картой. Если такой карты нет - взять карту
    private void BotMoveOnStage2()
    {
        var zone = TurnPlayerPlace.GetPlayerCardsZone;
        if (zone.CardsCount != 0)
        {
            var cardList = zone.GetCardListToReadOnly;
            for (int i = 0; i < cardList.Count; i++)
            {
                var card = cardList[i];
                if (card.AllowClick)
                {
                    game.CardService.SelectCard(card);
                    game.AutoPlayCardService.PlaySelectedCard(TurnPlayerPlace);
                    return;
                }
            }
        }
        // no cards
        DrawCardOnStage2Event();
    }

    public void DrawCardOnStage2Event()
    {
        game.Log("DrawCardOnStage2Event", debug: true);
        ResetAndBlock();
        game.CardService.TakeCardFromDeck(TurnPlayerPlace.GetPlayerId, game.DeckService.GetPlayableDeck, CT.TOP_CARD, 1, true, false);
        SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_ActivateStage3));
    }

    [NetworkCallable]
    public void NetOwner_ActivateStage3()
    {
        SendCustomEventDelayedSeconds(nameof(ActivateStage3), 0.5f, EventTiming.FixedUpdate);
    }

    // discard cards
    public void ActivateStage3()
    {
        // Owner
        if (RepeatStage2)
        {
            if (game.IsDebugMode)
                game.Log("Repeat stage 2");
            ActivateStage2();
            RepeatStage2 = false;
            return;
        }

        GameStage = GameStageEnum.Stage3;

        int cardsInHand = TurnPlayerPlace.GetPlayerCardsZone.CardsCount;
        if (cardsInHand > CT.MAX_CARDS_IN_HAND)
        {
            // discard cards
            var cardsCount = (byte)(cardsInHand - CT.MAX_CARDS_IN_HAND);

            if (TurnPlayerPlace.IsBot)
            {
                var cardsList = TurnPlayerPlace.GetPlayerCardsZone.GetCardListToReadOnly;
                for (int i = 0; i < game.CardService.MaxSelectedCards; i++)
                {
                    game.CardService.SelectCard(cardsList[i]);
                }

                DiscardExtraCardsOnStage3Event();
            }
            else
            {
                SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_DiscardCardsOnStage3), cardsCount);
            }
        }
        else
        {
            NextTurn();
        }
    }

    [NetworkCallable]
    public void NetAll_DiscardCardsOnStage3(byte cardsCount)
    {
        if (!IsMyTurn)
            return;

        game.CardService.MaxSelectedCards = cardsCount;
        game.ArrowService.CreateArrow(game.DeckService.GetDiscardDeck.SlotPos, Quaternion.identity, this, nameof(DiscardExtraCardsOnStage3Event));
        TurnPlayerPlace.SetWarnText(game.Lang.Translate("disacrd_extra_cards_in_hand").Replace("%0", game.CardService.MaxSelectedCards.ToString()));
    }

    // arrow event
    public void DiscardExtraCardsOnStage3Event()
    {
        if (game.CardService.SelectedCardsCount != game.CardService.MaxSelectedCards)
            return;

        game.CardService.ReturnSelectedCardsToDeck(game.DeckService.GetDiscardDeck);
        ResetAndBlock();
        SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_NextTurn));
    }

    public void WhenPlayerPlayCard() => ResetAndBlock();

    // no allow to select card, hide all arrows, deselect all, hide all help text, no any card can be clicked
    private void ResetAndBlock()
    {
        game.Log("ResetAndBlock", debug: true);
        game.CardService.MaxSelectedCards = 0;
        game.CardService.DeselectAllCards();
        game.ArrowService.HideAllArrows();
        game.PlayerService.UpdateAllCardInteractState(canClick: false);
        if (TurnPlayerPlace != null)
            TurnPlayerPlace.SetWarnText("");
    }

    private void SetHighLightPlace(PlayerPlace place)
    {
        activePlayerPS.transform.SetPositionAndRotation(place.transform.position, place.transform.rotation);
        activePlayerPS.SetActive(true);
    }

    private void ClearHighLightPlace()
    {
        activePlayerPS.SetActive(false);
    }

    /// <summary> Check card can be clicked to play. </summary>
    public bool CardCanBeClickedToPlay(Card card)
    {
        if (localGameStage == GameStageEnum.Stage1)
            return false;

        if (TurnPlayerPlace.IsBot && !game.NetService.IsOwner())
            return false;
        if (!TurnPlayerPlace.IsBot && !IsMyTurn)
            return false;

        if (localGameStage == GameStageEnum.Stage2) // enable all but tpru and conditions
        {
            if (card.Data.CardType == CardTypeEnum.Instant)
            {
                return false;
            }
            else if (card.Data.PlayConditions != null && card.Data.PlayConditions.Length != 0)
            {
                // filter
                game.CardActionSet.ConditionResult = true; // default value

                foreach (string playConditions in card.Data.PlayConditions)
                {
                    game.Log("TODO: " + playConditions, LogType.Warning);
                    //game.CardActionSet.SendCustomEvent(playConditions);
                }

                return game.CardActionSet.ConditionResult;
            }
            else
                return true;
        }

        return localGameStage == GameStageEnum.Stage3;
    }

}
