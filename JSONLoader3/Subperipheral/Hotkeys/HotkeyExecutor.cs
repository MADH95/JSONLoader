using System;
using System.Linq;

namespace JSONLoader3.Subperipheral.Hotkeys;

/// <summary>
/// Handles the Execution of Hotkeys.
/// </summary>
public class HotkeyExecutor
{
    /// <summary>
    /// Gets the currently Activate Hotkey, prioritizing Hotkeys with a greater number of Keys.
    /// </summary>
    /// <returns>The Hotkey which met the condition of being Activated.</returns>
    public static Hotkey GetActivatedHotkey()
    {
        return HotkeyHelper.allRegisteredHotkeysPublic.Where(x => x.IsActivated()).OrderByDescending(x => x.Keybind.Count).FirstOrDefault();
    }

    /// <summary>
    /// Executes the currently Activated Hotkey.
    /// </summary>
    public static void ExecuteHotkeys()
    {
        Hotkey hotkey = GetActivatedHotkey();
        if (hotkey == null)
            return;

        try
        {
            hotkey.Execute();
        } catch (Exception ex)
        {
            JSONLoader3.FormatLogger("Error", "HotkeyExecutor", $"Failed to Execute Hotkey: {hotkey.GetDiagnostic()}\n{ex}");
        }
    }
}