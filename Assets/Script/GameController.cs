using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class GameController : UdonSharpBehaviour
{
    [SerializeField] DeckOfCards[] deckOfCards;
    [SerializeField] PlayerPlace[] playerPlaces;
    [SerializeField] InputService inputService;
    [SerializeField] Events events;
    [SerializeField] DeckSearchUI deckSearchUI;
    [SerializeField] Camera mainCamera;
    [SerializeField] MyInteractService myInteractService;
    [SerializeField] GameObject videoPlayer;
    [SerializeField] Transform cardContainer;
    [SerializeField] CardBuilder cardBuilder;
    [SerializeField] StageService stageService;
    [SerializeField] MyLogger myLogger;
    [SerializeField] GameObject[] enableAfterLoad;
    [SerializeField] GameObject[] disableAfterLoad;

    [HideInInspector] public readonly bool AutoPlayMode; // WIP

    bool cardBuilderStarted;
    UserLangEnum applyNewLangAfterLoad;
    float timer;

    public Config Config;
    public SyncedData SyncedData;
    public ListManager ListManager;
    public NetService NetService;
    public PlayerService PlayerService;
    public Assets GameAssets;
    public CardInfoService CardInfoService;
    public LocalPlayerService LocalPlayerService;
    public CardService CardService;
    public SlotService SlotService;
    public SFX Sounds;
    public Lang Lang;
    public CardActionSet CardActionSet;
    public DeckService DeckService;
    public AutoPlayCardService AutoPlayCardService;
    public ArrowService ArrowService;
    public PlayerDataService PlayerDataService;
    public GameUI GameUI;
    public GameOptionsUI GameOptionsUI;
    public PlayCardEffectService PlayCardEffectService;
    public PlayCardEvent PlayCardEvent;

    [HideInInspector] public bool IsDebugMode;
    [HideInInspector] public bool IsLocalMode;

    public bool Loaded { get; private set; }
    public Camera GetCamera => mainCamera;
    public Card[] GetAllCards { get; private set; }
    public PlayerPlace[] GetPlayerPlaces => playerPlaces;
    public DeckSearchUI DeckSearch => deckSearchUI;
    public MyInteractService MyInteraction => myInteractService;
    public ushort LocalPlayerId => (ushort)LocalPlayerService.Player.playerId;
    public StageService GetStageService => stageService;
    public MyLogger GetMyLogger => myLogger;

    private void Start()
    {
        for (int i = 0; i < enableAfterLoad.Length; i++)
            enableAfterLoad[i].SetActive(false);

        IsDebugMode = true;
        IsLocalMode = Networking.LocalPlayer.displayName == CT.LOCAL_PLAYER_1_NAME || Networking.LocalPlayer.displayName == "EFLFE";
        applyNewLangAfterLoad = UserLangEnum.None;

        if (IsLocalMode)
            ListManager.RunValidate();

        SyncedData.Init(this);
        myLogger.Init(this);
        events.Init(this);
        NetService.Init(this);
        PlayerDataService.Init(this);
        inputService.Init(this);
        PlayCardEffectService.Init(this);
        PlayCardEvent.Init(this);

        LocalPlayerService.Init(this);

        if (IsDebugMode)
            videoPlayer.SetActive(false);
    }

    // CardBuilder callback
    public void CardBuilderLoaded()
    {
        Log("Post loading");
        GetAllCards = cardBuilder.GetLoadedCards;

        for (int i = 0; i < enableAfterLoad.Length; i++)
            enableAfterLoad[i].SetActive(true);
        for (int i = 0; i < disableAfterLoad.Length; i++)
            disableAfterLoad[i].SetActive(false);
        CardService.Init(this);
        DeckService.Init(this, deckOfCards);

        for (int i = 0; i < deckOfCards.Length; i++)
            deckOfCards[i].Init(this);
        for (int i = 0; i < playerPlaces.Length; i++)
            playerPlaces[i].Init(this);

        CardInfoService.Init(this);
        PlayerService.Init(this);
        SlotService.Init(this);
        GameUI.Init(this);
        deckSearchUI.Init(this);
        myInteractService.Init(this);

        stageService.Init(this);
        AutoPlayCardService.Init(this);

        CardActionSet.Init(this);
        GameOptionsUI.Init(this);
        ArrowService.Init(this);
        SyncedData.Refresh();

        Log("Loaded");
        Loaded = true;

        if (applyNewLangAfterLoad != UserLangEnum.None)
            ApplyNewLang(applyNewLangAfterLoad, false);
        else if (LocalPlayerService.UserLang == UserLangEnum.Rus)
            SetLangRus();
        else
            SetLangEng();

        if (NetService.IsOwner())
        {
            var seed = (ushort)Random.Range(0, ushort.MaxValue);
            DeckService.GetPlayableDeck.ShuffleCards(seed, false);
            DeckService.GetNurseryDeck.ShuffleCards(seed, false);
        }
        else
            NetService.SayResyncRequest((ushort)Networking.LocalPlayer.playerId);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (Loaded)
        {
            inputService.ManualUpdate();
            LocalPlayerService.ManualUpdate();
            myInteractService.ManualUpdate();
            CardService.ManualUpdate();

            for (int i = 0; i < deckOfCards.Length; i++)
                deckOfCards[i].ManualUpdate();

            PlayCardEvent.ManualUpdate();
            GameUI.ManualUpdate();
            deckSearchUI.ManualUpdate();

            LocalPlayerService.PostUpdate();
        }

        if (timer > 1f)
        {
            timer -= 1f;

            if (!cardBuilderStarted)
            {
                // wait to all player joined (events) and restore player data
                if (events.IsPlayerDataRestored && PlayerDataService.Valid())
                {
                    cardBuilderStarted = true;
                    cardBuilder.Build(this, cardContainer, cardContainer);
                }
            }
        }

        myLogger.ManualUpdate();
    }

    private void FixedUpdate()
    {
        if (!Loaded)
            return;

        PlayCardEffectService.ManualFixedUpdate();
    }

    // binded from button
    public void FullResetClick()
    {
        if (!PlayerService.IsLocalPlayerInGame)
            return;

        NetService.FullReset(
            (ushort)LocalPlayerService.Player.playerId,
            (ushort)Random.Range(1, ushort.MaxValue),
            Config.TwoPlayerMode,
            Config.ExtraCards);
    }

    public void RunFullReset(ushort playerIdInitiator, bool playSound, ushort rndSeed)
    {
        // new config aplyed
        if (playSound)
            Sounds.PlayFullReset();

        var initiatorPlayer = VRCPlayerApi.GetPlayerById(playerIdInitiator);
        if (initiatorPlayer == null)
            Log("FULL RESET!", LogType.Warning);
        else
            Log("FULL RESET! Initiator: " + initiatorPlayer.displayName, LogType.Warning);

        if (NetService.IsOwner())
            SyncedData.SetTurnPlayerPlace(0, true);

        CardService.FullReset();
        PlayerService.FullReset();

        foreach (var item in playerPlaces)
            item.FullReset();

        foreach (var card in GetAllCards)
            card.FullReset();

        foreach (var deck in deckOfCards)
            deck.FullReset();

        stageService.FullReset();

        if (rndSeed != 0)
        {
            DeckService.GetPlayableDeck.ShuffleCards(rndSeed, false);
            DeckService.GetNurseryDeck.ShuffleCards(rndSeed, false);
        }
    }

    public void Log(string text, LogType logType = LogType.Log, bool debug = false)
    {
        myLogger.Log(text, logType, debug);
    }

    // bind
    public void SetLangEng() => ApplyNewLang(UserLangEnum.Eng, true);

    // bind
    public void SetLangRus() => ApplyNewLang(UserLangEnum.Rus, true);

    public void ApplyNewLang(UserLangEnum newLang, bool setPersistence)
    {
        if (newLang == UserLangEnum.None)
            return;

        if (!Loaded)
        {
            applyNewLangAfterLoad = newLang;
            return;
        }

        Log("Translating: " + newLang.ToString());

        LocalPlayerService.SetLanguage(newLang);
        Lang.ApplyTranslate();
        deckSearchUI.ApplyTranslate();

        for (int i = 0; i < playerPlaces.Length; i++)
            playerPlaces[i].ApplyTranslate();

        for (int i = 0; i < deckOfCards.Length; i++)
            deckOfCards[i].ApplyTranslate();

        GameOptionsUI.ApplyTranslate();

        if (setPersistence)
            events.SetPersistenceLang(newLang);
    }

}
