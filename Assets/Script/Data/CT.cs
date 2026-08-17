using UdonSharp;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CT : UdonSharpBehaviour
{
    // LayerMask.GetMask Не работает в vrc (всегда возвращает 0). Следует использовать `1 << $Layer_mask_number$`.
    public const int
        LAYER_ALL = -5,
        LAYER_DEFAULT = 0,
        LAYER_CARD = 22,
        LAYER_CARD_CELL = 23,
        LAYER_DECK = 24,
        LAYER_MY_INTERACT = 25;

    public const int MAX_PLAYERS = 8;

    public const float CARD_MAGNET_RADIUS = 0.12f;
    public const string LOCAL_PLAYER_1_NAME = "[1] Local Player";

    public const int MAX_CARDS_IN_HAND = 7;
    public const int CARDS_IN_ROW = 7;
    public const ushort TOP_CARD = ushort.MaxValue;
}
