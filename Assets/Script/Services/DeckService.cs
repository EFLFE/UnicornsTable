using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class DeckService : UdonSharpBehaviour
{
    GameController game;
    DeckOfCards[] decks;

    public DeckOfCards GetPlayableDeck { get; private set; }
    public DeckOfCards GetDiscardDeck { get; private set; }
    public DeckOfCards GetNurseryDeck { get; private set; }

    public void Init(GameController game, DeckOfCards[] decks)
    {
        this.game = game;
        this.decks = decks;

        GetPlayableDeck = GetDeckOfCards(DeckOfCardsTypeEnum.Playable);
        GetDiscardDeck = GetDeckOfCards(DeckOfCardsTypeEnum.Discard);
        GetNurseryDeck = GetDeckOfCards(DeckOfCardsTypeEnum.Nursery);
    }

    public DeckOfCards[] GetDeckOfCards() => decks;

    public DeckOfCards GetDeckOfCards(DeckOfCardsTypeEnum type)
    {
        for (int i = 0; i < decks.Length; i++)
        {
            var item = decks[i];
            if (item.GetDeckType == type)
                return item;
        }
        return null;
    }

}
