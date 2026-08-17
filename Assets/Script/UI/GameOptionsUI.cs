using System.Text.RegularExpressions;
using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.Udon.Common.Enums;

public enum GameOptionsUIMenu
{
    NewGame,
    HelpContent,
}

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class GameOptionsUI : UdonSharpBehaviour
{
    [Header("Game Options UI")]
    [SerializeField] Transform defaultPos;
    [SerializeField] GameObject lockObj;
    [SerializeField] Button resetGameButton;
    [SerializeField] TextMeshProUGUI resetGameButtonText;
    [SerializeField] Toggle twoPlayerModeToggle;
    [SerializeField] Toggle dlcToggle;
    [SerializeField] Toggle gripHotkeyToggle;
    [Header("My Scale")]
    [Tooltip("root scale: +-0.3 max/orig 1.0")]
    [SerializeField] float stepScale;
    [SerializeField] Vector2 minMaxScale;
    [Header("World config")]
    [SerializeField] Toggle sfxToggle;
    [SerializeField] Toggle debugToggle;
    [Header("Localization")]
    [SerializeField] TextMeshProUGUI translateGripToggleText;
    [SerializeField] TextMeshProUGUI[] translateTMPs;
    [SerializeField] TextMeshProUGUI[] parseTMPs;
    [Header("Menu")]
    [SerializeField] GameObject ttsModeMenu; // table top simulator style
    [SerializeField] GameObject helpContentMenu;
    [SerializeField] GameObject fullResetConfirm;
    [Header("Help content")]
    [SerializeField] TextMeshProUGUI helpTitleText;
    [SerializeField] Scrollbar helpScrollbar;
    [SerializeField] ScrollRect helpScrollRect;
    [SerializeField] RectTransform helpScrollViewRect;
    [SerializeField] RectTransform helpContentViewport; // name: title-key-lang

    GameController game;
    float helpScrollViewRectSizeDeltaY;

    // math text inside {brace} to get config value
    Regex regex;

    // navigation by arrow
    GameObject[] helpContentItems;
    int helpContentItemIndex;

    public void Init(GameController game)
    {
        this.game = game;
        Ext.SetActiveFast(gameObject, false);
        regex = new Regex("{(.*?)}", RegexOptions.Compiled);
        ttsModeMenu.SetActive(false);
        helpContentMenu.SetActive(false);

        int cc = helpContentViewport.childCount;
        helpContentItems = new GameObject[cc];
        for (int i = 0; i < cc; i++)
        {
            helpContentItems[i] = helpContentViewport.GetChild(i).gameObject;
        }

        if (parseTMPs != null)
        {
            for (int i = 0; i < parseTMPs.Length; i++)
            {
                parseTMPs[i].text = ParseText(parseTMPs[i].text);
            }
        }

        helpScrollViewRectSizeDeltaY = helpScrollViewRect.sizeDelta.y;

        if (defaultPos == null)
            game.Log("GameOptionsUI: Missing defaultPos!", LogType.Error);
    }

    public void Show(GameOptionsUIMenu menu)
    {
        if (!gameObject.activeSelf)
        {
            var place = game.PlayerService.LocalPlayerPlace;
            var pos = place != null ? place.GetStable.transform.position : defaultPos.position;
            pos.y += 0.41f;
            var rot = Ext.RotateToTarget(pos, game.LocalPlayerService.HeadPos);
            transform.SetPositionAndRotation(pos, rot);
        }

        // only owner can reset game
        bool isOwner = game.NetService.IsOwner();
        resetGameButton.interactable = isOwner;
        resetGameButtonText.text = game.Lang.Translate(isOwner ? "reset-game" : "reset-game-owner-only");
        translateGripToggleText.text = game.Lang.Translate("grip-draw-card", true);

        twoPlayerModeToggle.SetIsOnWithoutNotify(game.Config.TwoPlayerMode);
        dlcToggle.SetIsOnWithoutNotify(game.Config.ExtraCards);
        sfxToggle.SetIsOnWithoutNotify(game.Sounds.IsEnabled);
        debugToggle.SetIsOnWithoutNotify(game.IsLocalMode);
        gripHotkeyToggle.SetIsOnWithoutNotify(game.Config.DrawCardFromDeckOnHotKey);

        fullResetConfirm.SetActive(false);
        lockObj.SetActive(false);
        ttsModeMenu.SetActive(menu == GameOptionsUIMenu.NewGame && !game.AutoPlayMode);
        helpContentMenu.SetActive(menu == GameOptionsUIMenu.HelpContent);

        if (menu == GameOptionsUIMenu.HelpContent)
            ShowHelpContent(0);

        game.Sounds.PlayUiClick(transform.position);
        gameObject.SetActive(true);
    }

    // bind
    public void ShowMainMenu()
    {
        Show(GameOptionsUIMenu.NewGame);
    }

    public void ShowHelpContent(int index)
    {
        helpContentItemIndex = Mathf.Clamp(index, 0, helpContentItems.Length - 1);
        GameObject item = helpContentItems[helpContentItemIndex];

        helpTitleText.text = game.Lang.Translate(item.name);
        for (int i = 0; i < helpContentItems.Length; i++)
        {
            Ext.SetActiveFast(helpContentItems[i], i == helpContentItemIndex);
        }
        helpScrollRect.content = item.GetComponent<RectTransform>();

        helpScrollbar.value = 1;
        SendCustomEventDelayedFrames(nameof(InternalForceUpdateLayout), 2);
    }

    public void ApplyTranslate()
    {
        for (int i = 0; i < translateTMPs.Length; i++)
        {
            var item = translateTMPs[i];
            if (item != null)
                item.text = game.Lang.Translate(item.name);
        }

        translateGripToggleText.text = game.Lang.Translate("grip-draw-card", true);
    }

    private string ParseText(string text)
    {
        // parse {key} text
        if (text.IndexOf('{') == -1)
            return text;

        var m = regex.Matches(text);
        // u# не умеет в foreach для regex
        for (int i = 0; i < m.Count; i++)
        {
            Match item = m[i];
            if (item.Groups == null)
            {
                game.Log("ParseText: item.Groups = null!", LogType.Error);
                return text;
            }
            if (item.Groups.Count < 2)
            {
                game.Log("ParseText: item.Groups.Count < 2!", LogType.Error);
                return text;
            }
            // 0 = {a}, 1 = a
            string valueStr = game.Config.GetValue(item.Groups[1].Value);
            text = text.Replace(item.Groups[0].Value, valueStr);
        }

        return text;
    }

    public void HelpNextClick()
    {
        ShowHelpContent(helpContentItemIndex + 1);
        game.Sounds.PlayUiClick(transform.position);
    }

    public void HelpBackClick()
    {
        ShowHelpContent(helpContentItemIndex - 1);
        game.Sounds.PlayUiClick(transform.position);
    }

    public void StartClick()
    {
        if (game.AutoPlayMode)
        {
            game.GetStageService.StartGame();
            game.Sounds.PlayUiClick(transform.position);
        }
    }

    public void LeaveClick()
    {
        game.PlayerService.LeavePlayerFromGame(Networking.LocalPlayer, 0, true);
        Close();
    }

    public void LockForTime()
    {
        // заблочить на время что бы не кликнуть куда не надо после нажания новой игры
        lockObj.SetActive(true);
        SendCustomEventDelayedSeconds(nameof(Unlock), 3f, EventTiming.FixedUpdate);
    }

    public void CloseClick()
    {
        game.Sounds.PlayUiClick(transform.position);

        Close();
        ttsModeMenu.SetActive(false);
        helpContentMenu.SetActive(false);
    }

    public void HelpClick()
    {
        Show(GameOptionsUIMenu.HelpContent);
    }

    public void ToggleSFXClick()
    {
        game.Sounds.IsEnabled = sfxToggle.isOn;
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ToggleDebugToggleClick()
    {
        game.Sounds.PlayUiClick(transform.position);
        game.IsLocalMode = debugToggle.isOn;
        game.GetMyLogger.gameObject.SetActive(game.IsLocalMode);
    }

    public void ToggleGripDrawCard()
    {
        game.Sounds.PlayUiClick(transform.position);
        game.Config.DrawCardFromDeckOnHotKey = gripHotkeyToggle.isOn;
    }

    public void Unlock()
    {
        lockObj.SetActive(false);
    }

    public void InternalForceUpdateLayout()
    {
        // заставить ui обновить размер текста для скрола
        helpScrollViewRect.sizeDelta = new Vector2(helpScrollViewRect.sizeDelta.x, helpScrollViewRectSizeDeltaY + Random.Range(0f, 1f));
        helpScrollbar.value = 1;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void FullResetClick()
    {
        fullResetConfirm.SetActive(true);
        game.Sounds.PlayBlip(transform.position);
    }

    public void ConfirmFullResetClick()
    {
        Close();
        game.Config.TwoPlayerMode = twoPlayerModeToggle.isOn;
        game.Config.ExtraCards = dlcToggle.isOn;

        game.Sounds.PlayUiClick(transform.position);
        game.FullResetClick();
    }

    public void RusClick()
    {
        game.SetLangRus();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void EngClick()
    {
        game.SetLangEng();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void UpScaleClick()
    {
        game.Sounds.PlayUiClick(transform.position);
        SetNewScale(transform.localScale.x + stepScale);
    }

    public void DownScaleClick()
    {
        game.Sounds.PlayUiClick(transform.position);
        SetNewScale(transform.localScale.x - stepScale);
    }

    public void ResetScaleClick()
    {
        game.Sounds.PlayUiClick(transform.position);
        SetNewScale(1f);
    }

    private void SetNewScale(float newScale)
    {
        newScale = Mathf.Clamp(newScale, minMaxScale.x, minMaxScale.y);
        newScale = (float)System.Math.Round(newScale, 1);
        transform.localScale = new Vector3(newScale, newScale, newScale);
    }

}