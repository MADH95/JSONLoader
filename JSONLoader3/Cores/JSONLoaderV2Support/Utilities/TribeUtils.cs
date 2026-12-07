using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using DiskCardGame;
using InscryptionAPI.Card;
using JSONLoader3.Cores.JSONLoaderV2Support.Objects;
using JSONLoader3.Peripheral.JSON_LINT;
using JSONLoader3.Peripheral.JSON_SCHEMA;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;
using Sirenix.Utilities;
using Tribe = JSONLoader3.Cores.JSONLoaderV2Support.Schemas.Tribe;

namespace JSONLoader3.Cores.JSONLoaderV2Support.Utilities;

/// <summary>
/// A class for <see cref="Tribe"/> related Utilities.
/// </summary>
public class TribeUtils
{
    /// <summary>
    /// A list of all the <see cref="Tribe"/> Files in which we need to load.
    /// </summary>
    internal static List<(string pluginName, string file)> TribesToLoad = new List<(string pluginName, string file)>();

    /// <summary>
    /// An internal facing List of all JLDR2 <see cref="Tribe"/>s passed to the API.
    /// </summary>
    internal static List<TribeManager.TribeInfo> allJLDR2Tribes = new List<TribeManager.TribeInfo>();

    /// <summary>
    /// A public facing read-only collection of all JLDR2 <see cref="Tribe"/>s passed to the API.
    /// </summary>
    public static ReadOnlyCollection<TribeManager.TribeInfo> allJLDR2TribesPublic => allJLDR2Tribes.AsReadOnly();

    /// <summary>
    /// A function to handle the loading of <see cref="Tribe"/>'s.
    /// </summary>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void HandleTribes(bool reloading = false)
    {
        if (TribesToLoad.Count == 0)
        {
            return;
        }

        JSONLoader3.FormatLogger("Debug", "TribeUtils", $"Writing JSONLoaderV2's {typeof(Tribe).Name}'s Schema so that we can Lint against it.");
        WriteSchema.WriteJSONSchema<Tribe>("JSONLoaderV2");
        JSONLoader3.FormatLogger("Debug", "TribeUtils", $"Loading JSONLoaderV2's {typeof(Tribe).Name}'s Schema so that we can Lint against it.");
        List<string> Schema = LoadSchema.FindAndLoadSchema<Tribe>("JSONLoaderV2");
        
        foreach ((string pluginName, string file) in TribesToLoad)
        {
            JSONLoader3.FormatLogger("Debug", "TribeUtils", $"Linting {file} against Schema.");
            (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) =
                LintingTools.LintAgainstSchema<Tribe>(file, Schema, "JSONLoaderV2");
            if (!check)
            {
                continue;
            }

            JSONLoader3.FormatLogger("Debug", "TribeUtils", $"Linting {file} against Schema was Successful, attempting to Parse into a JSONLoaderV2's {typeof(Tribe).Name}.");
            if (reloading)
                ReloadOrParse(validatedJSON, file, pluginName);
            else
                Parse(validatedJSON, file, pluginName);
        }
    }
    
    private static void TrackTribeInfo(TribeManager.TribeInfo info)
    {
        if (info == null)
            return;

        int index = allJLDR2Tribes.FindIndex(x => x != null && x.guid == info.guid && x.name == info.name);
        
        if (index >= 0)
        {
            allJLDR2Tribes[index] = info;
            return;
        }

        allJLDR2Tribes.Add(info);
    }

    private static void TrackTribeInfo(List<TribeManager.TribeInfo> infos)
    {
        if (infos == null)
            return;

        foreach (TribeManager.TribeInfo info in infos)
        {
            TrackTribeInfo(info);
        }
    }
    
    /// <summary>
    /// This function handles the Parsing of a Tribe into the Game.
    /// </summary>
    /// <param name="JSONTribe">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Tribe.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    internal static void ReloadOrParse(List<(int depth, string propertyName, string propertyValue)> JSONTribe, string file, string pluginName)
    {
        TribeObject tribeObject = ParseObject(JSONTribe, file, pluginName);
        string JSONTribes = JSONTribe.First(x => x.depth == 1 && x.propertyName == "tribes").propertyValue;
        List<string> tribeObjects = LintingTools.GetArrayItems(JSONTribes);

        for (int i = 0; i < tribeObject.tribes.Count; i++)
        {
            TribeDataObject tribe = tribeObject.tribes[i];
            TribeManager.TribeInfo existingInfo = allJLDR2Tribes.FirstOrDefault(x => x != null && $"{x.guid}_{x.name}" == tribe.name);

            if (existingInfo == null)
            {
                tribe.ConvertTribeDataObjectIntoTribeInfo(TrackTribeInfo);
                continue;
            }

            if (tribe.fieldsToEdit == null || tribe.fieldsToEdit.Count == 0)
            {
                tribe.fieldsToEdit = ReloadableFieldResolver.GetReloadFields(LintingTools.GetObjectProperties(tribeObjects[i]), 2);
            }

            TrackTribeInfo(tribe.ConvertTribeDataObjectIntoTribeInfo(existingInfo));
        }
    }
    
    /// <summary>
    /// This function handles the Parsing of a Tribe into the Game.
    /// </summary>
    /// <param name="JSONTribe">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Tribe.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void Parse(List<(int depth, string propertyName, string propertyValue)> JSONTribe, string file, string pluginName)
    {
        TribeObject tribeObject = ParseObject(JSONTribe, file, pluginName);
        tribeObject.ConvertTribeObjectToTribeInfo(TrackTribeInfo);
    }

