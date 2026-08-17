using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public enum CellType
{
    None,
    Unicorn,
    BonusOrDebuff,
    Spell,
}

// Ячейки на столе, куда можно положить карту
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardCell : SlotObject
{
    public const int MAX_CARDS_IN_CELL = 8;

    [Header("Cell")]
    [SerializeField] CellType cellType;

    GameController game;
    Card[] cardsArray;
    int cardsCount;
    bool arrangeCardCalled;

    public CellType GetCellType => cellType;
    public int CardsCount
    {
        get => cardsCount;
        set
        {
            cardsCount = value;
            MyInteractionText = cardsCount == 0 ? " " : cardsCount.ToString();
        }
    }
    public Card[] GetCardsToReadOnly => cardsArray;
    public Stable GetStable { get; private set; }

    public void Init(GameController game, Stable inStable)
    {
        this.game = game;
        GetStable = inStable;
        //MyInteractionText = " ";
        cardsArray = new Card[MAX_CARDS_IN_CELL];
        SlotPos = transform.position;
    }

    public void FullReset()
    {
        for (int i = 0; i < MAX_CARDS_IN_CELL; i++)
            cardsArray[i] = null;
        CardsCount = 0;
    }

    public override void WhenInteractClick()
    {
        base.WhenInteractClick();
        game.CardService.SetSelectedCardsSlot(SlotID, false, true);
    }

    /// <summary>
    /// Push card on top of this cell and assign InsideCell to card. InsideCell auto removed.
    /// Return true if added (limit - MAX_CARDS_IN_CELL).
    /// </summary>
    public bool PushCard(Card card, bool playSound = true)
    {
        if (CardsCount == MAX_CARDS_IN_CELL)
            return false;

        card.Free();
        card.InsideCell = this;
        card.HiddenCard = false;
        card.IsPickupable = true;
        card.AllowClick = !game.AutoPlayMode;

        cardsArray[CardsCount] = card;
        CardsCount++;
        ArrangeCard();
        if (playSound)
            game.Sounds.PlayPutCard(transform.position);
        return true;
    }

    /// <summary>
    /// Remove card from cell and set Card.InsideCell to null. Return true if removed.
    /// </summary>
    public bool RemoveCard(Card card)
    {
        for (int i = 0; i < CardsCount; i++)
        {
            if (cardsArray[i] == card)
            {
                card.InsideCell = null;
                CardsCount--;
                cardsArray[i] = cardsArray[CardsCount];
                cardsArray[CardsCount] = null;
                ArrangeCard();
                return true;
            }
        }
        return false;
    }

    private void ArrangeCard()
    {
        if (!arrangeCardCalled)
        {
            arrangeCardCalled = true;
            SendCustomEventDelayedFrames(nameof(InternalArrangeCard), 2);
        }
    }

    /// <summary> private custom event. </summary>
    public void InternalArrangeCard()
    {
        arrangeCardCalled = false;
        const float zRotIter = -9f;
        Vector3 rotate = transform.rotation.eulerAngles;
        rotate.x = 90; // rotate card

        for (int i = 0; i < CardsCount; i++)
        {
            var card = cardsArray[i];
            var targetPos = transform.position + new Vector3(0, i * 0.0015f + 0.008f, 0);

            if (card.transform.position != targetPos)
            {
                rotate.z = zRotIter * i;
                var qrot = Quaternion.Euler(rotate);
                card.SetPosition(targetPos, qrot);
            }
        }
    }

    /// <summary>
    /// Read all cards data in cell.
    /// </summary>
    public void ReadData(ref int index, ushort[] cardIdArr, byte[] cardSlotIdArr)
    {
        for (int i = 0; i < cardsCount; i++)
        {
            var card = cardsArray[i];
            cardIdArr[index] = card.ID;
            cardSlotIdArr[index] = SlotID;
            index++;
        }
    }

    public void UpdateCardInteractState(bool canClick)
    {
        for (int i = 0; i < cardsCount; i++)
        {
            cardsArray[i].CanClicked(canClick);
        }
    }

}
