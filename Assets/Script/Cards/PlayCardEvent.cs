using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class PlayCardEvent : MyInteractObject
{
    [Header("Play card event")]
    [SerializeField] float hideCardAfter;
    [SerializeField] TextMeshPro cardTitleText;
    [SerializeField] TextMeshPro cardDescText;
    [SerializeField] MeshRenderer cardMesh0;
    [SerializeField] MeshRenderer cardMesh1;

    GameController game;
    float hideCardTimer;
    bool freezeTimer;

    public void Init(GameController game)
    {
        this.game = game;
    }

    public void ManualUpdate()
    {
        if (!gameObject.activeSelf)
            return;

        transform.rotation = Ext.RotateToTarget(transform.position, game.LocalPlayerService.HeadPos);

        if (!freezeTimer)
        {
            hideCardTimer += Time.deltaTime;
            if (hideCardTimer > hideCardAfter)
                Hide();
        }
    }

    public override void WhenInteractClick()
    {
        base.WhenInteractClick();
        cardDescText.enabled = !cardDescText.enabled;
        game.Sounds.PlayUiClick(transform.position);

        // не прятать карту автоматически если показат текст описания карты
        freezeTimer = cardDescText.enabled;
    }

    public override void WhenAltInteractClick()
    {
        base.WhenAltInteractClick();
        Hide();
    }

    /// <summary>
    /// Анонсировать карту что играет игрок для всех (увеличинная карта на столе).
    /// </summary>
    public void Show(Card card, bool showToAll)
    {
        if (showToAll)
            SendCustomNetworkEvent(NetworkEventTarget.All, nameof(NetAll_Show), card.ID, game.LocalPlayerId);
        else
            NetAll_Show(card.ID, game.LocalPlayerId);
    }

    [NetworkCallable]
    public void NetAll_Show(ushort cardId, ushort playerId)
    {
        if (!game.CardService.FindCardById(cardId, out var card))
        {
            game.Log($"PlayCardEvent.NetAll_Show: Card by id {cardId} not found!", LogType.Error);
            return;
        }

        game.Lang.GetCardLocal(card.ID, out string title, out string desc);
        var playerPlace = game.PlayerService.FindPlayerPlace(playerId);

        if (playerPlace != null)
            game.Log($"Player '{playerPlace.GetPlayerName}' play the card: {title}.");
        else
        {
            game.Log($"Player ??? play the card: {title}.");
            game.Log($"PlayCardEvent.NetAll_Show: Player place id {playerId} not found!", LogType.Warning);
        }

        cardDescText.enabled = false;
        Card.ApplySpriteStatic(cardMesh0, cardMesh1, card.GetTextureIndex, card.GetSpriteRow, card.GetSpriteCol, null);

        cardTitleText.text = title;
        cardDescText.text = desc;

        // Card icon?

        hideCardTimer = 0;
        freezeTimer = false;
        gameObject.SetActive(true);
        game.Sounds.PlayNextTurn(false);
    }

    public void Hide()
    {
        game.Sounds.PlayBlip(gameObject.transform.position);
        gameObject.SetActive(false);
    }

}
