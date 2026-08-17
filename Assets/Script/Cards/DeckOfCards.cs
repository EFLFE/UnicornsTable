using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.Udon.Common.Enums;

public enum DeckOfCardsTypeEnum : byte
{
    Playable,
    Discard,
    Nursery,
}

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class DeckOfCards : SlotObject
{
    [Header("Deck Of Cards")]
    [SerializeField] DeckOfCardsTypeEnum deckOfCardsTypeEnum;
    [SerializeField] TextMeshPro debugTMP;
    [SerializeField] Collider pickupCollider;
    [SerializeField] URandom rnd;
    [SerializeField] bool useSearchUI;
    [Header("Buttons")]
    [SerializeField] GameObject canvasObj;
    [SerializeField] Button returnSelectedCardsButton;
    [SerializeField] Button take1Button;
    [SerializeField] Button take5Button;
    [SerializeField] Button searchButton;
    [SerializeField] Button sortButton;
    [SerializeField] Button mixButton;
    [Header("Translate")]
    [SerializeField] TextMeshProUGUI[] translateUGUIs;

    GameController game;
    CardList cardList;
    CardList sortedCardList;
    float autoHideUITimer;
    Quaternion cardRotate;

    public DeckOfCardsTypeEnum GetDeckType => deckOfCardsTypeEnum;

    public bool IsUIVisible
    {
        get => canvasObj.activeSelf;
        set
        {
            if (canvasObj.activeSelf == value)
                return;

            canvasObj.SetActive(value);
            autoHideUITimer = 0;
            if (value)
            {
                // rotate to face
                Vector3 headRot = game.LocalPlayerService.HeadRotate.eulerAngles;
                canvasObj.transform.rotation = Quaternion.Euler(0, headRot.y, 0);
                autoHideUITimer = 3f;
            }
        }
    }

    public int CardsCount => cardList.Count;

    public void Init(GameController game)
    {
        this.game = game;
        SlotPos = transform.position;
        cardList = game.ListManager.NewCardList();
        sortedCardList = game.ListManager.NewCardList();
        debugTMP.gameObject.SetActive(game.IsDebugMode);
        cardRotate = Quaternion.Euler(90, 0, 0);

        Ext.SetActiveFast(canvasObj, false);
        mixButton.gameObject.SetActive(deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Discard);
        sortButton.gameObject.SetActive(deckOfCardsTypeEnum != DeckOfCardsTypeEnum.Discard);
        take5Button.gameObject.SetActive(deckOfCardsTypeEnum != DeckOfCardsTypeEnum.Nursery);

        FillFromPool();
        // ShuffleCards(Random.Range(0, int.MaxValue), false);
        UpdateInfo();
        ApplyTranslate();

        if (!pickupCollider.enabled)
            pickupCollider.enabled = true;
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
        if (autoHideUITimer != 0)
        {
            autoHideUITimer -= Time.fixedDeltaTime;
            if (autoHideUITimer <= 0f)
            {
                autoHideUITimer = 0;
                canvasObj.SetActive(false);
            }
        }
    }

    private void UpdateInfo()
    {
        if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Discard)
            MyInteractionText = $"{game.Lang.Translate("discard-deck")}: {cardList.Count}";
        else if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Playable)
            MyInteractionText = $"{game.Lang.Translate("play-deck")}: {cardList.Count}";
        else if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Nursery)
            MyInteractionText = $"{game.Lang.Translate("nursery-deck")}: {cardList.Count}";
        else
            MyInteractionText = $"{game.Lang.Translate("deck_of_card")}Deck of card: {cardList.Count}";

        if (game.IsDebugMode)
            debugTMP.text = cardList.Count.ToString();
    }

    // take all cards to deck
    private void FillFromPool()
    {
        cardList.Clear();

        if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Discard)
            return;

        foreach (var card in game.GetAllCards)
        {
            if (game.Config.TwoPlayerMode && card.Data.HideFor2Players)
                continue;

            if (!game.Config.ExtraCards && card.Data.ExtraCard)
                continue;

            if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Nursery && card.Data.CardType != CardTypeEnum.BabyUnicorn)
                continue;

            if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Playable && card.Data.CardType == CardTypeEnum.BabyUnicorn)
                continue;

            PushCard(card, true);
        }
    }

    /// <param name="playSound"> Default true. </param>
    public void ShuffleCards(ushort rndSeed, bool playSound)
    {
        int j = cardList.Count;
        if (j < 2) return;

        game.Log($"Shuffle {cardList.Count} {Ext.DeckOfCardsTypeEnumToString(deckOfCardsTypeEnum)} cards. Seed {rndSeed}");
        rnd.SetSeed(rndSeed);

        // sort by ID
        for (int i = 0; i < cardList.Count; i++)
        {
            var card = cardList.Items[i];
            for (int s = 0; s < sortedCardList.Count; s++)
            {
                if (card.ID < sortedCardList[s].ID)
                {
                    sortedCardList.Insert(s, card);
                    card = null;
                    break;
                }
            }
            if (card != null)
                sortedCardList.Add(card);
        }

        sortedCardList.Shuffle(rnd);
        cardList.Clear();

        for (int i = 0; i < sortedCardList.Count; i++)
        {
            cardList.Add(sortedCardList[i]);
        }

        sortedCardList.Clear();

        if (playSound)
            game.Sounds.PlayShuffle(transform.position);
    }

    /// <summary>
    /// Take card from list (or null if no cards).
    /// </summary>
    /// <param name="cardId"> Specific card id or <see cref="CT.TOP_CARD"/>. </param>
    public Card TryTakeCard(ushort cardId)
    {
        Card card = null;
        if (cardList.Count == 0)
            return card;

        if (cardId != CT.TOP_CARD)
        {
            for (int i = 0; i < cardList.Count; i++)
            {
                var item = cardList[i];
                if (item.ID == cardId)
                {
                    cardList.RemoveAt(i, false);
                    UpdateInfo();
                    item.InsideDeck = null;
                    return item;
                }
            }
            game.Log($"TryTakeCard: cardId {cardId} in deck {Ext.DeckOfCardsTypeEnumToString(deckOfCardsTypeEnum)} not found!", LogType.Error);
            return card;
        }

        card = cardList.Items[cardList.Count - 1];
        cardList.RemoveLast(false);

        UpdateInfo();
        card.InsideDeck = null;
        return card;
    }

    public Card[] TakeAllCards()
    {
        var cards = new Card[cardList.Count];
        System.Array.Copy(cardList.Items, cards, cards.Length);
        cardList.Clear();
        game.Sounds.PlayShuffle(transform.position);
        UpdateInfo();
        return cards;
    }

    public void PushCard(Card card, bool force)
    {
        if (!cardList.Contains(card))
        {
            card.Free();
            card.SetPosition(transform.position, cardRotate, force);
            cardList.Add(card);
            card.InsideDeck = this;
            card.IsPickupable = false;
            card.HiddenCard = true;
            UpdateInfo();
        }
    }

    /// <summary> Take all the cards out and lay them out on the table (to search through them). </summary>
    public void Unpack(CardTypeEnum cardTypeFilter, string titleFilter)
    {
        // TODO: ставить карты вертикально и лицом к игроку
        // x -1..1; y 1.3+; z 1

        const int MAX_CARDS_ROW = 20;
        if (titleFilter == null)
            titleFilter = "";

        // show
        Vector3 spotPos = transform.position;
        spotPos.y += 0.09f;
        int maxY = (int)System.Math.Ceiling((float)cardList.Count / MAX_CARDS_ROW);
        int x = 0;
        int y = 0;

        float width = Mathf.Min(cardList.Count, MAX_CARDS_ROW) * Card.CARD_WIDTH;
        float height = maxY * Card.CARD_HEIGHT;
        Vector3 startPos = spotPos;

        startPos.x = spotPos.x - (width / 2f);
        startPos.z = spotPos.z - (height / 2f);

        for (int i = 0; i < cardList.Count; i++)
        {
            var card = cardList[i];
            game.Lang.GetCardLocal(card.ID, out string title, out string desc);
            bool filter1 = cardTypeFilter == CardTypeEnum.None || cardTypeFilter == card.Data.CardType;
            bool filter2 = titleFilter.Length == 0 || title.Contains(titleFilter, System.StringComparison.OrdinalIgnoreCase);

            if (filter1 && filter2)
            {
                var tpos = new Vector3(
                    x * Card.CARD_WIDTH + startPos.x,
                    startPos.y,
                    y * Card.CARD_HEIGHT + startPos.z);

                card.SetPosition(tpos, cardRotate, force: false);
                card.HiddenCard = false;
                card.IsPickupable = true;

                x++;
                if (x == MAX_CARDS_ROW)
                {
                    x = 0;
                    y++;
                }
            }
            else
            {
                // hide
                card.HiddenCard = true;
                card.IsPickupable = false;
                card.SetPosition(transform.position, cardRotate, force: false);
            }
        }
    }

    // move all deck cards to itself
    public void Pack()
    {
        for (int i = 0; i < cardList.Count; i++)
        {
            var card = cardList[i];
            if (!card.HiddenCard)
            {
                card.HiddenCard = true;
                card.IsPickupable = false;
                card.SetPosition(transform.position, cardRotate, force: false);
            }
        }
    }

    public void FullReset()
    {
        cardList.Clear();
        FillFromPool();
        UpdateInfo();
    }

    public override void WhenInteractClick()
    {
        base.WhenInteractClick();
        game.DeckSearch.Hide();
        IsUIVisible = !canvasObj.activeSelf;
        game.Sounds.PlayUiClick(transform.position);
    }

    public override void WhenAltInteractClick()
    {
        base.WhenAltInteractClick();

        // draw card from deck by RMB/Hold grip
        if (game.Config.DrawCardFromDeckOnHotKey && game.PlayerService.IsLocalPlayerInGame)
        {
            // if any card selected: send to deck
            if (game.CardService.SelectedCardsCount > 0)
                game.CardService.ReturnSelectedCardsToDeck(this);
            else
                Take1CardClick();
        }
    }

    public void SetSyncData(ref int index, ushort[] cardIdArr, byte[] cardSlotIdArr)
    {
        for (int i = 0; i < cardList.Count; i++)
        {
            var card = cardList[i];
            cardIdArr[index] = card.ID;
            cardSlotIdArr[index] = SlotID;
            index++;
        }
    }

    // take cards from deck and push to this
    public void MixWith(DeckOfCards deck)
    {
        var newCards = deck.TakeAllCards();
        for (int i = 0; i < newCards.Length; i++)
            PushCard(newCards[i], true);

        UpdateInfo();
    }

    // binded
    public void Take1CardClick()
    {
        if (cardList.Count != 0)
        {
            game.NetService.SayOwnerTakeCardFromDeck(GetDeckType, Networking.LocalPlayer.playerId, 1);
        }
        autoHideUITimer = 3f;
    }

    // binded
    public void Take5CardsClick()
    {
        if (cardList.Count != 0)
        {
            var takeCount = (byte)Mathf.Min(5, cardList.Count);
            game.NetService.SayOwnerTakeCardFromDeck(GetDeckType, Networking.LocalPlayer.playerId, takeCount);

            take5Button.interactable = false;
            SendCustomEventDelayedSeconds(nameof(InternalAllButtonsInteractable), 2f, EventTiming.FixedUpdate);
        }

        autoHideUITimer = 3f;
    }

    // binded
    public void ReturnSelectedCardsClick()
    {
        game.CardService.ReturnSelectedCardsToDeck(this);
        autoHideUITimer = 3f;
    }

    // binded
    public void SearchClick()
    {
        IsUIVisible = false;
        game.DeckSearch.Show(this, useSearchUI);
        game.Sounds.PlayUiClick(transform.position);
    }

    // binded
    public void MixClick()
    {
        // только для колоды сброса: смешать ее с игровой
        if (deckOfCardsTypeEnum == DeckOfCardsTypeEnum.Discard && cardList.Count != 0)
        {
            game.CardService.MixDisacrdDeckWithPlayableRequest();

            autoHideUITimer = 3f;
            mixButton.interactable = false;
            SendCustomEventDelayedSeconds(nameof(InternalAllButtonsInteractable), 2f, EventTiming.FixedUpdate);
        }
    }

    // binded
    public void ShuffleClick()
    {
        if (cardList.Count < 2)
            return;

        game.CardService.ShuffleDeck(this);
        autoHideUITimer = 5f;

        sortButton.interactable = false;
        SendCustomEventDelayedSeconds(nameof(InternalAllButtonsInteractable), 2f, EventTiming.FixedUpdate);
    }

    public void InternalAllButtonsInteractable()
    {
        take5Button.interactable = true;
        mixButton.interactable = true;
        sortButton.interactable = true;
    }

    /// <summary>
    /// Try to peek 'count' cards from deck. If picked less that 'count' then return false.
    /// </summary>
    public bool TryPeekCardsId(ushort[] cardsId, int count)
    {
        var items = cardList.Items;
        for (int i = 0; i < count && i < cardList.Count; i++)
            cardsId[i] = items[i].ID;
        return count <= cardList.Count;
    }

    public void LogCardsInside(string preText)
    {
        for (int i = 0; i < cardList.Count; i++)
        {
            preText += $"{cardList[i].ID}, ";
        }
        game.Log(preText);
    }

}
