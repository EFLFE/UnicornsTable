#if UNITY_EDITOR
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Autogeneration CardBuilder.cs file from json files.
/// </summary>
public class LevelBuilderWindow : EditorWindow
{
    class CardData
    {
        public int TextureIndex;
        public int SpriteRow;
        public int SpriteCol;

        public string CardType;
        public int ExtraCount; // 1 + this value
        public bool IsSuperTpru;
        public bool IsNarwhal;
        public bool HideFor2Players;
        public bool ExtraPack;
        public bool NSFW;

        public string Title_rus;
        public string Desc_rus;
        public string Title_eng;
        public string Desc_eng;

        public string PlayConditions;
        public string Stage1Conditions;
        public string Stage1Play;
        public string Play;
        public string WhenMyUnicornWillBeDestroy;
        public string DestoryedOrSacrifice;
    }

    static readonly string[] defines = new string[]
    {
        // key, value, ...
        "%PenaltyPlay%", "SelectOtherPlayer; Tpru; SendCardToSelectedPlayerStable"
    };

    static readonly string dataDir = Environment.CurrentDirectory + @"\Assets\Script\Editors\data";
    static readonly string outFileCardBulder = Environment.CurrentDirectory + @"\Assets\Script\Cards\CardBuilder.cs";
    static HashSet<string> actionsSet;

    const string T1 = "\t";
    const string T02 = "\t\t";

