using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

// tip: playerId always new (join or rejoin) and start from 1
// https://creators.vrchat.com/worlds/udon/networking/events

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class NetService : UdonSharpBehaviour
{
    GameController game;
    VRCPlayerApi localPlayer;

    public void Init(GameController game)
    {
        this.game = game;
        localPlayer = Networking.LocalPlayer;
    }


    /// <summary>
    /// Send full reset with current config. Send current config also.
    /// </summary>
    public void FullReset(ushort playerIdInitiator, ushort rndSeed, bool twoPlayerMode, bool extraCards)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(NetAll_FullReset),
            playerIdInitiator, rndSeed, twoPlayerMode, extraCards);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 1)]
    public void NetAll_FullReset(ushort playerIdInitiator, ushort rndSeed, bool twoPlayerMode, bool extraCards)
    {
        if (!game.Loaded) return;
        game.Config.TwoPlayerMode = twoPlayerMode;
        game.Config.ExtraCards = extraCards;
        game.RunFullReset(playerIdInitiator, true, rndSeed);
    }


    /// <summary>
    /// Попросить овнера отправить ресинк для игрока.
    /// </summary>
    /// <param name="playerId"> Для этого игрока. </param>
    public void SayResyncRequest(ushort playerId)
    {
        // Зaпрос игрока сделать для себя ресинк. Не путать кто Owner и кому кидается Owner.
        game.Log($"SayResyncRequest {playerId}; IsOwner: {IsOwner()} (true=skip)");
        if (IsOwner()) return;
        SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(NetOwner_ResyncRequest), playerId);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 1)]
    public void NetOwner_ResyncRequest(ushort playerId)
    {
        if (!game.Loaded)
        {
            game.Log($"NetOwner_ResyncRequest by {playerId}; Game not loaded!", LogType.Warning);
            return;
        }
        game.Log("NetOwner_ResyncRequest by " + playerId.ToString());
        // TODO: Передавать только одному игроку через Owner объект (только если будут проблемы с ресинк и/или мир будет популярным).

        // отправить игроку актуальные данные. Первое отправление происходит примерно спустя секунду.
        if (VRCPlayerApi.GetPlayerCount() < 2)
        {
            game.Log("NetOwner_ResyncRequest skip (players < 2).");
            return;
        }

        // player places
        ushort[] joinedPlayersData = game.PlayerService.GetJoinedPlayersData();

        // cards two arrays: card id, card slot id.
        var allCards = game.GetAllCards;
        var cardIdArr = new ushort[allCards.Length];
        var cardSlotIdArr = new byte[allCards.Length];
        int index = 0;

        // see SlotService: Deck, Player place, cell
        foreach (var item in game.DeckService.GetDeckOfCards())
        {
            item.SetSyncData(ref index, cardIdArr, cardSlotIdArr);
        }

        foreach (var item in game.GetPlayerPlaces)
        {
            item.GetPlayerCardsZone.ReadData(ref index, cardIdArr, cardSlotIdArr);
        }

        foreach (var item in game.GetPlayerPlaces)
        {
            foreach (var cell in item.GetStable.GetAllCells)
            {
                cell.ReadData(ref index, cardIdArr, cardSlotIdArr);
            }
        }

        SendCustomNetworkEvent(NetworkEventTarget.Others, nameof(Net_SayResyncPlayer),
            playerId,
            joinedPlayersData,
            cardIdArr,
            cardSlotIdArr,
            game.SyncedData.GetTurnPlayerPlace);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable]
    public void Net_SayResyncPlayer(ushort playerId, ushort[] playersIdInZones, ushort[] cardIdArr, byte[] cardSlotIdArr, byte turnPlayerPlace)
    {
        game.Log("SayResyncPlayer " + playerId.ToString());

        if (!game.Loaded)
        {
            game.Log("Game not loaded!", LogType.Warning);
            return;
        }
        if (localPlayer.playerId != playerId)
            return;

        if (playersIdInZones == null)
        {
            game.Log("Net_SayResyncPlayer: playersIdInZones = null!", LogType.Error);
            return;
        }

        game.RunFullReset(0, false, 0);

        // cards two arrays: card id, card slot id.
        // see SlotService: Deck, Player place, cell
        if (cardIdArr.Length != cardSlotIdArr.Length)
        {
            game.Log($"Net_SayResyncPlayer: Incorrect card id and slot arrays ({cardIdArr.Length} != {cardSlotIdArr.Length})!", LogType.Error);
            return;
        }

        var allCards = game.GetAllCards;
        // free all cards
        for (int i = 0; i < allCards.Length; i++)
        {
            allCards[i].Free();
        }

        for (int i = 0; i < cardIdArr.Length; i++)
        {
            if (cardSlotIdArr[i] == 0)
            {
                // карта вне игры, отключена опциями
                var card = allCards[cardIdArr[i]];
                card.SendAway();
            }
            else if (game.SlotService.FindSlot(cardSlotIdArr[i], out var deck, out var place, out var cell))
            {
                var card = allCards[cardIdArr[i]];

                if (deck != null)
                    game.CardService.PushCardToCorrectDeck(deck, card, true);
                else if (place != null)
                    place.GetPlayerCardsZone.AddCard(card, true);
                else if (cell != null)
                    cell.PushCard(card);
                else
                    game.Log($"Net_SayResyncPlayer: SlotService.FindSlot, where any out type?!", LogType.Error);
            }
            else
            {
                game.Log($"Net_SayResyncPlayer: SlotId not found ({cardSlotIdArr[i]})!", LogType.Error);
            }
        }

        // join to place: last stage
        // playersIdInZones: index=placeNumber + 1, value=playerId
        for (int i = 0; i < playersIdInZones.Length; i++)
        {
            if (playersIdInZones[i] == 0)
                continue;

            int placeNumber = i + 1;
            TryGetPlayerDataById(playersIdInZones[i], nameof(Net_SayResyncPlayer), out var player);
            if (player == null)
            {
                game.Log($"Net_SayResyncPlayer: player by id {playersIdInZones[i]} not found!", LogType.Error);
                continue;
            }
            game.PlayerService.JoinPlayerToGame(player, placeNumber, false);
        }
        
        game.SyncedData.SetTurnPlayerPlace(turnPlayerPlace, false);
    }


    public void SayOthersPlayerJoin(ushort whoPlayerID, int placeNumber)
    {
        SendCustomNetworkEvent(NetworkEventTarget.Others, nameof(Net_PlayerJoin), whoPlayerID, (byte)placeNumber);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable]
    public void Net_PlayerJoin(ushort playerId, byte placeNumber)
    {
        if (!game.Loaded) return;
        if (TryGetPlayerDataById(playerId, "NetPlayerJoin", out var player))
            game.PlayerService.JoinPlayerToGame(player, placeNumber, false);
    }


    public void SayOthersPlayerLeftFromGame(VRCPlayerApi who)
    {
        SendCustomNetworkEvent(NetworkEventTarget.Others, nameof(Net_PlayerLeftFromGame), who.playerId);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable]
    public void Net_PlayerLeftFromGame(int playerId)
    {
        if (!game.Loaded) return;
        if (TryGetPlayerById(playerId, "NetPlayerLeftFromGame", out var player))
            game.PlayerService.LeavePlayerFromGame(player, 0, false);
    }


    public void SayOwnerTakeCardFromDeck(DeckOfCardsTypeEnum deck, int playerId, byte count)
    {
        // что бы несколько игроков одновременно не взяли одну и туже карту колоде,
        // они кидают запрос овнеру, а тот уже всем говорит кто какую карту взял

        byte deckByte = (byte)deck; // удону нужно носом тыкать я не понимаю?
        SendCustomNetworkEvent(
            NetworkEventTarget.Owner, nameof(NetOwner_TakeCardFromDeckRequies),
            deckByte, (ushort)playerId, count);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 6)]
    public void NetOwner_TakeCardFromDeckRequies(byte deckType, ushort playerId, byte count)
    {
        if (!game.Loaded) return;
        var deck = game.DeckService.GetDeckOfCards((DeckOfCardsTypeEnum)deckType);
        ushort[] cards = game.CardService.TakeCardFromDeck(playerId, deck, CT.TOP_CARD, count, false, false);

        if (cards == null || cards.Length == 0)
        {
            game.Log("Net_TakeCardFromDeckRequies: No cards in deck!", LogType.Warning);
        }
        else if (cards.Length == 1)
        {
            SendCustomNetworkEvent(
                NetworkEventTarget.Others, nameof(Net_TakeCardFromDeck),
                deckType, cards[0], playerId);
        }
        else
        {
            SendCustomNetworkEvent(
                NetworkEventTarget.Others, nameof(Net_TakeCardsArrayFromDeck),
                deckType, cards, playerId);
        }
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 5)]
    public void Net_TakeCardFromDeck(byte deckType, ushort cardId, ushort playerId)
    {
        if (!game.Loaded) return;
        var deck = game.DeckService.GetDeckOfCards((DeckOfCardsTypeEnum)deckType);
        game.CardService.TakeCardFromDeck(playerId, deck, cardId, 1, false, false);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 5)]
    public void Net_TakeCardsArrayFromDeck(byte deckType, ushort[] cardsId, ushort playerId)
    {
        if (!game.Loaded) return;
        var deck = game.DeckService.GetDeckOfCards((DeckOfCardsTypeEnum)deckType);
        game.CardService.TakeSeveralCardsFromDeck(playerId, deck, cardsId);
    }


    public void SayOthersSetCardsSlot(byte slotID, ushort whoPlayerId, ushort[] cardsIds)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.Others, nameof(Net_SetCardsSlot),
            slotID, whoPlayerId, cardsIds);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 3)]
    public void Net_SetCardsSlot(byte slotID, ushort whoPlayerId, ushort[] cardsIds)
    {
        if (!game.Loaded) return;
        for (int i = 0; i < cardsIds.Length; i++)
        {
            var card = game.GetAllCards[cardsIds[i]];
            game.CardService.SetCardSlot(card, slotID, whoPlayerId, force: false, deselect: true, sayOthersNet: false);
        }
    }


    public void SayAllShuffleDeck(byte deckEnum, ushort seed)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(Net_ShuffleDeck),
            deckEnum, seed, game.LocalPlayerId);
    }
    public void SayOthersShuffleDeck(byte deckEnum, ushort seed, ushort whoPlayerId)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.Others, nameof(Net_ShuffleDeck),
            deckEnum, seed, whoPlayerId);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 1)]
    public void Net_ShuffleDeck(byte deckEnum, ushort seed, ushort whoPlayerId)
    {
        if (!game.Loaded) return;
        var deck = game.DeckService.GetDeckOfCards((DeckOfCardsTypeEnum)deckEnum);
        deck.ShuffleCards(seed, true);
    }


    public void SayOwnerMixDisacrdDeckWithPlayable()
    {
        var rnd = (ushort)Random.Range(0, ushort.MaxValue);
        if (IsOwner())
            Net_SayOwnerMixDisacrdDeckWithPlayable(rnd);
        else
            SendCustomNetworkEvent(NetworkEventTarget.Owner, nameof(Net_SayOwnerMixDisacrdDeckWithPlayable), rnd);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 1)]
    public void Net_SayOwnerMixDisacrdDeckWithPlayable(ushort rnd)
    {
        if (!game.Loaded) return;
        // owner
        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(Net_SayAllMixDisacrdDeckWithPlayable), rnd);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 1)]
    public void Net_SayAllMixDisacrdDeckWithPlayable(ushort rnd)
    {
        if (!game.Loaded) return;
        game.CardService.MixDisacrdDeckWithPlayableLocal();
        game.DeckService.GetPlayableDeck.ShuffleCards(rnd, false);
    }

    public void SayAllStartNewGame(int seed, ushort[] peekPlayCards, ushort[] peekNurseryCards, byte firstPlayerStart)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(Net_SayAllStartNewGame),
            seed, peekPlayCards, peekNurseryCards, firstPlayerStart);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable]
    public void Net_SayAllStartNewGame(int seed, ushort[] peekPlayCards, ushort[] peekNurseryCards, byte firstPlayerStart)
    {
        if (!game.Loaded) return;
        game.GetStageService.NetAll_StartNewGame(seed, peekPlayCards, peekNurseryCards, firstPlayerStart);
    }


    public void SayOtherTakeCardFromDeck(DeckOfCardsTypeEnum deck, int playerId, ushort[] takedCardsId)
    {
        byte deckByte = (byte)deck; // удону нужно носом тыкать
        SendCustomNetworkEvent(
            NetworkEventTarget.Others, nameof(Net_SayOtherTakeCardFromDeck),
            deckByte, (ushort)playerId, takedCardsId);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 8)]
    public void Net_SayOtherTakeCardFromDeck(byte deckType, ushort playerId, ushort[] takedCardsId)
    {
        if (!game.Loaded) return;
        var deck = game.DeckService.GetDeckOfCards((DeckOfCardsTypeEnum)deckType);
        game.CardService.TakeSeveralCardsFromDeck(playerId, deck, takedCardsId);
    }

    public void SayAllPlayCard(byte placeNumber, ushort cardId)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(Net_SayAllPlayCard),
            placeNumber, cardId);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 1)]
    public void Net_SayAllPlayCard(byte placeNumber, ushort cardId)
    {
        if (!game.Loaded) return;
        game.AutoPlayCardService.NetAll_PlayCard(placeNumber, cardId);
    }

    public void SayOthersPlayerPlaceSelected(byte placeNumber)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.Others, nameof(Net_SayOthersPlayerPlaceSelected),
            placeNumber);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 3)]
    public void Net_SayOthersPlayerPlaceSelected(byte placeNumber)
    {
        if (!game.Loaded) return;
        game.GetPlayerPlaces[placeNumber - 1].IsSelected = true;
    }

    public void SayForPlayerCreateArrow(ushort playerId)
    {
        SendCustomNetworkEvent(
            NetworkEventTarget.Others, nameof(Net_SayForPlayerCreateArrow),
            playerId);
    }
    /// <summary> internal NetworkCallable </summary>
    [NetworkCallable(maxEventsPerSecond: 5)]
    public void Net_SayForPlayerCreateArrow(ushort playerId)
    {
        if (!game.Loaded) return;
        if (game.LocalPlayerId != playerId) return;


    }

    public void RequestUnfairBargain(byte myPlace, byte placeTarget)
    {
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_RequestUnfairBargain), myPlace, placeTarget);
    }

    [NetworkCallable]
    public void NetAll_RequestUnfairBargain(byte myPlace, byte placeTarget)
    {
        var place = game.GetPlayerPlaces[placeTarget - 1];
        place.GetRequestUnfairBargain(myPlace, placeTarget);
    }

    public void UnfairBargain(byte placeNumber1, byte placeNumber2)
    {
        if (placeNumber1 < 1 || placeNumber1 > CT.MAX_PLAYERS)
        {
            game.Log($"NetService.UnfairBargain: placeNumber1 wrong value {placeNumber1}!", LogType.Error);
            return;
        }
        if (placeNumber2 < 1 || placeNumber2 > CT.MAX_PLAYERS)
        {
            game.Log($"NetService.UnfairBargain: placeNumber2 wrong value {placeNumber1}!", LogType.Error);
            return;
        }
        if (placeNumber1 == placeNumber2)
        {
            game.Log($"NetService.UnfairBargain: placeNumber1 == placeNumber2 ({placeNumber1})!", LogType.Error);
            return;
        }

        SendCustomNetworkEvent(
            NetworkEventTarget.Owner, nameof(NetOwner_UnfairBargain),
            placeNumber1, placeNumber2);
    }

    [NetworkCallable]
    public void NetOwner_UnfairBargain(byte placeNumber1, byte placeNumber2)
    {
        var place1 = game.GetPlayerPlaces[placeNumber1 - 1];
        var cardList1 = place1.GetPlayerCardsZone.GetCardListToReadOnly;
        var cards1 = new ushort[cardList1.Count];

        for (int i = 0; i < cardList1.Count; i++)
            cards1[i] = cardList1[i].ID;

        var place2 = game.GetPlayerPlaces[placeNumber2 - 1];
        var cardList2 = place2.GetPlayerCardsZone.GetCardListToReadOnly;
        var cards2 = new ushort[cardList2.Count];

        for (int i = 0; i < cardList2.Count; i++)
            cards2[i] = cardList2[i].ID;

        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(NetAll_ApplyUnfairBargain),
            placeNumber1, placeNumber2, cards1, cards2);
    }

    [NetworkCallable]
    public void NetAll_ApplyUnfairBargain(byte placeNumber1, byte placeNumber2, ushort[] cards1, ushort[] cards2)
    {
        var place1 = game.GetPlayerPlaces[placeNumber1 - 1];
        for (int i = 0; i < cards2.Length; i++)
        {
            if (game.CardService.FindCardById(cards2[i], out var card))
                place1.GetPlayerCardsZone.AddCard(card, false);
            else
                game.Log($"NetAll_ApplyUnfairBargain: card id {cards2[i]} not found!", LogType.Error);
        }

        var place2 = game.GetPlayerPlaces[placeNumber2 - 1];
        for (int i = 0; i < cards1.Length; i++)
        {
            if (game.CardService.FindCardById(cards1[i], out var card))
                place2.GetPlayerCardsZone.AddCard(card, false);
            else
                game.Log($"NetAll_ApplyUnfairBargain: card id {cards1[i]} not found!", LogType.Error);
        }
    }

    private bool TryGetPlayerById(int playerId, string ownMethod, out VRCPlayerApi player)
    {
        player = VRCPlayerApi.GetPlayerById(playerId);
        if (player == null)
        {
            game.Log($"NetService.{ownMethod}: Player by id {playerId} not found!", LogType.Error);
            return false;
        }
        return true;
    }

    private bool TryGetPlayerDataById(int playerId, string ownMethod, out MyPlayerData player)
    {
        player = game.PlayerDataService.GetPlayerById(playerId);
        if (player == null)
        {
            game.Log($"NetService.{ownMethod}: Player by id {playerId} not found!", LogType.Error);
            return false;
        }
        return true;
    }

    public bool IsOwner()
    {
        return Networking.IsOwner(gameObject);
    }

    public override void OnOwnershipTransferred(VRCPlayerApi player)
    {
        base.OnOwnershipTransferred(player);
        if (game != null)
            game.Log("NetService new owner: " + player.displayName);
        else
            Debug.Log("NetService new owner: " + player.displayName);
    }

}
