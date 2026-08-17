using System.Runtime.CompilerServices;
using TMPro;
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Ext : UdonSharpBehaviour
{
    public static GameObject[] GetAllChildGameObjects(Transform transform)
    {
        var array = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
            array[i] = transform.GetChild(i).gameObject;
        return array;
    }

    public static void RemoveAllChildGameObjects(Transform transform, int startOffset = 0, bool detach = false)
    {
        if (transform == null)
            return;

        for (int i = transform.childCount - 1; i >= startOffset; --i)
        {
            var child = transform.GetChild(i).gameObject;
            Destroy(child);
        }

        if (detach)
            transform.DetachChildren();
    }

    public static void LogGray(string text)
    {
        Debug.Log($"<color=#666>{text}</color>");
    }

    /// <summary> Insert text into color tag. Color: name or #rrggbbaa. </summary>
    public static string ColoredText(string text, string color)
    {
        // https://docs.unity3d.com/2019.1/Documentation/Manual/StyledText.html#ColorTag
        return $"<color={color}>{text}</color>";
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetActiveFast(GameObject gameObject, bool state)
    {
        if (gameObject != null && gameObject.activeSelf != state)
            gameObject.SetActive(state);
    }

    public static void SetTextFast(TextMeshPro tmp, string text)
    {
        if (tmp.text != text)
            tmp.text = text;
    }

    public static void SetTextFast(TextMeshProUGUI tmp, string text)
    {
        if (tmp.text != text)
            tmp.text = text;
    }

    /// <summary>
    /// Do Physics.RaycastNonAlloc and return index of nearest point from results (owerrise -1).
    /// </summary>
    public static int Raycast(Vector3 startPos, Vector3 direction, RaycastHit[] results, float maxDistance, int layer = -5)
    {
        int minIndex = -1;
        int hits = Physics.RaycastNonAlloc(startPos, direction, results, maxDistance, layer);

        if (hits > 0)
        {
            float minDist = maxDistance;
            for (int i = 0; i < hits; i++)
            {
                float d = results[i].distance;
                if (minDist > d)
                {
                    minDist = d;
                    minIndex = i;
                }
            }
        }
        return minIndex;
    }

    public static void ExtractMyInteractObject(MyInteractObject mio, out Card card, out CardCell cell, out DeckOfCards deck, out PlayerCardsZone zone)
    {
        cell = mio.GetComponent<CardCell>();
        deck = mio.GetComponent<DeckOfCards>();
        zone = mio.GetComponent<PlayerCardsZone>();
        card = mio.GetComponent<Card>();
    }

    public static string DeckOfCardsTypeEnumToString(DeckOfCardsTypeEnum deck)
    {
        if (deck == DeckOfCardsTypeEnum.Playable) return "Playable";
        if (deck == DeckOfCardsTypeEnum.Discard) return "Discard";
        if (deck == DeckOfCardsTypeEnum.Nursery) return "Nursery";
        return deck.ToString();
    }

    public static string GameStageEnumToString(GameStageEnum gameStage)
    {
        if (gameStage == GameStageEnum.NotStarted) return "NotStarted";
        if (gameStage == GameStageEnum.EndGame) return "EndGame";
        if (gameStage == GameStageEnum.Stage1) return "Stage1";
        if (gameStage == GameStageEnum.Stage2) return "Stage2";
        if (gameStage == GameStageEnum.Stage3) return "Stage3";
        return gameStage.ToString();
    }

    public static string KeyCodeToString(KeyCode keyCode)
    {
        // я люблю udon# (обожаю)
        if (keyCode == KeyCode.None) return "None";
        if (keyCode == KeyCode.Backspace) return "Backspace";
        if (keyCode == KeyCode.Tab) return "Tab";
        if (keyCode == KeyCode.Clear) return "Clear";
        if (keyCode == KeyCode.Return) return "Return";
        if (keyCode == KeyCode.Pause) return "Pause";
        if (keyCode == KeyCode.Escape) return "Escape";
        if (keyCode == KeyCode.Space) return "Space";
        if (keyCode == KeyCode.Exclaim) return "Exclaim";
        if (keyCode == KeyCode.DoubleQuote) return "DoubleQuote";
        if (keyCode == KeyCode.Hash) return "Hash";
        if (keyCode == KeyCode.Dollar) return "Dollar";
        if (keyCode == KeyCode.Percent) return "Percent";
        if (keyCode == KeyCode.Ampersand) return "Ampersand";
        if (keyCode == KeyCode.Quote) return "Quote";
        if (keyCode == KeyCode.LeftParen) return "LeftParen";
        if (keyCode == KeyCode.RightParen) return "RightParen";
        if (keyCode == KeyCode.Asterisk) return "Asterisk";
        if (keyCode == KeyCode.Plus) return "Plus";
        if (keyCode == KeyCode.Comma) return "Comma";
        if (keyCode == KeyCode.Minus) return "Minus";
        if (keyCode == KeyCode.Period) return "Period";
        if (keyCode == KeyCode.Slash) return "Slash";
        if (keyCode == KeyCode.Alpha0) return "Alpha0";
        if (keyCode == KeyCode.Alpha1) return "Alpha1";
        if (keyCode == KeyCode.Alpha2) return "Alpha2";
        if (keyCode == KeyCode.Alpha3) return "Alpha3";
        if (keyCode == KeyCode.Alpha4) return "Alpha4";
        if (keyCode == KeyCode.Alpha5) return "Alpha5";
        if (keyCode == KeyCode.Alpha6) return "Alpha6";
        if (keyCode == KeyCode.Alpha7) return "Alpha7";
        if (keyCode == KeyCode.Alpha8) return "Alpha8";
        if (keyCode == KeyCode.Alpha9) return "Alpha9";
        if (keyCode == KeyCode.Colon) return "Colon";
        if (keyCode == KeyCode.Semicolon) return "Semicolon";
        if (keyCode == KeyCode.Less) return "Less";
        if (keyCode == KeyCode.Equals) return "Equals";
        if (keyCode == KeyCode.Greater) return "Greater";
        if (keyCode == KeyCode.Question) return "Question";
        if (keyCode == KeyCode.At) return "At";
        if (keyCode == KeyCode.LeftBracket) return "LeftBracket";
        if (keyCode == KeyCode.Backslash) return "Backslash";
        if (keyCode == KeyCode.RightBracket) return "RightBracket";
        if (keyCode == KeyCode.Caret) return "Caret";
        if (keyCode == KeyCode.Underscore) return "Underscore";
        if (keyCode == KeyCode.BackQuote) return "BackQuote";
        if (keyCode == KeyCode.A) return "A";
        if (keyCode == KeyCode.B) return "B";
        if (keyCode == KeyCode.C) return "C";
        if (keyCode == KeyCode.D) return "D";
        if (keyCode == KeyCode.E) return "E";
        if (keyCode == KeyCode.F) return "F";
        if (keyCode == KeyCode.G) return "G";
        if (keyCode == KeyCode.H) return "H";
        if (keyCode == KeyCode.I) return "I";
        if (keyCode == KeyCode.J) return "J";
        if (keyCode == KeyCode.K) return "K";
        if (keyCode == KeyCode.L) return "L";
        if (keyCode == KeyCode.M) return "M";
        if (keyCode == KeyCode.N) return "N";
        if (keyCode == KeyCode.O) return "O";
        if (keyCode == KeyCode.P) return "P";
        if (keyCode == KeyCode.Q) return "Q";
        if (keyCode == KeyCode.R) return "R";
        if (keyCode == KeyCode.S) return "S";
        if (keyCode == KeyCode.T) return "T";
        if (keyCode == KeyCode.U) return "U";
        if (keyCode == KeyCode.V) return "V";
        if (keyCode == KeyCode.W) return "W";
        if (keyCode == KeyCode.X) return "X";
        if (keyCode == KeyCode.Y) return "Y";
        if (keyCode == KeyCode.Z) return "Z";
        if (keyCode == KeyCode.LeftCurlyBracket) return "LeftCurlyBracket";
        if (keyCode == KeyCode.Pipe) return "Pipe";
        if (keyCode == KeyCode.RightCurlyBracket) return "RightCurlyBracket";
        if (keyCode == KeyCode.Tilde) return "Tilde";
        if (keyCode == KeyCode.Delete) return "Delete";
        if (keyCode == KeyCode.Keypad0) return "Keypad0";
        if (keyCode == KeyCode.Keypad1) return "Keypad1";
        if (keyCode == KeyCode.Keypad2) return "Keypad2";
        if (keyCode == KeyCode.Keypad3) return "Keypad3";
        if (keyCode == KeyCode.Keypad4) return "Keypad4";
        if (keyCode == KeyCode.Keypad5) return "Keypad5";
        if (keyCode == KeyCode.Keypad6) return "Keypad6";
        if (keyCode == KeyCode.Keypad7) return "Keypad7";
        if (keyCode == KeyCode.Keypad8) return "Keypad8";
        if (keyCode == KeyCode.Keypad9) return "Keypad9";
        if (keyCode == KeyCode.KeypadPeriod) return "KeypadPeriod";
        if (keyCode == KeyCode.KeypadDivide) return "KeypadDivide";
        if (keyCode == KeyCode.KeypadMultiply) return "KeypadMultiply";
        if (keyCode == KeyCode.KeypadMinus) return "KeypadMinus";
        if (keyCode == KeyCode.KeypadPlus) return "KeypadPlus";
        if (keyCode == KeyCode.KeypadEnter) return "KeypadEnter";
        if (keyCode == KeyCode.KeypadEquals) return "KeypadEquals";
        if (keyCode == KeyCode.UpArrow) return "UpArrow";
        if (keyCode == KeyCode.DownArrow) return "DownArrow";
        if (keyCode == KeyCode.RightArrow) return "RightArrow";
        if (keyCode == KeyCode.LeftArrow) return "LeftArrow";
        if (keyCode == KeyCode.Insert) return "Insert";
        if (keyCode == KeyCode.Home) return "Home";
        if (keyCode == KeyCode.End) return "End";
        if (keyCode == KeyCode.PageUp) return "PageUp";
        if (keyCode == KeyCode.PageDown) return "PageDown";
        if (keyCode == KeyCode.F1) return "F1";
        if (keyCode == KeyCode.F2) return "F2";
        if (keyCode == KeyCode.F3) return "F3";
        if (keyCode == KeyCode.F4) return "F4";
        if (keyCode == KeyCode.F5) return "F5";
        if (keyCode == KeyCode.F6) return "F6";
        if (keyCode == KeyCode.F7) return "F7";
        if (keyCode == KeyCode.F8) return "F8";
        if (keyCode == KeyCode.F9) return "F9";
        if (keyCode == KeyCode.F10) return "F10";
        if (keyCode == KeyCode.F11) return "F11";
        if (keyCode == KeyCode.F12) return "F12";
        if (keyCode == KeyCode.F13) return "F13";
        if (keyCode == KeyCode.F14) return "F14";
        if (keyCode == KeyCode.F15) return "F15";
        if (keyCode == KeyCode.Numlock) return "Numlock";
        if (keyCode == KeyCode.CapsLock) return "CapsLock";
        if (keyCode == KeyCode.ScrollLock) return "ScrollLock";
        if (keyCode == KeyCode.RightShift) return "RightShift";
        if (keyCode == KeyCode.LeftShift) return "LeftShift";
        if (keyCode == KeyCode.RightControl) return "RightControl";
        if (keyCode == KeyCode.LeftControl) return "LeftControl";
        if (keyCode == KeyCode.RightAlt) return "RightAlt";
        if (keyCode == KeyCode.LeftAlt) return "LeftAlt";
        if (keyCode == KeyCode.RightMeta) return "RightMeta";
        if (keyCode == KeyCode.RightCommand) return "RightCommand";
        if (keyCode == KeyCode.RightApple) return "RightApple";
        if (keyCode == KeyCode.LeftMeta) return "LeftMeta";
        if (keyCode == KeyCode.LeftCommand) return "LeftCommand";
        if (keyCode == KeyCode.LeftApple) return "LeftApple";
        if (keyCode == KeyCode.LeftWindows) return "LeftWindows";
        if (keyCode == KeyCode.RightWindows) return "RightWindows";
        if (keyCode == KeyCode.AltGr) return "AltGr";
        if (keyCode == KeyCode.Help) return "Help";
        if (keyCode == KeyCode.Print) return "Print";
        if (keyCode == KeyCode.SysReq) return "SysReq";
        if (keyCode == KeyCode.Break) return "Break";
        if (keyCode == KeyCode.Menu) return "Menu";
        if (keyCode == KeyCode.Mouse0) return "Mouse0";
        if (keyCode == KeyCode.Mouse1) return "Mouse1";
        if (keyCode == KeyCode.Mouse2) return "Mouse2";
        if (keyCode == KeyCode.Mouse3) return "Mouse3";
        if (keyCode == KeyCode.Mouse4) return "Mouse4";
        if (keyCode == KeyCode.Mouse5) return "Mouse5";
        if (keyCode == KeyCode.Mouse6) return "Mouse6";
        if (keyCode == KeyCode.JoystickButton0) return "JoystickButton0";
        if (keyCode == KeyCode.JoystickButton1) return "JoystickButton1";
        if (keyCode == KeyCode.JoystickButton2) return "JoystickButton2";
        if (keyCode == KeyCode.JoystickButton3) return "JoystickButton3";
        if (keyCode == KeyCode.JoystickButton4) return "JoystickButton4";
        if (keyCode == KeyCode.JoystickButton5) return "JoystickButton5";
        if (keyCode == KeyCode.JoystickButton6) return "JoystickButton6";
        if (keyCode == KeyCode.JoystickButton7) return "JoystickButton7";
        if (keyCode == KeyCode.JoystickButton8) return "JoystickButton8";
        if (keyCode == KeyCode.JoystickButton9) return "JoystickButton9";
        if (keyCode == KeyCode.JoystickButton10) return "JoystickButton10";
        if (keyCode == KeyCode.JoystickButton11) return "JoystickButton11";
        if (keyCode == KeyCode.JoystickButton12) return "JoystickButton12";
        if (keyCode == KeyCode.JoystickButton13) return "JoystickButton13";
        if (keyCode == KeyCode.JoystickButton14) return "JoystickButton14";
        if (keyCode == KeyCode.JoystickButton15) return "JoystickButton15";
        if (keyCode == KeyCode.JoystickButton16) return "JoystickButton16";
        if (keyCode == KeyCode.JoystickButton17) return "JoystickButton17";
        if (keyCode == KeyCode.JoystickButton18) return "JoystickButton18";
        if (keyCode == KeyCode.JoystickButton19) return "JoystickButton19";
        if (keyCode == KeyCode.Joystick1Button0) return "Joystick1Button0";
        if (keyCode == KeyCode.Joystick1Button1) return "Joystick1Button1";
        if (keyCode == KeyCode.Joystick1Button2) return "Joystick1Button2";
        if (keyCode == KeyCode.Joystick1Button3) return "Joystick1Button3";
        if (keyCode == KeyCode.Joystick1Button4) return "Joystick1Button4";
        if (keyCode == KeyCode.Joystick1Button5) return "Joystick1Button5";
        if (keyCode == KeyCode.Joystick1Button6) return "Joystick1Button6";
        if (keyCode == KeyCode.Joystick1Button7) return "Joystick1Button7";
        if (keyCode == KeyCode.Joystick1Button8) return "Joystick1Button8";
        if (keyCode == KeyCode.Joystick1Button9) return "Joystick1Button9";
        if (keyCode == KeyCode.Joystick1Button10) return "Joystick1Button10";
        if (keyCode == KeyCode.Joystick1Button11) return "Joystick1Button11";
        if (keyCode == KeyCode.Joystick1Button12) return "Joystick1Button12";
        if (keyCode == KeyCode.Joystick1Button13) return "Joystick1Button13";
        if (keyCode == KeyCode.Joystick1Button14) return "Joystick1Button14";
        if (keyCode == KeyCode.Joystick1Button15) return "Joystick1Button15";
        if (keyCode == KeyCode.Joystick1Button16) return "Joystick1Button16";
        if (keyCode == KeyCode.Joystick1Button17) return "Joystick1Button17";
        if (keyCode == KeyCode.Joystick1Button18) return "Joystick1Button18";
        if (keyCode == KeyCode.Joystick1Button19) return "Joystick1Button19";
        if (keyCode == KeyCode.Joystick2Button0) return "Joystick2Button0";
        if (keyCode == KeyCode.Joystick2Button1) return "Joystick2Button1";
        if (keyCode == KeyCode.Joystick2Button2) return "Joystick2Button2";
        if (keyCode == KeyCode.Joystick2Button3) return "Joystick2Button3";
        if (keyCode == KeyCode.Joystick2Button4) return "Joystick2Button4";
        if (keyCode == KeyCode.Joystick2Button5) return "Joystick2Button5";
        if (keyCode == KeyCode.Joystick2Button6) return "Joystick2Button6";
        if (keyCode == KeyCode.Joystick2Button7) return "Joystick2Button7";
        if (keyCode == KeyCode.Joystick2Button8) return "Joystick2Button8";
        if (keyCode == KeyCode.Joystick2Button9) return "Joystick2Button9";
        if (keyCode == KeyCode.Joystick2Button10) return "Joystick2Button10";
        if (keyCode == KeyCode.Joystick2Button11) return "Joystick2Button11";
        if (keyCode == KeyCode.Joystick2Button12) return "Joystick2Button12";
        if (keyCode == KeyCode.Joystick2Button13) return "Joystick2Button13";
        if (keyCode == KeyCode.Joystick2Button14) return "Joystick2Button14";
        if (keyCode == KeyCode.Joystick2Button15) return "Joystick2Button15";
        if (keyCode == KeyCode.Joystick2Button16) return "Joystick2Button16";
        if (keyCode == KeyCode.Joystick2Button17) return "Joystick2Button17";
        if (keyCode == KeyCode.Joystick2Button18) return "Joystick2Button18";
        if (keyCode == KeyCode.Joystick2Button19) return "Joystick2Button19";
        if (keyCode == KeyCode.Joystick3Button0) return "Joystick3Button0";
        if (keyCode == KeyCode.Joystick3Button1) return "Joystick3Button1";
        if (keyCode == KeyCode.Joystick3Button2) return "Joystick3Button2";
        if (keyCode == KeyCode.Joystick3Button3) return "Joystick3Button3";
        if (keyCode == KeyCode.Joystick3Button4) return "Joystick3Button4";
        if (keyCode == KeyCode.Joystick3Button5) return "Joystick3Button5";
        if (keyCode == KeyCode.Joystick3Button6) return "Joystick3Button6";
        if (keyCode == KeyCode.Joystick3Button7) return "Joystick3Button7";
        if (keyCode == KeyCode.Joystick3Button8) return "Joystick3Button8";
        if (keyCode == KeyCode.Joystick3Button9) return "Joystick3Button9";
        if (keyCode == KeyCode.Joystick3Button10) return "Joystick3Button10";
        if (keyCode == KeyCode.Joystick3Button11) return "Joystick3Button11";
        if (keyCode == KeyCode.Joystick3Button12) return "Joystick3Button12";
        if (keyCode == KeyCode.Joystick3Button13) return "Joystick3Button13";
        if (keyCode == KeyCode.Joystick3Button14) return "Joystick3Button14";
        if (keyCode == KeyCode.Joystick3Button15) return "Joystick3Button15";
        if (keyCode == KeyCode.Joystick3Button16) return "Joystick3Button16";
        if (keyCode == KeyCode.Joystick3Button17) return "Joystick3Button17";
        if (keyCode == KeyCode.Joystick3Button18) return "Joystick3Button18";
        if (keyCode == KeyCode.Joystick3Button19) return "Joystick3Button19";
        if (keyCode == KeyCode.Joystick4Button0) return "Joystick4Button0";
        if (keyCode == KeyCode.Joystick4Button1) return "Joystick4Button1";
        if (keyCode == KeyCode.Joystick4Button2) return "Joystick4Button2";
        if (keyCode == KeyCode.Joystick4Button3) return "Joystick4Button3";
        if (keyCode == KeyCode.Joystick4Button4) return "Joystick4Button4";
        if (keyCode == KeyCode.Joystick4Button5) return "Joystick4Button5";
        if (keyCode == KeyCode.Joystick4Button6) return "Joystick4Button6";
        if (keyCode == KeyCode.Joystick4Button7) return "Joystick4Button7";
        if (keyCode == KeyCode.Joystick4Button8) return "Joystick4Button8";
        if (keyCode == KeyCode.Joystick4Button9) return "Joystick4Button9";
        if (keyCode == KeyCode.Joystick4Button10) return "Joystick4Button10";
        if (keyCode == KeyCode.Joystick4Button11) return "Joystick4Button11";
        if (keyCode == KeyCode.Joystick4Button12) return "Joystick4Button12";
        if (keyCode == KeyCode.Joystick4Button13) return "Joystick4Button13";
        if (keyCode == KeyCode.Joystick4Button14) return "Joystick4Button14";
        if (keyCode == KeyCode.Joystick4Button15) return "Joystick4Button15";
        if (keyCode == KeyCode.Joystick4Button16) return "Joystick4Button16";
        if (keyCode == KeyCode.Joystick4Button17) return "Joystick4Button17";
        if (keyCode == KeyCode.Joystick4Button18) return "Joystick4Button18";
        if (keyCode == KeyCode.Joystick4Button19) return "Joystick4Button19";
        if (keyCode == KeyCode.Joystick5Button0) return "Joystick5Button0";
        if (keyCode == KeyCode.Joystick5Button1) return "Joystick5Button1";
        if (keyCode == KeyCode.Joystick5Button2) return "Joystick5Button2";
        if (keyCode == KeyCode.Joystick5Button3) return "Joystick5Button3";
        if (keyCode == KeyCode.Joystick5Button4) return "Joystick5Button4";
        if (keyCode == KeyCode.Joystick5Button5) return "Joystick5Button5";
        if (keyCode == KeyCode.Joystick5Button6) return "Joystick5Button6";
        if (keyCode == KeyCode.Joystick5Button7) return "Joystick5Button7";
        if (keyCode == KeyCode.Joystick5Button8) return "Joystick5Button8";
        if (keyCode == KeyCode.Joystick5Button9) return "Joystick5Button9";
        if (keyCode == KeyCode.Joystick5Button10) return "Joystick5Button10";
        if (keyCode == KeyCode.Joystick5Button11) return "Joystick5Button11";
        if (keyCode == KeyCode.Joystick5Button12) return "Joystick5Button12";
        if (keyCode == KeyCode.Joystick5Button13) return "Joystick5Button13";
        if (keyCode == KeyCode.Joystick5Button14) return "Joystick5Button14";
        if (keyCode == KeyCode.Joystick5Button15) return "Joystick5Button15";
        if (keyCode == KeyCode.Joystick5Button16) return "Joystick5Button16";
        if (keyCode == KeyCode.Joystick5Button17) return "Joystick5Button17";
        if (keyCode == KeyCode.Joystick5Button18) return "Joystick5Button18";
        if (keyCode == KeyCode.Joystick5Button19) return "Joystick5Button19";
        if (keyCode == KeyCode.Joystick6Button0) return "Joystick6Button0";
        if (keyCode == KeyCode.Joystick6Button1) return "Joystick6Button1";
        if (keyCode == KeyCode.Joystick6Button2) return "Joystick6Button2";
        if (keyCode == KeyCode.Joystick6Button3) return "Joystick6Button3";
        if (keyCode == KeyCode.Joystick6Button4) return "Joystick6Button4";
        if (keyCode == KeyCode.Joystick6Button5) return "Joystick6Button5";
        if (keyCode == KeyCode.Joystick6Button6) return "Joystick6Button6";
        if (keyCode == KeyCode.Joystick6Button7) return "Joystick6Button7";
        if (keyCode == KeyCode.Joystick6Button8) return "Joystick6Button8";
        if (keyCode == KeyCode.Joystick6Button9) return "Joystick6Button9";
        if (keyCode == KeyCode.Joystick6Button10) return "Joystick6Button10";
        if (keyCode == KeyCode.Joystick6Button11) return "Joystick6Button11";
        if (keyCode == KeyCode.Joystick6Button12) return "Joystick6Button12";
        if (keyCode == KeyCode.Joystick6Button13) return "Joystick6Button13";
        if (keyCode == KeyCode.Joystick6Button14) return "Joystick6Button14";
        if (keyCode == KeyCode.Joystick6Button15) return "Joystick6Button15";
        if (keyCode == KeyCode.Joystick6Button16) return "Joystick6Button16";
        if (keyCode == KeyCode.Joystick6Button17) return "Joystick6Button17";
        if (keyCode == KeyCode.Joystick6Button18) return "Joystick6Button18";
        if (keyCode == KeyCode.Joystick6Button19) return "Joystick6Button19";
        if (keyCode == KeyCode.Joystick7Button0) return "Joystick7Button0";
        if (keyCode == KeyCode.Joystick7Button1) return "Joystick7Button1";
        if (keyCode == KeyCode.Joystick7Button2) return "Joystick7Button2";
        if (keyCode == KeyCode.Joystick7Button3) return "Joystick7Button3";
        if (keyCode == KeyCode.Joystick7Button4) return "Joystick7Button4";
        if (keyCode == KeyCode.Joystick7Button5) return "Joystick7Button5";
        if (keyCode == KeyCode.Joystick7Button6) return "Joystick7Button6";
        if (keyCode == KeyCode.Joystick7Button7) return "Joystick7Button7";
        if (keyCode == KeyCode.Joystick7Button8) return "Joystick7Button8";
        if (keyCode == KeyCode.Joystick7Button9) return "Joystick7Button9";
        if (keyCode == KeyCode.Joystick7Button10) return "Joystick7Button10";
        if (keyCode == KeyCode.Joystick7Button11) return "Joystick7Button11";
        if (keyCode == KeyCode.Joystick7Button12) return "Joystick7Button12";
        if (keyCode == KeyCode.Joystick7Button13) return "Joystick7Button13";
        if (keyCode == KeyCode.Joystick7Button14) return "Joystick7Button14";
        if (keyCode == KeyCode.Joystick7Button15) return "Joystick7Button15";
        if (keyCode == KeyCode.Joystick7Button16) return "Joystick7Button16";
        if (keyCode == KeyCode.Joystick7Button17) return "Joystick7Button17";
        if (keyCode == KeyCode.Joystick7Button18) return "Joystick7Button18";
        if (keyCode == KeyCode.Joystick7Button19) return "Joystick7Button19";
        if (keyCode == KeyCode.Joystick8Button0) return "Joystick8Button0";
        if (keyCode == KeyCode.Joystick8Button1) return "Joystick8Button1";
        if (keyCode == KeyCode.Joystick8Button2) return "Joystick8Button2";
        if (keyCode == KeyCode.Joystick8Button3) return "Joystick8Button3";
        if (keyCode == KeyCode.Joystick8Button4) return "Joystick8Button4";
        if (keyCode == KeyCode.Joystick8Button5) return "Joystick8Button5";
        if (keyCode == KeyCode.Joystick8Button6) return "Joystick8Button6";
        if (keyCode == KeyCode.Joystick8Button7) return "Joystick8Button7";
        if (keyCode == KeyCode.Joystick8Button8) return "Joystick8Button8";
        if (keyCode == KeyCode.Joystick8Button9) return "Joystick8Button9";
        if (keyCode == KeyCode.Joystick8Button10) return "Joystick8Button10";
        if (keyCode == KeyCode.Joystick8Button11) return "Joystick8Button11";
        if (keyCode == KeyCode.Joystick8Button12) return "Joystick8Button12";
        if (keyCode == KeyCode.Joystick8Button13) return "Joystick8Button13";
        if (keyCode == KeyCode.Joystick8Button14) return "Joystick8Button14";
        if (keyCode == KeyCode.Joystick8Button15) return "Joystick8Button15";
        if (keyCode == KeyCode.Joystick8Button16) return "Joystick8Button16";
        if (keyCode == KeyCode.Joystick8Button17) return "Joystick8Button17";
        if (keyCode == KeyCode.Joystick8Button18) return "Joystick8Button18";
        if (keyCode == KeyCode.Joystick8Button19) return "Joystick8Button19";
        return keyCode.ToString();
    }

    public static string StringJoin(string separator, ushort[] arr)
    {
        if (arr == null || arr.Length == 0)
            return "";
        string str = "";
        for (int i = 0; i < arr.Length; i++)
        {
            str += arr[i].ToString() + separator;
        }
        return str.Remove(str.Length - separator.Length, separator.Length);
    }

    public static string StringJoin(string separator, string[] arr)
    {
        if (arr == null || arr.Length == 0)
            return "";
        string str = "";
        for (int i = 0; i < arr.Length; i++)
        {
            str += arr[i] + separator;
        }
        return str.Remove(str.Length - separator.Length, separator.Length);
    }

    public static Quaternion RotateToTarget(Vector3 pos, Vector3 target)
    {
        Vector3 direction = (pos - target).normalized;
        return Quaternion.LookRotation(direction);
    }

    /// <summary> Rotate to face by face. </summary>
    /// <param name="rotateFrom"> Ex: LocalPlayerService.HeadRotate. </param>
    public static Quaternion RotateAxisY(Quaternion rotateFrom)
    {
        Vector3 headRot = rotateFrom.eulerAngles;
        return Quaternion.Euler(0, headRot.y, 0);
    }

}
