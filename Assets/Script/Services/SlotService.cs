using UdonSharp;
using UnityEngine;

/* Для передачи данных об позиции карт в одном массиве по уникальному номеру объекта.
 * Очередь раздачи номеров:
 * 1,2,3: Deck of cards
 * 4-11: Player places
 * 12+: Cells
 */

// Fast search
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SlotService : UdonSharpBehaviour
{
    GameController game;
    PlayerPlace[] playerPlaces;
    DeckOfCards[] deckOfCards;
    SlotObjectList slotsList;

    public void Init(GameController game)
    {
        this.game = game;
        byte slotIndex = 1;
        playerPlaces = game.GetPlayerPlaces;
        deckOfCards = game.DeckService.GetDeckOfCards();
        slotsList = game.ListManager.NewSlotObjectList(8 + (15 * 8) + 3);

        // Decks
        foreach (var item in deckOfCards)
        {
            item.SlotID = slotIndex;
            slotIndex++;
            slotsList.Add(item);
        }
        // Player places
        foreach (var item in playerPlaces)
        {
            item.GetPlayerCardsZone.SlotID = slotIndex;
            slotIndex++;
            slotsList.Add(item.GetPlayerCardsZone);
        }
        // Cells
        foreach (var item in playerPlaces)
        {
            foreach (var cell in item.GetStable.GetAllCells)
            {
                cell.SlotID = slotIndex;
                slotIndex++;
                slotsList.Add(cell);
            }
        }
    }

    public bool FindSlot(byte slotId, out DeckOfCards deckOfCardsOut, out PlayerPlace playerPlaceOut, out CardCell cardCellOut)
    {
        playerPlaceOut = null;
        deckOfCardsOut = null;
        cardCellOut = null;

        if (slotId == 0)
            return false;

        if (slotId < 4)
        {
            deckOfCardsOut = deckOfCards[slotId - 1];
            return true;
        }

        if (slotId < 12)
        {
            playerPlaceOut = playerPlaces[slotId - 4];
            return true;
        }

        foreach (var item in playerPlaces)
        {
            foreach (var cell in item.GetStable.GetAllCells)
            {
                if (cell.SlotID == slotId)
                {
                    cardCellOut = cell;
                    return true;
                }
            }
        }

        return false;
    }

    public bool FindNearSlotObject(Vector3 fromPos, float maxDist, out SlotObject foundSlot)
    {
        foundSlot = null;
        float minDist = maxDist; // 0.2 max

        for (int i = 0; i < slotsList.Count; i++)
        {
            var slot = slotsList[i];
            var dist = Vector3.Distance(fromPos, slot.SlotPos);
            if (dist < minDist && dist <= maxDist)
            {
                foundSlot = slot;
                minDist = dist;
            }
        }

        if (foundSlot != null)
        {
            return true;
        }

        return false;
    }
    
    /// <summary> Find correct free cell slot Id for card OR return byte.MaxValue. </summary>
    public byte FindCorrectFreeCellSlotIdForCard(Card card, PlayerPlace fromPlace)
    {
        var cardType = card.Data.CardType;
        var stable = fromPlace.GetStable;

        if (cardType == CardTypeEnum.BabyUnicorn || cardType == CardTypeEnum.BasicUnicorn || cardType == CardTypeEnum.MagicalUnicorn)
        {
            for (int i = 0; i < stable.UnicornCells.Length; i++)
            {
                if (stable.UnicornCells[i].CardsCount == 0)
                    return stable.UnicornCells[i].SlotID;
            }
        }
        else if (cardType == CardTypeEnum.Magic)
        {
            return stable.SpellCell.SlotID;
        }
        else if (cardType == CardTypeEnum.Upgrade || cardType == CardTypeEnum.Downgrade)
        {
            for (int i = 0; i < stable.BonusDebuffCells.Length; i++)
            {
                if (stable.BonusDebuffCells[i].CardsCount == 0)
                    return stable.BonusDebuffCells[i].SlotID;
            }
        }

        return byte.MaxValue;
    }

}
