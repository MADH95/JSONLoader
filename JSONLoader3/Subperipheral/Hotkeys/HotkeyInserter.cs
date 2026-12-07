using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using Sirenix.Utilities;

namespace JSONLoader3.Subperipheral.Hotkeys;

/// <summary>
/// Inserts/Creates Hotkeys
/// </summary>
public class HotkeyInserter
{
    /// <summary>
    /// Serializes the List of Keys into a String representing the Keybind.
    /// </summary>
    public static string SerializeKeys(List<Key> keybind)
    {
        if (keybind == null)
            return string.Empty;
        return string.Join(" + ", keybind.Select(x => x.DisplayKey.Contains("+") ? x.GetKeyCodes()[0].ToString() : x.DisplayKey));
    }

    /// <summary>
    /// Registers the Configuration Converter associated with Hotkeys.
    /// </summary>
    public static void RegisterConfigConverter()
    {
        TomlTypeConverter.AddConverter(typeof(List<Key>), new TypeConverter { ConvertToString = (value, type) => SerializeKeys((List<Key>)value), ConvertToObject = (value, type) => DeserializeKeys(value) });
    }
    
    /// <summary>
    /// Deserializes the Keybind into a List of Keys.
    /// </summary>
    /// <param name="keybind">The String of the Keybind.</param>
    /// <returns>A List of Key representing the Keybind.</returns>
    public static List<Key> DeserializeKeys(string keybind)
    {
        List<Key> keys = new List<Key>();

        if (keybind.IsNullOrWhitespace())
            return keys;

        foreach (string keyName in keybind.Split('+'))
        {
            Key key = HotkeyHelper.GetKey(keyName.Trim());

            if (key == null)
            {
                JSONLoader3.FormatLogger("Error", "HotkeyInserter", $"Unknown Key: \"{keyName}\" associated with Keybind \"{keybind}\"");
                return new List<Key>();
            }
            
            if (!keys.Contains(key))
                keys.Add(key);
        }

        return keys;
    }

    /// <summary>
    /// Creates the Hotkey.
    /// </summary>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The string form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateHotkey(string keybindName, string keybindDescriptor, string keybind, Action function, Func<string> diagnostic = null)
    {
        return new Hotkey(keybindName, keybindDescriptor, DeserializeKeys(keybind), function, diagnostic);
    }
    
    /// <summary>
    /// Creates the Hotkey.
    /// </summary>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The List of Key form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateHotkey(string keybindName, string keybindDescriptor, List<Key> keybind, Action function, Func<string> diagnostic = null)
    {
        return new Hotkey(keybindName, keybindDescriptor, keybind, function, diagnostic);
    }
    
    /// <summary>
    /// Creates the Hotkey.
    /// </summary>
    /// <param name="configFile">The Config File to apply the ConfigEntry to.</param>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The string form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateHotkey(ConfigFile configFile, string keybindName, string keybindDescriptor, string keybind, Action function, Func<string> diagnostic = null)
    {
        Hotkey hotkey = CreateHotkey(keybindName, keybindDescriptor, keybind, function, diagnostic);
        hotkey.SetConfig(configFile);
        return hotkey;
    }

    /// <summary>
    /// Creates the Hotkey.
    /// </summary>
    /// <param name="configFile">The Config File to apply the ConfigEntry to.</param>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The List of Key form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateHotkey(ConfigFile configFile, string keybindName, string keybindDescriptor, List<Key> keybind, Action function, Func<string> diagnostic = null)
    {
        Hotkey hotkey = CreateHotkey(keybindName, keybindDescriptor, keybind, function, diagnostic);
        hotkey.SetConfig(configFile);
        return hotkey;
    }

    /// <summary>
    /// Inserts the Hotkey to the Hotkey Registry.
    /// </summary>
    /// <param name="hotkey">The Hotkey to Insert</param>
    public static void InsertHotkey(Hotkey hotkey)
    {
        HotkeyHelper.ImplementHotkey(hotkey);
    }
    
    /// <summary>
    /// Creates and Inserts the Hotkey to the Hotkey Registry.
    /// </summary>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The string form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateAndInsertHotkey(string keybindName, string keybindDescriptor, string keybind, Action function, Func<string> diagnostic = null)
    {
        Hotkey hotkey = CreateHotkey(keybindName, keybindDescriptor, keybind, function, diagnostic);
        InsertHotkey(hotkey);
        return hotkey;
    }
    
    /// <summary>
    /// Creates and Inserts the Hotkey to the Hotkey Registry.
    /// </summary>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The List of Key form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateAndInsertHotkey(string keybindName, string keybindDescriptor, List<Key> keybind, Action function, Func<string> diagnostic = null)
    {
        Hotkey hotkey = CreateHotkey(keybindName, keybindDescriptor, keybind, function, diagnostic);
        InsertHotkey(hotkey);
        return hotkey;
    }
    
    /// <summary>
    /// Creates and Inserts the Hotkey to the Hotkey Registry.
    /// </summary>
    /// <param name="configFile">The Config File to apply the ConfigEntry to.</param>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The string form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateAndInsertHotkey(ConfigFile configFile, string keybindName, string keybindDescriptor, string keybind, Action function, Func<string> diagnostic = null)
    {
        Hotkey hotkey = CreateHotkey(configFile, keybindName, keybindDescriptor, keybind, function, diagnostic);
        InsertHotkey(hotkey);
        return hotkey;
    }
    
    /// <summary>
    /// Creates and Inserts the Hotkey to the Hotkey Registry.
    /// </summary>
    /// <param name="configFile">The Config File to apply the ConfigEntry to.</param>
    /// <param name="keybindName">The name of the hotkey.</param>
    /// <param name="keybindDescriptor">The descriptor of the hotkey.</param>
    /// <param name="keybind">The List of Key form of the Keybind.</param>
    /// <param name="function">The Function to take when the Keybind Executes.</param>
    /// <param name="diagnostic">The Diagnostic that will be used as context when the function throws.</param>
    /// <returns>The Created Hotkey.</returns>
    public static Hotkey CreateAndInsertHotkey(ConfigFile configFile, string keybindName, string keybindDescriptor, List<Key> keybind, Action function, Func<string> diagnostic = null)
    {
        Hotkey hotkey = CreateHotkey(configFile, keybindName, keybindDescriptor, keybind, function, diagnostic);
        InsertHotkey(hotkey);
        return hotkey;
    }
    
    /// <summary>
    /// Unserts the Hotkey to the Hotkey Registry.
    /// </summary>
    /// <param name="hotkey">The Hotkey to Unsert</param>
    public static void UnsertHotkey(Hotkey hotkey)
    {
        HotkeyHelper.DeplementHotkey(hotkey);
    }
}