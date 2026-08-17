using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Stable : UdonSharpBehaviour
{
    [SerializeField] CardCell[] allCells;
    [SerializeField] CardCell[] unicornCells;
    [SerializeField] CardCell[] bonusDebuffCells;
    [SerializeField] CardCell spellCell;
    
    public CardCell[] GetAllCells => allCells;
    public CardCell SpellCell => spellCell;
    public CardCell[] UnicornCells => unicornCells;
    public CardCell[] BonusDebuffCells => bonusDebuffCells;
    public PlayerPlace GetPlayerPlace { get; private set; }

    public void Init(GameController game, PlayerPlace playerPlace)
    {
        GetPlayerPlace = playerPlace;
        for (int i = 0; i < allCells.Length; i++)
            allCells[i].Init(game, this);
    }

    public void FullReset()
    {
        for (int i = 0; i < allCells.Length; i++)
            allCells[i].FullReset();
    }

    public void UpdateCardInteractState(bool canClick)
    {
        for (int i = 0; i < unicornCells.Length; i++)
            unicornCells[i].UpdateCardInteractState(canClick);

        for (int i = 0; i < bonusDebuffCells.Length; i++)
            bonusDebuffCells[i].UpdateCardInteractState(canClick);
    }

    public int GetTotalCards(bool includeSpellCell, bool includeStack)
    {
        int totalCard = 0;
        foreach (CardCell item in allCells)
        {
            if (!includeSpellCell && item.GetCellType == CellType.Spell)
                continue;

            totalCard += includeStack ? item.CardsCount : Mathf.Max(1, item.CardsCount);
        }
        return totalCard;
    }

}
