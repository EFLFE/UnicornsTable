using UdonSharp;
using UnityEngine;

public enum CardTypeEnum : byte
{
    None,
    BabyUnicorn,
    BasicUnicorn, 
    MagicalUnicorn,  
    Upgrade, 
    Downgrade,  
    Magic,  
    Instant 
}

[System.Flags]
public enum CardTypeFilterEnum : byte
{
    None = 0,
    BabyUnicorn = 1 << 0,
    BasicUnicorn = 1 << 1,
    MagicalUnicorn = 1 << 2,
    Upgrade = 1 << 3,
    Downgrade = 1 << 4,
    Magic = 1 << 5,
    Instant = 1 << 6,

    AnyUnicorn = BabyUnicorn | BasicUnicorn | MagicalUnicorn,
    UpgradeAndDowngrade = Upgrade | Downgrade,

    All = 255,
}

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Card : MyInteractObject
{
    public const float CARD_WIDTH = 0.0553f;
    public const float CARD_HEIGHT = 0.0734f;

    // material texture tiling data
    const float tilingX = 0.1f;
    const float tilingY = 0.1428571f;

    [Header("Card sprite")] // preview only
    [SerializeField, Range(0, 1)] int textureIndex;
    [SerializeField, Range(0, 9)] int spriteRow;
    [SerializeField, Range(0, 6)] int spriteCol;
    [SerializeField] MeshRenderer frontCardMesh_0;
    [SerializeField] MeshRenderer frontCardMesh_1;
    [SerializeField] MeshRenderer hideFront; // enable to hide card type
    [SerializeField] MeshRenderer lockCardMesh;

    [Space, Tooltip("True если объект на сцене.")] // иначе нельзя взять материал если объект не на сцене
    [SerializeField] bool applySpriteOnValidate;

    GameController game;
    bool isPickedUp;
    Vector3 anchorPos;
    Quaternion anchorRotate;

    Vector3 startMoveAnim;
    Quaternion startRotateAnim;
    float moveTime;

    /// <summary> gameObject.activeSelf </summary>
    public bool IsActive
    {
        get => gameObject.activeSelf;
        set
        {
            if (gameObject.activeSelf != value)
                gameObject.SetActive(value);
        }
    }

    public int GetTextureIndex => textureIndex;
    public int GetSpriteRow => spriteRow;
    public int GetSpriteCol => spriteCol;

    public PlayerPlace InsidePlayerPlace { get; set; }
    public CardCell InsideCell { get; set; }
    public DeckOfCards InsideDeck { get; set; }

    /// <summary> Get current pos. </summary>
    public Vector3 GetPos => transform.position;

    /// <summary> Get end of move animation pos. </summary>
    public Vector3 GetAnchorPos => anchorPos;

    public CardDataObject Data { get; private set; }

    public bool IsSelected { get; set; }

    /// <summary>
    /// ID as Index in AllCardsPool array.
    /// </summary>
    public ushort ID { get; private set; }

    /// <summary> Card type is hidden for players. </summary>
    public bool HiddenCard
    {
        get => hideFront.enabled;
        set
        {
            if (hideFront.enabled != value)
                hideFront.enabled = value;
        }
    }

    public void Init(GameController game, ushort id, int textureIndex, int spriteRow, int spriteCol, CardDataObject data)
    {
        this.game = game;
        InsidePlayerPlace = null;
        IsPickupable = false;
        IsSelected = false;
        moveTime = 1;
        if (game.IsDebugMode)
            name = "Card " + id.ToString();

        ID = id;
        Data = data;
        this.spriteRow = spriteRow;
        this.spriteCol = spriteCol;
        this.textureIndex = textureIndex;
        ApplySprite();
        SendAway();
    }

    public void ManualUpdate()
    {
        if (moveTime != 1 && !isPickedUp)
        {
            moveTime += Time.fixedDeltaTime * 3f;
            var t = transform;
            var p = Vector3.Lerp(startMoveAnim, anchorPos, moveTime);
            var r = Quaternion.Lerp(startRotateAnim, anchorRotate, moveTime);
            t.SetPositionAndRotation(p, r);

            if (moveTime >= 1f)
                moveTime = 1;
        }
    }

    private void OnValidate()
    {
        if (applySpriteOnValidate)
            ApplySprite();
    }

    public void FullReset()
    {
        Free();
        HiddenCard = true;
        moveTime = 1;
        SetPosition(new Vector3(-999, -999, -999), Quaternion.identity, true);
        transform.localScale = new Vector3(1, 1, 1);
    }

    /// <summary>
    /// Move card to new pos.
    /// </summary>
    public void SetPosition(in Vector3 targetPos, in Quaternion targetRot)
        => SetPosition(targetPos, targetRot, false);
    
    /// <summary>
    /// Move card to new pos.
    /// </summary>
    /// <param name="force"> Don't use move animation (default false). </param>
    public void SetPosition(in Vector3 targetPos, in Quaternion targetRot, bool force)
    {
        //DropMe(); bug freezing card
        moveTime = 0;
        startMoveAnim = transform.position;
        startRotateAnim = transform.rotation;
        anchorPos = targetPos;
        anchorRotate = targetRot;

        if (force && !isPickedUp)
        {
            moveTime = 1;
            transform.SetPositionAndRotation(targetPos, targetRot);
        }
    }

    // for disabled from config cards
    public void SendAway() => SetPosition(new Vector3(9999, 9999, 9999), Quaternion.identity, true);

    public void DropMe()
    {
        if (!isPickedUp)
            return;

        isPickedUp = false;
        moveTime = 0;
        startMoveAnim = transform.position;
        startRotateAnim = transform.rotation;
        game.CardInfoService.HideInfo();
    }

    /// <summary> Free card from all. </summary>
    public void Free()
    {
        if (InsidePlayerPlace != null)
        {
            InsidePlayerPlace.GetPlayerCardsZone.RemoveCard(this);
            InsidePlayerPlace = null;
        }

        if (InsideCell != null)
        {
            InsideCell.RemoveCard(this);
            InsideCell = null;
        }

        HiddenCard = false;

        if (InsideDeck != null)
        {
            InsideDeck.TryTakeCard(ID);
            InsideDeck = null;
        }
    }

    /// <summary> Set AllowClick value. </summary>
    public void CanClicked(bool value)
    {
        if (game.AutoPlayMode)
        {
            AllowClick = value;
            if (lockCardMesh.enabled != !value)
                lockCardMesh.enabled = !value;
        }
    }

    public override void WhenInteractPickedUp()
    {
        base.WhenInteractPickedUp();
        game.CardService.CurrentPickedUpCard = this;
        game.CardInfoService.ShowInfo(this);
        isPickedUp = true;

        transform.localScale = new Vector3(2, 2, 2);
    }

    public override void WhenInteractDrop()
    {
        base.WhenInteractDrop();
        DropMe();
        game.CardService.TryApplyCurrentPickedUpCard();
        game.CardService.CurrentPickedUpCard = null;
        isPickedUp = false;

        transform.localScale = new Vector3(1, 1, 1);
    }

    public override void WhenInteractClick()
    {
        base.WhenInteractClick();
        if (game.PlayerService.IsLocalPlayerInGame)
        {
            game.CardService.ToggleSelectedCard(this);
        }
    }

    private void ApplySprite() => ApplySpriteStatic(frontCardMesh_0, frontCardMesh_1, textureIndex, spriteRow, spriteCol, hideFront);

    public static void ApplySpriteStatic(
        MeshRenderer frontCardMesh_0, MeshRenderer frontCardMesh_1, int textureIndex,
        int spriteRow, int spriteCol, MeshRenderer hideFront)
    {
        frontCardMesh_0.enabled = textureIndex == 0;
        frontCardMesh_1.enabled = textureIndex == 1;

        Material mat = null;
        if (textureIndex == 0)
            mat = frontCardMesh_0.material;
        else if (textureIndex == 1)
            mat = frontCardMesh_1.material;

        if (mat != null)
        {
            mat.mainTextureOffset = new Vector2(spriteRow * tilingX, spriteCol * tilingY);
        }

        if (hideFront != null && hideFront.enabled)
            hideFront.enabled = false;
    }

}
