using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using DiskCardGame;
using JSONLoader3.Cores.JSONLoaderV2Support.Objects;
using JSONLoader3.Peripheral.JSON_LINT;
using JSONLoader3.Peripheral.JSON_SCHEMA;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;
using JSONLoader3.Subperipheral.JSONLoaderTranslatables;
using Sirenix.Utilities;
using Deck = JSONLoader3.Cores.JSONLoaderV2Support.Schemas.Deck;

namespace JSONLoader3.Cores.JSONLoaderV2Support.Utilities;

/// <summary>
/// A class for <see cref="JSONLoaderV2Support.Schemas.Deck"/> related Utilities.
/// </summary>
public class DeckUtils
{
    /// <summary>
    /// A list of all the <see cref="JSONLoaderV2Support.Schemas.Deck"/> Files in which we need to load.
    /// </summary>
    internal static List<(string pluginName, string file)> StarterDecksToLoad = new List<(string pluginName, string file)>();

    /// <summary>
    /// An internal facing List of all JLDR2 <see cref="JSONLoaderV2Support.Schemas.Deck"/>s passed to the API.
    /// </summary>
    internal static List<StarterDeckInfo> allJLDR2Decks = new List<StarterDeckInfo>();

    /// <summary>
    /// A public facing read-only collection of all JLDR2 <see cref="JSONLoaderV2Support.Schemas.Deck"/>s passed to the API.
    /// </summary>
    public static ReadOnlyCollection<StarterDeckInfo> allJLDR2DecksPublic => allJLDR2Decks.AsReadOnly();

