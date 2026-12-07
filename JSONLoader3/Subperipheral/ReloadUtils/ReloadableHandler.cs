using InscryptionAPI.Ascension;
using InscryptionAPI.Card;
using JSONLoader3.Cores.JSONLoaderV2Support.Schemas;
using JSONLoader3.Peripheral.FILE_Loader;
using JSONLoader3.Subperipheral.PostLoadUtils;

namespace JSONLoader3.Subperipheral.ReloadUtils;

/// <summary>
/// This class Handles Reloading.
/// </summary>
public class ReloadableHandler
{
    /// <summary>
    /// Handles Reloads in Singular Instances.
    /// </summary>
    /// <param name="reloadGame">Whether to Reload the Game or not.</param>
    /// <returns>False if Unsuccessful, True if Successful.</returns>
    public static bool ReloadableRunner(bool reloadGame = true)
    {
        CardManager.SyncCardList();
        bool success = PostLoadHandler.PostLoad();
        CardManager.SyncCardList();
        StarterDeckManager.SyncDeckList();

        if (!success)
        {
            JSONLoader3.FormatLogger("Warning", "ReloadableHandler", "Reloading could not be completed because there were unresolved Operations.");
            return false;
        }
        
        if (reloadGame)
            GameReloading.ReloadGame();
        return true;
    }

    /// <summary>
    /// Reloads the Entirety of the Loader's Content.
    /// </summary>
    /// <param name="reloadGame">Whether to Reload the Game or not.</param>
    /// <returns>True is Successful, False if Unsuccessful.</returns>
    public static bool ReloadAll(bool reloadGame = true)
    {
        JSONLoader3.FormatLogger("Info", "ReloadableHandler", "Beginning a complete reload of all Loaded Contents.");
        LoadFiles.ClearDiscoveredFiles();
        FindFiles.FindFilesToLoad();
        LoadFiles.LoadFoundFiles(true);
        return ReloadableRunner(reloadGame);
    }
}