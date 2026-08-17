using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;

/// <summary>
/// List of methods that cards can call by SendCustomEvent.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class CardActionSet : UdonSharpBehaviour
{
    [SerializeField] CardActionSetHelper h;

    GameController game;

    public CardActionSetHelper Helper => h;

    /// <summary> PlayerPlace number. Мы должны знать в чьё стойло положить карту по завершении разыгровки (or 0). </summary>
    public int PlayCardPlaceNumber;

    // CardActionSet state result
    public bool ConditionResult;

    public string[] Args;

    public void Init(GameController game)
    {
        this.game = game;
        h.Init(game, this);
    }

    public void Complete() => h.Complete();

    #region Play actions

    /// <summary> Wait if someone want to play the tpru card N seconds. </summary>
    public void Tpru()
    {
        // TODO
        h.Complete();
    }

    /// <summary> Выбрать единорога, которого можно уничтожить. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void SelectUnicornToDestroy()
    {
        // TODO
        h.Complete();
    }
    
    /// <summary> Выбрать единорога со своего стойла. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void SelectUnicornFromStable()
    {

    }

    public void SelectUnicornFromSelectedStable()
    {
        h.SelectCards(PlayerTarget.SelectedPlayers, SelectCardTarget.FromStable, CardTypeFilterEnum.AnyUnicorn);
    }

    /// <summary> Уничтожить выбранные карты. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void DestroySelectedCards()
    {
        // TODO
        h.Complete();
    }

    /// <summary> Забрать карту из своего слойла в руки. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void TakeCardFromStable()
    {
        h.TakeCardFromStable(PlayerTarget.ActivePlayer, 1);
    }

    /// <summary> Игрок тянет карту. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void DrawCard()
    {
        h.TakeCardsFromDeck(DeckOfCardsTypeEnum.Playable, PlayerTarget.ActivePlayer, 1);
    }

    /// <summary> Игрок тянет 2 карты. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void Draw2Cards()
    {
        h.TakeCardsFromDeck(DeckOfCardsTypeEnum.Playable, PlayerTarget.ActivePlayer, 2);
    }

    /// <summary> Игрок сбрасывает карту. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void DiscardCard()
    {
        h.DiscardCards(PlayerTarget.ActivePlayer, 1);
    }

    /// <summary> Игрок сбрасывает 3 карты. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void Discard3Cards()
    {
        h.DiscardCards(PlayerTarget.ActivePlayer, 3);
    }
    
    /// <summary> Игрок должен выбрать другого игрока. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void SelectOtherPlayer()
    {
        h.SelectPlayers(canSelectSelf: false, maxSelectedPlayers: 1);
    }

    /// <summary> Игрок должен выбрать любого другого игрока. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void SelectAnyPlayer()
    {
        h.SelectPlayers(canSelectSelf: true, maxSelectedPlayers: 1);
    }

    public void SelectCardInStableFromSelectedPlayer()
    {
        h.SelectCards(PlayerTarget.SelectedPlayers, SelectCardTarget.FromStable, CardTypeFilterEnum.All, 1);
    }

    /// <summary> Игрок должен выбрать карту у выбранных игроков. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void SelectCardFromSelectedPlayers()
    {
        // TODO
        h.Complete();
    }

    /// <summary> Положить карту (которую играют) выбранному игроку в стойло. </summary>
    public void SendCardToSelectedPlayerStable()
    {
        h.SendCardsToStable(
            SendCardType.SendPlayingCard,
            PlayerTarget.SelectedPlayers,
            complete: true);
    }

    /// <summary> Выбранный игрок берёт в руки выбранные карты. </summary>
    public void TakeSelectedCardsForSelectedPlayer()
    {
        // TODO
        h.Complete();
    }

    /// <summary> Выбранные игроки должны сбросить одну карту. </summary>
    public void DisacrdCardForSelectedPlayers()
    {
        // TODO
        h.Complete();
    }

    // Разыграть ещё одну карту
    public void RepeatStage2()
    {
        h.RepeatStage2();
    }

    /// <summary> Украсть карты у выбранных игроков и при этом видеть его карты. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void StealCardOpenly()
    {

    }
    
    /// <summary> Украсть карты у выбранных игроков но не видеть его карты. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void StealCardBlind()
    {

    }
    
    /// <summary> Выбрать бонус или штраф с любого стойла. Совместим с <see cref="ForSelectedPlayers"/>. </summary>
    public void SelectBonusOrDebuffFromAnyStable()
    {

    }
    
    /// <summary> Переместить выбранные карты в стойло выбранного игрока. </summary>
    public void MoveSelectedCardsToSelectedPlayerStable()
    {

    }

    #endregion

    #region Condisions

    // Do not use Complete

    /// <summary>
    /// Set <see cref="CardActionSetHelper.ConditionResult"/> to: Any unicorn on any stable can be destroy (not by magic spell).
    /// </summary>
    public void AnyUnicornCanBeDestroy()
    {
        // TODO
        ConditionResult = false;
        //h.Complete();
    }

    /// <summary>
    /// Set <see cref="CardActionSetHelper.ConditionResult"/> to: Any unicorn on any stable can be destroy by spell.
    /// </summary>
    public void AnyUnicornCanBeDestroyBySpell()
    {
        // TODO
        ConditionResult = false;
        //h.Complete();
    }

    #endregion
}
