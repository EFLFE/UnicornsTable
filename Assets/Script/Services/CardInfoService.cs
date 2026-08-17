using UdonSharp;
using UnityEngine;
using TMPro;

// part of Card.cs
/// <summary>
/// Show card info readable for players when holding.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardInfoService : UdonSharpBehaviour
{
    GameController game;
    TextMeshPro titleTMP;
    TextMeshPro descTMP;
    TextMeshPro extraInfoTMP;
    Transform titleTMPTran;
    Transform descTMPTran;
    Transform extraInfoTMPTran;

    public void Init(GameController game)
    {
        this.game = game;
        titleTMP = game.GameAssets.TitleCardText;
        descTMP = game.GameAssets.DescCardText;
        extraInfoTMP = game.GameAssets.ExtraCardText;
        titleTMPTran = titleTMP.gameObject.transform;
        descTMPTran = descTMP.gameObject.transform;
        extraInfoTMPTran = extraInfoTMP.gameObject.transform;

        HideInfo();
    }

    public void ShowInfo(Card card)
    {
        if (card.HiddenCard || (!game.Config.ShowCardInfoInVR && game.LocalPlayerService.IsUserInVR))
            return;

        game.Lang.GetCardLocal(card.ID, out string title, out string desc);
        titleTMP.text = title;
        titleTMPTran.SetParent(card.transform, false);
        titleTMPTran.transform.localPosition = Vector3.zero;
        titleTMPTran.localRotation = Quaternion.identity;

        descTMP.text = desc;
        descTMPTran.SetParent(card.transform, false);
        descTMPTran.transform.localPosition = Vector3.zero;
        descTMPTran.localRotation = Quaternion.identity;

        if (game.IsLocalMode)
        {
            extraInfoTMP.text = $"ID: {card.ID}\n{Ext.StringJoin("\n", card.Data.Play)}";
            extraInfoTMPTran.SetParent(card.transform, false);
            extraInfoTMPTran.transform.localPosition = Vector3.zero;
            extraInfoTMPTran.localRotation = Quaternion.identity;
        }
    }

    public void HideInfo()
    {
        titleTMP.text = "";
        descTMP.text = "";
        extraInfoTMP.text = "";
    }

}
