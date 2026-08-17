using System.Runtime.CompilerServices;
using TMPro;
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Lang : UdonSharpBehaviour
{
    [SerializeField] TextMeshPro[] translateUGUIs;

    GameController game;

    string[] ruCardTitle;
    string[] ruCardDesc;

    string[] enCardTitle;
    string[] enCardDesc;

    // костыляй, udon# превозмогай
    StringList keyIndex; // key as index for langs list
    StringList keyEngList;
    StringList keyRusList;

    public bool IsRUS => game.LocalPlayerService.UserLang == UserLangEnum.Rus;

    public void Init(GameController game, int totalCards)
    {
        this.game = game;
        ruCardTitle = new string[totalCards];
        ruCardDesc = new string[totalCards];
        enCardTitle = new string[totalCards];
        enCardDesc = new string[totalCards];
        keyIndex = game.ListManager.NewStringList();
        keyEngList = game.ListManager.NewStringList();
        keyRusList = game.ListManager.NewStringList();

        AddKeyValueTranslate("hide-cards", rus: "Спрятать карты", eng: "Hide cards");
        AddKeyValueTranslate("show-cards-to-all", rus: "Показать карты всем", eng: "Show cards to everyone");
        AddKeyValueTranslate("show-cards-to-player", rus: "Показать карты игроку", eng: "Show cards to the player");
        AddKeyValueTranslate("allow-steal-cards", rus: "Разрешить воровать карты", eng: "Allow card stealing");
        AddKeyValueTranslate("leave-game", rus: "Покинуть игру", eng: "Leave from game");
        AddKeyValueTranslate("unfair-bargain", rus: "Нечестная сделка", eng: "Unfair bargain");

        AddKeyValueTranslate("grip-draw-card:vr", rus: "Взять карту на Grip из деки", eng: "Draw card from deck on Grip");
        AddKeyValueTranslate("grip-draw-card:pc", rus: "Взять карту на ПКМ из деки", eng: "Draw card from deck on RMB");
        AddKeyValueTranslate("sounds", rus: "Звуки", eng: "Sounds");
        AddKeyValueTranslate("two-players", rus: "2 игрока", eng: "2 players");
        AddKeyValueTranslate("game-options", rus: "Настройки игры", eng: "Game options");
        AddKeyValueTranslate("world-options", rus: "Настройки мира", eng: "World options");
        AddKeyValueTranslate("dlc-cards", rus: "DLC карты", eng: "DLC cards");
        AddKeyValueTranslate("help", rus: "Справка", eng: "Help");
        AddKeyValueTranslate("confirm-reset-game", rus: "Подтвердить сброс игры", eng: "Confirm game reset");
        AddKeyValueTranslate("close", rus: "Закрыть", eng: "Close");
        AddKeyValueTranslate("game-menu", rus: "Игровое меню", eng: "Game menu");
        AddKeyValueTranslate("back", rus: "Назад", eng: "Back");
        AddKeyValueTranslate("reset-game", rus: "Сброс игры", eng: "Reset the game");
        AddKeyValueTranslate("reset-game-owner-only", rus: "Сброс игры (только владелец мира)", eng: "Reset the game (owner only)");
        AddKeyValueTranslate("full-reset-text", rus: "Полный сброс очистит весь стол и применит текущие настройки игры!", eng: "A full reset will clear the entire table and apply the current game settings!");

        AddKeyValueTranslate("play-card", rus: "ИГРАТЬ КАРТУ", eng: "PLAY CARD");
        AddKeyValueTranslate("apply-play-card", rus: "ЗАКОНЧИТЬ ХОД", eng: "COMPLETE STAGE");

        AddKeyValueTranslate("join-to-game", rus: "Войти в игру", eng: "Join to game");

        AddKeyValueTranslate("mix-with-play-deck", rus: "Смешать с игровой", eng: "Mix with the playing");
        AddKeyValueTranslate("shuffle", rus: "Перемешать", eng: "Shuffle");
        AddKeyValueTranslate("search", rus: "Поиск", eng: "Search");
        AddKeyValueTranslate("plus-5-cards", rus: "+5 карт", eng: "+5 cards");
        AddKeyValueTranslate("plus-1-card", rus: "+1 карта", eng: "+1 card");
        AddKeyValueTranslate("return-cards", rus: "Вернуть карты", eng: "Return cards");

        // only for deck search ui
        AddKeyValueTranslate("ds-baby-unicorn", rus: "- Малыш", eng: "- Baby");
        AddKeyValueTranslate("ds-regular", rus: "- Обычный", eng: "- Basic");
        AddKeyValueTranslate("ds-magic", rus: "- Волшебный", eng: "Magical");
        AddKeyValueTranslate("ds-bonus", rus: "- Бонус", eng: "- Upgrade");
        AddKeyValueTranslate("ds-penalty", rus: "- Штраф", eng: "- Downgrade");
        AddKeyValueTranslate("ds-spell", rus: "- Магическая", eng: "- Spell");
        AddKeyValueTranslate("ds-instant", rus: "- Мгновенная", eng: "- Instant");
        AddKeyValueTranslate("ds-all", rus: "ВСЕ", eng: "ALL");

        // labels
        AddKeyValueTranslate("play-deck", rus: "Игровая", eng: "Playing");
        AddKeyValueTranslate("discard-deck", rus: "Сброс", eng: "Discard");
        AddKeyValueTranslate("nursery-deck", rus: "Питомник", eng: "Nursery");

        AddKeyValueTranslate("take_card_from_deck", "Возьмите карты из колоды", eng: "Draw cards from deck");
        AddKeyValueTranslate("disacrd_extra_cards_in_hand", "Сбросте %0 карт", eng: "Discard %0 cards");
        AddKeyValueTranslate("more_7_card_in_hand", "В руках более 7 карт!", eng: "More than 7 cards in your hand!");
        AddKeyValueTranslate("everyone_see_your_cards", rus: "Все видят ваши карты!", eng: "Everyone can see your cards!");
        AddKeyValueTranslate("someone_see_your_cards", rus: "Кое кто видит ваши карты!", eng: "Someone can see your cards!");
        AddKeyValueTranslate("cards_can_be_stolen", rus: "Карты могут украсть!", eng: "Cards can be stolen!");

        AddKeyValueTranslate("stage_1_info", rus: "Можете активировать карту в стойле или возьмите карту", eng: "You can activate a card in the stable or draw a card");
        AddKeyValueTranslate("stage_2_info", rus: "Играйте карту из рук или возьмите карту", eng: "Play a card from your hand or draw a card");

        AddKeyValueTranslate("select_card_on_stable", rus: "Выберите карту из стойла", eng: "Select card from stable");
        AddKeyValueTranslate("select_%0_cards_on_stable", rus: "Выберите карты (%0) из стойла", eng: "Select %0 cards from stable");

        //AddKeyValueTranslate("", rus: "", eng: "");

        InitHelp();
    }

    private void InitHelp()
    {
        AddKeyValueTranslate("control-vr", rus: "Управление (VR)", eng: "Control (VR)");
        AddKeyValueTranslate("control-pc", rus: "Управление (PC)", eng: "Control (PC)");
        AddKeyValueTranslate("about-game", rus: "Об игре", eng: "About game");
        AddKeyValueTranslate("preparing-game", rus: "Подготовка к игре", eng: "Preparing game");
        AddKeyValueTranslate("gameplay", rus: "Ход игры", eng: "Gameplay");
        AddKeyValueTranslate("basic-concepts", rus: "Основные понятия", eng: "Basic concepts");
        AddKeyValueTranslate("card-types", rus: "Типы карт", eng: "Сard types");
        AddKeyValueTranslate("end-game", rus: "Конец игры", eng: "End game");
        AddKeyValueTranslate("special-rules", rus: "Особые правила и пояснения", eng: "Special rules");

        AddKeyValueTranslate("control-vr-title", rus: "Управление (VR)", eng: "Control (VR)");
        AddKeyValueTranslate("control-vr-desc",
            rus: 
                "Grip по карте по указателю или рядом с рукой - взять в руки. Карта в руке покажет описание и её можно перетащить себе в руки или любое стойло (включая выделенные карты).\n\n" +
                "Trigger по карте - выделить/снять выделение.\n\n" +
                "Trigger по слоте в стойле - положить выделенные карты в данный слот.\n\n" +
                "Grip по колоде карт - взять одну карту в руки. Если есть выделенные карты то они будут отправлены в колоду.\n\n" +
                "Удерживая Trigger + Grip по колоде карт - положить выделенные карты в колоду.",
            eng: 
                "Grip on a card using the pointer or near your hand to pick it up. When the card is in your hand, its description will appear, and you can drag it to your hand or any slot (including highlighted cards).\n\n" +
                "Trigger on a card - select/deselect.\n\n" +
                "Trigger on a cell in stable - place the selected cards in this slot.\n\n" +
                "Grip on a deck of cards - draw one card. If there are any marked cards, they will be returned to the deck.\n\n" +
                "Hold Trigger + Grip on a deck of cards - put the selected cards back into the deck.");

        AddKeyValueTranslate("control-pc-title", rus: "Управление (PC)", eng: "Control (PC)");
        AddKeyValueTranslate("control-pc-desc",
            rus: 
                "ПКМ на карте - взять в руки. Карта в руке покажет описание и её можно перетащить себе в руки или любое стойло (включая выделенные карты).\n\n" +
                "ЛКМ по карте - выделить/снять выделение.\n\n" +
                "ЛКМ по клетке на столе - положить выделенные карты на клетку.\n\n" +
                "ЛКМ по колоде карт - взять одну карту в руки. Если есть выделенные карты то они будут отправлены в колоду.\n\n" +
                $"Клашива {Ext.KeyCodeToString(game.Config.PC_PutCardOverKey)}: Положить карту поверх карты под курсором или в колоду.\n\n" +
                $"Клашива {Ext.KeyCodeToString(game.Config.PC_DeselectAllCards)}: Снять выделение всех карт.\n\n" +
                $"Клашива {Ext.KeyCodeToString(game.Config.PC_ToggleHelp)}: Показать справку.\n\n" +
                $"Клашива {Ext.KeyCodeToString(game.Config.PC_TakeCardToHand)}: Взять выделенные карты в руки.",
            eng: 
                "Right-click on a card on the board to pick it up. When you have the card in your hand, its description will appear, and you can drag it to your hand or any slot (including highlighted cards).\n\n" +
                "Left-Click on the map - select/deselect.\n\n" +
                "Left-Click on the cell on the table - place the selected cards on the cell.\n\n" +
                "Left-click on the deck to draw one card into your hand. If any cards are selected, they will be returned to the deck.\n\n" +
                $"{Ext.KeyCodeToString(game.Config.PC_PutCardOverKey)} Key: Place the card on top of the card under the cursor or in the deck.\n\n" +
                $"{Ext.KeyCodeToString(game.Config.PC_DeselectAllCards)} Key: Deselect all cards.\n\n" +
                $"{Ext.KeyCodeToString(game.Config.PC_ToggleHelp)} Key: Show this help panel.\n\n" +
                $"{Ext.KeyCodeToString(game.Config.PC_TakeCardToHand)} Key: Pick up selected cards.\n\n");

        AddKeyValueTranslate("about-game-title", rus: "Об игре", eng: "About game");
        AddKeyValueTranslate("about-game-desc",
            rus:
                "Неудержимые единорожки - это настольная игра о мифических существах, которые будут сражаться между собой под вашим контролем. Используйте уникальную силу каждого из них и устройте настоящую резню. Для победы в игре вам нужно собрать армию из 7 разных единорогов быстрее всех.\n\n\n" +
                "<b>Процесс игры (упрощенно):</b>\n" +
                "• Вначале хода берем новые карты;\n" +
                "• Играем карты из руки;\n" +
                "• Передаем ход следующему.\n\n" +
                "<b>Кому подойдет игра?</b>\n" +
                "• Правила очень простые - игра подойдет как для детей, так и для взрослых;\n" +
                "• Есть специальные правила для игры вдвоем;\n" +
                "• Любителям милых изображений и существ будут по душе иллюстрации единорожков.",
            eng:
                "Unstoppable Unicorns is a board game about mythical creatures that will battle each other under your command. Use each creature’s unique power and unleash a veritable bloodbath. To win the game, you must be the first to assemble an army of 7 different unicorns.\n\n" +
                "Gameplay:\n" +
                "• At the beginning of the turn, we draw new cards;\n" +
                "• We play the cards from our hand;\n" +
                "• We pass the turn to the next player.\n\n" +
                "Who is this game for?\n" +
                "• The rules are very simple - the game is suitable for both children and adults;\n" +
                "• There are special rules for playing with two players;\n" +
                "• Fans of cute images and creatures will love these illustrations of unicorns.");

        AddKeyValueTranslate("preparing-game-title", rus: "Подготовка к игре", eng: "Preparing for the Game");
        AddKeyValueTranslate("preparing-game-desc",
            rus:
                "В начале игры каждый игрок берёт любого на выбор <b>Малыша единорога</b> из колоды <b>Питомник</b> и затем помещает её в свою конюшню. Для этого нужно кликнуть по колоде, в появившемся меню выбрать <b>Поиск</b> и взять понравившуюся карту.\n\n" +
                "Каждый игрок берёт 5 карт из <b>Игровой</b> колоды себе в руки (клик по колоде, там будет кнопка '+5 карт').\n\n" +
                "Тот участник, у которого больше всего цветов в одежде, будет Сверх-Единорогом и, следовательно, ходить будет первым! Смена хода происходит по клику на кнопку со стрелкой, слева от рук игрока.",
            eng:
                "At the start of the game, each player takes any <b>Baby Unicorn</b> from the <b>Nursery</b> deck and then places it in their stable.\n\n" +
                "Each player draws 5 cards from the Game Deck (click on the deck; there will be a ‘+5 cards’ button there).\n\n" +
                "The participant with the most colors in their outfit will be the Super Unicorn and, therefore, will go first!");

        AddKeyValueTranslate("terms-title", rus: "Термины", eng: "Terms");
        AddKeyValueTranslate("terms-desc",
            rus:
                "Ниже приведен список определенных терминов, которые необходимо знать во время игры.\n\n" +
                "<b>Термины, обозначающие расположение карт:</b>\n" +
                "• Стойло (Конюшня): место, где вы играете картами с Единорогами, Усиливающими и Ослабляющими картами. Иконки подсказывают какие типы карт должны располагаться (сверху - единороги, снизу - бонусы или штрафы). Над стойлом есть место для карты заклинания.\n" +
                "• Питомник - место, где хранятся карты с Малышами Единорогами.\n" +
                "• Колода игральных карт: стопка карт, из которой игроки вытягивают себе карты в течение игры.\n" +
                "• Колода Сброса: стопка карт, которые были пожертвованы, уничтожены или сброшены во время игры. Кроме того, некоторые карточные эффекты требуют перевода карт в колоду Сброса.\n\n" +
                "<b>Термины, обозначающие действия:</b>\n" +
                "• ПОЖЕРТВУЙТЕ: Возьмите карту из своей \"Конюшни\" и отправьте ее в колоду Сброса.\n\n" +
                "• УНИЧТОЖЬТЕ: Возьмите карту из \"Конюшни\" любого игрока и отправьте ее в колоду Сброса.\n\n" +
                "• УКРАДИТЕ: Переместите одну карту из \"Конюшни\" любого игрока в свою \"Конюшню\".\n\n" +
                "• СБРОСЬТЕ: Отправьте карту с рук в колоду Сброса.\n\n" +
                "• ВЫТЯНИТЕ: Вытяните карту с верхушки колоды игральных карт и добавьте ее к своим картам на руках.",
            eng:
                "Below is a list of specific terms you need to know while playing the game.\n\n" +
                "Terms describing the orientation of cards:\n" +
                "• Stable: The area where you play cards with Unicorns, Buffs, and Debuffs. The icons indicate which types of cards should be placed there (Unicorns on top, bonuses or penalties on the bottom). Above the stall, there is a space for a spell card.\n" +
                "• The Nursery is where the cards featuring Baby Unicorns are kept.\n" +
                "• A deck of playing cards: a stack of cards from which players draw cards throughout the game.\n" +
                "• Discard Pile: A stack of cards that have been sacrificed, destroyed, or discarded during the game. In addition, some card effects require cards to be moved to the Discard Pile.\n\n" +
                "Terms denoting actions:\n" +
                "• SACRIFICE: Take a card from your Stable and send it to the Discard pile.\n\n" +
                "• DESTROY: Take a card from any player's Stable and send it to the Discard pile.\n\n" +
                "• STEAL: Move one card from any player's Stable to your Stable.\n\n" +
                "• DISCARD: Send the card from your hand to the Discard pile.\n\n" +
                "• DRAW: Draw a card from the top of the deck and add it to your hand.");

        AddKeyValueTranslate("how-to-play-title", rus: "Как играть", eng: "How to play");
        AddKeyValueTranslate("how-to-play-desc",
            rus:
                "Игроки ходят по часовой стрелке. Зона карт будет 'светиться' у того кто в данный момент ходит. Для передачи хода следующему игроку нужно нажать на кнопку со стрелкой влево, слева от ваших рук. (Это только визуальная часть и ни как на игру не влияет; Сделана что бы упростить игру.)\n\n" +
                "<b>Каждый ход состоит из четырех фаз:</b>\n" +
                "1) Начало хода: Если в вашей \"Конюшне\" есть карта, на которой утверждается следующее \"Если эта карта в вашей Конюшне в начале вашего хода, то... \", она должна быть приведена в действие сразу, но если вы перешли к фазе \"Вытяните карту\" без ее использования, то она теряет силу и не используется в течение этого хода.\n\n" +
                "2) Вытяните карту: Вытяните одну карту из колоды игральных карт.\n\n" +
                "3) Действуйте: сыграйте одной из карт, которые находятся у вас на руках, ИЛИ вытяните еще одну дополнительную карту из колоды игральных карт.\n\n" +
                "4) Окончание хода: СБРАСЫВАЙТЕ КАРТЫ до тех пор, пока количество карт у вас на руках не станет меньше установленного ограничения - 7 карт (если иное не определено).",
            eng:
                "Players take turns clockwise. The card area will \"glow\" for the player whose turn it is. To pass the turn to the next player, click the button with the left-pointing arrow to the left of your hand. (This is purely visual and does not affect the game in any way; it is included to make the game easier to play.)\n\n" +
                "<b>Each move consists of four phases:</b>\n" +
                "1) Start of Turn: If there is a card in your Stable that states, \"If this card is in your Stable at the start of your turn, then...,\" it must be activated immediately; however, if you proceed to the Draw Card phase without using it, it becomes invalid and is not used during that turn.\n\n" +
                "2) Draw a card: Draw one card from the deck of playing cards.\n\n" +
                "3) Take your turn: Play one of the cards in your hand, OR draw one more card from the deck.\n\n" +
                "4) End of the round: DISCARD CARDS until the number of cards in your hand falls below the set limit of 7 cards (unless otherwise specified).");

        AddKeyValueTranslate("types-of-cards-title", rus: "Виды карт", eng: "Types of cards");
        AddKeyValueTranslate("types-of-cards-desc",
            rus:
                "В игре есть 5 видов карт:\n\n" +
                "• <b>Мгновенные карты</b> могут быть сыграны в любое время и любым игроком (если иное не установлено). Если Мгновенная карта сыграна в ответ на вашу карту, вы можете ответить вашей Мгновенной картой (несмотря на то, что вы уже завершили третью фазу вашего хода). Любое количество Мгновенных карт может быть задействовано в течение одного хода.\n\n" +
                "• <b>Усиливающие карты</b> производят положительный эффект. Вы можете играть Усиливающими картами в любой Конюшне любого игрока. Усиливающие карты в вашей Конюшне действуют только в ней (если иное не оговорено).\n\n" +
                "• <b>Ослабляющие карты</b> производят негативный эффект. Вы можете играть Ослабляющими картами в любой Конюшне любого игрока. Ослабляющие карты в вашей Конюшне действуют только в ней (если иное не оговорено).\n\n" +
                "• <b>Магические карты</b> производят единовременный эффект. Когда вы играете Магической картой, она сразу проявляет свою силу, а затем отправляется в колоду Сброса.\n\n" +
                "• <b>Карты с Единорогами</b>. Вы можете играть картами с Единорогами в любой Конюшне у любого игрока. Всего есть три подвида карт с Единорогами:\n\n" +
                "•• Карты с <b>Малышами Единорогами</b> это те карты с Единорогами, которые помещаются в вашу Конюшню из Питомника. Они никогда не добавляются в колоду игральных карт, в карты, которые на руках у игроков, или в колоду Сброса.\n\n" +
                "•• Карты с <b>Обычными Единорогами</b> - это те карты, которые не производят никакого эффекта, но могут занять особое местечко в вашем сердце.\n\n" +
                "•• Карты с <b>Магическими Единорогами</b> - это те карты с Единорогами, которые проявляют эффекты. Некоторые эффекты являются инициированными, а некоторые постоянными.",
            eng:
                "There are 5 types of cards in the game.\n\n" +
                "Instant cards can be cast at any time by any player (unless otherwise specified). If an Instant card is cast in response to your card, you may respond with your own Instant card (even if you have already completed the third step of your turn).\n\n" +
                "Any number of Instant cards may be played during a single turn.\n\n" +
                "Boost cards have a positive effect. You can play Boost cards in any player's Stable.\n\n" +
                "Boost cards in your Stable are only active within the Stable (unless otherwise specified).\n\n" +
                "Weakening cards have a negative effect. You can play Weakening cards in any player's Stable.\n\n" +
                "Weakening cards in your Stable only take effect within the Stable (unless otherwise specified).\n\n" +
                "Magic cards have a one-time effect. When you play a Magic card, it takes effect immediately and is then sent to the Discard pile.\n\n" +
                "Unicorn Cards. You can play Unicorn Cards at any Stable owned by any player. There are three types of Unicorn Cards in total:\n\n" +
                "Baby Unicorn cards are the Unicorn cards that are placed in your Stable from the Nursery. They are never added to the playing deck, the cards in players’ hands, or the Discard pile.\n\n" +
                "Cards featuring Common Unicorns are those that don’t have any special effects, but might just hold a special place in your heart.\n\n" +
                "Magic Unicorn Cards are those Unicorn cards that have effects. Some effects are triggered, while others are persistent.");

        AddKeyValueTranslate("how-to-win-title", rus: "Как выиграть", eng: "How to win");
        AddKeyValueTranslate("how-to-win-desc",
            rus:
                "Первый, кто наберет требуемое количество Единорогов в своей Конюшне, тот и выиграет. Каждая карта Единорог считается за одного Единорога (если иное не оговорено). Если игрок набирает требуемое количество Единорогов, в то время пока цепь эффектов активна, этот игрок не может быть объявлен победителем до тех пор, пока все звенья в цепи не будут решены.\n\n" +
                "• При участии 2-5 игроков, чтобы выиграть, нужно собрать 7 Единорогов.\n" +
                "• При участии 6-8 игроков, чтобы выиграть, нужно собрать 6 Единорогов.\n\n" +
                "Если в колоде заканчиваются карты до того, как кто-либо из игроков наберет требуемое количество Единорогов в своей Конюшне, то победителем считается игрок с самым большим количеством Единорогов.\n\n" +
                "Если у двух игроков и более одинаковое количество Единорогов в их Конюшнях, то каждый игрок, который сыграл вничью, должен подсчитать количество букв в названии всех карт с Единорогами, которые находятся у него в Конюшне. Игрок с наибольшим количеством букв выигрывает. Если оба или более игроков сравняли счеты в количестве Единорогов и букв, то в таком случае нет победителя - все проиграли.",
            eng:
                "The first player to collect the required number of Unicorns in their Stable wins. Each Unicorn card counts as one Unicorn (unless otherwise specified). If a player collects the required number of Unicorns while the chain of effects is active, that player cannot be declared the winner until all links in the chain have been resolved.\n\n    With 2 to 5 players, to win, you need to\n\n    Collect 7 Unicorns\n\n    With 6–8 players, to win, you need to\n\n    Collect 6 Unicorns\n\nIf the deck runs out of cards before any player has collected the required number of Unicorns in their Stable, the player with the most Unicorns is declared the winner.\n\nIf two or more players have the same number of Unicorns in their Stables, each player who tied must count the number of letters in the names of all the Unicorn cards in their Stable. The player with the most letters wins. If two or more players are tied in both the number of Unicorns and the number of letters, there is no winner - everyone loses.");

        AddKeyValueTranslate("key-features-title", rus: "Особенности", eng: "Key features");
        AddKeyValueTranslate("key-features-desc",
            rus:
                "<b>Третья фаза \"Действуйте\"</b>\n\nВо время третьей фазы вы можете совершить одно из следующих действий:\n" +
                "• Сыграть усиливающей картой\n" +
                "• Сыграть Ослабляющей картой\n" +
                "• Сыграть Магической картой\n" +
                "• Сыграть картой с Единорогом\n" +
                "ИЛИ ВЫТЯНУТЬ еще одну карту\n\n" +

                "<b>Конюшни и Эффекты</b>\n" +
                "Карты с Единорогами, Усиливающие карты и Ослабляющие карты не имеют никакого эффекта, пока они находятся среди тех карт, которые у вас на руках. Их эффекты активизируются только тогда, когда они находятся в вашей Конюшне.\n\n" +
                "Инициированные и Постоянные Эффекты Некоторые эффекты инициируются только при определенных условиях. Инициированные эффекты всегда предваряются такими словами, как \"если\" или \"когда\".\n\n" +
                "Некоторые инициированные эффекты являются обязательными для выполнения (например \"Если эта карта находится в вашей Конюшне в начале вашего хода, СБРОСЬТЕ 1 карту\"), в то время как другие карты предоставляют выбор (опциональные эффекты), например: \"если эта карта находится в вашей Конюшне в начале вашего хода, вы можете УКРАСТЬ 1 карту с Единорогом\".\n\n" +
                "Любой эффект на Усиливающей карте, Ослабляющей карте или карте с Единорогом, который не является инициированным эффектом, может считаться постоянным эффектом. Постоянный карточный эффект является действующим до тех пор, пока данная карта находится в Конюшне (если иное не оговорено).\n\n" +

                "<b>Определение мишени</b>\n\n" +
                "В картах используется специальная терминология по отношению к игрокам:\n\n" +
                "• Термин \"Любой игрок\" относится к любому одному игроку, включая вас.\n" +
                "• Термин \"Любой другой игрок\" относится к любому одному игроку, исключая вас.\n" +
                "• Термин \"Каждый игрок\" относится ко всем игрокам, включая вас.\n" +
                "• Термин \"Каждый другой игрок\" относится ко всем игрокам, исключая вас.\n" +
                "• Термин \"Любое количество игроков\"\" имеет отношение к количеству игроков выбранных вами, исключая вас.\n\n" +

                "<b>Последовательность решения задач: Цепочка Эффектов</b>\n\n" +
                "Иногда эффект одной карты инициирует эффект другой карты. Когда такое происходит, каждый эффект считается отдельным звеном в цепи. Прежде чем перейти к следующему звену в цепочке, вы должны решить задачу первого звена. Все звенья в цепочке должны быть решены до продолжения игры.\n\n" +
                " Иногда многочисленные эффекты можно инициировать одновременно, например, во время первой фазы \"Начало Хода\", и они будут считаться одним звеном в цепи эффектов. Любая мишень этих эффектов должна быть выбрана до того, как данное звено в цепи эффектов будет решено. Если какой-либо из этих эффектов инициирует эффект другой карты, то к цепи эффектов добавляется еще одно звено.\n\n" +
                "Если многочисленные инициированные эффекты требуют мишень, то одна и та же карта не может быть выбрана в одном и том же звене. Если у игрока недостаточно карт для выбора его как мишени, то вы можете инициировать столько эффектов, сколько у вас имеется на выбор. Вы сначала должны выбрать мишени для обязательных эффектов перед выбором мишеней для опциональных эффектов.\n\n" +

                "<b>Карточные эффекты с многократными действиями</b>\n\n" +
                "Когда эффект карты требует многократных действий, то перечисление этих действий иногда разделяется союзом \"и\", наречием \"затем\" или условием \"если вы сделаете\". Когда применяете эффекты карт, всегда выполняйте многократные действия в том порядке, в котором они перечисляются на карте.\n\n" +
                "Если на карте написано \"и\", тогда вы должны выполнить оба действия.\n\n" +
                "Если на карте написано \"затем\", то вы можете исполнить второе действие только в том случае, если успешно исполнили первое.\n\n" +
                "Если на карте написано \"если вы сделаете\", то выполняйте второе действие только в том случае, если вы выбрали для исполнения первое действие.\n\n" +

                "<b>Невозможные действия:</b>\n\n" +
                "Если у вас на руках есть карта, которая требует выполнения неосуществимого действия, то вы можете не играть ее. Однако иногда эффект карты в вашей конюшне или карты, сыгранной другим игроком, может потребовать от вас выполнить невозможное действие. Если так случилось, игнорируйте это действие. Ниже приведены некоторые из невозможных действий:\n" +
                "• СБРОСЬТЕ карту, когда у вас нет карт на руках.\n" +
                "• ПОЖЕРТВУЙТЕ карту, когда у вас нет карт в Конюшне.\n" +
                "• ПОЖЕРТВУЙТЕ карту, которая не может быть пожертвована.\n" +
                "• Играйте картой / Поместите карту в свою Конюшню.\n\n" +
                "\"Играйте картой\" относится к тому, что вы можете сыграть одной из карт, которые находятся у вас на руках во время фазы \"Действуйте\" или сыграть Мгновенной картой, которая может быть сыграна в любое время вне вашего хода. Если вы положили (помещаете) карту прямо в вашу Конюшню, вы не \"играете\" этой картой. Это означает, что любая карта, помещенная сразу в вашу Конюшню, не может быть остановлена Мгновенной картой.\n\n" +

                "<b>Иммунитет</b>\n\n" +
                "Карты могут быть \"подвержены воздействию\" прямо или косвенно. Некоторые карты определяют, что они не могут быть подвержены воздействию по определенным причинам. Прямые эффекты выбирают карту индивидуально или как часть группы. Если на карте указано следующее: \"эта карта не может быть подвержена эффектам карт\", то это означает, что она неуязвима как к прямым, так и косвенным эффектам.\n\n" +

                "<b>Вытяните / Выберете</b>\n\n" +
                "Когда вы \"вытягиваете\" карту, то вы должны сделать это наугад. Когда вы \"выбираете\" карту, то вы можете сравнить все варианты и выбрать ту, которая вам больше всего нужна.\n\n" +

                "<b>Поиск карт</b>\n\n" +
                "Некоторые эффекты карт позволяют вам искать карту в колоде Сброса (к примеру, если вам попалась карта, утверждающая следующее \"Когда эта карта кладется в вашу Конюшню, вы можете поискать Ослабляющую карту в колоде игральных карт и добавить ее к тем, которые у вас на руках\"). Как только вы нашли эту карту, вы должны показать ее каждому игроку до добавления к тем картам, которые у вас на руках.",
            eng:
                "Phase Three: “Action”:\n\nDuring the third phase, you can do one of the following:\n\n- Play a buff card \n\n- Play a debuff card \n\n- Play a magic card \n\n- Play a unicorn card\n\nOR DRAW another card\n\nStables and Effects\n\nUnicorn cards, Buff cards, and Debuff cards have no effect while they are in your hand. Their effects only take effect when they are in your Stable.\n\nTriggered and Permanent Effects Some effects are triggered only under certain conditions. Triggered effects are always introduced by words such as “if” or “when.”\n\nSome triggered effects are mandatory (for example, “If this card is in your Stable at the start of your turn, DISCARD 1 card”), while other cards offer a choice (optional effects), such as: “If this card is in your Stable at the start of your turn, you may STEAL 1 card with the Unicorn.”\n\nAny effect on a Buff Card, Debuff Card, or Unicorn Card that is not a triggered effect may be considered a persistent effect. A persistent card effect remains active as long as the card is in the Stable (unless otherwise specified).\n\nTarget identification\n\nThe cards use specific terminology to refer to the players:\n\nTerm \"Any player\" applies to any single player, including you.\n\nTerm \"Any other player\" refers to any single player other than you.\n\nTerm \"Every player\" applies to all players, including you.\n\nTerm \"Every other player\" applies to all players except you.\n\nTerm \"Any number of players\" depends on the number of players you have selected, excluding yourself.\n\nProblem-solving sequence: Chain of Effects\n\nSometimes the effect of one card triggers the effect of another card. When this happens, each effect is considered a separate link in a chain. Before moving on to the next link in the chain, you must resolve the first link. All links in the chain must be resolved before play continues.\n\nSometimes multiple effects can be triggered simultaneously—for example, during the first phase of the “Start of Turn”—and they will be treated as a single link in the chain of effects. Any target for these effects must be chosen before that link in the chain of effects is resolved. If any of these effects triggers another card’s effect, another link is added to the chain of effects.\n\nIf multiple triggered effects require a target, the same card cannot be chosen as a target within the same chain. If a player does not have enough cards to choose as targets, you may trigger as many effects as you have available to choose from. You must first choose targets for mandatory effects before choosing targets for optional effects.\n\n<b>Card tricks with multiple effects</b>\n\nWhen a card's effect requires multiple actions, the list of those actions is sometimes separated by the conjunction “and,” the adverb “then,” or the condition “if you do.” When applying card effects, always perform the multiple actions in the order in which they are listed on the card.\n\nIf the card says “and,” then you must do both actions.\n\nIf the card says “then,” you may perform the second action only if you have successfully completed the first one.\n\nIf the card says “if you do,” then perform the second action only if you have chosen to perform the first action.\n\n<b>Impossible actions:</b>\n\nIf you have a card in your hand that requires you to perform an impossible action, you may choose not to play it. However, sometimes the effect of a card in your stable or a card played by another player may require you to perform an impossible action. If this happens, simply ignore that action. Below are some examples of impossible actions:\n\n<b>\n\n    Discard a card when you have no cards in your hand\n\n    SACRIFICE OF a card when you have no cards in your Stable\n\n    SACRIFICE a card that cannot be sacrificed\n\nPlay the card / Place the card in your Stable\n\n</b>\n\n“Play your card” refers to playing one of the cards in your hand during the “Act” phase or playing an Instant card, which can be played at any time outside of your turn. If you put (place) a card directly into your Stable, you are not “playing” that card. This means that any card placed directly into your Stable cannot be stopped by an Instant card.\n\n<b>Immunity</b>\n\nCards can be “affected” directly or indirectly. Some cards specify that they cannot be affected for certain reasons. Direct effects target a card individually or as part of a group. If a card states, “This card cannot be affected by card effects,” it means that it is immune to both direct and indirect effects.\n\n<b>Draw / Select\n\n</b>\n\nWhen you “draw” a card, you should do so at random. When you “choose” a card, you can compare all the options and pick the one that best suits your needs.\n\n<b>Search for maps</b>\n\nSome card effects allow you to search the Discard Pile for a card (for example, if you draw a card that states: “When this card is placed in your Stable, you may search the deck for a Weakening card and add it to your hand”). Once you have found that card, you must show it to every player before adding it to the cards in your hand.");

        AddKeyValueTranslate("about-world-title", rus: "Об мире", eng: "About this world");
        AddKeyValueTranslate("about-world-desc",
            rus:
                "Задача автора мира была создать возможность играть в уже существующую настольную игру игру \"Неудержимые единорожки\" в vrchat. Управление картами, колодой, зонами игрока и сетевой код - минимальная и основная логика игры. Все остальное остается на волю игроков, ибо ставить игру на заскриптованные рельсы очень долго и сложно (для врчата и его U#).\n\n" +
                "Если у вас есть вопросы, предложения или баги, то можете написать мне (<b>EFLFE</b>) в дискорд.",
            eng:
                "The world creator’s goal was to make it possible to play The Unstoppable Unicorns as a board game that’s more or less suitable for VRChat. Managing the cards, deck, player zones, and network code - these are the minimal and core mechanics of the game. Everything else is left up to the players, since putting the game on a scripted track is a very long and complicated process (for VRChat and its U#).\n\n" +
                "If you have any questions, suggestions, or bug reports, feel free to message me (<b>EFLFE</b>) on Discord.");
    }

    private void AddKeyValueTranslate(string key, string rus, string eng)
    {
        keyIndex.Add(key);
        keyEngList.Add(eng);
        keyRusList.Add(rus);
    }

    public string Translate(string key)
    {
        return Translate(key, false);
    }

    public string Translate(string key, bool appendPlatformKey)
    {
        if (appendPlatformKey)
            key += game.LocalPlayerService.IsUserInVR ? ":vr" : ":pc";

        int index = keyIndex.IndexOf(key);
        if (index == -1)
            return key;

        if (IsRUS)
            return keyRusList[index];
        return keyEngList[index];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetCardLocal(int cardID, string ruTitle, string ruDesc, string enTitle, string enDesc)
    {
        ruCardTitle[cardID] = ruTitle;
        ruCardDesc[cardID] = ruDesc;
        enCardTitle[cardID] = enTitle;
        enCardDesc[cardID] = enDesc;
    }

    public void GetCardLocal(int cardID, out string title, out string desc)
    {
        if (cardID < 0 || cardID >= ruCardTitle.Length)
        {
            title = "GetCardLocal error!";
            desc = $"Index {cardID} < 0 || >= {ruCardTitle.Length}";
            return;
        }

        if (game.LocalPlayerService.UserLang == UserLangEnum.Rus)
        {
            title = ruCardTitle[cardID];
            desc = ruCardDesc[cardID];
        }
        else
        {
            title = enCardTitle[cardID];
            desc = enCardDesc[cardID];

            // auto fix missing text to rus
            if (title.Length == 0) title = ruCardTitle[cardID];
            if (desc.Length == 0) desc = ruCardDesc[cardID];
        }
    }

    public string GetDeckOfCardsType(DeckOfCardsTypeEnum deck)
    {
        if (IsRUS)
        {
            if (deck == DeckOfCardsTypeEnum.Playable) return "Игровая";
            if (deck == DeckOfCardsTypeEnum.Discard) return "Сброс";
            if (deck == DeckOfCardsTypeEnum.Nursery) return "Питомник";
        }
        else
        {
            if (deck == DeckOfCardsTypeEnum.Playable) return "Playable";
            if (deck == DeckOfCardsTypeEnum.Discard) return "Discard";
            if (deck == DeckOfCardsTypeEnum.Nursery) return "Nursery";
        }
        return deck.ToString();
    }

    public void ApplyTranslate()
    {
        for (int i = 0; i < translateUGUIs.Length; i++)
        {
            var item = translateUGUIs[i];
            item.text = game.Lang.Translate(item.gameObject.name);
        }
    }

}
