using System.Collections.Generic;
using System.IO;
using JSONLoader3.Peripheral.XML_Parser;
using JSONLoader3.Subperipheral.PostLoadUtils;

namespace JSONLoader3.Peripheral.FILE_Loader;

/// <summary>
/// This class handles the Loading of Files into their Respective Lists.
/// </summary>
public class LoadFiles
{
    /// <summary>
    /// A list of ALL JLDR Files.
    /// </summary>
    internal static List<(string plugin, string file)> JLDRFiles = new List<(string plugin, string file)>();

    /// <summary>
    /// A list of ALL JLDR2 Files.
    /// </summary>
    internal static List<(string plugin, string file)> JLDR2Files = new List<(string plugin, string file)>();

    /// <summary>
    /// A list of all JLDR3 Files.
    /// </summary>
    internal static List<(string plugin, string file)> JLDR3Files = new List<(string plugin, string file)>();

    /// <summary>
    /// A list of all CSV Files.
    /// </summary>
    internal static List<(string plugin, string file)> CSVFiles = new List<(string plugin, string file)>();

    /// <summary>
    /// A function to Load All Found Files.
    /// </summary>
    public static void LoadFoundFiles(bool isReload = false)
    {
        JSONLoader3.FormatLogger("Info", "LoadFiles", "Storing XML Documentation File!!");
        ReadDocumentationFile.FetchDocFile();

        JSONLoader3.FormatLogger("Info", "LoadFiles", "Storing JLDR Files!!");
        foreach ((string pluginName, string file) in JLDRFiles)
        {
            Cores.JSONLoaderV1Support.Utilities.CardUtils.CardsToLoad.Add((pluginName, file));
        }

        JSONLoader3.FormatLogger("Info", "LoadFiles", "Storing JLDR2 Files!!");
        foreach ((string pluginName, string file) in JLDR2Files)
        {
            if (Path.GetFileNameWithoutExtension(file).EndsWith("_deck") || Path.GetFileNameWithoutExtension(file).EndsWith("_decks"))
            {
                Cores.JSONLoaderV2Support.Utilities.DeckUtils.StarterDecksToLoad.Add((pluginName, file));
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_tribe") || Path.GetFileNameWithoutExtension(file).EndsWith("_tribes"))
            {
                Cores.JSONLoaderV2Support.Utilities.TribeUtils.TribesToLoad.Add((pluginName, file));
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_talk") || Path.GetFileNameWithoutExtension(file).EndsWith("_talking"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_encounter"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_gram") || Path.GetFileNameWithoutExtension(file).EndsWith("_gramophone"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_region"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_item"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_sigil"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_language"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_mask"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            } else if (Path.GetFileNameWithoutExtension(file).EndsWith("_trait") || Path.GetFileNameWithoutExtension(file).EndsWith("_traits"))
            {
                JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. We will prioritize getting this back to your hands soon!");
            }
            else
            {
                Cores.JSONLoaderV2Support.Utilities.CardUtils.CardsToLoad.Add((pluginName, file));
            }
        }

        JSONLoader3.FormatLogger("Info", "LoadFiles", "Storing JLDR3 Files!!");
        foreach ((string pluginName, string file) in JLDR3Files)
        {
            JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. Our Priority is first reestablishing JSONLoaderV1 and JSONLoaderV2 support in full.");
        }

        JSONLoader3.FormatLogger("Info", "LoadFiles", "Storing CSV Files!!");
        foreach ((string pluginName, string file) in CSVFiles)
        {
            JSONLoader3.FormatLogger("Info", "LoadFiles", $"This note is here to say that we have loaded in the following file. {file} However, we currently don't have the support built in for this, if not evident by the lack of documentation. Our Priority is first reestablishing JSONLoaderV1 and JSONLoaderV2 support in full.");
        }
        
        JSONLoader3.FormatLogger("Info", "LoadFiles", "Loading JLDR2 Tribes!!");
        Cores.JSONLoaderV2Support.Utilities.TribeUtils.HandleTribes(isReload);
        JSONLoader3.FormatLogger("Info", "LoadFiles", "Loading JLDR Cards!!");
        Cores.JSONLoaderV1Support.Utilities.CardUtils.HandleCards(isReload);
        JSONLoader3.FormatLogger("Info", "LoadFiles", "Loading JLDR2 Cards!!");
        Cores.JSONLoaderV2Support.Utilities.CardUtils.HandleCards(isReload);
        JSONLoader3.FormatLogger("Info", "LoadFiles", "Loading JLDR2 Decks!!");
        Cores.JSONLoaderV2Support.Utilities.DeckUtils.HandleDecks(isReload);
        if (!isReload)
            PostLoadHandler.PostLoad();
    }
    
    /// <summary>
    /// Clears out all Discovered File Directories.
    /// </summary>
    public static void ClearDiscoveredFiles()
    {
        JLDRFiles.Clear();
        JLDR2Files.Clear();
        JLDR3Files.Clear();
        CSVFiles.Clear();

        Cores.JSONLoaderV1Support.Utilities.CardUtils.CardsToLoad.Clear();
        Cores.JSONLoaderV2Support.Utilities.CardUtils.CardsToLoad.Clear();
        Cores.JSONLoaderV2Support.Utilities.DeckUtils.StarterDecksToLoad.Clear();
        Cores.JSONLoaderV2Support.Utilities.TribeUtils.TribesToLoad.Clear();
    }
}