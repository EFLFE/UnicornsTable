using UdonSharp;
using UnityEngine;

// Take selected cards to hand
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardPlus : MyInteractObject
{
    [SerializeField] CardService cardService;

    public override void WhenInteractClick()
    {
        base.WhenInteractClick();
        cardService.TakeSelectedCards();
    }
}
