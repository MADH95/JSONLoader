using System;
using System.Collections.Generic;
using System.Linq;
using EasyFeedback.APIs;
using UnityEngine;

namespace JSONLoader3.Subperipheral.Hotkeys;

/// <summary>
/// A helper for Hotkey Related needs.
/// </summary>
public class HotkeyHelper
{
    /// <summary>
    /// All Registered Keys.
    /// </summary>
    private static List<Key> allRegisteredKeys = new List<Key>();
    /// <summary>
    /// All Registered Keys as a Public Collection.
    /// </summary>
    public static IReadOnlyCollection<Key> allRegisteredKeysPublic => allRegisteredKeys.AsReadOnly();
    /// <summary>
    /// All Registered Hotkeys.
    /// </summary>
    private static List<Hotkey> allRegisteredHotkeys = new List<Hotkey>();
    /// <summary>
    /// All Registered Hotkeys as a Public Collection.
    /// </summary>
    public static IReadOnlyCollection<Hotkey> allRegisteredHotkeysPublic => allRegisteredHotkeys.AsReadOnly();

    /// <summary>
    /// Instantiates the Full List of Keys.
    /// </summary>
    public static void Instantiate()
    {
        if (allRegisteredKeys.Count > 0)
            return;

        // Alphabetical Keys
        allRegisteredKeys.Add(new Key(KeyCode.A));
        allRegisteredKeys.Add(new Key(KeyCode.B));
        allRegisteredKeys.Add(new Key(KeyCode.C));
        allRegisteredKeys.Add(new Key(KeyCode.D));
        allRegisteredKeys.Add(new Key(KeyCode.E));
        allRegisteredKeys.Add(new Key(KeyCode.F));
        allRegisteredKeys.Add(new Key(KeyCode.G));
        allRegisteredKeys.Add(new Key(KeyCode.H));
        allRegisteredKeys.Add(new Key(KeyCode.I));
        allRegisteredKeys.Add(new Key(KeyCode.J));
        allRegisteredKeys.Add(new Key(KeyCode.K));
        allRegisteredKeys.Add(new Key(KeyCode.L));
        allRegisteredKeys.Add(new Key(KeyCode.M));
        allRegisteredKeys.Add(new Key(KeyCode.N));
        allRegisteredKeys.Add(new Key(KeyCode.O));
        allRegisteredKeys.Add(new Key(KeyCode.P));
        allRegisteredKeys.Add(new Key(KeyCode.Q));
        allRegisteredKeys.Add(new Key(KeyCode.R));
        allRegisteredKeys.Add(new Key(KeyCode.S));
        allRegisteredKeys.Add(new Key(KeyCode.T));
        allRegisteredKeys.Add(new Key(KeyCode.U));
        allRegisteredKeys.Add(new Key(KeyCode.V));
        allRegisteredKeys.Add(new Key(KeyCode.W));
        allRegisteredKeys.Add(new Key(KeyCode.X));
        allRegisteredKeys.Add(new Key(KeyCode.Y));
        allRegisteredKeys.Add(new Key(KeyCode.Z));

        // Numerical Keys
        allRegisteredKeys.Add(new Key(KeyCode.Alpha0, "0"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha1, "1"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha2, "2"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha3, "3"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha4, "4"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha5, "5"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha6, "6"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha7, "7"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha8, "8"));
        allRegisteredKeys.Add(new Key(KeyCode.Alpha9, "9"));

        // Numerical Keypad
        allRegisteredKeys.Add(new Key(KeyCode.Keypad0, "Numpad 0"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad1, "Numpad 1"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad2, "Numpad 2"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad3, "Numpad 3"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad4, "Numpad 4"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad5, "Numpad 5"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad6, "Numpad 6"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad7, "Numpad 7"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad8, "Numpad 8"));
        allRegisteredKeys.Add(new Key(KeyCode.Keypad9, "Numpad 9"));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadPeriod, "Numpad ."));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadDivide, "Numpad /"));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadMultiply, "Numpad *"));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadMinus, "Numpad -"));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadPlus, "Numpad +"));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadEnter, "Numpad Enter"));
        allRegisteredKeys.Add(new Key(KeyCode.KeypadEquals, "Numpad ="));

        // Function Keys
        allRegisteredKeys.Add(new Key(KeyCode.F1));
        allRegisteredKeys.Add(new Key(KeyCode.F2));
        allRegisteredKeys.Add(new Key(KeyCode.F3));
        allRegisteredKeys.Add(new Key(KeyCode.F4));
        allRegisteredKeys.Add(new Key(KeyCode.F5));
        allRegisteredKeys.Add(new Key(KeyCode.F6));
        allRegisteredKeys.Add(new Key(KeyCode.F7));
        allRegisteredKeys.Add(new Key(KeyCode.F8));
        allRegisteredKeys.Add(new Key(KeyCode.F9));
        allRegisteredKeys.Add(new Key(KeyCode.F10));
        allRegisteredKeys.Add(new Key(KeyCode.F11));
        allRegisteredKeys.Add(new Key(KeyCode.F12));
        allRegisteredKeys.Add(new Key(KeyCode.F13));
        allRegisteredKeys.Add(new Key(KeyCode.F14));
        allRegisteredKeys.Add(new Key(KeyCode.F15));

        // Modifier Keys
        allRegisteredKeys.Add(new Key(KeyCode.LeftControl, "Ctrl (Control)", new List<KeyCode> { KeyCode.RightControl }, new List<string> { "Ctrl", "Control" }));
        allRegisteredKeys.Add(new Key(KeyCode.LeftShift, "Shift", new List<KeyCode> { KeyCode.RightShift }));
        allRegisteredKeys.Add(new Key(KeyCode.LeftAlt, "Alt", new List<KeyCode> { KeyCode.RightAlt }, new List<string> { "Alternate" }));
        allRegisteredKeys.Add(new Key(KeyCode.LeftWindows, "Windows", new List<KeyCode> { KeyCode.RightWindows }, new List<string> { "Win", "Super" }));
        allRegisteredKeys.Add(new Key(KeyCode.LeftCommand, "Command", new List<KeyCode> { KeyCode.RightCommand }, new List<string> { "Cmd", "Apple", "LeftApple", "RightApple" }));
        allRegisteredKeys.Add(new Key(KeyCode.AltGr, "AltGr (Alternate Graphic)", alternateDisplayKeys: new List<string> { "Alternate Graphic", "AltGraph" }));

        // Navigation Keys
        allRegisteredKeys.Add(new Key(KeyCode.UpArrow, "Up Arrow"));
        allRegisteredKeys.Add(new Key(KeyCode.DownArrow, "Down Arrow"));
        allRegisteredKeys.Add(new Key(KeyCode.LeftArrow, "Left Arrow"));
        allRegisteredKeys.Add(new Key(KeyCode.RightArrow, "Right Arrow"));
        allRegisteredKeys.Add(new Key(KeyCode.Home));
        allRegisteredKeys.Add(new Key(KeyCode.End));
        allRegisteredKeys.Add(new Key(KeyCode.PageUp, "Page Up"));
        allRegisteredKeys.Add(new Key(KeyCode.PageDown, "Page Down"));
        allRegisteredKeys.Add(new Key(KeyCode.Insert, "Insert", alternateDisplayKeys: new List<string> { "Ins" }));
        allRegisteredKeys.Add(new Key(KeyCode.Delete, "Delete", alternateDisplayKeys: new List<string> { "Del" }));

        // Control Keys
        allRegisteredKeys.Add(new Key(KeyCode.Escape, "Escape", alternateDisplayKeys: new List<string> { "Esc" }));
        allRegisteredKeys.Add(new Key(KeyCode.Return, "Enter", alternateDisplayKeys: new List<string> { "Return" }));
        allRegisteredKeys.Add(new Key(KeyCode.Backspace));
        allRegisteredKeys.Add(new Key(KeyCode.Tab));
        allRegisteredKeys.Add(new Key(KeyCode.Space, "Space", alternateDisplayKeys: new List<string> { "Spacebar" }));
        allRegisteredKeys.Add(new Key(KeyCode.Clear));
        allRegisteredKeys.Add(new Key(KeyCode.Pause));
        allRegisteredKeys.Add(new Key(KeyCode.Break));
        allRegisteredKeys.Add(new Key(KeyCode.Help));
        allRegisteredKeys.Add(new Key(KeyCode.Menu));
        allRegisteredKeys.Add(new Key(KeyCode.Print, "Print Screen", alternateDisplayKeys: new List<string> { "PrtSc", "PrintScreen" }));
        allRegisteredKeys.Add(new Key(KeyCode.SysReq, "System Request"));

        // Lock Keys
        allRegisteredKeys.Add(new Key(KeyCode.CapsLock, "Caps Lock"));
        allRegisteredKeys.Add(new Key(KeyCode.Numlock, "Num Lock"));
        allRegisteredKeys.Add(new Key(KeyCode.ScrollLock, "Scroll Lock"));

        // Symbol Keys
        allRegisteredKeys.Add(new Key(KeyCode.Exclaim, "!"));
        allRegisteredKeys.Add(new Key(KeyCode.DoubleQuote, "\""));
        allRegisteredKeys.Add(new Key(KeyCode.Hash, "#"));
        allRegisteredKeys.Add(new Key(KeyCode.Dollar, "$"));
        allRegisteredKeys.Add(new Key(KeyCode.Percent, "%"));
        allRegisteredKeys.Add(new Key(KeyCode.Ampersand, "&"));
        allRegisteredKeys.Add(new Key(KeyCode.Quote, "'"));
        allRegisteredKeys.Add(new Key(KeyCode.LeftParen, "("));
        allRegisteredKeys.Add(new Key(KeyCode.RightParen, ")"));
        allRegisteredKeys.Add(new Key(KeyCode.Asterisk, "*"));
        allRegisteredKeys.Add(new Key(KeyCode.Plus, "+"));
        allRegisteredKeys.Add(new Key(KeyCode.Comma, ","));
        allRegisteredKeys.Add(new Key(KeyCode.Minus, "-"));
        allRegisteredKeys.Add(new Key(KeyCode.Period, "."));
        allRegisteredKeys.Add(new Key(KeyCode.Slash, "/"));
        allRegisteredKeys.Add(new Key(KeyCode.Colon, ":"));
        allRegisteredKeys.Add(new Key(KeyCode.Semicolon, ";"));
        allRegisteredKeys.Add(new Key(KeyCode.Less, "<"));
        allRegisteredKeys.Add(new Key(KeyCode.Equals, "="));
        allRegisteredKeys.Add(new Key(KeyCode.Greater, ">"));
        allRegisteredKeys.Add(new Key(KeyCode.Question, "?"));
        allRegisteredKeys.Add(new Key(KeyCode.At, "@"));
        allRegisteredKeys.Add(new Key(KeyCode.LeftBracket, "["));
        allRegisteredKeys.Add(new Key(KeyCode.RightBracket, "]"));
        allRegisteredKeys.Add(new Key(KeyCode.Backslash, "\\"));
        allRegisteredKeys.Add(new Key(KeyCode.Caret, "^"));
        allRegisteredKeys.Add(new Key(KeyCode.Underscore, "_"));
        allRegisteredKeys.Add(new Key(KeyCode.BackQuote, "`"));
        allRegisteredKeys.Add(new Key(KeyCode.LeftCurlyBracket, "{"));
        allRegisteredKeys.Add(new Key(KeyCode.RightCurlyBracket, "}"));
        allRegisteredKeys.Add(new Key(KeyCode.Pipe, "|"));
        allRegisteredKeys.Add(new Key(KeyCode.Tilde, "~"));

        // Mouse Buttons
        allRegisteredKeys.Add(new Key(KeyCode.Mouse0, "Left Mouse Button"));
        allRegisteredKeys.Add(new Key(KeyCode.Mouse1, "Right Mouse Button"));
        allRegisteredKeys.Add(new Key(KeyCode.Mouse2, "Middle Mouse Button"));
        allRegisteredKeys.Add(new Key(KeyCode.Mouse3, "Mouse Button 4"));
        allRegisteredKeys.Add(new Key(KeyCode.Mouse4, "Mouse Button 5"));
        allRegisteredKeys.Add(new Key(KeyCode.Mouse5, "Mouse Button 6"));
        allRegisteredKeys.Add(new Key(KeyCode.Mouse6, "Mouse Button 7"));
        
        // Joystick Buttons
        foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)).Cast<KeyCode>().Distinct())
        {
            if (keyCode.ToString().StartsWith("Joystick"))
                allRegisteredKeys.Add(new Key(keyCode));
        }
    }

    /// <summary>
    /// Gets the Key via a KeyCode
    /// </summary>
    /// <param name="key">The KeyCode of the Key.</param>
    /// <returns>The Key associated with the KeyCode.</returns>
    public static Key GetKey(KeyCode key)
    {
        return allRegisteredKeysPublic.FirstOrDefault(x => x.GetKeyCodes().Contains(key));
    }
    
    /// <summary>
    /// Gets the Key via a Display Key
    /// </summary>
    /// <param name="key">The Display Key of the Key.</param>
    /// <returns>The Key associated with the Display Key.</returns>
    public static Key GetKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        return allRegisteredKeysPublic.FirstOrDefault(x => x.GetKeyNames().Contains(key.Trim(), StringComparer.OrdinalIgnoreCase));
    }

    internal static void ImplementHotkey(Hotkey hotkey)
    {
        if (hotkey != null && !allRegisteredHotkeys.Contains(hotkey))
            allRegisteredHotkeys.Add(hotkey);
    }
    
    internal static void DeplementHotkey(Hotkey hotkey)
    {
        allRegisteredHotkeys.Remove(hotkey);
    }
}