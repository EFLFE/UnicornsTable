using System.Text;
using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Network;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class GameUI : UdonSharpBehaviour
{
    [SerializeField] TextMeshProUGUI debugTmp;
    [SerializeField] TextMeshProUGUI selectedCardsText;
    [SerializeField] TextMeshProUGUI autoPlayInfo;
    [SerializeField] GameObject splash;

    GameController game;
    StringBuilder sb;
    
    public string SelectedCardsText
    {
        get => selectedCardsText.text;
        set => Ext.SetTextFast(selectedCardsText, value);
    }

    public string AutoPlayInfoText
    {
        get => autoPlayInfo.text;
        set => Ext.SetTextFast(autoPlayInfo, value);
    }

    private void Start()
    {
        splash.SetActive(false);
    }

    public void Init(GameController game)
    {
        this.game = game;
        sb = new StringBuilder();
        selectedCardsText.text = "";
        autoPlayInfo.text = "";
    }

    public void ManualUpdate()
    {
        if (game.IsDebugMode)
        {
            // https://creators.vrchat.com/worlds/udon/networking/events
            // https://creators.vrchat.com/worlds/udon/networking/network-stats
            int nq = NetworkCalling.GetAllQueuedEvents();
            if (nq != 0)
                sb.Append($"Net queue: {nq}\n");

            if (Networking.IsClogged)
                sb.Append("Clogged!\n");

            if (Stats.Suffering != 0f)
                sb.Append($"Suffering: {Stats.Suffering}\n");

            debugTmp.text = sb.ToString();
            sb.Clear();
        }
    }

    public void ShowSelectedCardsInfo()
    {
        if (game.LocalPlayerService.IsUserInVR)
            return;

        if (game.CardService.SelectedCardsCount == 0)
            SelectedCardsText = "";
        else
            SelectedCardsText = $"Selected cards: {game.CardService.SelectedCardsCount}\n{Ext.KeyCodeToString(game.Config.PC_DeselectAllCards)}: Deselect";
    }

    // PC
    public void ToggleHelp()
    {
        game.GameOptionsUI.Show(GameOptionsUIMenu.HelpContent);
    }

}