    [MenuItem("Tools/Build cards")]
    public static void BuildCards()
    {
        string status = "";
        actionsSet = new HashSet<string>(StringComparer.Ordinal);
        try
        {
            var sb = new StringBuilder();
            var dataList = new List<CardData>();
            status = "Reading " + dataDir;
            foreach (var item in Directory.GetFiles(dataDir, "*.json", SearchOption.TopDirectoryOnly))
            {
                status = "Reading file " + item;

                if (Path.GetFileName(item)[0] == '_')
                    continue;

                string txt = File.ReadAllText(item);

                // apply defines
                for (int i = 0; i < defines.Length; i += 2)
                {
                    txt = txt.Replace(defines[i], defines[i + 1]);
                }

                var data = JsonConvert.DeserializeObject<List<CardData>>(txt);
                dataList.AddRange(data);
            }

            int totalCards = 0;
            for (int i = 0; i < dataList.Count; i++)
                totalCards += 1 + dataList[i].ExtraCount;

            status = "Creating CardBuilder file data";
            int buildIndex = 0;

            sb.AppendLine(@"// Auto generated from CardTool.cs
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CardBuilder : UdonSharpBehaviour {
	public const int TOTAL_CARDS = %0;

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
			SendCustomEventDelayedSeconds(""InternalBuild_0"", 1);
	}
".Replace("%0", totalCards.ToString()));
            sb.AppendLine("#region Loading cards");

            for (int i = 0; i < dataList.Count; i++)
            {
                var item = dataList[i];
                for (int count = 0; count <= item.ExtraCount; count++)
                {
                    sb.AppendLine($"{T1}public void InternalBuild_{buildIndex}() {{");
                    sb.AppendLine($"{T02}var obj = Instantiate(game.GameAssets.CardDataObjectPrefab, cardDataTran);");
                    sb.AppendLine($"{T02}var cardDataObject = obj.GetComponent<CardDataObject>();");
                    sb.AppendLine($"{T02}cardDataObject.CardType = CardTypeEnum.{item.CardType};");
                    if (item.IsSuperTpru)
                        sb.AppendLine($"{T02}cardDataObject.IsSuperTpru = true;");
                    if (item.IsNarwhal)
                        sb.AppendLine($"{T02}cardDataObject.IsNarwhal = true;");
                    if (item.HideFor2Players)
                        sb.AppendLine($"{T02}cardDataObject.HideFor2Players = true;");
                    if (item.ExtraPack)
                        sb.AppendLine($"{T02}cardDataObject.ExtraCard = true;");

                    ParseAction(sb, item.Play, "Play");
                    ParseAction(sb, item.Stage1Play, "Stage1Play");
                    ParseAction(sb, item.PlayConditions, "PlayConditions");
                    ParseAction(sb, item.Stage1Conditions, "Stage1Conditions");
                    ParseAction(sb, item.DestoryedOrSacrifice, "DestoryedOrSacrifice");
                    ParseAction(sb, item.WhenMyUnicornWillBeDestroy, "WhenMyUnicornWillBeDestroy");

                    sb.AppendLine();
                    sb.AppendLine($"{T02}obj = Instantiate(game.GameAssets.CardPrefab, poolOfCardsTran);");
                    sb.AppendLine($"{T02}var card = obj.GetComponent<Card>();");
                    sb.AppendLine($"{T02}card.Init(game, id, textureIndex: {item.TextureIndex}, spriteRow: {item.SpriteRow}, spriteCol: {item.SpriteCol}, data: cardDataObject);");
                    sb.AppendLine($"{T02}cards[id] = card;");

                    sb.AppendLine($"{T02}game.Lang.SetCardLocal(cardID: id, ruTitle: \"{item.Title_rus}\", ruDesc: \"{item.Desc_rus}\", enTitle: \"{item.Title_eng}\", enDesc: \"{item.Desc_eng}\");");

                    sb.AppendLine($"{T02}id++;");
                    buildIndex++;
                    sb.AppendLine($"{T02}SendCustomEventDelayedFrames(\"InternalBuild_{buildIndex}\", 1);");
                    sb.AppendLine($"{T1}}}");
                }
                sb.AppendLine();
            }
            sb.AppendLine("#endregion");

            sb.AppendLine($"{T1}public void InternalBuild_{buildIndex}() {{");
            sb.AppendLine($"{T02}GetLoadedCards = cards;");
            sb.AppendLine($"{T02}LoadReady = true;");
            sb.AppendLine($"{T02}game.CardBuilderLoaded();");
            sb.AppendLine($"{T1}}}");

            // action set test method
            sb.AppendLine($"{T1}// Проверка наличия методов из карт действий");
            sb.AppendLine($"{T1}public void InternalActionTest(CardActionSet cas) {{");
            foreach (var item in actionsSet)
            {
                if (!item.Contains('='))
                    sb.AppendLine($"{T02}cas.{item}();");
            }
            sb.AppendLine($"{T1}}}");

            sb.AppendLine("}"); // end class

            status = "Writing CardBuilder";
            File.WriteAllText(outFileCardBulder, sb.ToString());
            sb.Clear();
            Debug.Log("Build card: done");
        }
        catch (Exception ex)
        {
            Debug.LogWarning(status);
            Debug.LogError(ex.ToString());
        }
        actionsSet = null;
    }

    private static string BoolToString(bool value) => value ? "true" : "false";

    private static void ParseAction(StringBuilder sb, string actData, string fieldName)
    {
        string emptyData = $"{T02}cardDataObject.{fieldName} = emptyArray;";

        if (actData == null)
        {
            sb.AppendLine(emptyData);
            return;
        }

        string[] acts = actData.Split(';');
        if (acts.Length == 0 || string.IsNullOrWhiteSpace(acts[0]))
        {
            sb.AppendLine(emptyData);
            return;
        }

        sb.Append($"{T02}cardDataObject.{fieldName} = new string[{acts.Length}]{{");

        foreach (var item in acts)
        {
            var itemTrim = item.Trim();
            actionsSet.Add(itemTrim);
            sb.Append($"\"{itemTrim}\",");
        }

        sb.Remove(sb.Length - 1, 1);
        sb.AppendLine("};");
    }

}

/* json sample
[
    {
        "textureIndex": 0,
        "spriteRow": 0,
        "spriteCol": 0,

        "cardType": "Baby",
        "isSuperTpru": false,
        "isNarwhal": false,
        "hideFor2Players": false,
        "extraPack": false,
        "nsfw": false,

        "PlayConditions": "",
        "Stage1Conditions": "",
        "Stage1Play": "",
        "Play": "",
        "WhenMyUnicornWillBeDestroy": "",
        "DestoryedOrSacrifice": "",

        "title_rus": "",
        "desc_rus": "",

        "title_eng": "",
        "desc_eng": ""
    },
]
*/
#endif