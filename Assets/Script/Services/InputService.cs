using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class InputService : UdonSharpBehaviour
{
    GameController game;

    public void Init(GameController game)
    {
        this.game = game;
    }

    public void ManualUpdate()
    {
        if (!game.LocalPlayerService.IsUserInVR)
        {
            if (Input.GetKeyDown(game.Config.PC_DeselectAllCards))
            {
                game.CardService.DeselectAllCards();
            }
            else if (Input.GetKeyDown(game.Config.PC_PutCardOverKey))
            {
                game.CardService.PutCardsOverCardOrDeck();
            }
            else if (Input.GetKeyDown(game.Config.PC_ToggleHelp))
            {
                game.GameUI.ToggleHelp();
            }
        }
    }
}