    /// <summary>
    /// This function handles the Parsing of a Tribe into the Game.
    /// </summary>
    /// <param name="JSONTribe">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Tribe.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<TribeManager.TribeInfo> ParseImmediate(List<(int depth, string propertyName, string propertyValue)> JSONTribe, string file, string pluginName)
    {
        TribeObject tribeObject = ParseObject(JSONTribe, file, pluginName);
        List<TribeManager.TribeInfo> infos = tribeObject.ConvertTribeObjectToTribeInfo();

        if (infos != null)
            TrackTribeInfo(infos);

        return infos;
    }
    
    /// <summary>
    /// Reloads the passed JSON into an existing TribeInfo.
    /// </summary>
    /// <param name="JSONTribe">The validated JSON representing the Tribe.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <param name="existingInfo">The TribeInfo to reload.</param>
    /// <returns>The reloaded TribeInfo.</returns>
    internal static TribeManager.TribeInfo ReloadImmediate(List<(int depth, string propertyName, string propertyValue)> JSONTribe, string file, string pluginName, TribeManager.TribeInfo existingInfo)
    {
        if (existingInfo == null)
            return null;
        TribeObject tribeObject = ParseObject(JSONTribe, file, pluginName);
        if (tribeObject.tribes.Count != 1)
        {
            JSONLoader3.FormatLogger("Error", "TribeUtils", "An individual Reload Operation must contain exactly one Tribe.");
            return null;
        }
        TribeDataObject tribe = tribeObject.tribes[0];
        string existingName = existingInfo.guid + "_" + existingInfo.name;
        if (tribe.name != existingName)
        {
            JSONLoader3.FormatLogger("Error", "TribeUtils", $"Attempted to reload '{existingName}' using a JSON definition associated with '{tribe.name}'.");
            return null;
        }
        if (tribe.fieldsToEdit == null || tribe.fieldsToEdit.Count == 0)
        {
            string JSONTribes = JSONTribe.First(x => x.depth == 1 && x.propertyName == "tribes").propertyValue;
            List<string> tribeObjects = LintingTools.GetArrayItems(JSONTribes);
            List<(int depth, string propertyName, string propertyValue)> tribeProperties = LintingTools.GetObjectProperties(tribeObjects[0]);
            tribe.fieldsToEdit = ReloadableFieldResolver.GetReloadFields(tribeProperties, 2);
        }
        return tribe.ConvertTribeDataObjectIntoTribeInfo(existingInfo);
    }

    /// <summary>
    /// This function handles the Parsing of a Tribe into the Game.
    /// </summary>
    /// <param name="JSONTribe">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Tribe.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static TribeObject ParseObject(List<(int depth, string propertyName, string propertyValue)> JSONTribe, string file, string pluginName)
    {
        List<(int depth, string propertyName, string propertyValue)> tribes = new List<(int depth, string propertyName, string propertyValue)>();
        List<TribeDataObject> tribesToPass = new List<TribeDataObject>();
        foreach ((int depth, string propertyName, string propertyValue) in JSONTribe)
        {
            if (propertyName == "tribes" && depth == 1)
            {
                List<string> tribeObjects = LintingTools.GetArrayItems(propertyValue);
                foreach (string tribe in tribeObjects)
                {
                    tribes = LintingTools.GetObjectProperties(tribe);

                    List<string> fieldsToEdit = new List<string>();
                    string name = "";
                    string modPrefix = "";
                    string tribeIcon = "";
                    bool appearInTribeChoices = false;
                    string choiceCardBackTexture = "";

                    foreach ((int depth2, string propertyName2, string propertyValue2) in tribes)
                    {
                        if (propertyName2 == "fieldsToEdit" && depth2 == 2)
                        {
                            fieldsToEdit = LintingTools.GetArrayItems(propertyValue2).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                            JSONLoader3.FormatLogger("Verbose", "TribeUtils", $"Found {propertyName2} with value of ({string.Join(", ", fieldsToEdit)}) successfully while parsing {typeof(Tribe).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "name" && depth2 == 2)
                        {
                            name = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "TribeUtils", $"Found {propertyName2} with value of ({name}) successfully while parsing {typeof(Tribe).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if ((propertyName2 == "modPrefix" && depth2 == 2) || (propertyName2 == "guid" && depth2 == 2))
                        {
                            modPrefix = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "TribeUtils", $"Found {propertyName2} with value of ({modPrefix}) successfully while parsing {typeof(Tribe).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "tribeIcon" && depth2 == 2)
                        {
                            tribeIcon = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "TribeUtils", $"Found {propertyName2} with value of ({tribeIcon}) successfully while parsing {typeof(Tribe).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "appearInTribeChoices" && depth2 == 2)
                        {
                            appearInTribeChoices = bool.Parse(propertyValue2);
                            JSONLoader3.FormatLogger("Verbose", "TribeUtils", $"Found {propertyName2} with value of ({appearInTribeChoices}) successfully while parsing {typeof(Tribe).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "choiceCardBackTexture" && depth2 == 2)
                        {
                            choiceCardBackTexture = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "TribeUtils", $"Found {propertyName2} with value of ({choiceCardBackTexture}) successfully while parsing {typeof(Tribe).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }
                    }
                    
                    if (modPrefix.IsNullOrWhitespace())
                    {
                        modPrefix = JSONLoader3.PluginGuid;
                    }

                    TribeDataObject tribeDataObject = new TribeDataObject(fieldsToEdit, name, tribeIcon, modPrefix, appearInTribeChoices, choiceCardBackTexture, file, pluginName);
                    tribesToPass.Add(tribeDataObject);
                }
            }
        }

        return new TribeObject(tribesToPass, file, pluginName);
    }
}