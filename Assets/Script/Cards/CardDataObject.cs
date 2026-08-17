using UdonSharp;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardDataObject : UdonSharpBehaviour
{
    [System.Obsolete("Unused?")]
    public ushort ID;
    public CardTypeEnum CardType;
    public bool IsSuperTpru;
    public bool IsNarwhal;
    public bool HideFor2Players;
    public bool ExtraCard;

    public string[] PlayConditions;
    public string[] Stage1Conditions;
    public string[] Stage1Play;
    public string[] Play;
    public string[] WhenMyUnicornWillBeDestroy;
    public string[] DestoryedOrSacrifice;
}
