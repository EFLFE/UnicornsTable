using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Enums;
using VRC.Udon.Common.Interfaces;

public enum InsertEventValueAtEnum
{
    Begin,
    End,
    AfterCurrentEvent
}

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class AutoPlayCardService : UdonSharpBehaviour
{
    public const string EVENT_FOR_SELECTED_PLAYER = "forSelectedPlayers";
    //public const string EVENT_SET_ACTIVE_CARD = "card";
    //public const string EVENT_SET_ACTIVE_PLAYER = "player";

    [Header("AutoPlayCardService")]

    GameController game;
    Card playingCard;
    bool waitToApplyCard;

    int eventIndex;
    StringList eventsList;

    /// <summary> Get current playing card or null. </summary>
    public Card GetPlayingCard => playingCard;
    public bool CanPlayCard;

    public void Init(GameController game)
    {
        this.game = game;
        eventsList = game.ListManager.NewStringList();
        eventsList.BindCustomEventOnCollectionChanged(this, nameof(WhenEventsListChanged));
    }

    public void FullReset()
    {
        playingCard = null;
        waitToApplyCard = false;
        eventIndex = -1;
        UpdateDebugInfo();
    }

    /// <summary> Internal event. </summary>
    public void WhenEventsListChanged()
    {
        UpdateDebugInfo();
    }

    public void ApplyPlayingCard()
    {
        if (waitToApplyCard)
        {
            // and play card
            waitToApplyCard = false;
            EndStage2();
        }
    }

    /// <summary>
    /// Play single selected card from Player place hand. Synced.
    /// </summary>
    public void PlaySelectedCard(PlayerPlace playerPlace)
    {
        if (waitToApplyCard)
        {
            // and play card
            waitToApplyCard = false;
            EndStage2();
            return;
        }

        if (!game.CardService.HasSelectedCards)
        {
            game.Log("PlaySelectedCard: No selected cards!", LogType.Warning);
            return;
        }

        var card = game.CardService.ReadSelectedCards[0];
        PlayCard(playerPlace, card);
    }

    public void PlayCard(PlayerPlace playerPlace, Card card)
    {
        // проверить ещё раз что мы можем играть карту, для которого есть свободный слот в стойле
        if (card.Data.CardType == CardTypeEnum.BabyUnicorn
            || card.Data.CardType == CardTypeEnum.BasicUnicorn
            || card.Data.CardType == CardTypeEnum.MagicalUnicorn
            || card.Data.CardType == CardTypeEnum.Upgrade)
        {
            byte slotID = game.SlotService.FindCorrectFreeCellSlotIdForCard(card, playerPlace);
            if (slotID == byte.MaxValue)
            {
                game.Log("PlayCard FindCorrectFreeCellSlotIdForCard: Free slot not found!", LogType.Warning);
                return;
            }
        }

        game.GetStageService.WhenPlayerPlayCard();
        game.NetService.SayAllPlayCard((byte)playerPlace.GetPlaceNumber, card.ID);
        // => NetAll_PlayCard
    }

    /// <summary> Player play a card. Network event for all. </summary>
    public void NetAll_PlayCard(byte placeNumber, ushort cardID)
    {
        if (game.IsDebugMode)
            game.Log($"NetAll_PlayCard: placeNumber={placeNumber}, cardID={cardID}");

        CanPlayCard = false;
        game.CardService.FindCardById(cardID, out playingCard);
        PlayerPlace place = game.GetPlayerPlaces[placeNumber - 1];

        // определить заранее куда ложить карту, пока это не переопределится
        if (playingCard.Data.CardType == CardTypeEnum.Magic || playingCard.Data.CardType == CardTypeEnum.Downgrade)
        {
            // для штрафа мы можем не знать заранее какому игроку его отдать
            game.CardService.SetCardSlot(playingCard, place.GetStable.SpellCell.SlotID, (ushort)place.GetPlayerId, false, false, true);
        }
        else if (playingCard.Data.CardType == CardTypeEnum.Instant)
        {
            // TODO: Play Tpru
        }
        else
        {
            game.CardActionSet.PlayCardPlaceNumber = place.GetPlaceNumber;

            if (game.CardService.IsCardTypeForStable(playingCard.Data.CardType)
                && game.CardActionSet.PlayCardPlaceNumber >= 1
                && game.CardActionSet.PlayCardPlaceNumber <= 8)
            {
                // stable
                byte slotID = game.SlotService.FindCorrectFreeCellSlotIdForCard(playingCard, place);
                if (!game.CardService.SetCardSlot(playingCard, slotID, (ushort)place.GetPlayerId, false,false, true))
                {
                    // slot not found. Send to discard deck
                    game.CardService.SetCardSlot(playingCard, game.DeckService.GetDiscardDeck.SlotID, (ushort)place.GetPlayerId,false,false,true);
                }
            }
        }

        game.Lang.GetCardLocal(playingCard.ID, out string cardTitle, out string cardDesc);
        game.Log($"User '{place.GetPlayerName}' play '{cardTitle}'");

        game.PlayCardEvent.Show(playingCard, false);
        game.CardActionSet.Helper.TrySetActiveCard(playingCard.ID);
        game.CardActionSet.Helper.TrySetActivePlayer(placeNumber);
        UpdateDebugInfo();

        if (game.GetStageService.IsMyTurn || game.GetStageService.IsBotTurn)
        {
            if (playingCard.Data.Play.Length != 0)
            {
                // add play events
                eventIndex = -1;
                game.CardActionSet.Helper.ResetData();

                foreach (var eventName in playingCard.Data.Play)
                {
                    if (eventName.Equals(EVENT_FOR_SELECTED_PLAYER, System.StringComparison.OrdinalIgnoreCase))
                        eventsList.Add(eventName);
                    else
                        eventsList.Add($"{eventName},{placeNumber},{cardID}");
                }

                //eventsList.Add($"{nameof(CardActionSet.Complete)}");
                NextEvent();
            }
            else
            {
                // no play data. end stage 2 (wait to click)
                EndOfEvents();
            }
        }
    }

    public void InsertEvent(string eventName, InsertEventValueAtEnum insertAt)
    {
        if (string.IsNullOrEmpty(eventName))
        {
            game.Log("InsertEvent: eventName has no value!", LogType.Error);
            return;
        }

        if (insertAt == InsertEventValueAtEnum.End)
            eventsList.Add(eventName);
        else if (insertAt == InsertEventValueAtEnum.Begin)
            eventsList.Insert(0, eventName);
        else if (insertAt == InsertEventValueAtEnum.AfterCurrentEvent)
            eventsList.Insert(eventIndex + 1, eventName);
    }

    public void InsertEvent(string[] eventNameSet, InsertEventValueAtEnum insertAt)
    {
        if (eventNameSet == null || eventNameSet.Length == 0)
        {
            game.Log("InsertEvent: eventNameSet has no value!", LogType.Error);
            return;
        }

        if (insertAt == InsertEventValueAtEnum.End)
            eventsList.Add(eventNameSet);
        else if (insertAt == InsertEventValueAtEnum.Begin)
        {
            for (int i = eventNameSet.Length - 1; i >= 0; i--)
                eventsList.Insert(0, eventNameSet[i].Trim());
        }
        else if (insertAt == InsertEventValueAtEnum.AfterCurrentEvent)
        {
            for (int i = eventNameSet.Length - 1; i >= 0; i--)
                eventsList.Insert(eventIndex + 1, eventNameSet[i].Trim());
        }
    }

    private void EndStage2()
    {
        if (playingCard == null)
        {
            game.Log("EndStage2: playingCard is null!", LogType.Error);
            return;
        }

        game.GetStageService.TurnPlayerPlace.GetPlayerCardsZone.CanPlaySelectedCard(false, null);

        // send card to
        if (!game.CardService.IsCardTypeForStable(playingCard.Data.CardType))
        {
            // discard deck
            byte slotID = game.DeckService.GetDiscardDeck.SlotID;
            var whoPlayerId = (ushort)game.GetStageService.TurnPlayerPlace.GetPlayerId;
            if (!game.CardService.SetCardSlot(playingCard, slotID, whoPlayerId,false,false,true))
            {
                // slot not found. Send to discard deck
                game.CardService.SetCardSlot(playingCard, game.DeckService.GetDiscardDeck.SlotID, whoPlayerId,false,false,true);
            }
        }

        playingCard = null;
        game.GetStageService.ActivateStage3();
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_EndStage2));
    }

    [NetworkCallable]
    public void NetAll_EndStage2()
    {
        game.PlayCardEvent.Hide();
    }

    public string GetCurrentEvent()
    {
        if (eventIndex > -1 && eventIndex < eventsList.Count)
            return eventsList[eventIndex];
        return "";
    }

    public void NextEvent()
    {
        // to avoid RecursiveMethod
        for (int i = 0; i < 99; i++)
        {
            if (InternalNextEvent())
                break;
        }
    }

    // return false if need call again
    private bool InternalNextEvent()
    {
        eventIndex++;

        if (playingCard == null)
            game.Log("- playingCard = null!", LogType.Error);

        if (eventIndex < eventsList.Count)
        {
            string nextEvent = eventsList[eventIndex];
            game.Log("NextEvent: " + nextEvent);

            if (nextEvent.StartsWith(EVENT_FOR_SELECTED_PLAYER, System.StringComparison.OrdinalIgnoreCase))
            {
                // fsp/ForSelectedPlayers = TakeCardFromStable, DiscardCard
                string[] eventAndArgs = nextEvent.Split('=');
                string eventName = eventAndArgs[0].Trim();
                string[] args = eventAndArgs[1].Split(',', System.StringSplitOptions.RemoveEmptyEntries);

                if (args.Length == 0)
                {
                    game.Log($"- '{nextEvent}' has no args!", LogType.Error);
                }
                else
                {
                    for (int i = 0; i < args.Length; i++)
                        args[i] = args[i].Trim();

                    game.CardActionSet.Args = args;
                    game.CardActionSet.Helper.AddEventsForSelectedPlayers(args);

                    UpdateDebugInfo();
                    return false;
                }
            }
            else
            {
                // [event name],[active player place num],[card id]
                string[] nextEventData = nextEvent.Split(',');

                if (ushort.TryParse(nextEventData[2], out var cardID))
                {
                    if (!game.CardActionSet.Helper.TrySetActiveCard(cardID))
                        return false;
                }
                else
                    game.Log($"NextEvent '{nextEvent}': Bad number format for card id!", LogType.Error);

                if (byte.TryParse(nextEventData[1], out var activePlayerPlaceNum))
                {
                    if (!game.CardActionSet.Helper.TrySetActivePlayer(activePlayerPlaceNum))
                        return false;
                }
                else
                    game.Log($"NextEvent '{nextEvent}': Bad number format for active player place num!", LogType.Error);

                game.CardActionSet.SendCustomEventDelayedSeconds(nextEventData[0].Trim(), 1f, EventTiming.FixedUpdate);
            }
        }
        else
        {
            EndOfEvents();
        }

        UpdateDebugInfo();
        return true;
    }

    // complite current stage after all events
    private void EndOfEvents()
    {
        bool isMyTrun = game.GetStageService.IsMyTurn;
        bool botTurn = game.GetStageService.IsBotTurn;
        game.Log($"End of events. Stage = {game.GetStageService.GameStage}, my turn = {isMyTrun}, bot turn = {botTurn}");

        eventsList.Clear();
        game.CardActionSet.Helper.FullReset();

        if (game.GetStageService.GameStage == GameStageEnum.Stage2 && (isMyTrun || botTurn))
        {
            if (playingCard == null)
            {
                game.Log("EndOfEvents: playingCard == null!", LogType.Error);
                return;
            }

            waitToApplyCard = true;
            if (botTurn)
            {
                SendCustomEventDelayedSeconds(nameof(ApplyPlayingCard), 2.5f, EventTiming.FixedUpdate);
            }
            else
            {
                var zone = game.GetStageService.TurnPlayerPlace.GetPlayerCardsZone;
                zone.SendCustomEventDelayedSeconds(nameof(PlayerCardsZone.CanApplySelectedCard), 0.5f, EventTiming.FixedUpdate);
            }
        }
    }

    private void UpdateDebugInfo()
    {
        if (game.IsDebugMode)
        {
            string text = $"Index={eventIndex}, Active={game.CardActionSet.Helper.DebugInfo()}\n";
            for (int i = 0; i < eventsList.Count; i++)
            {
                if (i == eventIndex)
                    text += $"| > {eventsList[i]}\n";
                else
                    text += $"| {eventsList[i]}\n";
            }
            game.GameUI.AutoPlayInfoText = text;
        }
    }

}
