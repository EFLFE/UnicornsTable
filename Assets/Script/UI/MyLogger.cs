using System.Text;
using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MyLogger : UdonSharpBehaviour
{
    const int MAX_LOG_WORD_SIZE = 4_000;

    [SerializeField] TextMeshProUGUI logText;
    [SerializeField] TMP_InputField exportInputField;
    [SerializeField] Scrollbar helpScrollbar;
    [SerializeField] RectTransform helpScrollViewRect;
    [SerializeField] TextMeshProUGUI dynLogText;

    GameController game;
    float helpScrollViewRectSizeDeltaY;
    StringBuilder dynText;
    float timer;

    public void Init(GameController game)
    {
        this.game = game;
        logText.text = "";
        helpScrollViewRectSizeDeltaY = helpScrollViewRect.sizeDelta.y;
        gameObject.SetActive(game.IsLocalMode);
        dynText = new StringBuilder();
        dynLogText.text = "Loading";
    }

    public void ManualUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= 0.5f)
        {
            timer -= 0.5f;
            if (game.Loaded)
            {
                dynText.Clear();

                var owner = Networking.GetOwner(game.NetService.gameObject);
                dynText.AppendLine($"Owner: {owner.displayName} :: {owner.playerId}");

                dynText.AppendLine($"TurnPlayerPlace: {game.SyncedData.GetTurnPlayerPlace}");

                Ext.SetTextFast(dynLogText, dynText.ToString());
            }
        }
    }

    public void Log(string text, LogType logType, bool debug)
    {
        string textTagged = text;

        if (logType == LogType.Warning)
        {
            textTagged = Ext.ColoredText(text, "yellow");
            Debug.LogWarning(textTagged);
        }
        else if (logType == LogType.Error || logType == LogType.Exception)
        {
            textTagged = Ext.ColoredText(text, "red");
            Debug.LogError(textTagged);
            game.Sounds.PlayMetalPipeError();
        }
        else
        {
            if (debug)
            {
                textTagged = Ext.ColoredText(text, "gray");
                Debug.Log(textTagged);
            }
            else
                Debug.Log(text);
        }

        string fullLogText = logText.text + textTagged + "\n";
        if (fullLogText.Length > MAX_LOG_WORD_SIZE)
            fullLogText = fullLogText.Remove(0, MAX_LOG_WORD_SIZE / 10);

        logText.text = fullLogText;
        exportInputField.text = fullLogText;

        if (logType == LogType.Error)
            Ext.SetActiveFast(gameObject, true);

        if (gameObject.activeSelf)
        {
            helpScrollbar.value = 0;
            SendCustomEventDelayedFrames(nameof(InternalForceUpdateLayout), 2);
        }
    }

    public void InternalForceUpdateLayout()
    {
        // заставить ui обновить размер текста для скрола
        helpScrollViewRect.sizeDelta = new Vector2(helpScrollViewRect.sizeDelta.x, helpScrollViewRectSizeDeltaY + Random.Range(0f, 1f));
        helpScrollbar.value = 0;
    }

}
