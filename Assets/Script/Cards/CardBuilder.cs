// Auto generated from CardTool.cs
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardBuilder : UdonSharpBehaviour {
	public const int TOTAL_CARDS = 149;

	GameController game;
	Transform poolOfCardsTran;
	Transform cardDataTran;
	Card[] cards;
	ushort id;
	string[] emptyArray;

	public bool LoadReady { get; private set; }
	public Card[] GetLoadedCards { get; private set; }

	public void Build(GameController game, Transform poolOfCardsTran, Transform cardDataTran) {
		this.game = game;
		this.poolOfCardsTran = poolOfCardsTran;
		this.cardDataTran = cardDataTran;
		
		game.Lang.Init(game, TOTAL_CARDS);
		cards = new Card[TOTAL_CARDS];
		emptyArray = new string[0];

		if (game.IsDebugMode)
			InternalBuild_0();
		else
			SendCustomEventDelayedSeconds("InternalBuild_0", 1);
	}

#region Loading cards
	public void InternalBuild_0() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 9, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш нарвал", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby narwhal", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_1", 1);
	}

	public void InternalBuild_1() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 0, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_2", 1);
	}

	public void InternalBuild_2() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 1, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_3", 1);
	}

	public void InternalBuild_3() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 2, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_4", 1);
	}

	public void InternalBuild_4() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 3, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_5", 1);
	}

	public void InternalBuild_5() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 4, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_6", 1);
	}

	public void InternalBuild_6() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 5, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_7", 1);
	}

	public void InternalBuild_7() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 6, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_8", 1);
	}

	public void InternalBuild_8() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 7, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_9", 1);
	}

	public void InternalBuild_9() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 8, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_10", 1);
	}

	public void InternalBuild_10() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 9, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_11", 1);
	}

	public void InternalBuild_11() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 0, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_12", 1);
	}

	public void InternalBuild_12() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BabyUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 1, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Малыш единорог", ruDesc: "Если эта карта будет пожертвована, уничтожена или возвращена в руку, верните ее в Питомник.", enTitle: "Baby Unicorn", enDesc: "If this card is sacrificed, destroyed, or returned to your hand, return it to the Nursery.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_13", 1);
	}

	public void InternalBuild_13() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Радужная аура", ruDesc: "Ваших единорогов нельзя уничтожены.", enTitle: "Rainbow aura", enDesc: "Your unicorns cannot be destroyed.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_14", 1);
	}

	public void InternalBuild_14() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Радужная грива", ruDesc: "Эта карта кладется в вашу Конюшню, только если в ней уже есть карта с Обычным Единорогом. Если эта карта находится в вашей Конюшне в начале вашего хода, то вы можете переместить одну карту с Обычным Единорогом из руки прямо в вашу Конюшню.", enTitle: "Rainbow Mane", enDesc: "This card is placed in your Stable only if there is already a Regular Unicorn card there. If this card is in your Stable at the start of your turn, you may move one Regular Unicorn card from your hand directly to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_15", 1);
	}
	public void InternalBuild_15() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Радужная грива", ruDesc: "Эта карта кладется в вашу Конюшню, только если в ней уже есть карта с Обычным Единорогом. Если эта карта находится в вашей Конюшне в начале вашего хода, то вы можете переместить одну карту с Обычным Единорогом из руки прямо в вашу Конюшню.", enTitle: "Rainbow Mane", enDesc: "This card is placed in your Stable only if there is already a Regular Unicorn card there. If this card is in your Stable at the start of your turn, you may move one Regular Unicorn card from your hand directly to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_16", 1);
	}
	public void InternalBuild_16() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Радужная грива", ruDesc: "Эта карта кладется в вашу Конюшню, только если в ней уже есть карта с Обычным Единорогом. Если эта карта находится в вашей Конюшне в начале вашего хода, то вы можете переместить одну карту с Обычным Единорогом из руки прямо в вашу Конюшню.", enTitle: "Rainbow Mane", enDesc: "This card is placed in your Stable only if there is already a Regular Unicorn card there. If this card is in your Stable at the start of your turn, you may move one Regular Unicorn card from your hand directly to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_17", 1);
	}

	public void InternalBuild_17() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Двойной подскок", ruDesc: "Можете сыграть двумя картами в течение фазы «Действуйте» во время вашего хода.", enTitle: "Double dutch", enDesc: "You may play two cards during the “Act” phase on your turn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_18", 1);
	}

	public void InternalBuild_18() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Сверкающая бомба", ruDesc: "Можете ПОЖЕРТВОВАТЬ 1 карту, затем УНИЧТОЖЬТЕ 1 карту.", enTitle: "Glitter Bomb", enDesc: "You may SACRIFICE 1 card. If you do so, DESTROY 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_19", 1);
	}
	public void InternalBuild_19() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Сверкающая бомба", ruDesc: "Можете ПОЖЕРТВОВАТЬ 1 карту, затем УНИЧТОЖЬТЕ 1 карту.", enTitle: "Glitter Bomb", enDesc: "You may SACRIFICE 1 card. If you do so, DESTROY 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_20", 1);
	}

	public void InternalBuild_20() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ритуал призыва", ruDesc: "Можете СБРОСИТЬ 2 карты с Единорогами, затем переместите 1 карту с Единорогом из колоды Сброса в вашу Конюшню.", enTitle: "Summoning Ritual", enDesc: "You may SACRIFICE 2 Unicorn cards. If you do so, move 1 Unicorn card from the Discard pile to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_21", 1);
	}

	public void InternalBuild_21() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорожье лассо", ruDesc: "Можете УКРАСТЬ 1 карту с Единорогом. В конце вашего хода верните украденную карту с Единорогом в ту Конюшню, из которой вы ее украли.", enTitle: "Unicorn Lasso", enDesc: "You may STEAL 1 Unicorn card. At the end of your turn, return the stolen Unicorn card to the Stable from which you stole it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_22", 1);
	}

	public void InternalBuild_22() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "ЕЕЙ!", ruDesc: "Карты, которыми вы играете, не могут быть остановлены Мгновенной картой.", enTitle: "Yay!", enDesc: "The cards you play cannot be stopped by an Instant.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_23", 1);
	}
	public void InternalBuild_23() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "ЕЕЙ!", ruDesc: "Карты, которыми вы играете, не могут быть остановлены Мгновенной картой.", enTitle: "Yay!", enDesc: "The cards you play cannot be stopped by an Instant.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_24", 1);
	}

	public void InternalBuild_24() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Дополнительный хвост", ruDesc: "Эта карта кладется в вашу Конюшню только если в ней есть карта с Обычным Единорогом. В начале вашего хода вы можете ВЫТЯНУТЬ одну дополнительную карту.", enTitle: "Extra tail", enDesc: "This card is placed in your Stable only if there is a card featuring a Regular Unicorn in it. At the start of your turn, you may DRAW one additional card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_25", 1);
	}
	public void InternalBuild_25() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Дополнительный хвост", ruDesc: "Эта карта кладется в вашу Конюшню только если в ней есть карта с Обычным Единорогом. В начале вашего хода вы можете ВЫТЯНУТЬ одну дополнительную карту.", enTitle: "Extra tail", enDesc: "This card is placed in your Stable only if there is a card featuring a Regular Unicorn in it. At the start of your turn, you may DRAW one additional card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_26", 1);
	}
	public void InternalBuild_26() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Дополнительный хвост", ruDesc: "Эта карта кладется в вашу Конюшню только если в ней есть карта с Обычным Единорогом. В начале вашего хода вы можете ВЫТЯНУТЬ одну дополнительную карту.", enTitle: "Extra tail", enDesc: "This card is placed in your Stable only if there is a card featuring a Regular Unicorn in it. At the start of your turn, you may DRAW one additional card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_27", 1);
	}

	public void InternalBuild_27() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 0, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Радужное лассо", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ 3 карты, чтобы УКРАСТЬ единорога.", enTitle: "Rainbow Lasso", enDesc: "At the start of your turn, you may DISCARD 3 cards to STEAL a unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_28", 1);
	}

	public void InternalBuild_28() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 1, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Автомат с игрушками", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ карту, чтобы взять карту из колоды.", enTitle: "Claw machine", enDesc: "At the start of your turn, you may DISCARD a card to draw a card from the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_29", 1);
	}
	public void InternalBuild_29() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 1, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Автомат с игрушками", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ карту, чтобы взять карту из колоды.", enTitle: "Claw machine", enDesc: "At the start of your turn, you may DISCARD a card to draw a card from the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_30", 1);
	}
	public void InternalBuild_30() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 1, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Автомат с игрушками", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ карту, чтобы взять карту из колоды.", enTitle: "Claw machine", enDesc: "At the start of your turn, you may DISCARD a card to draw a card from the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_31", 1);
	}

	public void InternalBuild_31() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 5, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Конская артиллерия", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ 2 карты, чтобы УНИЧТОЖИТЬ единорога.", enTitle: "Stable artillery", enDesc: "At the start of your turn, you may DISCARD 2 cards to DESTROY the unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_32", 1);
	}
	public void InternalBuild_32() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 5, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Конская артиллерия", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ 2 карты, чтобы УНИЧТОЖИТЬ единорога.", enTitle: "Stable artillery", enDesc: "At the start of your turn, you may DISCARD 2 cards to DESTROY the unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_33", 1);
	}
	public void InternalBuild_33() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 5, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Конская артиллерия", ruDesc: "В начале вашего хода вы можете СБРОСИТЬ 2 карты, чтобы УНИЧТОЖИТЬ единорога.", enTitle: "Stable artillery", enDesc: "At the start of your turn, you may DISCARD 2 cards to DESTROY the unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_34", 1);
	}

	public void InternalBuild_34() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Upgrade;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 6, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Кофеиновый передоз", ruDesc: "Если эта карта находится в вашей Конюшне в начале вашего хода, вы можете ПОЖЕРТВОВАТЬ карту, чтобы взять 2 карты из колоды.", enTitle: "Caffeine overload", enDesc: "If this card is in your Stable at the start of your turn, you may SACRIFICE the card to draw 2 cards from the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_35", 1);
	}

	public void InternalBuild_35() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Великий нарвал", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете найти в колоде игральных карт 1 карту с названием 'Нарвал' и взять ее в руку. После перемешайте колоду игральных карт.", enTitle: "The Great Narwhal", enDesc: "When this card is placed in your Stable, you may search the deck for 1 card named ‘Narwhal’ and add it to your hand. Then shuffle the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_36", 1);
	}

	public void InternalBuild_36() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Утонченный нарвал", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете найти в колоде игральных карт Усиливающую карту и взять в руки. После перемешайте колоду карт.", enTitle: "Classy Narwhal", enDesc: "When this card is placed in your Stable, you may search the deck of playing cards for a Power-Up card and add it to your hand. Then shuffle the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_37", 1);
	}

	public void InternalBuild_37() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Носорогорог", ruDesc: "Если эта карта находится в вашей Конюшне в начале хода, вы можете УНИЧТОЖИТЬ 1 единорога, после чего ваш ход заканчивается.", enTitle: "Rhinocorn", enDesc: "If this card is in your Stable at the start of your turn, you may DESTROY 1 unicorn, after which your turn ends.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_38", 1);
	}

	public void InternalBuild_38() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Коварный нарвал", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете найти в колоде игральных карт Ослабляющую карту и взять в руки. Перемешайте колоду карт.", enTitle: "Shabby the Narwhal", enDesc: "When this card is placed in your Stable, you may search the deck for a Weakening card and add it to your hand. Shuffle the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_39", 1);
	}

	public void InternalBuild_39() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Щенорог", ruDesc: "Каждый раз, когда любой игрок начинает свой ход, перетащите эту карту в Конюшню этого игрока. Эта карта не может быть пожертвована или уничтожена.", enTitle: "Puppicorn", enDesc: "Every time a player takes their turn, move this card to that player’s Stable. This card cannot be sacrificed or destroyed.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_40", 1);
	}

	public void InternalBuild_40() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Нарвал - торпеда", ruDesc: "Когда эта карта кладется в вашу конюшню, ПОЖЕРТВУЙТЕ все Ослабляющие карты.", enTitle: "Narwhal Torpedo", enDesc: "When this card is placed in your stable, SACRIFICE all Weakening cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_41", 1);
	}

	public void InternalBuild_41() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - черный рыцарь", ruDesc: "Если одна из ваших карт с Единорогами будет уничтожена, то взамен вы можете ПОЖЕРТВОВАТЬ эту карту.", enTitle: "Black Knight Unicorn", enDesc: "If one of your Unicorn cards is destroyed, you may SACRIFICE that card instead.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_42", 1);
	}

	public void InternalBuild_42() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Тучный единорог", ruDesc: "Эта карта считается за две карты Единорогов. Вы не можете играть Мгновенными картами.", enTitle: "Ginormous Unicorn", enDesc: "This card counts as two Unicorn cards. You cannot play Instant cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_43", 1);
	}

	public void InternalBuild_43() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - русалка", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете выбрать любого игрока и заставить его взять на руку карту из его Конюшни на ваш выбор.", enTitle: "Mermaid Unicorn", enDesc: "When this card is placed in your Stable, you may choose any player and force them to draw a card of your choice from their Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_44", 1);
	}

	public void InternalBuild_44() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - зомби", ruDesc: "Если эта карта находится в вашей Конюшне в начале вашего хода, вы можете СБРОСИТЬ одну карту с Единорогом и выбрать одну карту с Единорогом из колоды сброса. Переместите ее в вашу Конюшню, затем немедленно перейдите к последней фазе вашего хода.", enTitle: "Zombie Unicorn", enDesc: "If this card is in your Stable at the start of your turn, you may DISCARD one Unicorn card and choose one Unicorn card from the discard pile. Move it to your Stable, then immediately proceed to the last phase of your turn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_45", 1);
	}

	public void InternalBuild_45() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Бензопиларог", ruDesc: "Когда эта карта кладется в вашу конюшню, вы можете ПОЖЕРТВОВАТЬ или УНИЧТОЖИТЬ одну Усиливающую или Ослабляющую карту.", enTitle: "Chainsaw unicorn", enDesc: "When this card is placed in your stable, you may SACRIFICE or DESTROY one Buff or Debuff card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_46", 1);
	}

	public void InternalBuild_46() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Крайне плодовитый единорог", ruDesc: "Если эта карта находится в вашей Конюшне в начале вашего хода, вы можете сбросить 1 карту, после чего перетащить карту с Малышом Единорогом из Питомника в вашу Конюшню.", enTitle: "Extremely fertile unicorn", enDesc: "If this card is in your Stable at the start of your turn, you may discard 1 card, then drag the Baby Unicorn card from the Nursery to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_47", 1);
	}

	public void InternalBuild_47() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Надоедлевый летающий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете выбрать любого игрока. Этот игрок должен СБРОСИТЬ 1 карту. Если эта карта будет пожертвована или уничтожена, верните ее обратно в те карты, которые у вас на руках.", enTitle: "Annoying Flying Unicorn", enDesc: "When this card is placed in your Stable, you may choose any player. That player must DISCARD 1 card. If this card is sacrificed or destroyed, return it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_48", 1);
	}

	public void InternalBuild_48() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Очаровательный нарвал", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете УКРАСТЬ 1 Усиливающую карту.", enTitle: "Alluring narwhal", enDesc: "When this card is placed in your Stable, you may STEAL 1 Enhancer card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_49", 1);
	}

	public void InternalBuild_49() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.HideFor2Players = true;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Бьютирог", ruDesc: "Обычные единороги теперь не могут входить в стойла других игроков (только в твоё).", enTitle: "Beauticorn", enDesc: "Regular unicorns can no longer enter other players' stables (only yours).");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_50", 1);
	}

	public void InternalBuild_50() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = new string[2]{"Tpru","DrawCard"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Жадный летающий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, ВЫТЯНИТЕ 1 карту. Если эта карта пожертвована или уничтожена, верните ее обратно к картам на руках.", enTitle: "Greedy Flying Unicorn", enDesc: "When this card is placed in your Stable, DRAW 1 card. If this card is sacrificed or destroyed, return it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_51", 1);
	}

	public void InternalBuild_51() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Америрог", ruDesc: "Когда эта карта кладется в вашу Конюшню, выберите любого игрока и вытяните 1 карту из тех карт, которые находятся у него на руках.", enTitle: "Americorn", enDesc: "When this card is placed in your Stable, choose any player and draw 1 card from their hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_52", 1);
	}

	public void InternalBuild_52() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Магический которог", ruDesc: "Эта карта не может быть уничтожена или подвержена другим эффектам Магических карт.", enTitle: "Magical kittencorn", enDesc: "This card cannot be destroyed or affected by other Magic card effects.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_53", 1);
	}

	public void InternalBuild_53() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ламарог", ruDesc: "Когда эта карта кладется в вашу Конюшню, каждый игрок должен СБРОСИТЬ по одной карте. Перетасуйте колоду Сброса с колодой игральных карт.", enTitle: "Llamacorn", enDesc: "When this card is placed in your Stable, each player must DISCARD one card. Shuffle the Discard Pile with the deck of playing cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_54", 1);
	}

	public void InternalBuild_54() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 4, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Акуларог", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете ПОЖЕРТВОВАТЬ эту карту. Если вы это сделаете, УНИЧТОЖЬТЕ 1 карту с Единорогом.", enTitle: "Shark with a horn", enDesc: "When this card is placed in your Stable, you may SACRIFICE this card. If you do, DESTROY 1 Unicorn card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_55", 1);
	}

	public void InternalBuild_55() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.HideFor2Players = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Радужный единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, Вы можете поместить карту с Обычным Единорогом из вашей руки непосредственно в свою Конюшню.", enTitle: "Rainbow Unicorn", enDesc: "When this card is placed in your Stable, you may put a Regular Unicorn card from your hand directly into your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_56", 1);
	}

	public void InternalBuild_56() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Уничтожитель единорогов", ruDesc: "Если эта карта пожертвована или уничтожена, вы можете УНИЧТОЖИТЬ 1 карту с Единорогом.", enTitle: "Stabby the Unicorn", enDesc: "If this card is sacrificed or destroyed, you may DESTROY 1 card featuring a Unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_57", 1);
	}

	public void InternalBuild_57() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Кукурузный рог", ruDesc: "Когда эта карта кладется в вашу Конюшню, ВЫТЯНИТЕ 2 карты и СБРОСЬТЕ 1 карту.", enTitle: "Unicorn on the cob", enDesc: "When this card is placed in your Stable, DRAW 2 cards and DISCARD 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_58", 1);
	}

	public void InternalBuild_58() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - ангел", ruDesc: "Если этот единорожек должен быть принесён в жертву или уничтожен, можешь сбросить 1 карту, чтобы его спасти.", enTitle: "Angel Unicorn", enDesc: "If this unicorn is to be sacrificed or destroyed, you may discard 1 card to save it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_59", 1);
	}

	public void InternalBuild_59() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Величественный летающий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете выбрать карту с Единорогом из колоды Сброса и добавить ее в руку. Если эта карта будет пожертвована или уничтожена, верните ее обратно в руку.", enTitle: "Majestic Flying Unicorn", enDesc: "When this card is placed in your Stable, you may choose a Unicorn card from the Discard pile and add it to your hand. If this card is sacrificed or destroyed, return it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_60", 1);
	}

	public void InternalBuild_60() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Магический летающий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете выбрать Магическую карту из колоды Сброса и добавить ее себе в руку. Если эта карта будет пожертвована или уничтожена, верните ее обратно в руку.", enTitle: "Magical Flying Unicorn", enDesc: "When this card is placed in your Stable, you may choose a Magic card from the Discard pile and add it to your hand. If this card is sacrificed or destroyed, return it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_61", 1);
	}

	public void InternalBuild_61() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Фениксорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, СБРОСЬТЕ 1 карту. Если эта карта пожертвована или уничтожена, перенесите ее обратно в вашу Конюшню в том случае, если у вас есть как минимум 1 карта на руках.", enTitle: "Unicorn Phoenix", enDesc: "When this card is placed in your Stable, DISCARD 1 card. If this card is sacrificed or destroyed, return it to your Stable if you have at least 1 card in your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_62", 1);
	}

	public void InternalBuild_62() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - разрушитель", ruDesc: "Когда эта карта кладется в вашу Конюшню, каждый игрок должен ПОЖЕРТВОВАТЬ 1 карту с Единорогом.", enTitle: "Extremely destructive unicorn", enDesc: "When this card is placed in your Stable, each player must SACRIFICE 1 Unicorn card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_63", 1);
	}

	public void InternalBuild_63() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Стремительно летящий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете выбрать Мгновенную карту из колоды Сброса и добавить ее в руку. Если эта карта будет пожертвована или уничтожена, верните в руку.", enTitle: "Swift flying unicorn", enDesc: "When this card is placed in your Stable, you may choose an Instant card from the Discard pile and add it to your hand. If this card is sacrificed or destroyed, return it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_64", 1);
	}

	public void InternalBuild_64() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 3, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Чарующий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете СБРОСИТЬ карту. Если вы сделали это, УКРАДИТЕ карту Единорога.", enTitle: "Seductive Unicorn", enDesc: "When this card is placed in your Stable, you may DISCARD a card. If you do so, STEAL a Unicorn card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_65", 1);
	}

	public void InternalBuild_65() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 2, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - некромант", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете СБРОСИТЬ двух единорогов с руки, чтобы взять единорога из колоды сброса и добавить его в свою Конюшню.", enTitle: "Necromancer Unicorn", enDesc: "When this card is placed in your Stable, you may DISCARD two unicorns from your hand to take a unicorn from the discard pile and add it to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_66", 1);
	}

	public void InternalBuild_66() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 3, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - оракул", ruDesc: "Когда эта карта кладется в вашу Конюшню, посмотрите три верхние карты в колоде и возьмите одну из них в свою руку, а затем верните две другие наверх колоды в любом порядке.", enTitle: "Oracle Unicorn", enDesc: "When this card is placed in your Stable, look at the top three cards of the deck, take one of them into your hand, and then return the other two to the top of the deck in any order.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_67", 1);
	}

	public void InternalBuild_67() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 4, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - темный ангел", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете ПОЖЕРТВОВАТЬ карту единорога, чтобы взять из колоды сброса единорога и добавить его в свою Конюшню.", enTitle: "Dark Angel Unicorn", enDesc: "When this card is placed in your Stable, you may SACRIFICE a unicorn card to take a unicorn from the discard pile and add it to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_68", 1);
	}

	public void InternalBuild_68() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.HideFor2Players = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 7, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Матушка гусыня", ruDesc: "Когда эта карта кладется в вашу Конюшню, вы можете взять Малыша Единорога из ПИТОМНИКА и добавить его в свою Конюшню.", enTitle: "Mother Goose unicorn", enDesc: "When this card is placed in your Stable, you may take the Baby Unicorn from the NURSERY and add it to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_69", 1);
	}

	public void InternalBuild_69() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Вечно молодой единорог", ruDesc: "Если эта карта находится в вашей Конюшне в начале вашего хода, замените единорога в Конюшне любого игрока Малышом Единорогом. Замененного единорога положите в колоду сброса.", enTitle: "Eternal young unicorn", enDesc: "If this card is in your Stable at the start of your turn, replace a unicorn in any player’s Stable with a Baby Unicorn. Place the replaced unicorn in the discard pile.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_70", 1);
	}

	public void InternalBuild_70() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 0, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Геймерог", ruDesc: "Когда эта карта кладется в вашу Конюшню, Вы можете положить Усиливающую карту из своей руки в свою Конюшню.", enTitle: "Gamercorn", enDesc: "When this card is placed in your Stable, you may put a Boost card from your hand into your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_71", 1);
	}

	public void InternalBuild_71() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 1, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог просто космос", ruDesc: "Когда эта карта кладется в вашу Конюшню, замешайте карты в руках всех игроков и колоду сброса и игровую колоду. После этого каждый игрок берет пять карт из колоды.", enTitle: "Unicorn of the cosmos", enDesc: "When this card is placed in your Stable, shuffle the cards in all players’ hands, the discard pile, and the deck. Then, each player draws five cards from the deck.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_72", 1);
	}

	public void InternalBuild_72() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 2, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог службы спасения", ruDesc: "Когда эта карта кладется в вашу Конюшню, каждый игрок ЖЕРТВУЕТ все Ослабляющие карты. НАЙДИТЕ в колоде Усиливающую карту и поместите ее непосредственно в свою Конюшню.", enTitle: "Disaster relief Unicorn", enDesc: "When this card is placed in your Stable, each player SACRIFICES all Weakening cards. FIND a Strengthening card in the deck and place it directly into your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_73", 1);
	}

	public void InternalBuild_73() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 3, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Единорог - дресировщий", ruDesc: "Когда эта карта кладется в вашу Конюшню, Вы можете сбросить 2 карты, чтобы выбрать 2 единорогов из стопки сброса и добавить их к себе в руку.", enTitle: "Creature master Unicorn", enDesc: "When this card is placed in your Stable, you may discard 2 cards to choose 2 unicorns from the discard pile and add them to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_74", 1);
	}

	public void InternalBuild_74() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 5, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Легендарный летающий единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню каждый игрок должен сбросить карту. Если эта карта ПОЖЕРТВОВАНА или УНИЧТОЖЕНА, верните ее в свою руку.", enTitle: "Legendary Flying Unicorn", enDesc: "When this card is placed in your Stable, each player must discard a card. If this card is SACRIFICED or DESTROYED, return it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_75", 1);
	}

	public void InternalBuild_75() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 6, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Самый гордый единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, каждый игрок должен отдать вам карту из своей руки.", enTitle: "The Proudest Unicorn", enDesc: "When this card is placed in your Stable, each player must give you a card from their hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_76", 1);
	}

	public void InternalBuild_76() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 7, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Самый рогатый единорог", ruDesc: "Если эта карта находится в вашей Конюшне в начале вашего хода, вы можете переместить единорога из Конюшни любого игрока в вашу Конюшню. В конце вашего хода, переместите единорога обратно в его первоначальную Конюшню.", enTitle: "The Horniest Unicorn", enDesc: "If this card is in your Stable at the start of your turn, you may move a unicorn from any player’s Stable to your Stable. At the end of your turn, move the unicorn back to its original Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_77", 1);
	}

	public void InternalBuild_77() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.MagicalUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 8, spriteCol: 5, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Стимпанк единорог", ruDesc: "Когда эта карта кладется в вашу Конюшню, Вы можете положить Усиливающую карту из своей руки в свою Конюшню.", enTitle: "Steampunk Unicorn", enDesc: "When this card is placed in your Stable, you may put a Boost card from your hand into your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_78", 1);
	}

	public void InternalBuild_78() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Видеоняня", ruDesc: "Ваши карты на руках видят все игроки.", enTitle: "Nanny cam", enDesc: "Your cards will be visible to all players.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_79", 1);
	}

	public void InternalBuild_79() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Пандамониум", ruDesc: "Все ваши карты с Единорогами считаются Пандами. Карты, которые воздействуют на карты с Единорогами, не воздействуют на ваших панд.", enTitle: "Pandamonium", enDesc: "All of your cards featuring unicorns are considered pandas. Cards that affect cards featuring unicorns do not affect your pandas.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_80", 1);
	}

	public void InternalBuild_80() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Колючая проволока", ruDesc: "Каждый раз, когда карта Единорог кладется или покидает вашу Конюшню, СБРОСЬТЕ 1 карту.", enTitle: "Barbed wire", enDesc: "Every time a Unicorn card is placed in or removed from your Stable, DISCARD 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_81", 1);
	}

	public void InternalBuild_81() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Крошечная конюшня", ruDesc: "Каждый раз, когда у вас появляется больше 5 карт с Единорогами в вашей Конюшне, ПОЖЕРТВУЙТЕ 1 карту с Единорогом.", enTitle: "Tiny stable", enDesc: "Every time you have more than 5 Unicorn cards in your Stable, SACRIFICE 1 Unicorn card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_82", 1);
	}

	public void InternalBuild_82() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Замедление", ruDesc: "Вы не можете играть Мгновенными картами.", enTitle: "Slowdown", enDesc: "You cannot play Instant cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_83", 1);
	}

	public void InternalBuild_83() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.HideFor2Players = true;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Изуверский ритуал", ruDesc: "В начале своего хода принеси в жертву 1 единорожка, а затем возьми 1 карту.", enTitle: "Sadistic Ritual", enDesc: "At the beginning of your turn, sacrifice 1 unicorn, then draw 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_84", 1);
	}

	public void InternalBuild_84() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Downgrade;
		cardDataObject.Play = new string[3]{"SelectOtherPlayer","Tpru","SendCardToSelectedPlayerStable"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 0, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ослепляющий свет", ruDesc: "Инициирующие эффекты ваших кард с единорогами не активны.", enTitle: "Blinding light", enDesc: "The trigger effects of your unicorn cards are not active.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_85", 1);
	}

	public void InternalBuild_85() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: " ", enTitle: "Basic unicorn", enDesc: " ");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_86", 1);
	}
	public void InternalBuild_86() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: " ", enTitle: "Basic unicorn", enDesc: " ");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_87", 1);
	}
	public void InternalBuild_87() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: " ", enTitle: "Basic unicorn", enDesc: " ");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_88", 1);
	}

	public void InternalBuild_88() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Борода - это брутально.", enTitle: "Basic unicorn", enDesc: "A beard is rugged.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_89", 1);
	}
	public void InternalBuild_89() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Борода - это брутально.", enTitle: "Basic unicorn", enDesc: "A beard is rugged.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_90", 1);
	}
	public void InternalBuild_90() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Борода - это брутально.", enTitle: "Basic unicorn", enDesc: "A beard is rugged.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_91", 1);
	}

	public void InternalBuild_91() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Тонкий аромат тыквы пробуждает вкус к жизни.", enTitle: "Basic unicorn", enDesc: "The subtle aroma of pumpkin awakens your appetite for life.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_92", 1);
	}
	public void InternalBuild_92() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Тонкий аромат тыквы пробуждает вкус к жизни.", enTitle: "Basic unicorn", enDesc: "The subtle aroma of pumpkin awakens your appetite for life.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_93", 1);
	}
	public void InternalBuild_93() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Тонкий аромат тыквы пробуждает вкус к жизни.", enTitle: "Basic unicorn", enDesc: "The subtle aroma of pumpkin awakens your appetite for life.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_94", 1);
	}

	public void InternalBuild_94() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Танцуй так, будто ни кто не смотрит.", enTitle: "Basic unicorn", enDesc: "Dance as if no one is watching.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_95", 1);
	}
	public void InternalBuild_95() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Танцуй так, будто ни кто не смотрит.", enTitle: "Basic unicorn", enDesc: "Dance as if no one is watching.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_96", 1);
	}
	public void InternalBuild_96() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Танцуй так, будто ни кто не смотрит.", enTitle: "Basic unicorn", enDesc: "Dance as if no one is watching.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_97", 1);
	}

	public void InternalBuild_97() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Только виниловые пластинки и микстейп.", enTitle: "Basic unicorn", enDesc: "Just vinyl records and a mixtape.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_98", 1);
	}
	public void InternalBuild_98() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Только виниловые пластинки и микстейп.", enTitle: "Basic unicorn", enDesc: "Just vinyl records and a mixtape.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_99", 1);
	}
	public void InternalBuild_99() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Только виниловые пластинки и микстейп.", enTitle: "Basic unicorn", enDesc: "Just vinyl records and a mixtape.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_100", 1);
	}

	public void InternalBuild_100() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Рубашка с поднятым воротником только для вечерних свиданий.", enTitle: "Basic unicorn", enDesc: "A shirt with a turned-up collar is only for evening dates.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_101", 1);
	}
	public void InternalBuild_101() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Рубашка с поднятым воротником только для вечерних свиданий.", enTitle: "Basic unicorn", enDesc: "A shirt with a turned-up collar is only for evening dates.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_102", 1);
	}
	public void InternalBuild_102() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "Рубашка с поднятым воротником только для вечерних свиданий.", enTitle: "Basic unicorn", enDesc: "A shirt with a turned-up collar is only for evening dates.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_103", 1);
	}

	public void InternalBuild_103() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "#без_мейкапа #без_фильтров #бесстыжий #селфи #солнцезащитные_очки #обычный #TGIF #не_заботит_внешний_вид", enTitle: "Basic unicorn", enDesc: "#no_makeup #no_filters #no_shame #selfie #sunglasses #ordinary #TGIF #don't_care_about_my_appearance");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_104", 1);
	}
	public void InternalBuild_104() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "#без_мейкапа #без_фильтров #бесстыжий #селфи #солнцезащитные_очки #обычный #TGIF #не_заботит_внешний_вид", enTitle: "Basic unicorn", enDesc: "#no_makeup #no_filters #no_shame #selfie #sunglasses #ordinary #TGIF #don't_care_about_my_appearance");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_105", 1);
	}
	public void InternalBuild_105() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обычный единорог", ruDesc: "#без_мейкапа #без_фильтров #бесстыжий #селфи #солнцезащитные_очки #обычный #TGIF #не_заботит_внешний_вид", enTitle: "Basic unicorn", enDesc: "#no_makeup #no_filters #no_shame #selfie #sunglasses #ordinary #TGIF #don't_care_about_my_appearance");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_106", 1);
	}

	public void InternalBuild_106() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.BasicUnicorn;
		cardDataObject.IsNarwhal = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Нарвал", ruDesc: "Эта карта без магических сил, но она определенно милая!", enTitle: "Narwhal", enDesc: "This card doesn't have any magical powers, but it's definitely cute!");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_107", 1);
	}

	public void InternalBuild_107() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[4]{"Tpru","Draw2Cards","Discard3Cards","RepeatStage2"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Череда удач", ruDesc: "ВЫТЯНИТЕ 2 карты и СБРОСЬТЕ 3 карты, затем сыграйте еще один ход.", enTitle: "Change of Luck", enDesc: "DRAW 2 cards and SACRIFICE 3 cards, then take another turn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_108", 1);
	}
	public void InternalBuild_108() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[4]{"Tpru","Draw2Cards","Discard3Cards","RepeatStage2"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Череда удач", ruDesc: "ВЫТЯНИТЕ 2 карты и СБРОСЬТЕ 3 карты, затем сыграйте еще один ход.", enTitle: "Change of Luck", enDesc: "DRAW 2 cards and SACRIFICE 3 cards, then take another turn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_109", 1);
	}

	public void InternalBuild_109() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[3]{"SelectUnicornToDestroy","Tpru","DestroySelectedCards"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = new string[1]{"AnyUnicornCanBeDestroy"};
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Яд для единорогов", ruDesc: "Уничтожьте одного единорога.", enTitle: "Unicorns Poison", enDesc: "Defeat one unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_110", 1);
	}
	public void InternalBuild_110() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[3]{"SelectUnicornToDestroy","Tpru","DestroySelectedCards"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = new string[1]{"AnyUnicornCanBeDestroy"};
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Яд для единорогов", ruDesc: "Уничтожьте одного единорога.", enTitle: "Unicorns Poison", enDesc: "Defeat one unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_111", 1);
	}
	public void InternalBuild_111() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[3]{"SelectUnicornToDestroy","Tpru","DestroySelectedCards"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = new string[1]{"AnyUnicornCanBeDestroy"};
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Яд для единорогов", ruDesc: "Уничтожьте одного единорога.", enTitle: "Unicorns Poison", enDesc: "Defeat one unicorn.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_112", 1);
	}

	public void InternalBuild_112() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[4]{"SelectOtherPlayer","SelectCardInStableFromSelectedPlayer","Tpru","ForSelectedPlayers = TakeCardFromStable, DiscardCard"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Лягание", ruDesc: "Выберите любого игрока. Верните 1 карту из его Конюшни в карты, которые у него на руках. Выбранный игрок должен СБРОСИТЬ 1 карту.", enTitle: "Back Kick", enDesc: "Choose any player. Return 1 card from their Stable to their hand. The chosen player must SACRIFICE 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_113", 1);
	}
	public void InternalBuild_113() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[4]{"SelectOtherPlayer","SelectCardInStableFromSelectedPlayer","Tpru","ForSelectedPlayers = TakeCardFromStable, DiscardCard"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Лягание", ruDesc: "Выберите любого игрока. Верните 1 карту из его Конюшни в карты, которые у него на руках. Выбранный игрок должен СБРОСИТЬ 1 карту.", enTitle: "Back Kick", enDesc: "Choose any player. Return 1 card from their Stable to their hand. The chosen player must SACRIFICE 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_114", 1);
	}
	public void InternalBuild_114() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = new string[4]{"SelectOtherPlayer","SelectCardInStableFromSelectedPlayer","Tpru","ForSelectedPlayers = TakeCardFromStable, DiscardCard"};
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Лягание", ruDesc: "Выберите любого игрока. Верните 1 карту из его Конюшни в карты, которые у него на руках. Выбранный игрок должен СБРОСИТЬ 1 карту.", enTitle: "Back Kick", enDesc: "Choose any player. Return 1 card from their Stable to their hand. The chosen player must SACRIFICE 1 card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_115", 1);
	}

	public void InternalBuild_115() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Наглое воровство", ruDesc: "Выберите любого игрока и загляните в карты, которые у него на руках. Выберите 1 карту из тех, что у него на руках, и добавьте ее к своим картам.", enTitle: "Blatant Thievery", enDesc: "Choose any player and look at the cards in their hand. Choose 1 card from their hand and add it to your hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_116", 1);
	}

	public void InternalBuild_116() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Перенаправление", ruDesc: "Переместите одну Усиливающую или Ослабляющую карту из Конюшни любого игрока в Конюшню любого другого игрока.", enTitle: "Re-Target", enDesc: "Move one Boost or Debuff card from any player's Stable to any other player's Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_117", 1);
	}
	public void InternalBuild_117() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Перенаправление", ruDesc: "Переместите одну Усиливающую или Ослабляющую карту из Конюшни любого игрока в Конюшню любого другого игрока.", enTitle: "Re-Target", enDesc: "Move one Boost or Debuff card from any player's Stable to any other player's Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_118", 1);
	}

	public void InternalBuild_118() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обмен единорогами", ruDesc: "Переместите 1 карту с Единорогом из своей Конюшни в Конюшню любого другого игрока, затем УКРАДИТЕ 1 карту с Единорогом из его же Конюшни.", enTitle: "Unicorn Swap", enDesc: "Move 1 Unicorn card from your Stable to another player's Stable, then STEAL 1 Unicorn card from that player's Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_119", 1);
	}
	public void InternalBuild_119() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 5, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Обмен единорогами", ruDesc: "Переместите 1 карту с Единорогом из своей Конюшни в Конюшню любого другого игрока, затем УКРАДИТЕ 1 карту с Единорогом из его же Конюшни.", enTitle: "Unicorn Swap", enDesc: "Move 1 Unicorn card from your Stable to another player's Stable, then STEAL 1 Unicorn card from that player's Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_120", 1);
	}

	public void InternalBuild_120() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 6, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Целенаправленное уничтожение", ruDesc: "ПОЖЕРТВУЙТЕ или УНИЧТОЖЬТЕ Усиливающую или Ослабляющую карту.", enTitle: "Targeted destruction", enDesc: "SACRIFICE or DESTROY a Buff or Debuff card.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_121", 1);
	}

	public void InternalBuild_121() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 7, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Кнопка сброса", ruDesc: "Каждый игрок должен ПОЖЕРТОВАТЬ всеми Усиливающими и Ослабляющими картами. Перетасуйте колоду Сброса с колодой игральных карт.", enTitle: "Reset button", enDesc: "Each player must SACRIFICE all their Buff and Debuff cards. Shuffle the Discard Pile with the deck of playing cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_122", 1);
	}

	public void InternalBuild_122() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Нечестная сделка", ruDesc: "Обменяйтесь картами на руках с другим игроком.", enTitle: "A shady deal", enDesc: "Swap the cards in your hand with another player.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_123", 1);
	}
	public void InternalBuild_123() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Нечестная сделка", ruDesc: "Обменяйтесь картами на руках с другим игроком.", enTitle: "A shady deal", enDesc: "Swap the cards in your hand with another player.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_124", 1);
	}

	public void InternalBuild_124() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Выгодная сделка", ruDesc: "Возьмите 3 карты и сбросьте одну (не обязательно из взятых).", enTitle: "Good deal", enDesc: "Draw 3 cards and discard one.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_125", 1);
	}
	public void InternalBuild_125() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 2, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Выгодная сделка", ruDesc: "Возьмите 3 карты и сбросьте одну (не обязательно из взятых).", enTitle: "Good deal", enDesc: "Draw 3 cards and discard one.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_126", 1);
	}

	public void InternalBuild_126() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Сверкающее торнадо", ruDesc: "Верните одну карту из Конюшни каждого игрока в карты, которые у них на руках.", enTitle: "Glitter tornado", enDesc: "Return one card from each player's Stable to their hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_127", 1);
	}
	public void InternalBuild_127() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 0, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Сверкающее торнадо", ruDesc: "Верните одну карту из Конюшни каждого игрока в карты, которые у них на руках.", enTitle: "Glitter tornado", enDesc: "Return one card from each player's Stable to their hand.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_128", 1);
	}

	public void InternalBuild_128() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.ExtraCard = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 1, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Уменьшитель единорогов", ruDesc: "Выберите любого игрока. Переместите все его карты с Единорогами из Конюшни в стопку сброса без активации эффектов. Затем переместите такое же количество карт с Малышами Единорогами из Питомника в Конюшню этого игрока.", enTitle: "Unicorn Shrinkray", enDesc: "Choose any player. Move all of their Unicorn cards from the Stable to the discard pile without triggering any effects. Then move the same number of Baby Unicorn cards from the Nursery to that player’s Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_129", 1);
	}

	public void InternalBuild_129() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 2, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Мистический водоворот", ruDesc: "Каждый игрок должен СБРОСИТЬ по одной карте. Перетасуйте колоду Сброса с колодой игральных карт.", enTitle: "Mystical Vortex", enDesc: "Each player must discard one card. Shuffle the discard pile with the deck of playing cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_130", 1);
	}

	public void InternalBuild_130() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Два по цене одного", ruDesc: "Пожертвуйте одну карту, затем уничтожьте 2 карты.", enTitle: "Two-for-One", enDesc: "Sacrifice one card, then destroy two cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_131", 1);
	}
	public void InternalBuild_131() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 3, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Два по цене одного", ruDesc: "Пожертвуйте одну карту, затем уничтожьте 2 карты.", enTitle: "Two-for-One", enDesc: "Sacrifice one card, then destroy two cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_132", 1);
	}

	public void InternalBuild_132() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 4, spriteCol: 1, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Встряска", ruDesc: "СБРОСЬТЕ эту карту и карты на руках и перетасуйте колоду Сброса с колодой игральных карт. ВЫТЯНИТЕ 5 карт.", enTitle: "Shake up", enDesc: "Discard this card and the cards in your hand, then shuffle the Discard Pile with the deck of playing cards. Draw 5 cards.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_133", 1);
	}

	public void InternalBuild_133() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Magic;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 1, spriteRow: 8, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Поцелуй жизни", ruDesc: "Возьмите единорога из колоды сброса и добавьте его в свою Конюшню.", enTitle: "Kiss of Life", enDesc: "Take a unicorn from the discard pile and add it to your Stable.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_134", 1);
	}

	public void InternalBuild_134() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.IsSuperTpru = true;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 8, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Мощное ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее. Эта карта не может быть остановлена Ржанием.", enTitle: "Super neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it. This card cannot be stopped by Laughter.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_135", 1);
	}

	public void InternalBuild_135() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_136", 1);
	}
	public void InternalBuild_136() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_137", 1);
	}
	public void InternalBuild_137() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_138", 1);
	}
	public void InternalBuild_138() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_139", 1);
	}
	public void InternalBuild_139() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_140", 1);
	}
	public void InternalBuild_140() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_141", 1);
	}
	public void InternalBuild_141() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_142", 1);
	}
	public void InternalBuild_142() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_143", 1);
	}
	public void InternalBuild_143() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_144", 1);
	}
	public void InternalBuild_144() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_145", 1);
	}
	public void InternalBuild_145() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_146", 1);
	}
	public void InternalBuild_146() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_147", 1);
	}
	public void InternalBuild_147() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_148", 1);
	}
	public void InternalBuild_148() {
		var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);
		var cardDataObject = obj.GetComponent<CardDataObject>();
		cardDataObject.CardType = CardTypeEnum.Instant;
		cardDataObject.Play = emptyArray;
		cardDataObject.Stage1Play = emptyArray;
		cardDataObject.PlayConditions = emptyArray;
		cardDataObject.Stage1Conditions = emptyArray;
		cardDataObject.DestoryedOrSacrifice = emptyArray;
		cardDataObject.WhenMyUnicornWillBeDestroy = emptyArray;

		obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);
		var card = obj.GetComponent<Card>();
		card.Init(game, id, textureIndex: 0, spriteRow: 9, spriteCol: 6, data: cardDataObject);
		cards[id] = card;
		game.Lang.SetCardLocal(cardID: id, ruTitle: "Ржание", ruDesc: "Играйте эту карту, когда любой другой игрок пытается сыграть свою карту. Отмените активацию эффекта той карты и сбросте ее.", enTitle: "Neigh", enDesc: "Play this card when any other player tries to play a card. Cancel the activation of that card's effect and discard it.");
		id++;
		SendCustomEventDelayedFrames("InternalBuild_149", 1);
	}

#endregion
	public void InternalBuild_149() {
		GetLoadedCards = cards;
		LoadReady = true;
		game.CardBuilderLoaded();
	}
	// Проверка наличия методов из карт действий
	public void InternalActionTest(CardActionSet cas) {
		cas.Tpru();
		cas.DrawCard();
		cas.SelectOtherPlayer();
		cas.SendCardToSelectedPlayerStable();
		cas.Draw2Cards();
		cas.Discard3Cards();
		cas.RepeatStage2();
		cas.SelectUnicornToDestroy();
		cas.DestroySelectedCards();
		cas.AnyUnicornCanBeDestroy();
		cas.SelectCardInStableFromSelectedPlayer();
	}
}
