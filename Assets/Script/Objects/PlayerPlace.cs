//#define STARTED_PRESET
// временно отключил. Люди сами должны выбрать своего малыша единорога и понять как брать краты

using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common.Enums;
using VRC.Udon.Common.Interfaces;

public enum PlayerPlaceStateEnum : byte
{
    None,
    RevealCardsForAll,
    RevealCardsForPlayer,
    AllowTheft,
}

public enum SelectPlayerAction
{
    None,
    RevealCards,
    UnfairBargain,
}

// Место для игрока на столе
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class PlayerPlace : UdonSharpBehaviour
{
    [Header("Player Place")]
    [SerializeField, Range(1, 8)] int placeNumber;
    [SerializeField] TextMeshPro playerNameText;
    [SerializeField] TextMeshPro warningText;
    [SerializeField] PlayerCardsZone playerCardsZone;
    [SerializeField] GameObject selectedPlaceFx;
    [SerializeField] Stable stable;
    [SerializeField] Transform arrowSlot; // point to player
    [Header("UI")]
    [SerializeField] GameObject uiRoot;
    [SerializeField] RectTransform uiRootCanvas;
    [SerializeField] GameObject expandUI;
    [SerializeField] GameObject mainButtons;
    [SerializeField] GameObject selectPlaceButtons;
    [SerializeField] GameObject unfairBargainRequestContent;
    [SerializeField] Button unfairBargainRequestButton;
    [SerializeField] TextMeshProUGUI unfairBargainRequestText;
    [Header("Translate")]
    [SerializeField] TextMeshProUGUI[] translateUGUIs;
    [SerializeField] InteractAction joinCubeInteractAction;

    GameController game;
    MyPlayerData player;
    SelectPlayerAction selectPlayerAction;

    [UdonSynced] PlayerPlaceStateEnum state;
    [UdonSynced] byte selectedPlaceNumber; // AllowTheft target 1-8
#if STARTED_PRESET
    [UdonSynced] bool startedPreset;
#endif

    public PlayerPlaceStateEnum GetState => state;
    public byte GetSelectedPlaceNumber => selectedPlaceNumber;
    /// <summary> Player place number (1-8). </summary>
    public int GetPlaceNumber => placeNumber;
    public byte GetPlaceNumberByte => (byte)placeNumber;
    public PlayerCardsZone GetPlayerCardsZone => playerCardsZone;
    public bool HasPlayer => player != null;
    public Transform GetArrowSlot => arrowSlot;

    public bool IsMyPlace
    {
        get
        {
            if (player == null)
                return false;
            if (game.GetStageService.IsBotTurn)
            {
                return player.PlayerID == game.GetStageService.TurnPlayerPlace.GetPlayerId;
            }
            return player.PlayerID == game.LocalPlayerId;
        }
    }

    /// <summary> Get joined player 'displayName' or NO_PLAYER. </summary>
    public string GetPlayerName => player == null ? "<NO_PLAYER>" : player.DisplayName;
    /// <summary> VRChat player id. </summary>
    public int GetPlayerId => player == null ? 0 : player.PlayerID;
    public bool IsBot => player != null && player.IsBot;

    public bool IsSelected
    {
        get => selectedPlaceFx.activeSelf;
        set => selectedPlaceFx.SetActive(value);
    }

    public Stable GetStable => stable;

    public void Init(GameController game)
    {
        this.game = game;

        if (placeNumber < 1 || placeNumber > 8)
            game.Log($"Incorrect place number ({gameObject.name})!", LogType.Error);

        uiRoot.SetActive(false);
        playerCardsZone.Init(game, this);

        stable.Init(game, this);

        FullReset();
        ApplyTranslate();
    }

    public void ApplyTranslate()
    {
        for (int i = 0; i < translateUGUIs.Length; i++)
        {
            var item = translateUGUIs[i];
            item.text = game.Lang.Translate(item.gameObject.name);
        }
        joinCubeInteractAction.InteractionText = game.Lang.Translate(joinCubeInteractAction.gameObject.name);
    }

    public void SetWarnText(string text)
    {
        Ext.SetTextFast(warningText, text);
    }

    /// <param name="force"> Override current player. Default false. </param>
    public bool SetPlayer(MyPlayerData newPlayer, bool force)
    {
        if (!force && player != null)
        {
            game.Log($"Set player fail: Place {placeNumber} already locked by {player.DisplayName}!", LogType.Warning);
            return false;
        }

        player = newPlayer;
        playerNameText.text = newPlayer.DisplayName;

        if (newPlayer.IsLocal)
        {
            selectPlaceButtons.SetActive(false);
            if (expandUI.activeSelf)
                ToggleExpandUI();
            uiRoot.SetActive(true);
        }

        if (!newPlayer.IsBot)
            Networking.SetOwner(newPlayer.PlayerApi, gameObject);

        game.Log($"Player '{player.DisplayName}' joined to No {placeNumber}");
        return true;
    }

    public void RemovePlayer()
    {
        if (player != null)
        {
            game.Log($"Player '{player.DisplayName}' leave from No {placeNumber}");
            player = null;
            playerNameText.text = "";
            state = PlayerPlaceStateEnum.None;
            selectedPlaceNumber = 0;
            RequestSerialization();
        }
    }

    public bool TheftAllowed(int selectedPlaceNumberFilter)
    {
        return
            state == PlayerPlaceStateEnum.AllowTheft ||
          (state == PlayerPlaceStateEnum.RevealCardsForPlayer && selectedPlaceNumber == selectedPlaceNumberFilter);
    }

    // binded
    public void WhenLocalPlayerLeaveFromGame()
    {
        if (player != null)
        {
            uiRoot.SetActive(false);
            game.PlayerService.LeavePlayerFromGame(Networking.LocalPlayer, placeNumber, true);
        }
    }

    public void FullReset()
    {
        RemovePlayer();

        player = null;
        playerNameText.text = "";
        warningText.text = "";
        uiRoot.SetActive(false);
        playerCardsZone.FullReset();
        state = PlayerPlaceStateEnum.None;
        selectedPlaceNumber = 0;
        mainButtons.SetActive(true);
        unfairBargainRequestContent.SetActive(false);
        selectPlaceButtons.SetActive(false);
#if STARTED_PRESET
        startedPreset = false;
#endif

        stable.FullReset();

        RequestSerialization();
        OnDeserialization();
    }

    public override void OnDeserialization()
    {
        if (game != null && game.Loaded)
            playerCardsZone.ApplyState();
    }

    // кнопки выбра игроков для нечестной сделаки и тд
    private void ShowPlayerButtons(SelectPlayerAction selectPlayerAction)
    {
        this.selectPlayerAction = selectPlayerAction;

        for (int i = 1; i <= CT.MAX_PLAYERS; i++)
        {
            var tranButton = selectPlaceButtons.transform.GetChild(i);
            var place = game.GetPlayerPlaces[i - 1];

            if (!place.HasPlayer || i == placeNumber)
            {
                tranButton.gameObject.SetActive(false);
                continue;
            }

            var tmpTran = tranButton.GetChild(0);
            var tmp = tmpTran.gameObject.GetComponent<TextMeshProUGUI>();
            tmp.text = place.player.DisplayName;
            tranButton.gameObject.SetActive(true);
        }

        mainButtons.SetActive(false);
        unfairBargainRequestContent.SetActive(false);
        selectPlaceButtons.SetActive(true);
    }

    private void ToggleExpandUI()
    {
        if (expandUI.activeSelf)
        {
            uiRootCanvas.transform.localPosition = new Vector3(0.01f, 0, 0);
            uiRootCanvas.sizeDelta = new Vector2(70, 238);
        }
        else
        {
            uiRootCanvas.transform.localPosition = new Vector3(0.255f, 0, 0);
            uiRootCanvas.sizeDelta = new Vector2(560, 238);
        }

        expandUI.SetActive(!expandUI.activeSelf);
        mainButtons.SetActive(true);
        unfairBargainRequestContent.SetActive(false);
        selectPlaceButtons.SetActive(false);
    }

    // +5 cards, + baby unicorn on stable
    public void ApplyStartedPreset()
    {
#if STARTED_PRESET
        if (startedPreset)
            return;

        if (!Networking.IsOwner(gameObject))
            Networking.SetOwner(Networking.LocalPlayer, gameObject);

        startedPreset = true;
        game.DeckService.GetPlayableDeck.Take5CardsClick();

        Card baby = game.DeckService.GetNurseryDeck.TryTakeCard(CT.TOP_CARD);
        if (baby != null)
        {
            var slotID = game.SlotService.FindCorrectFreeCellSlotIdForCard(baby, this);
            if (slotID != byte.MaxValue)
                game.CardService.SetCardSlot(baby, slotID, (ushort)GetPlayerId, false, false, true);
        }

        RequestSerialization();
        OnDeserialization();
#endif
    }

    // click events:
    public void HideCardsClick()
    {
        state = PlayerPlaceStateEnum.None;
        RequestSerialization();
        OnDeserialization();
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void ToggleExpandUIClick()
    {
        ToggleExpandUI();
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void RevealCardsForAllClick()
    {
        state = PlayerPlaceStateEnum.RevealCardsForAll;
        RequestSerialization();
        OnDeserialization();
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void RevealCardsForPlayerClick()
    {
        ShowPlayerButtons(SelectPlayerAction.RevealCards);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void UnfairBargainClick()
    {
        ShowPlayerButtons(SelectPlayerAction.UnfairBargain);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void AllowTheftClick()
    {
        state = PlayerPlaceStateEnum.AllowTheft;
        RequestSerialization();
        OnDeserialization();
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    private void SelectPlace(byte place)
    {
        if (selectPlayerAction == SelectPlayerAction.None)
        {
            game.Log("SelectPlace: Missing SelectPlayerAction!", LogType.Warning);
            return;
        }

        selectedPlaceNumber = place;

        if (selectPlayerAction == SelectPlayerAction.RevealCards)
        {
            state = PlayerPlaceStateEnum.RevealCardsForPlayer;
            RequestSerialization();
            OnDeserialization();
        }
        else if (selectPlayerAction == SelectPlayerAction.UnfairBargain)
        {
            game.Log("Send UnfairBargain request palce " + place.ToString());
            game.NetService.RequestUnfairBargain((byte)placeNumber, place); // => GetRequestUnfairBargain
        }

        mainButtons.SetActive(true);
        selectPlaceButtons.SetActive(false);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void GetRequestUnfairBargain(byte myPlace, byte placeTarget)
    {
        // запрос обменяться картами. Ждём подтверждение
        if (placeTarget == myPlace || myPlace < 1 || myPlace > CT.MAX_PLAYERS)
            return;

        game.Log($"UnfairBargain request ({myPlace} - {placeTarget})");
        selectedPlaceNumber = myPlace;

        if (!expandUI.activeSelf)
            ToggleExpandUI();

        mainButtons.SetActive(false);
        unfairBargainRequestContent.SetActive(true);

        var place = game.GetPlayerPlaces[myPlace - 1];
        unfairBargainRequestText.text = $"Игрок {place.GetPlayerName} предлагает вам сделать нечестную сделку (обменяться картами).";

        unfairBargainRequestButton.interactable = false;
        SendCustomEventDelayedSeconds(nameof(DelayedEnableUnfairBargainRequestButton), 1f, EventTiming.FixedUpdate);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void DelayedEnableUnfairBargainRequestButton()
    {
        unfairBargainRequestButton.interactable = true;
    }

    public void UnfairBargainYesClick()
    {
        game.Sounds.PlayUiClick(uiRoot.transform.position);
        ToggleExpandUI();
        game.NetService.UnfairBargain(selectedPlaceNumber, (byte)placeNumber);
    }

    public void UnfairBargainNoClick()
    {
        game.Sounds.PlayUiClick(uiRoot.transform.position);
        ToggleExpandUI();
    }

    public void SelectPlaceBackClick()
    {
        mainButtons.SetActive(true);
        selectPlaceButtons.SetActive(false);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void NextTurnClick()
    {
        game.Sounds.PlayUiClick(uiRoot.transform.position);

        // next turn if current player place has no player
        if (game.SyncedData.GetTurnPlayerPlace != 0)
        {
            var place = game.GetPlayerPlaces[game.SyncedData.GetTurnPlayerPlace - 1];
            if (!place.HasPlayer)
            {
                game.PlayerService.NextPlayerTurnTTS();
                return;
            }
        }

        if (game.SyncedData.GetTurnPlayerPlace == GetPlaceNumberByte)
            game.PlayerService.NextPlayerTurnTTS();
    }

    public void DisacrdAllCardsClick()
    {
        game.Sounds.PlayUiClick(uiRoot.transform.position);
        var carsList = playerCardsZone.GetCardListToReadOnly;
        if (carsList.Count == 0)
            return;

        game.CardService.DeselectAllCards();

        for (int i = 0; i < carsList.Count; i++)
        {
            game.CardService.SelectCard(carsList[i]);
        }
        game.CardService.ReturnSelectedCardsToDeck(game.DeckService.GetDiscardDeck);
    }

    public void CleanStableClick()
    {
        game.CardService.DeselectAllCards();

        foreach (var item in stable.UnicornCells)
        {
            foreach (var card in item.GetCardsToReadOnly)
            {
                if (card == null)
                    break;
                game.CardService.SelectCard(card);
            }
        }

        foreach (var item in stable.BonusDebuffCells)
        {
            foreach (var card in item.GetCardsToReadOnly)
            {
                if (card == null)
                    break;
                game.CardService.SelectCard(card);
            }
        }

        foreach (var card in stable.SpellCell.GetCardsToReadOnly)
        {
            if (card == null)
                break;
            game.CardService.SelectCard(card);
        }

        game.CardService.ReturnSelectedCardsToDeck(game.DeckService.GetDiscardDeck);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void HelpClick()
    {
        game.GameOptionsUI.Show(GameOptionsUIMenu.HelpContent);
        game.Sounds.PlayUiClick(uiRoot.transform.position);
    }

    public void SelectPlace1Click() => SelectPlace(1);
    public void SelectPlace2Click() => SelectPlace(2);
    public void SelectPlace3Click() => SelectPlace(3);
    public void SelectPlace4Click() => SelectPlace(4);
    public void SelectPlace5Click() => SelectPlace(5);
    public void SelectPlace6Click() => SelectPlace(6);
    public void SelectPlace7Click() => SelectPlace(7);
    public void SelectPlace8Click() => SelectPlace(8);

}
