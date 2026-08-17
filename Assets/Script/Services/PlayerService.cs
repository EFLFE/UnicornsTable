using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class PlayerService : UdonSharpBehaviour
{
    GameController game;
    PlayerPlace[] places;

    public bool IsLocalPlayerInGame { get; private set; }
    public PlayerPlace LocalPlayerPlace { get; private set; }
    public int PlayersInGame { get; private set; }

    public void Init(GameController game)
    {
        this.game = game;
        places = game.GetPlayerPlaces;
        game.GameAssets.CardPlusObject.SetActive(false);
    }

    public bool IsMyPlace(int placeNumber)
    {
        if (!IsLocalPlayerInGame)
            return false;
        return LocalPlayerPlace.GetPlaceNumber == placeNumber;
    }

    /// <summary> Return data of PlayerPlace.PlayerId. </summary>
    public ushort[] GetJoinedPlayersData()
    {
        var data = new ushort[places.Length];
        for (int i = 0; i < places.Length; i++)
            data[i] = (ushort)places[i].GetPlayerId;
        return data;
    }

    public void JoinPlayerToGame(MyPlayerData player, int placeNumber, bool sendNetwork)
    {
        if (!game.Loaded)
            return;

        if (placeNumber < 1 || placeNumber > 8)
        {
            game.Log($"JoinPlayerToGame: placeNumber out of range ({placeNumber})!", LogType.Error);
            return;
        }

        // apply place for player
        var place = places[placeNumber - 1];
        if (place.SetPlayer(player, false))
        {
            PlayersInGame++;
            if (player.IsLocal)
            {
                IsLocalPlayerInGame = true;
                LocalPlayerPlace = place;
                //game.GameAssets.CardPlusObject.SetActive(true);
                place.GetPlayerCardsZone.MyZoneVisible = true;
                place.GetPlayerCardsZone.ApplyState();
                place.GetPlayerCardsZone.ArrangeCard();

                // disable all join buttons
                foreach (var item in places)
                {
                    var zone = item.GetPlayerCardsZone;
                    zone.AllowedToJoinTop = false;
                }

                foreach (var item in game.DeckService.GetDeckOfCards())
                    item.IsPickupable = true;

                if (!game.GetStageService.GameIsActive)
                    game.GameOptionsUI.Show(GameOptionsUIMenu.NewGame);

                if (!game.AutoPlayMode)
                {
                    if (PlayersInGame == 1 && game.SyncedData.GetTurnPlayerPlace == 0)
                        game.SyncedData.SetTurnPlayerPlace(place.GetPlaceNumberByte, true);

                    place.ApplyStartedPreset();
                }
            }
            else
            {
                place.GetPlayerCardsZone.AllowedToJoin = false;
                place.GetPlayerCardsZone.OtherPlayerZoneVisible = true;
            }
        }

        game.CardService.UpdateVisibleAllCards();
        game.Sounds.PlayPlayerJoined();

        if (player.IsLocal && sendNetwork)
            game.NetService.SayOthersPlayerJoin(player.PlayerID, placeNumber);
    }

    /// <summary>
    /// Leave (remove) player from place.
    /// </summary>
    /// <param name="player"> Who. </param>
    /// <param name="placeNumber"> Place number (1..8). 0 - auto find by player name. Default 0. </param>
    /// <param name="sendNetwork"> Default true. </param>
    public void LeavePlayerFromGame(VRCPlayerApi player, int placeNumber, bool sendNetwork)
    {
        if (placeNumber == 0)
        {
            var pp = FindPlayerPlace(player.playerId);
            if (pp != null)
                placeNumber = pp.GetPlaceNumber;
        }

        if (placeNumber < 1 || placeNumber > 8)
        {
            game.Log($"LeavePlayerFromGame: placeNumber out of range ({placeNumber})!", LogType.Warning);
            return;
        }

        var place = places[placeNumber - 1];
        place.RemovePlayer();
        PlayersInGame--;

        if (player.isLocal)
        {
            // Игрок мог выйти из мира (networking не доступен)
            IsLocalPlayerInGame = false;
            game.GameAssets.CardPlusObject.SetActive(false);
            place.GetPlayerCardsZone.MyZoneVisible = false;

            // enable all join button for empty zones
            foreach (var item in places)
                item.GetPlayerCardsZone.AllowedToJoinTop = true;

            foreach (var item in game.DeckService.GetDeckOfCards())
            {
                item.IsPickupable = false;
                item.IsUIVisible = false;
            }

            game.DeckSearch.Hide();
            //game.GameOptionsUI.gameObject.SetActive(false);
            LocalPlayerPlace = null;
        }
        else
        {
            place = places[placeNumber - 1];
            place.GetPlayerCardsZone.AllowedToJoin = true;
            place.GetPlayerCardsZone.OtherPlayerZoneVisible = false;

            if (!game.AutoPlayMode && game.SyncedData.GetTurnPlayerPlace == place.GetPlaceNumberByte && game.NetService.IsOwner())
                NextPlayerTurnTTS();
        }

        game.CardService.DeselectAllCards();
        game.CardService.UpdateVisibleAllCards();
        game.Sounds.PlayPlayerLeave();

        if (player.isLocal && sendNetwork)
            game.NetService.SayOthersPlayerLeftFromGame(player);
    }

    public void NextPlayerTurnTTS()
    {
        game.Log("NextPlayerTurnTTS");
        if (game.AutoPlayMode || PlayersInGame < 1)
        {
            game.SyncedData.SetTurnPlayerPlace(0, true);
            return;
        }

        for (int i = 0; i <= CT.MAX_PLAYERS; i++)
        {
            int placeIndex = (game.SyncedData.GetTurnPlayerPlace + i) % CT.MAX_PLAYERS;
            var place = game.GetPlayerPlaces[placeIndex];
            if (place.HasPlayer)
            {
                game.SyncedData.SetTurnPlayerPlace((byte)(placeIndex + 1), true);
                return;
            }
        }

        game.SyncedData.SetTurnPlayerPlace(0, true);
    }

    public PlayerPlace FindPlayerPlace(int playerId)
    {
        for (int i = 0; i < places.Length; i++)
        {
            var place = places[i];
            if (place.HasPlayer && place.GetPlayerId == playerId)
                return place;
        }
        return null;
    }

    public void UpdateAllCardInteractState()
    {
        foreach (var item in game.GetPlayerPlaces)
        {
            if (item != null && item.HasPlayer)
                item.GetPlayerCardsZone.UpdateCardInteractState();
        }
    }

    public void UpdateAllCardInteractState(bool canClick)
    {
        foreach (var item in game.GetPlayerPlaces)
        {
            if (item != null && item.HasPlayer)
                item.GetPlayerCardsZone.UpdateCardInteractState(canClick);
        }
    }

    public void FullReset()
    {
        IsLocalPlayerInGame = false;
        game.DeckSearch.Hide();
        game.GameAssets.CardPlusObject.SetActive(false);
        PlayersInGame = 0;
        LocalPlayerPlace = null;

        foreach (var item in game.DeckService.GetDeckOfCards())
        {
            item.IsPickupable = false;
            item.IsUIVisible = false;
        }
    }

}
