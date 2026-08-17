using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Config : UdonSharpBehaviour
{
    [Header("PC")]
    public KeyCode PC_PutCardOverKey;
    public KeyCode PC_DeselectAllCards;
    public KeyCode PC_ToggleHelp;
    public KeyCode PC_TakeCardToHand;

    [Header("VR")]
    public bool ShowCardInfoInVR;

    [Header("Gameplay")]
    public bool TwoPlayerMode;
    public bool ExtraCards;
    public bool DrawCardFromDeckOnHotKey;

    public string GetValue(string nameOfField)
    {
        if (nameOfField.Equals(nameof(PC_PutCardOverKey), System.StringComparison.Ordinal)) return Ext.KeyCodeToString(PC_PutCardOverKey);
        if (nameOfField.Equals(nameof(PC_DeselectAllCards), System.StringComparison.Ordinal)) return Ext.KeyCodeToString(PC_DeselectAllCards);
        if (nameOfField.Equals(nameof(PC_ToggleHelp), System.StringComparison.Ordinal)) return Ext.KeyCodeToString(PC_ToggleHelp);
        if (nameOfField.Equals(nameof(PC_TakeCardToHand), System.StringComparison.Ordinal)) return Ext.KeyCodeToString(PC_TakeCardToHand);

        if (nameOfField.Equals(nameof(ShowCardInfoInVR), System.StringComparison.Ordinal)) return ShowCardInfoInVR.ToString();

        if (nameOfField.Equals(nameof(TwoPlayerMode), System.StringComparison.Ordinal)) return TwoPlayerMode.ToString();
        if (nameOfField.Equals(nameof(ExtraCards), System.StringComparison.Ordinal)) return ExtraCards.ToString();
        if (nameOfField.Equals(nameof(DrawCardFromDeckOnHotKey), System.StringComparison.Ordinal)) return DrawCardFromDeckOnHotKey.ToString();

        return nameOfField;
    }
}
