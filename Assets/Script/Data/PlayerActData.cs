using UdonSharp;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class PlayerActData : UdonSharpBehaviour
{
    int maxSelectedPlayers;
    PlayerPlace[] selectedPlayers;
    int arrowClickWaiting;
    CardList selectedCards;

    public void Init(GameController game)
    {
        selectedCards = game.ListManager.NewCardList();
        selectedPlayers = new PlayerPlace[CT.MAX_PLAYERS];
    }

}