    /// <summary>
    /// A function to handle the loading of <see cref="JSONLoaderV2Support.Schemas.Deck"/>'s.
    /// </summary>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void HandleDecks(bool reloading = false)
    {
        if (StarterDecksToLoad.Count == 0)
        {
            return;
        }

        JSONLoader3.FormatLogger("Debug", "DeckUtils", $"Writing JSONLoaderV2's {typeof(Deck).Name}'s Schema so that we can Lint against it.");
        WriteSchema.WriteJSONSchema<Deck>("JSONLoaderV2");
        JSONLoader3.FormatLogger("Debug", "DeckUtils", $"Loading JSONLoaderV2's {typeof(Deck).Name}'s Schema so that we can Lint against it.");
        List<string> Schema = LoadSchema.FindAndLoadSchema<Deck>("JSONLoaderV2");
        
        foreach ((string pluginName, string file) in StarterDecksToLoad)
        {
            JSONLoader3.FormatLogger("Debug", "DeckUtils", $"Linting {file} against Schema.");
            (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = LintingTools.LintAgainstSchema<Deck>(file, Schema, "JSONLoaderV2");
            if (!check)
            {
                continue;
            }

            JSONLoader3.FormatLogger("Debug", "DeckUtils", $"Linting {file} against Schema was Successful, attempting to Parse into a JSONLoaderV2's {typeof(Deck).Name}.");
            if (reloading)
                ReloadOrParse(validatedJSON, file, pluginName);
            else
                Parse(validatedJSON, file, pluginName);
        }
    }

    private static void TrackStarterDeckInfo(StarterDeckInfo info)
    {
        if (info == null)
            return;

        int index = allJLDR2Decks.FindIndex(x => x != null && x.name == info.name);

        if (index >= 0)
        {
            allJLDR2Decks[index] = info;
            return;
        }

        allJLDR2Decks.Add(info);
    }

    private static void TrackStarterDeckInfo(List<StarterDeckInfo> infos)
    {
        if (infos == null)
            return;

        foreach (StarterDeckInfo info in infos)
        {
            TrackStarterDeckInfo(info);
        }
    }

    /// <summary>
    /// This function handles the Parsing of a Starter Deck into the Game.
    /// </summary>
    /// <param name="JSONStarterDeck">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Starter Deck.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>'
    internal static void ReloadOrParse(List<(int depth, string propertyName, string propertyValue)> JSONStarterDeck, string file, string pluginName)
    {
        DeckObject deckObject = ParseObject(JSONStarterDeck, file, pluginName);
        string JSONDecks = JSONStarterDeck.First(x => x.depth == 1 && x.propertyName == "decks").propertyValue;
        List<string> deckObjects = LintingTools.GetArrayItems(JSONDecks);

        for (int i = 0; i < deckObject.decks.Count; i++)
        {
            DeckDataObject deck = deckObject.decks[i];
            string targetName = deck.name;

            if (deck.fieldsToEdit != null && deck.fieldsToEdit.Count > 0)
            {
                string prefix = deck.modPrefix + "_";
                if (targetName.StartsWith(prefix, System.StringComparison.Ordinal))
                    targetName = targetName.Substring(prefix.Length);
            }

            StarterDeckInfo existingInfo = allJLDR2Decks.FirstOrDefault(x => x != null && x.name == targetName);
            JSONLoader3.FormatLogger("Debug", "DeckUtils", $"Reloading Deck '{deck.name}'. " + $"FieldsToEdit: {string.Join(", ", deck.fieldsToEdit ?? new List<string>())}. " + $"Existing Info: {existingInfo?.name ?? "NULL"}. " + $"Incoming Title: '{deck.title}'. " + $"Existing Title: '{existingInfo?.title ?? "NULL"}'.");
            if (existingInfo == null)
            {
                deck.ConvertDeckDataObjectToStarterDeckInfo(TrackStarterDeckInfo);
                continue;
            }

            if (deck.fieldsToEdit == null || deck.fieldsToEdit.Count == 0)
            {
                deck.fieldsToEdit = ReloadableFieldResolver.GetReloadFields(LintingTools.GetObjectProperties(deckObjects[i]), 2);
            }

            TrackStarterDeckInfo(deck.ConvertDeckDataObjectToStarterDeckInfo(existingInfo));
        }
    }
    
    /// <summary>
    /// This function handles the Parsing of a Starter Deck into the Game.
    /// </summary>
    /// <param name="JSONStarterDeck">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Starter Deck.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void Parse(List<(int depth, string propertyName, string propertyValue)> JSONStarterDeck, string file, string pluginName)
    {
        DeckObject deckObject = ParseObject(JSONStarterDeck, file, pluginName);
        deckObject.ConvertDeckObjectToStarterDeckInfo(TrackStarterDeckInfo);
    }
    
    /// <summary>
    /// This function handles the Parsing of a Starter Deck into the Game.
    /// </summary>
    /// <param name="JSONStarterDeck">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Starter Deck.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<StarterDeckInfo> ParseImmediate(List<(int depth, string propertyName, string propertyValue)> JSONStarterDeck, string file, string pluginName)
    {
        DeckObject deckObject = ParseObject(JSONStarterDeck, file, pluginName);
        List<StarterDeckInfo> infos = deckObject.ConvertDeckObjectToStarterDeckInfo();

        if (infos != null)
            TrackStarterDeckInfo(infos);

        return infos;
    }
    
    /// <summary>
    /// Reloads the passed JSON into an existing StarterDeckInfo.
    /// </summary>
    /// <param name="JSONStarterDeck">The validated JSON representing the Starter Deck.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <param name="existingInfo">The StarterDeckInfo to reload.</param>
    /// <returns>The reloaded StarterDeckInfo.</returns>
    internal static StarterDeckInfo ReloadImmediate(List<(int depth, string propertyName, string propertyValue)> JSONStarterDeck, string file, string pluginName, StarterDeckInfo existingInfo)
    {
        if (existingInfo == null)
            return null;
        DeckObject deckObject = ParseObject(JSONStarterDeck, file, pluginName);
        if (deckObject.decks.Count != 1)
        {
            JSONLoader3.FormatLogger("Error", "DeckUtils", "An individual Reload Operation must contain exactly one Starter Deck.");
            return null;
        }
        DeckDataObject deck = deckObject.decks[0];
        if (deck.name != existingInfo.name)
        {
            JSONLoader3.FormatLogger("Error", "DeckUtils", $"Attempted to reload '{existingInfo.name}' using a JSON definition associated with '{deck.name}'.");
            return null;
        }
        if (deck.fieldsToEdit == null || deck.fieldsToEdit.Count == 0)
        {
            string JSONDecks = JSONStarterDeck.First(x => x.depth == 1 && x.propertyName == "decks").propertyValue;
            List<string> deckObjects = LintingTools.GetArrayItems(JSONDecks);
            List<(int depth, string propertyName, string propertyValue)> deckProperties = LintingTools.GetObjectProperties(deckObjects[0]);
            deck.fieldsToEdit = ReloadableFieldResolver.GetReloadFields(deckProperties, 2);
        }
        return deck.ConvertDeckDataObjectToStarterDeckInfo(existingInfo);
    }

    /// <summary>
    /// This function handles the Parsing of a Starter Deck into the Game.
    /// </summary>
    /// <param name="JSONStarterDeck">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Starter Deck.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static DeckObject ParseObject(List<(int depth, string propertyName, string propertyValue)> JSONStarterDeck, string file, string pluginName)
    {
        List<(int depth, string propertyName, string propertyValue)> decks = new List<(int depth, string propertyName, string propertyValue)>();
        List<DeckDataObject> decksToPass = new List<DeckDataObject>();
        foreach ((int depth, string propertyName, string propertyValue) in JSONStarterDeck)
        {
            if (propertyName == "decks" && depth == 1)
            {
                List<string> deckObjects = LintingTools.GetArrayItems(propertyValue);

                foreach (string deck in deckObjects)
                {
                    decks = LintingTools.GetObjectProperties(deck);

                    JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName} with value of ({string.Join(", ", decks.Select(x => $"{x.propertyName}: {x.propertyValue}"))}) successfully while parsing {typeof(JSONLoaderV2Support.Schemas.Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");

                    List<string> fieldsToEdit = new List<string>();
                    string name = "";
                    string modPrefix = "";
                    string title = " ";
                    List<string> cards = new List<string>();
                    string iconTexture = "";
                    int unlockLevel = 0;
                    List<TranslatableString> translatables = new List<TranslatableString>();
                    TranslatableString translatableTitle = new TranslatableString("title");
                    foreach ((int depth2, string propertyName2, string propertyValue2) in decks)
                    {
                        if (propertyName2 == "fieldsToEdit" && depth2 == 2)
                        {
                            fieldsToEdit = LintingTools.GetArrayItems(propertyValue2).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({string.Join(", ", fieldsToEdit)}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "name" && depth2 == 2)
                        {
                            name = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({name}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if ((propertyName2 == "modPrefix" && depth2 == 2) || (propertyName2 == "guid" && depth2 == 2))
                        {
                            modPrefix = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({modPrefix}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "title" && depth2 == 2)
                        {
                            title = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({title}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "cards" && depth2 == 2)
                        {
                            cards = LintingTools.GetArrayItems(propertyValue2).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({string.Join(", ", cards)}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "iconTexture" && depth2 == 2)
                        {
                            iconTexture = propertyValue2.Trim('\"');
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({iconTexture}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }

                        if (propertyName2 == "unlockLevel" && depth2 == 2)
                        {
                            unlockLevel = int.Parse(propertyValue2);
                            JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({unlockLevel}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                        }
                        
                        foreach (string lang in GetAllLanguageCodesUtil.TranslationCodes)
                        {
                            if (propertyName2 == $"title_{lang}" && depth2 == 2)
                            {
                                translatableTitle.ReplaceTranslation(lang, propertyValue2.Trim('\"'));
                                JSONLoader3.FormatLogger("Verbose", "DeckUtils", $"Found {propertyName2} with value of ({translatableTitle.GetTranslation(lang)}) successfully while parsing {typeof(Deck).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                            }
                        }
                    }

                    if (modPrefix.IsNullOrWhitespace())
                    {
                        modPrefix = JSONLoader3.PluginGuid;
                    }
                    
                    translatables.Add(translatableTitle);

                    DeckDataObject deckDataObject = new DeckDataObject(fieldsToEdit, name, modPrefix, title, cards, iconTexture, unlockLevel, translatables, file, pluginName);
                    decksToPass.Add(deckDataObject);
                }
            }
        }

        return new DeckObject(decksToPass, file, pluginName);
    }
}