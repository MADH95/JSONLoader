using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;

namespace JSONLoader3.Subperipheral.Hotkeys;

/// <summary>
/// The Key Object.
/// </summary>
public class Key
{
    /// <summary>
    /// The Internal version of the Key.
    /// </summary>
    private readonly KeyCode InternalKey;
    /// <summary>
    /// Alternative Keycodes associated with the Key.
    /// </summary>
    private readonly List<KeyCode> AlternateKeys;
    /// <summary>
    /// The Display version of the Key.
    /// </summary>
    public string DisplayKey { get; }
    /// <summary>
    /// Alternate Display Names associated with the Key.
    /// </summary>
    public List<string> AlternateDisplayKeys { get; }

    /// <summary>
    /// Instantiates the Key.
    /// </summary>
    /// <param name="internalKey">The <see cref="KeyCode"/> associated with the Key.</param>
    /// <param name="displayKey">The Key's display name.</param>
    /// <param name="alternateKeys">The Alternate <see cref="KeyCode"/>'s associated with the Key.</param>
    /// <param name="alternateDisplayKeys">The Alternate Display Names associated with the Key.</param>
    public Key(KeyCode internalKey, string displayKey = null, List<KeyCode> alternateKeys = null, List<string> alternateDisplayKeys = null)
    {
        InternalKey = internalKey;
        AlternateKeys = alternateKeys ?? new List<KeyCode>();
        AlternateDisplayKeys = alternateDisplayKeys ?? new List<string>();
        DisplayKey = string.IsNullOrWhiteSpace(displayKey) ? internalKey.ToString() : displayKey;
    }

    /// <summary>
    /// Gets the Internal Keys associated with this Key, the first is the Primary.
    /// </summary>
    /// <returns>The Internal <see cref="KeyCode"/> associated with this key.</returns>
    public List<KeyCode> GetKeyCodes()
    {
        List<KeyCode> AllKeys = new List<KeyCode>();
        AllKeys.Add(InternalKey);
        AllKeys.AddRange(AlternateKeys);
        return AllKeys;
    }
    
    /// <summary>
    /// Gets all of the Names associated with this Key, the first is the Primary.
    /// </summary>
    /// <returns>The Names associated with this Key.</returns>
    public List<string> GetKeyNames()
    {
        List<string> AllNames = new List<string> { DisplayKey };
        AllNames.AddRange(AlternateDisplayKeys);
        AllNames.AddRange(GetKeyCodes().Select(x => x.ToString()));

        return AllNames.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// Determines whether the Key or any of its Alternative Keys are Pressed.
    /// </summary>
    /// <returns>True if Pressed, False if not Pressed.</returns>
    public bool IsPressed()
    {
        return Input.GetKey(InternalKey) || AlternateKeys.Any(x => Input.GetKey(x));
    }

    /// <summary>
    /// Determines whether the Key or any of its Alternative Keys are Newly Pressed.
    /// </summary>
    /// <returns>True if Newly Pressed, False if not Newly Pressed.</returns>
    public bool IsNewlyPressed()
    {
        return Input.GetKeyDown(InternalKey) || AlternateKeys.Any(x => Input.GetKeyDown(x));
    }

    /// <summary>
    /// Turns the Key into a String.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return DisplayKey;
    }
}

/// <summary>
/// The Hotkey Object.
/// </summary>
public class Hotkey
{
    /// <summary>
    /// The Name of the Keybind.
    /// </summary>
    public string KeybindName { get; }
    /// <summary>
    /// The Description of the Keybind.
    /// </summary>
    public string KeybindDescriptor { get; }
    /// <summary>
    /// The Default List of Keys representing the Keybind.
    /// </summary>
    private readonly List<Key> DefaultKeybind;
    /// <summary>
    /// The List of Keys representing the currently configured Keybind.
    /// </summary>
    public List<Key> Keybind => configEntry?.Value ?? DefaultKeybind;
    /// <summary>
    /// The Function triggerred when the Keybind is Triggerred.
    /// </summary>
    public Action Function { get; }
    /// <summary>
    /// The Diagnostic in which provides more information about the Keybind.
    /// </summary>
    public Func<string> Diagnostic { get; }
    /// <summary>
    /// The Configuration value associated with the Hotkey.
    /// </summary>
    private ConfigEntry<List<Key>> configEntry { get; set; }

    /// <summary>
    /// Instantiates the Hotkey.
    /// </summary>
    /// <param name="keybindName">The Name of the Keybind.</param>
    /// <param name="keybindDescriptor">The Description of the Keybind.</param>
    /// <param name="keybind">The List of <see cref="Key"/> to be used to represent the Keybind.</param>
    /// <param name="function">The Function triggerred when the Keybind is Triggerred.</param>
    /// <param name="diagnostic">The Diagnostic in which provides more information about the Keybind.</param>
    /// <exception cref="ArgumentNullException">Thrown when we have no valid Keybind or Function.</exception>
    public Hotkey(string keybindName, string keybindDescriptor, List<Key> keybind, Action function, Func<string> diagnostic = null)
    {
        KeybindName = keybindName;
        KeybindDescriptor = keybindDescriptor;
        DefaultKeybind = keybind ?? throw new ArgumentNullException(nameof(keybind));
        Function = function ?? throw new ArgumentNullException(nameof(function));
        Diagnostic = diagnostic;
    }

    /// <summary>
    /// Determines whether all of the Keys are Pressed.
    /// </summary>
    /// <returns>True if All Keys are Pressed, False if All Keys are not Pressed.</returns>
    public bool IsPressed()
    {
        return Keybind.Count > 0 && Keybind.All(x => x.IsPressed());
    }
    
    /// <summary>
    /// Determines whether all of the Keys are Pressed, and at least one of the Keys is Newly Pressed.
    /// </summary>
    /// <returns>True if the Hotkey has been Activated, otherwise False.</returns>
    public bool IsActivated()
    {
        return IsPressed() && Keybind.Any(x => x.IsNewlyPressed());
    }

    /// <summary>
    /// Executes the Function associated with the Keybind.
    /// </summary>
    public void Execute()
    {
        Function.Invoke();
    }

    /// <summary>
    /// Binds the Hotkey to the Config File.
    /// </summary>
    /// <param name="configFile">The Config File.</param>
    /// <returns>The Config Entry associated with the Hotkey.</returns>
    public ConfigEntry<List<Key>> SetConfig(ConfigFile configFile)
    {
        if (configEntry != null)
            return configEntry;
        configEntry = configFile.Bind("Hotkeys", $"Hotkey: {KeybindName}", DefaultKeybind, KeybindDescriptor + $"\n\nTo set the keybind enter the definition in the following format: Ctrl + Shift + R\n\nYou can find a full list in the HotkeyHelper class.");
        return configEntry;
    }
    
    /// <summary>
    /// A function used to get the Diagnostic of the CallOperation.
    /// </summary>
    /// <returns>A String representing the Full Diagnostic Information.</returns>
    public string GetDiagnostic()
    {
        string fallback = $"The {KeybindName} Keybind is described as \"{KeybindDescriptor}\" and is bound with \"{string.Join(" + ", Keybind)}\".";
        try
        {
            string diagnostic = Diagnostic?.Invoke();

            return string.IsNullOrEmpty(diagnostic) ? fallback : diagnostic;
        }
        catch (Exception ex)
        {
            return $"{fallback} Failed to retrieve diagnostic information: {ex.Message}";
        }
    }
}