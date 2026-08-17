using UdonSharp;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Events : UdonSharpBehaviour
{
    // Persistence.PlayerData
    const string LANG_KEY = "lang";

    GameController game;

    /// <summary> Persistence player data. </summary>
    public bool IsPlayerDataRestored { get; private set; }

    public void Init(GameController game)
    {
        this.game = game;
    }

    public override void OnPlayerJoined(VRCPlayerApi player)
    {
        game.Log("Player " + player.displayName + " joined");
        game.PlayerDataService.CreatePlayerData(player);
    }

    public override void OnPlayerLeft(VRCPlayerApi player)
    {
        game.Log("Player " + player.displayName + " leave");

        if (game.Loaded)
        {
            var place = game.PlayerService.FindPlayerPlace(player.playerId);
            if (place != null)
                game.PlayerService.LeavePlayerFromGame(player, place.GetPlaceNumber, false);
        }

        game.PlayerDataService.RemovePlayerData(player.playerId);
    }

    // https://creators.vrchat.com/worlds/udon/persistence/player-data
    public override void OnPlayerRestored(VRCPlayerApi player)
    {
        if (player.isLocal)
        {
            game.Log("OnPlayerRestored (Persistence)");
            IsPlayerDataRestored = true;

            if (VRC.SDK3.Persistence.PlayerData.HasKey(Networking.LocalPlayer, LANG_KEY))
            {
                byte userLangEnumRaw = VRC.SDK3.Persistence.PlayerData.GetByte(player, LANG_KEY);
                UserLangEnum userLang = (UserLangEnum)userLangEnumRaw;
                game.ApplyNewLang(userLang, false);
            }
        }
    }

    public void SetPersistenceLang(UserLangEnum lang)
    {
        byte langByte = (byte)lang;
        VRC.SDK3.Persistence.PlayerData.SetByte(LANG_KEY, langByte);
    }

    // PC
    public void HelpNotepadClick()
    {
        game.GameUI.ToggleHelp();
    }

}
