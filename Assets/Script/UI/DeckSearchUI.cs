using TMPro;
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class DeckSearchUI : UdonSharpBehaviour
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TMP_InputField searchField;
    [SerializeField] GameObject searchContent;
    [Header("Translate")]
    [SerializeField] TextMeshProUGUI[] translateUGUIs;

    GameController game;
    DeckOfCards deckUnpacked;
    CardTypeEnum cardTypeFilter;

    public void Init(GameController game)
    {
        this.game = game;
        Hide();
        ApplyTranslate();
    }

    public void ApplyTranslate()
    {
        for (int i = 0; i < translateUGUIs.Length; i++)
        {
            var item = translateUGUIs[i];
            item.text = game.Lang.Translate(item.gameObject.name);
        }
    }

    public void ManualUpdate()
    {
        if (!gameObject.activeSelf)
            return;

        // rotate to face
        Vector3 direction = (transform.position - game.LocalPlayerService.HeadPos).normalized;
        gameObject.transform.rotation = Quaternion.LookRotation(direction);
    }

    public void Show(DeckOfCards deck, bool showSearchContent)
    {
        Hide();

        deckUnpacked = deck;
        if (game.Lang.IsRUS)
            title.text = $"Поиск ({Ext.DeckOfCardsTypeEnumToString(deck.GetDeckType)})";
        else
            title.text = $"Search ({Ext.DeckOfCardsTypeEnumToString(deck.GetDeckType)})";

        searchField.SetTextWithoutNotify("");
        cardTypeFilter = CardTypeEnum.None;
        ApplyFilter();

        searchContent.SetActive(showSearchContent);
        gameObject.SetActive(true);
    }

    // bind
    public void Hide()
    {
        if (deckUnpacked != null)
        {
            searchField.SetTextWithoutNotify("");
            deckUnpacked.Pack();
            deckUnpacked = null;
            game.CardService.DeselectAllCards();
            game.Sounds.PlayUiClick(transform.position);
        }
        gameObject.SetActive(false);
    }

    private void ApplyFilter()
    {
        if (deckUnpacked == null)
            return;

        deckUnpacked.Unpack(cardTypeFilter, searchField.text.Trim());
        game.CardService.DeselectAllCards();
    }

    // bind
    public void OnSearchTextChanged()
    {
        ApplyFilter();
    }

    public void ClickBaby()
    {
        cardTypeFilter = CardTypeEnum.BabyUnicorn;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickRegularUnicorn()
    {
        cardTypeFilter = CardTypeEnum.BasicUnicorn;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickMagicUnicorn()
    {
        cardTypeFilter = CardTypeEnum.MagicalUnicorn;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickBonus()
    {
        cardTypeFilter = CardTypeEnum.Upgrade;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickPenalty()
    {
        cardTypeFilter = CardTypeEnum.Downgrade;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickSpell()
    {
        cardTypeFilter = CardTypeEnum.Magic;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickTpru()
    {
        cardTypeFilter = CardTypeEnum.Instant;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

    public void ClickAnyType()
    {
        cardTypeFilter = CardTypeEnum.None;
        ApplyFilter();
        game.Sounds.PlayUiClick(transform.position);
    }

}
