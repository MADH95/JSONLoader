using System.Collections.Generic;
using BepInEx.Configuration;
using JSONLoader3.Subperipheral.Hotkeys;
using UnityEngine;

namespace JSONLoader3.Subperipheral.ReloadUtils;

/// <summary>
/// This class handles registration of the Reload Hotkey.
/// </summary>
public class ReloadableHotkey
{
    /// <summary>
    /// Inserts the Reload Hotkey.
    /// </summary>
    /// <param name="configFile">The Config File.</param>
    public static void InsertReloadableHotkey(ConfigFile configFile)
    {
        HotkeyInserter.CreateAndInsertHotkey(configFile, "Reload Loader", "Reloads the Loaders Content entirely.", new List<Key>() {HotkeyHelper.GetKey(KeyCode.LeftControl), HotkeyHelper.GetKey(KeyCode.LeftShift), HotkeyHelper.GetKey(KeyCode.R)}, () => ReloadableHandler.ReloadAll());
    }
}