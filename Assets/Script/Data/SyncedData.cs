using UdonSharp;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class SyncedData : UdonSharpBehaviour
{
    GameController game;

    [UdonSynced] byte turnPlayerPlaceNum;

    public byte GetTurnPlayerPlace => turnPlayerPlaceNum;

    public void Init(GameController game)
    {
        this.game = game;
    }

    /// <summary> Turn player place number (0 - off). TTS mode. </summary>
    public void SetTurnPlayerPlace(byte value, bool syncToAll)
    {
        if (game.IsLocalMode)
            game.Log("Set TurnPlayerPlace to " + value.ToString());
        if (syncToAll)
            SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_SetTurnPlayerPlace), value);
        else
        {
            turnPlayerPlaceNum = value;
            Refresh();
        }
    }

    [NetworkCallable]
    public void NetAll_SetTurnPlayerPlace(byte turnPlayerPlaceNum)
    {
        this.turnPlayerPlaceNum = turnPlayerPlaceNum;
        if (game != null && game.Loaded)
        {
            game.Log("TurnPlayerPlace=" + turnPlayerPlaceNum.ToString());
            Refresh();
        }
    }

    public void Refresh()
    {
        if (turnPlayerPlaceNum < 1 || turnPlayerPlaceNum > CT.MAX_PLAYERS)
        {
            game.GameAssets.ActivePlayerPS.SetActive(false);
        }
        else
        {
            var place = game.GetPlayerPlaces[turnPlayerPlaceNum - 1];
            game.GameAssets.ActivePlayerPS.transform.SetPositionAndRotation(place.transform.position, place.transform.rotation);
            game.GameAssets.ActivePlayerPS.SetActive(true);

            if (game.PlayerService.PlayersInGame > 1
                && game.PlayerService.IsLocalPlayerInGame
                && game.PlayerService.LocalPlayerPlace.GetPlaceNumberByte == turnPlayerPlaceNum)
                game.Sounds.PlayNextTurn(true);
        }
    }
}
