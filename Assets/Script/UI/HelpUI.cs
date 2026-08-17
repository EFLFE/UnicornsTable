#if false
using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

[System.Obsolete("Replaced by GameOptionsUI")]
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class HelpUI : UdonSharpBehaviour
{
    [SerializeField] GameObject helpHelpTextObj;
    [SerializeField] TextMeshProUGUI mainTextMeshPro;
    [SerializeField] RectTransform scrollViewRect;
    [SerializeField] Scrollbar scrollbar;
    [SerializeField] GameObject categoryButton;
    [SerializeField] Transform leftButtonsContainer;
    [SerializeField] Transform rightButtonsContainer;
    [SerializeField] VRC_Pickup pickup;

    GameController game;
    // parent transfrom
    Vector3 startPos;
    Quaternion startRot;
    GameObjectList createdCatButtonsList;

    float scrollViewRectSizeDeltaY;

    public void Init(GameController game)
    {
        this.game = game;
        startPos = transform.parent.position;
        startRot = transform.parent.rotation;
        createdCatButtonsList = game.ListManager.NewGameObjectList();

        helpHelpTextObj.SetActive(false);
        scrollViewRectSizeDeltaY = scrollViewRect.sizeDelta.y;

        Setup();
        mainTextMeshPro.text = "F1";
        
        categoryButton.SetActive(false);
    }

    public void Setup()
    {
        for (int i = 0; i < createdCatButtonsList.Count; i++)
            Destroy(createdCatButtonsList[i]);
        createdCatButtonsList.Clear();

        if (game.LocalPlayerService.UserLang == UserLangEnum.Rus)
            SetRus();
        else
            SetEng();
    }

    private void SetRus()
    {
        if (game.LocalPlayerService.IsUserInVR)
        {
            mainTextMeshPro.text = "HELP";
            CreateCategory(false, "УПРАВЛЕНИЕ",
                $"- Тригер по карте - выделить.\n\n" +
                $"- Клик по ячейке на столе + в вашей зоне: взять карты в руки.\n\n" +
                $"- Взяв карту в руку можно получить более удобное описание карты.\n\n" +
                $"- Карту можно взять в руку и перетащить в нужное место (в ячейку или колоду). Криво, но ПОКА ЧТО как есть.\n\n" +
                $""
                );
        }
        else
        {
            mainTextMeshPro.text = "F1 - Показать справку";
            CreateCategory(false, "УПРАВЛЕНИЕ",
                $"- Зажать ЛКМ на карте то бы взять карту и увидеть информацию об карте\n\n" +
                $"- Выделить карту под курсором на ПКМ\n\n" +
                $"- Клик ЛКМ по клетке на столе что бы положить выделенные карты на клетку\n\n" +
                $"- Положить карту поверх карты под курсором или в колоду: кнопка {Ext.KeyCodeToString(game.Config.PC_PutCardOverKey)}\n\n" +
                $"- Снять выделение всех карт на кпопку {Ext.KeyCodeToString(game.Config.PC_DeselectAllCards)}\n\n"
                );
        }
        // 2
        CreateCategory(false, "ПОДГОТОВКА К ИГРЕ",
            "<b>ПОДГОТОВКА К ИГРЕ</b>\n\nРаздайте каждому игроку по одной Справочной карте.\n\nКаждому игроку разрешается выбрать своего любимца из стопки карт с Малышами Единорогами и затем поместить ее в свою «Конюшню».\n\nСоставьте колоду из карт с черными рубашками (включая все дополнительные карты, которые вы хотите использовать в игре) и перетасуйте её, затем раздайте каждому игроку по 5 карт.\n\nТот участник, у которого больше всего цветов в одежде, будет Сверх-Единорогом и, следовательно, ходить будет первым!");

        CreateCategory(false, "КАК ИГРАТЬ",
            "<b>КАК ИГРАТЬ</b>\n\nИгроки ходят по часовой стрелке. Каждый ход состоит из четырех фаз:\n\nНачало хода: Если в вашей «Конюшне» есть карта, на которой утверждается следующее «Если эта карта в вашей Конюшне в начале вашего хода, то... », она должна быть приведена в действие сразу, но если вы перешли к фазе «Вытяните карту» без ее использования, то она теряет силу и не используется в течение этого хода.\n\n    <b>Вытяните карту:</b> ВЫТЯНИТЕ одну карту из колоды игральных карт.\n\n    <b>Действуйте:</b> сыграйте одной из карт, которые находятся у вас на руках, или ВЫТЯНИТЕ еще одну дополнительную карту из колоды игральных карт.\n\n    <b>Окончание хода:</b> СБРАСЫВАЙТЕ КАРТЫ до тех пор, пока количество карт у вас на руках не станет меньше установленного ограничения - 7 карт (если иное не определено).");

        CreateCategory(false, "ТЕРМИНЫ",
            "ТЕРМИНЫ\n\nНиже приведен список определенных терминов, которые необходимо знать во время игры:\n\nТермины, обозначающие расположение карт:\n\nКонюшня: место, где вы играете картами с Единорогами, Усиливающими и Ослабляющими картами.\n\nПитомник: место, где хранятся карты с Малышами Единорогами, исключая те, которые находятся в «Конюшне» каждого игрока.\n\nКолода игральных карт: стопка карт с черной рубашкой, из которой игроки ВЫТЯГИВАЮТ себе карты в течение игры. Колода может включать черно-рубашечные карты из других дополнений к игре.\n\nКолода Сброса: стопка карт с черной рубашкой, которые были пожертвованы, уничтожены или сброшены во время игры. Кроме того, некоторые карточные эффекты требуют перевода карт в колоду Сброса.\n\nТермины, обозначающие действия:\n\nПОЖЕРТВУЙТЕ: Возьмите карту из своей «Конюшни» и отправьте ее в колоду Сброса.\n\nУНИЧТОЖЬТЕ: Возьмите карту из «Конюшни» любого игрока и отправьте ее в колоду Сброса.\n\nУКРАДИТЕ: Переместите одну карту из «Конюшни» любого игрока в свою «Конюшню».\n\nСБРОСЬТЕ: Отправьте карту с рук в колоду Сброса.\n\nВЫТЯНИТЕ: Вытяните карту с верхушки колоды игральных карт и добавьте ее к своим картам на руках.");

        CreateCategory(false, "ВИДЫ КАРТ",
            "ВИДЫ КАРТ\n\nВ игре есть 5 видов карт.\n\nМгновенные карты могут быть сыграны в любое время и любым игроком (если иное не установлено). Если Мгновенная карта сыграна в ответ на вашу карту, вы можете ответить вашей Мгновенной картой (несмотря на то, что вы уже завершили третью фазу вашего хода).\n\nЛюбое количество Мгновенных карт может быть задействовано в течение одного хода.\n\nУсиливающие карты производят положительный эффект. Вы можете играть Усиливающими картами в любой Конюшне любого игрока.\n\nУсиливающие карты в вашей Конюшне действуют только в ней (если иное не оговорено).\n\nОслабляющие карты производят негативный эффект. Вы можете играть Ослабляющими картами в любой Конюшне любого игрока.\n\nОслабляющие карты в вашей Конюшне действуют только в ней (если иное не оговорено).\n\nМагические карты производят единовременный эффект. Когда вы играете Магической картой, она сразу проявляет свою силу, а затем отправляется в колоду Сброса.\n\nКарты с Единорогами. Вы можете играть картами с Единорогами в любой Конюшне у любого игрока. Всего есть три подвида карт с Единорогами:\n\nКарты с Малышами Единорогами это те карты с Единорогами, которые помещаются в вашу Конюшню из Питомника. Они никогда не добавляются в колоду игральных карт, в карты, которые на руках у игроков, или в колоду Сброса.\n\nКарты с Обычными Единорогами - это те карты, которые не производят никакого эффекта, но могут занять особое местечко в вашем сердце.\n\nКарты с Магическими Единорогами - это те карты с Единорогами, которые проявляют эффекты. Некоторые эффекты являются инициированными, а некоторые постоянными.");

        // 1
        CreateCategory(true, "ОСОБЕНОСТИ",
            "ОСОБЕНОСТИ\n\nТретья фаза «Действуйте»:\n\nВо время третьей фазы вы можете совершить одно из следующих действий:\n\n- Сыграть усиливающей картой - Сыграть Ослабляющей картой - Сыграть Магической картой - Сыграть картой с Единорогом\n\nИЛИ ВЫТЯНУТЬ еще одну карту\n\nКонюшни и Эффекты\n\nКарты с Единорогами, Усиливающие карты и Ослабляющие карты не имеют никакого эффекта, пока они находятся среди тех карт, которые у вас на руках. Их эффекты активизируются только тогда, когда они находятся в вашей Конюшне.\n\nИнициированные и Постоянные Эффекты Некоторые эффекты инициируются только при определенных условиях. Инициированные эффекты всегда предваряются такими словами, как «если» или «когда».\n\nНекоторые инициированные эффекты являются обязательными для выполнения (например «Если эта карта находится в вашей Конюшне в начале вашего хода, СБРОСЬТЕ 1 карту»), в то время как другие карты предоставляют выбор (опциональные эффекты), например: «если эта карта находится в вашей Конюшне в начале вашего хода, вы можете УКРАСТЬ 1 карту с Единорогом».\n\nЛюбой эффект на Усиливающей карте, Ослабляющей карте или карте с Единорогом, который не является инициированным эффектом, может считаться постоянным эффектом. Постоянный карточный эффект является действующим до тех пор, пока данная карта находится в Конюшне (если иное не оговорено).\n\nОпределение мишени\n\nВ картах используется специальная терминология по отношению к игрокам:\n\nТермин \"Любой игрок\" относится к любому одному игроку, включая вас.\n\nТермин \"Любой другой игрок\" относится к любому одному игроку, исключая вас.\n\nТермин \"Каждый игрок\" относится ко всем игрокам, включая вас.\n\nТермин \"Каждый другой игрок\" относится ко всем игрокам, исключая вас.\n\nТермин \"Любое количество игроков\"\" имеет отношение к количеству игроков выбранных вами, исключая вас.\n\nПоследовательность решения задач: Цепочка Эффектов\n\nИногда эффект одной карты инициирует эффект другой карты. Когда такое происходит, каждый эффект считается отдельным звеном в цепи. Прежде чем перейти к следующему звену в цепочке, вы должны решить задачу первого звена. Все звенья в цепочке должны быть решены до продолжения игры.\n\nИногда многочисленные эффекты можно инициировать одновременно, например, во время первой фазы «Начало Хода», и они будут считаться одним звеном в цепи эффектов. Любая мишень этих эффектов должна быть выбрана до того, как данное звено в цепи эффектов будет решено. Если какой-либо из этих эффектов инициирует эффект другой карты, то к цепи эффектов добавляется еще одно звено.\n\nЕсли многочисленные инициированные эффекты требуют мишень, то одна и та же карта не может быть выбрана в одном и том же звене. Если у игрока недостаточно карт для выбора его как мишени, то вы можете инициировать столько эффектов, сколько у вас имеется на выбор. Вы сначала должны выбрать мишени для обязательных эффектов перед выбором мишеней для опциональных эффектов.\n\n<b>Карточные эффекты с многократными действиями</b>\n\nКогда эффект карты требует многократных действий, то перечисление этих действий иногда разделяется союзом «и», наречием «затем» или условием «если вы сделаете». Когда применяете эффекты карт, всегда выполняйте многократные действия в том порядке, в котором они перечисляются на карте.\n\nЕсли на карте написано «и», тогда вы должны выполнить оба действия.\n\nЕсли на карте написано «затем», то вы можете исполнить второе действие только в том случае, если успешно исполнили первое.\n\nЕсли на карте написано «если вы сделаете», то выполняйте второе действие только в том случае, если вы выбрали для исполнения первое действие.\n\n<b>Невозможные действия:</b>\n\nЕсли у вас на руках есть карта, которая требует выполнения неосуществимого действия, то вы можете не играть ее. Однако иногда эффект карты в вашей конюшне или карты, сыгранной другим игроком, может потребовать от вас выполнить невозможное действие. Если так случилось, игнорируйте это действие. Ниже приведены некоторые из невозможных действий:\n\n<b>\n\n    СБРОСЬТЕ карту, когда у вас нет карт на руках\n\n    ПОЖЕРТВУЙТЕ карту, когда у вас нет карт в Конюшне\n\n    ПОЖЕРТВУЙТЕ карту, которая не может быть пожертвована\n\nИграйте картой / Поместите карту в свою Конюшню\n\n</b>\n\n\"Играйте картой\" относится к тому, что вы можете сыграть одной из карт, которые находятся у вас на руках во время фазы \"Действуйте» или сыграть Мгновенной картой, которая может быть сыграна в любое время вне вашего хода. Если вы положили (помещаете) карту прямо в вашу Конюшню, вы не «играете» этой картой. Это означает, что любая карта, помещенная сразу в вашу Конюшню, не может быть остановлена Мгновенной картой.\n\n<b>Иммунитет</b>\n\nКарты могут быть «подвержены воздействию» прямо или косвенно. Некоторые карты определяют, что они не могут быть подвержены воздействию по определенным причинам. Прямые эффекты выбирают карту индивидуально или как часть группы. Если на карте указано следующее: «эта карта не может быть подвержена эффектам карт», то это означает, что она неуязвима как к прямым, так и косвенным эффектам.\n\n<b>Вытяните / Выберете\n\n</b>\n\nКогда вы «вытягиваете» карту, то вы должны сделать это наугад. Когда вы «выбираете» карту, то вы можете сравнить все варианты и выбрать ту, которая вам больше всего нужна.\n\n<b>Поиск карт</b>\n\nНекоторые эффекты карт позволяют вам искать карту в колоде Сброса (к примеру, если вам попалась карта, утверждающая следующее «Когда эта карта кладется в вашу Конюшню, вы можете поискать Ослабляющую карту в колоде игральных карт и добавить ее к тем, которые у вас на руках»). Как только вы нашли эту карту, вы должны показать ее каждому игроку до добавления к тем картам, которые у вас на руках.");

        // 2
        CreateCategory(true, "КАК ВЫИГРАТЬ",
            "<b>КАК ВЫИГРАТЬ</b>\n\nПервый, кто наберет требуемое количество Единорогов в своей Конюшне, тот и выиграет. Каждая карта Единорог считается за одного Единорога (если иное не оговорено). Если игрок набирает требуемое количество Единорогов, в то время пока цепь эффектов активна, этот игрок не может быть объявлен победителем до тех пор, пока все звенья в цепи не будут решены.\n\n    При участии 2*-5 игроков, чтобы выиграть, нужно\n\n    собрать 7 Единорогов\n\n    При участии 6-8 игроков, чтобы выиграть, нужно\n\n    собрать 6 Единорогов\n\nЕсли в колоде заканчиваются карты до того, как кто-либо из игроков наберет требуемое количество Единорогов в своей Конюшне, то победителем считается игрок с самым большим количеством Единорогов.\n\nЕсли у двух игроков и более одинаковое количество Единорогов в их Конюшнях, то каждый игрок, который сыграл вничью, должен подсчитать количество букв в названии всех карт с Единорогами, которые находятся у него в Конюшне. Игрок с наибольшим количеством букв выигрывает. Если оба или более игроков сравняли счеты в количестве Единорогов и букв, то в таком случае нет победителя - все проиграли.");
        // 3
        CreateCategory(true, "ОБ ИГРЕ",
            "\"Неудержимые единорожки\" - это настольная игра о мифических существах, которые будут сражаться между собой под вашим контролем. Используйте уникальную силу каждого из них и устройте настоящую резню. Для победы в игре вам нужно собрать армию из 7 разных единорогов быстрее всех.\n\nПроцесс игры\n\n- Вначале хода берем новые карты;\n\n- Играем эти карты или карты из руки;\n\n- Передаем ход следующему.\n\nКому подойдет игра?\n\n- Правила очень простые - игра подойдет как для детей, так и для взрослых;\n\n- Есть специальные правила для игры вдвоем;\n\n- Любителям милых изображений и существ будут по душе иллюстрации единорожков.");
        // 4
        CreateCategory(true, "ОБ МИРЕ",
            "Задача автора мира (EFLFE) была сделать возможность играть в игру \"Неудержимые единорожки\" как в настольную игру, более менее удобную для vrchat. Управление картами, колодой, зонами игрока и сетевой код - минимальная и основная логика игры. Все остальное остается на волю игроков, ибо ставить игру на заскриптованные рельсы очень ОЧЕНЬ сложно (для врчата и его U#).\n\nЕсли в мир будут часто играть другие люди то, возможно, будет повод добавить новые карты (а их много) да и сам мир улучшить.");
        // 5 (x button?)
        //CreateCategory(true, "",
        //    "");
    }

    private void SetEng()
    {
        if (game.LocalPlayerService.IsUserInVR)
        {
            mainTextMeshPro.text = "";
            CreateCategory(false, "INPUT",
                $"- Trigger on card to select.\n\n" +
                $"- Click on a cell on the table within your area: pick up the cards.\n\n" +
                $"- If you hold the map in your hand, you can get a clearer view of it.\n\n" +
                $"- You can pick up a card and drag it to the desired location (slot or deck). It's a bit clunky, but that's how it is for now.\n\n" +
                $""
                );
        }
        else
        {
            mainTextMeshPro.text = "F1 - Show help";
            CreateCategory(false, "INPUT",
                $"- Click and hold the left mouse button on the map to select it and view information about it\n\n" +
                $"- Right-click to select the map under the cursor\n\n" +
                $"- Left-click on a cell on the table to place the selected cards in that cell\n\n" +
                $"- Place the card on top of the card under the cursor or in the deck: button {Ext.KeyCodeToString(game.Config.PC_PutCardOverKey)}\n\n" +
                $"- Deselect all cards by pressing the key: {Ext.KeyCodeToString(game.Config.PC_DeselectAllCards)}\n\n"
                );
        }
        // 2
        CreateCategory(false, "PREPARING",
        "<b>PREPARING FOR THE GAME</b>\n\nDeal one Reference Card to each player.\n\nEach player may choose their favorite card from the pile of Baby Unicorn cards and then place it in their “Stable.”\n\nAssemble a deck of cards with black backs (including any additional cards you wish to use in the game), shuffle it, and then deal 5 cards to each player.\n\nThe participant with the most flowers in their outfit will be the Super Unicorn and, therefore, will go first!");
        // 3
        CreateCategory(false, "HOW TO PLAY",
            "<b>HOW TO PLAY</b>\n\nPlayers take turns in clockwise order. Each turn consists of four phases:\n\nStart of Turn: If there is a card in your “Stable” that states, “If this card is in your Stable at the start of your turn, then...”, it must be activated immediately; however, if you proceed to the “Draw a Card” phase without using it, it becomes invalid and cannot be used during that turn.\n\n    <b>Draw card:</b> Draw one card from the deck of playing cards.\n\n    <b>Action:</b> Play one of the cards in your hand, or DRAW another card from the deck.\n\n    <b>End of the move:</b> SACRIFICE OF CARDS until the number of cards in your hand falls below the set limit of 7 cards (unless otherwise specified).");
        // 4
        CreateCategory(false, "TERMS",
            "TERMS\n\nBelow is a list of key terms you need to know while playing:\n\nTerms describing the orientation of cards:\n\nThe Stable: a place where you play cards with Unicorns, Buff cards, and Debuff cards.\n\nThe Nursery: a place where Baby Unicorn cards are stored, excluding those in each player's “Stable.”\n\nThe deck: a stack of black-backed cards from which players DRAW cards throughout the game. The deck may include black-backed cards from other game expansions.\n\nDiscard Pile: A stack of cards with black backs that have been sacrificed, destroyed, or discarded during the game. Additionally, some card effects require cards to be moved to the Discard Pile.\n\nTerms denoting actions:\n\nSACRIFICE: Take a card from your “Stable” and send it to the Discard pile.\n\nDESTROY: Take a card from any player's “Stable” and send it to the Discard pile.\n\nSTEAL: Move one card from any player's “Stable” to your “Stable.”\n\nSACRIFICE OF: Send the card from your hand to the Discard pile.\n\nDRAW: Draw a card from the top of the deck and add it to your hand.");
        // 5
        CreateCategory(false, "TYPES OF CARDS",
            "TYPES OF CARDS\n\nThere are 5 types of cards in the game.\n\nInstant cards can be cast at any time by any player (unless otherwise specified). If an Instant card is cast in response to your card, you may respond with your own Instant card (even if you have already completed the third step of your turn).\n\nAny number of Instant cards may be played during a single turn.\n\nBoost cards have a positive effect. You can play Boost cards in any player's Stable.\n\nBoost cards in your Stable are only active within the Stable (unless otherwise specified).\n\nWeakening cards have a negative effect. You can play Weakening cards in any player's Stable.\n\nWeakening cards in your Stable only take effect within the Stable (unless otherwise specified).\n\nMagic cards have a one-time effect. When you play a Magic card, it takes effect immediately and is then sent to the Discard pile.\n\nUnicorn Cards. You can play Unicorn Cards at any Stable owned by any player. There are three types of Unicorn Cards in total:\n\nBaby Unicorn cards are the Unicorn cards that are placed in your Stable from the Nursery. They are never added to the playing deck, the cards in players’ hands, or the Discard pile.\n\nCards featuring Common Unicorns are those that don’t have any special effects, but might just hold a special place in your heart.\n\nMagic Unicorn Cards are those Unicorn cards that have effects. Some effects are triggered, while others are persistent.");

        // 1
        CreateCategory(true, "FEATURES",
            "FEATURES\n\nPhase Three: “Action”:\n\nDuring the third phase, you can do one of the following:\n\n- Play a buff card \n\n- Play a debuff card \n\n- Play a magic card \n\n- Play a unicorn card\n\nOR DRAW another card\n\nStables and Effects\n\nUnicorn cards, Buff cards, and Debuff cards have no effect while they are in your hand. Their effects only take effect when they are in your Stable.\n\nTriggered and Permanent Effects Some effects are triggered only under certain conditions. Triggered effects are always introduced by words such as “if” or “when.”\n\nSome triggered effects are mandatory (for example, “If this card is in your Stable at the start of your turn, DISCARD 1 card”), while other cards offer a choice (optional effects), such as: “If this card is in your Stable at the start of your turn, you may STEAL 1 card with the Unicorn.”\n\nAny effect on a Buff Card, Debuff Card, or Unicorn Card that is not a triggered effect may be considered a persistent effect. A persistent card effect remains active as long as the card is in the Stable (unless otherwise specified).\n\nTarget identification\n\nThe cards use specific terminology to refer to the players:\n\nTerm \"Any player\" applies to any single player, including you.\n\nTerm \"Any other player\" refers to any single player other than you.\n\nTerm \"Every player\" applies to all players, including you.\n\nTerm \"Every other player\" applies to all players except you.\n\nTerm \"Any number of players\" depends on the number of players you have selected, excluding yourself.\n\nProblem-solving sequence: Chain of Effects\n\nSometimes the effect of one card triggers the effect of another card. When this happens, each effect is considered a separate link in a chain. Before moving on to the next link in the chain, you must resolve the first link. All links in the chain must be resolved before play continues.\n\nSometimes multiple effects can be triggered simultaneously—for example, during the first phase of the “Start of Turn”—and they will be treated as a single link in the chain of effects. Any target for these effects must be chosen before that link in the chain of effects is resolved. If any of these effects triggers another card’s effect, another link is added to the chain of effects.\n\nIf multiple triggered effects require a target, the same card cannot be chosen as a target within the same chain. If a player does not have enough cards to choose as targets, you may trigger as many effects as you have available to choose from. You must first choose targets for mandatory effects before choosing targets for optional effects.\n\n<b>Card tricks with multiple effects</b>\n\nWhen a card's effect requires multiple actions, the list of those actions is sometimes separated by the conjunction “and,” the adverb “then,” or the condition “if you do.” When applying card effects, always perform the multiple actions in the order in which they are listed on the card.\n\nIf the card says “and,” then you must do both actions.\n\nIf the card says “then,” you may perform the second action only if you have successfully completed the first one.\n\nIf the card says “if you do,” then perform the second action only if you have chosen to perform the first action.\n\n<b>Impossible actions:</b>\n\nIf you have a card in your hand that requires you to perform an impossible action, you may choose not to play it. However, sometimes the effect of a card in your stable or a card played by another player may require you to perform an impossible action. If this happens, simply ignore that action. Below are some examples of impossible actions:\n\n<b>\n\n    Discard a card when you have no cards in your hand\n\n    SACRIFICE OF a card when you have no cards in your Stable\n\n    SACRIFICE a card that cannot be sacrificed\n\nPlay the card / Place the card in your Stable\n\n</b>\n\n“Play your card” refers to playing one of the cards in your hand during the “Act” phase or playing an Instant card, which can be played at any time outside of your turn. If you put (place) a card directly into your Stable, you are not “playing” that card. This means that any card placed directly into your Stable cannot be stopped by an Instant card.\n\n<b>Immunity</b>\n\nCards can be “affected” directly or indirectly. Some cards specify that they cannot be affected for certain reasons. Direct effects target a card individually or as part of a group. If a card states, “This card cannot be affected by card effects,” it means that it is immune to both direct and indirect effects.\n\n<b>Draw / Select\n\n</b>\n\nWhen you “draw” a card, you should do so at random. When you “choose” a card, you can compare all the options and pick the one that best suits your needs.\n\n<b>Search for maps</b>\n\nSome card effects allow you to search the Discard Pile for a card (for example, if you draw a card that states: “When this card is placed in your Stable, you may search the deck for a Weakening card and add it to your hand”). Once you have found that card, you must show it to every player before adding it to the cards in your hand.");
        // 2
        CreateCategory(true, "HOW TO WIN",
            "<b>HOW TO WIN</b>\n\nThe first player to collect the required number of Unicorns in their Stable wins. Each Unicorn card counts as one Unicorn (unless otherwise specified). If a player collects the required number of Unicorns while the chain of effects is active, that player cannot be declared the winner until all links in the chain have been resolved.\n\n    With 2 to 5 players, to win, you need to\n\n    Collect 7 Unicorns\n\n    With 6–8 players, to win, you need to\n\n    Collect 6 Unicorns\n\nIf the deck runs out of cards before any player has collected the required number of Unicorns in their Stable, the player with the most Unicorns is declared the winner.\n\nIf two or more players have the same number of Unicorns in their Stables, each player who tied must count the number of letters in the names of all the Unicorn cards in their Stable. The player with the most letters wins. If two or more players are tied in both the number of Unicorns and the number of letters, there is no winner—everyone loses.");
        // 3
        CreateCategory(true, "ABOUT THE GAME",
            "\"Unstable Unicorns\" - is a board game featuring mythical creatures that will battle each other under your command. Use each creature’s unique power to unleash a veritable bloodbath. To win the game, you must be the first to assemble an army of 7 different unicorns.\n\nGameplay\n\n- At the start of the turn, we draw new cards;\n\n- Do we play these cards or the cards in our hand?;\n\n- We'll pass the baton to the next person.\n\nWho is this game for?\n\n- The rules are very simple - the game is suitable for both children and adults;\n\n- There are special rules for playing with two players;\n\n- Fans of cute images and creatures will love these illustrations of unicorns.");
        // 4
        CreateCategory(true, "ABOUT WORLD",
            "The goal of the game’s creator (EFLFE) was to make it possible to play “Unstable Unicorns” as a board game that’s more or less compatible with VRChat. Managing cards, the deck, player zones, and the network code—these are the minimal and core mechanics of the game. Everything else is left up to the players, because putting the game on a scripted track is VERY, VERY difficult (for VRChat and its U#).\n\nIf other people start playing the game more often, that might be a good reason to add new maps (and there are plenty of them) and improve the game itself.\n\nThis is an amateur translation and may contain errors.");
        // 5 (x button?)
        //CreateCategory(true, "",
        //    "");
    }

    private void CreateCategory(bool onRight, string titleRu, string contentRu)
    {
        var obj = Instantiate(categoryButton, onRight ? rightButtonsContainer : leftButtonsContainer);
        var cat = obj.GetComponent<HelpCategoryButton>();
        cat.Init(this, titleRu, contentRu);
        obj.SetActive(true);
        createdCatButtonsList.Add(obj);
    }

    public void SetText(HelpCategoryButton sender)
    {
        mainTextMeshPro.text = sender.ContentRu;
        scrollbar.value = 1;
        SendCustomEventDelayedFrames(nameof(InternalForceUpdateLayout), 2);
        game.Sounds.PlayUiClick(transform.position);
    }

    public void InternalForceUpdateLayout()
    {
        // заставить ui обновить размер текста для скрола
        scrollViewRect.sizeDelta = new Vector2(scrollViewRect.sizeDelta.x, scrollViewRectSizeDeltaY + Random.Range(0f, 1f));
        scrollbar.value = 1;
    }

    public void CloseClick()
    {
        if (game == null) return;

        if (pickup != null)
            pickup.Drop();
        transform.parent.SetPositionAndRotation(startPos, startRot);
        mainTextMeshPro.text = "F1";
    }

}
#endif