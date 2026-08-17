using UdonSharp;

/// <summary> Event context in card id for autoplay cards. </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class EventContext : UdonSharpBehaviour
{
    public Card InitiatorCard;
    public PlayerPlaceList SelectedPlayers;
    public CardList SelectedCards;

    public void Init(GameController game, Card card)
    {
        InitiatorCard = card;
        SelectedPlayers = game.ListManager.NewPlayerPlaceList(CT.MAX_PLAYERS);
        SelectedCards = game.ListManager.NewCardList();
    }

    /// <summary> Get player ID from card or 0. </summary>
    public ushort GetPlayerId()
    {
        if (InitiatorCard.InsidePlayerPlace != null)
            return (ushort)InitiatorCard.InsidePlayerPlace.GetPlayerId;

        if (InitiatorCard.InsideCell != null)
            return (ushort)InitiatorCard.InsideCell.GetStable.GetPlayerPlace.GetPlayerId;

        return 0;
    }
    
    public PlayerPlace GetPlayerPlace()
    {
        if (InitiatorCard.InsidePlayerPlace != null)
            return InitiatorCard.InsidePlayerPlace;

        if (InitiatorCard.InsideCell != null)
            return InitiatorCard.InsideCell.GetStable.GetPlayerPlace;

        return null;
    }

    public bool IsCardInsideDeck()
    {
        return InitiatorCard.InsideDeck != null;
    }

    public void FullReset()
    {
        SelectedPlayers.Clear();
        SelectedCards.Clear();
    }

    //private void OnDestroy() not worked on u#
    public void Unload()
    {
        Destroy(SelectedPlayers.gameObject);
        Destroy(SelectedCards.gameObject);
    }

}
