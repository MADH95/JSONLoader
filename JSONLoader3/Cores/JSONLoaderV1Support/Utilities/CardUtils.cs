using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using DiskCardGame;
using JSONLoader3.Cores.JSONLoaderV1Support.Objects;
using JSONLoader3.Peripheral.JSON_LINT;
using JSONLoader3.Peripheral.JSON_SCHEMA;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;
using JSONLoader3.Subperipheral.JSONLoaderTranslatables;
using Card = JSONLoader3.Cores.JSONLoaderV1Support.Schemas.Card;

namespace JSONLoader3.Cores.JSONLoaderV1Support.Utilities;

/// <summary>
/// A class for <see cref="JSONLoaderV1Support.Schemas.Card"/> related Utilities.
/// </summary>
public class CardUtils
{
    /// <summary>
    /// A list of all the <see cref="JSONLoaderV1Support.Schemas.Card"/> Files in which we need to load.
    /// </summary>
    internal static List<(string pluginName, string file)> CardsToLoad = new List<(string pluginName, string file)>();

    /// <summary>
    /// An internal facing List of all JLDR <see cref="JSONLoaderV1Support.Schemas.Card"/>s passed to the API.
    /// </summary>
    internal static List<CardInfo> allJLDRCards = new List<CardInfo>();

    /// <summary>
    /// A public facing read-only collection of all JLDR <see cref="JSONLoaderV1Support.Schemas.Card"/>s passed to the API.
    /// </summary>
    public static ReadOnlyCollection<CardInfo> allJLDRCardsPublic => allJLDRCards.AsReadOnly();
    
    private static readonly Dictionary<string, string> ReloadAlternativeNames = new()
    {
        { "cost", "bloodCost" }
    };

    /// <summary>
    /// A function to handle the loading of <see cref="JSONLoaderV1Support.Schemas.Card"/>'s.
    /// </summary>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void HandleCards(bool reloading = false)
    {
        if (CardsToLoad.Count == 0)
        {
            return;
        }

        JSONLoader3.FormatLogger("Debug", "CardUtils", $"Writing JSONLoaderV1's {typeof(Card).Name}'s Schema so that we can Lint against it.");
        WriteSchema.WriteJSONSchema<Card>("JSONLoaderV1");
        JSONLoader3.FormatLogger("Debug", "CardUtils", $"Loading JSONLoaderV1's {typeof(Card).Name}'s Schema so that we can Lint against it.");
        List<string> Schema = LoadSchema.FindAndLoadSchema<Card>("JSONLoaderV1");
        
        foreach ((string pluginName, string file) in CardsToLoad)
        {
            JSONLoader3.FormatLogger("Debug", "CardUtils", $"Linting {file} against Schema.");
            (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = LintingTools.LintAgainstSchema<Card>(file, Schema, "JSONLoaderV1");
            if (!check)
            {
                continue;
            }
            JSONLoader3.FormatLogger("Debug", "CardUtils", $"Linting {file} against Schema was Successful, attempting to Parse into a JSONLoaderV1's {typeof(Card).Name}.");
            if (reloading)
                ReloadOrParse(validatedJSON, file, pluginName);
            else
                Parse(validatedJSON, file, pluginName);
        }
    }
    
    private static void TrackCardInfo(CardInfo info)
    {
        if (info == null)
            return;

        int index = allJLDRCards.FindIndex(x => x != null && x.name == info.name);

        if (index >= 0)
        {
            allJLDRCards[index] = info;
            return;
        }

        allJLDRCards.Add(info);
    }
    
    internal static void ReloadOrParse(List<(int depth, string propertyName, string propertyValue)> JSONCard, string file, string pluginName)
    {
        CardObject objectCard = ParseObject(JSONCard, file, pluginName);
        CardInfo existingInfo = allJLDRCards.FirstOrDefault(x => x.name == objectCard.name);
        if (existingInfo == null)
        {
            Parse(JSONCard, file, pluginName);
            return;
        }
        TrackCardInfo(ReloadImmediate(JSONCard, file, pluginName, existingInfo));
    }
    
    /// <summary>
    /// Used for Normal Loader Parsing.
    /// </summary>
    /// <param name="JSONCard">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Card.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void Parse(List<(int depth, string propertyName, string propertyValue)> JSONCard, string file, string pluginName)
    {
        CardObject objectCard = ParseObject(JSONCard, file, pluginName);
        objectCard.ConvertCardObjectToCardInfo(info =>
        {
            if (info == null)
            {
                JSONLoader3.FormatLogger("Error", "CardUtils", "Returning early because the resultant info was null. The error that caused this is on the previous line from the CardObject class.");
                return;
            }
            TrackCardInfo(info);
        });
    }
    
    /// <summary>
    /// Used for Immediate Parsing.
    /// </summary>
    /// <param name="JSONCard">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Card.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static CardInfo ParseImmediate(List<(int depth, string propertyName, string propertyValue)> JSONCard, string file, string pluginName)
    {
        CardObject objectCard = ParseObject(JSONCard, file, pluginName);
        CardInfo info = objectCard.ConvertCardObjectToCardInfo();
        if (info != null)
            TrackCardInfo(info);
        return info;
    }
    
    /// <summary>
    /// Reloads the passed JSON into an existing CardInfo.
    /// </summary>
    /// <param name="JSONCard">The validated JSON representing the Card.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <param name="existingInfo">The CardInfo to reload.</param>
    /// <returns>The reloaded CardInfo.</returns>
    internal static CardInfo ReloadImmediate(List<(int depth, string propertyName, string propertyValue)> JSONCard, string file, string pluginName, CardInfo existingInfo)
    {
        if (existingInfo == null)
            return null;
        CardObject objectCard = ParseObject(JSONCard, file, pluginName);
        if (objectCard.name != existingInfo.name)
        {
            JSONLoader3.FormatLogger("Error", "CardUtils", $"Attempted to reload '{existingInfo.name}' using a JSON definition associated with '{objectCard.name}'.");
            return null;
        }
        if (objectCard.fieldsToEdit == null || objectCard.fieldsToEdit.Count == 0)
            objectCard.fieldsToEdit = ReloadableFieldResolver.GetReloadFields(JSONCard, alternativeNames: ReloadAlternativeNames);
        return objectCard.ConvertCardObjectToCardInfo(existingInfo);
    }

    /// <summary>
    /// This function handles the Parsing of a Card into the Game.
    /// </summary>
    /// <param name="JSONCard">A List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value) representing the Card.</param>
    /// <param name="file">The full Path to the File.</param>
    /// <param name="pluginName">The full Path to the Plugin.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static CardObject ParseObject(List<(int depth, string propertyName, string propertyValue)> JSONCard, string file, string pluginName)
    {
        List<string> fieldsToEdit = new List<string>();
        string name = string.Empty;
        string modPrefix = string.Empty;
        string displayedName = string.Empty;
        string description = string.Empty;
        List<string> metaCategories = new List<string>();
        string cardComplexity = "Vanilla";
        string temple = "Nature";
        int baseAttack = 0;
        int baseHealth = 1;
        bool hideAttackAndHealth = false;
        int bloodCost = 0;
        int bonesCost = 0;
        int energyCost = 0;
        List<string> gemColors = new List<string>();
        string specialStatIcon = string.Empty;
        List<string> tribes = new List<string>();
        List<string> traits = new List<string>();
        List<string> specialAbilities = new List<string>();
        List<string> abilities = new List<string>();
        List<AbilityData> customAbilities = new List<AbilityData>();
        List<SpecialAbilityData> customSpecialAbilities = new List<SpecialAbilityData>();
        EvolveData evolution = null;
        string defaultEvolutionName = string.Empty;
        TailData tail = null;
        IceCubeData iceCube = null;
        bool flipPortraitForStrafe = false;
        bool onePerDeck = false;
        List<string> appearanceBehaviour = new List<string>();
        string texture = string.Empty;
        string altTexture = string.Empty;
        string emissionTexture = string.Empty;
        string titleGraphic = string.Empty;
        string pixelTexture = string.Empty;
        List<string> decals = new List<string>();
        List<TranslatableString> translatables = new List<TranslatableString>();
        TranslatableString translatableDisplayedName = new TranslatableString("displayedName");
        TranslatableString translatableDescription = new TranslatableString("description");
        TranslatableString translatableDefaultEvolutionName = new TranslatableString("defaultEvolutionName");

        foreach ((int depth, string propertyName, string propertyValue) in JSONCard)
        {
            if (propertyName == "fieldsToEdit" && depth == 1)
            {
                fieldsToEdit = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", fieldsToEdit)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "name" && depth == 1)
            {
                name = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({name}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }
            
            if ((propertyName == "modPrefix" && depth == 1) || (propertyName == "guid" && depth==1))
            {
                modPrefix = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({modPrefix}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "displayedName" && depth == 1)
            {
                displayedName = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({displayedName}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "description" && depth == 1)
            {
                description = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({description}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "metaCategories" && depth == 1)
            {
                metaCategories = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", metaCategories)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "cardComplexity" && depth == 1)
            {
                cardComplexity = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({cardComplexity}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "temple" && depth == 1)
            {
                temple = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({temple}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "baseAttack" && depth == 1)
            {
                baseAttack = int.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({baseAttack}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "baseHealth" && depth == 1)
            {
                baseHealth = int.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({baseHealth}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "hideAttackAndHealth" && depth == 1)
            {
                hideAttackAndHealth = bool.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({hideAttackAndHealth}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if ((propertyName == "bloodCost" && depth == 1) || (propertyName == "cost" && depth == 1))
            {
                bloodCost = int.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({bloodCost}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "bonesCost" && depth == 1)
            {
                bonesCost = int.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({bonesCost}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "energyCost" && depth == 1)
            {
                energyCost = int.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({energyCost}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "gemColors" && depth == 1)
            {
                gemColors = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", gemColors)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "specialStatIcon" && depth == 1)
            {
                specialStatIcon = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({specialStatIcon}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "tribes" && depth == 1)
            {
                tribes = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", tribes)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "traits" && depth == 1)
            {
                traits = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", traits)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "specialAbilities" && depth == 1)
            {
                specialAbilities = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", specialAbilities)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "abilities" && depth == 1)
            {
                abilities = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", abilities)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "customAbilities" && depth == 1)
            {
                List<string> customAbilityObjects = LintingTools.GetArrayItems(propertyValue);

                foreach (string customAbilityObject in customAbilityObjects)
                {
                    List<(int depth, string propertyName, string propertyValue)> ability = LintingTools.GetObjectProperties(customAbilityObject);
                    string abilityName = ability.First(x => x.propertyName == "name").propertyValue.Trim('"');
                    string guid = ability.First(x => x.propertyName == "GUID").propertyValue.Trim('"');
                    customAbilities.Add(new AbilityData(abilityName, guid));
                }

                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", customAbilities)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "customSpecialAbilities" && depth == 1)
            {
                List<string> customSpecialAbilityObjects = LintingTools.GetArrayItems(propertyValue);

                foreach (string customSpecialAbilityObject in customSpecialAbilityObjects)
                {
                    List<(int depth, string propertyName, string propertyValue)> specialAbility = LintingTools.GetObjectProperties(customSpecialAbilityObject);
                    string abilityName = specialAbility.First(x => x.propertyName == "name").propertyValue.Trim('"');
                    string guid = specialAbility.First(x => x.propertyName == "GUID").propertyValue.Trim('"');
                    customSpecialAbilities.Add(new SpecialAbilityData(abilityName, guid));
                }

                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", customSpecialAbilities)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "evolution" && depth == 1)
            {
                List<(int depth, string propertyName, string propertyValue)> evolutionData = LintingTools.GetObjectProperties(propertyValue);
                string evolutionName = evolutionData.First(x => x.propertyName == "name").propertyValue.Trim('"');
                int turnsToEvolve = 1;
                string turnsValue = evolutionData.FirstOrDefault(x => x.propertyName == "turnsToEvolve").propertyValue;
                if (int.TryParse(turnsValue?.Trim('"'), out int parsedTurns))
                {
                    turnsToEvolve = parsedTurns;
                }
                evolution = new EvolveData(evolutionName, turnsToEvolve);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({evolution}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "defaultEvolutionName" && depth == 1)
            {
                defaultEvolutionName = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({defaultEvolutionName}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "tail" && depth == 1)
            {
                List<(int depth, string propertyName, string propertyValue)> tailData = LintingTools.GetObjectProperties(propertyValue);
                string tailName = tailData.First(x => x.propertyName == "name").propertyValue.Trim('"');
                string tailLostPortrait = tailData.FirstOrDefault(x => x.propertyName == "tailLostPortrait").propertyValue?.Trim('"') ?? string.Empty;
                tail = new TailData(tailName, tailLostPortrait);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({tail}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "iceCube" && depth == 1)
            {
                List<(int depth, string propertyName, string propertyValue)> iceCubeData = LintingTools.GetObjectProperties(propertyValue);
                string creatureWithin = iceCubeData.First(x => x.propertyName == "creatureWithin").propertyValue.Trim('"');
                iceCube = new IceCubeData(creatureWithin);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({iceCube}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "flipPortraitForStrafe" && depth == 1)
            {
                flipPortraitForStrafe = bool.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({flipPortraitForStrafe}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "onePerDeck" && depth == 1)
            {
                onePerDeck = bool.Parse(propertyValue);
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({onePerDeck}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "appearanceBehaviour" && depth == 1)
            {
                appearanceBehaviour = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", appearanceBehaviour)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "texture" && depth == 1)
            {
                texture = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({texture}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "altTexture" && depth == 1)
            {
                altTexture = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({altTexture}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "emissionTexture" && depth == 1)
            {
                emissionTexture = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({emissionTexture}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "titleGraphic" && depth == 1)
            {
                titleGraphic = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({titleGraphic}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "pixelTexture" && depth == 1)
            {
                pixelTexture = propertyValue.Trim('\"');
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({pixelTexture}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }

            if (propertyName == "decals" && depth == 1)
            {
                decals = LintingTools.GetArrayItems(propertyValue).Select(x => x.Trim().Trim('"')).Where(x => !string.IsNullOrEmpty(x)).ToList();
                JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({string.Join(", ", decals)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
            }
            
            foreach (string lang in GetAllLanguageCodesUtil.TranslationCodes)
            {
                if (propertyName == $"displayedName_{lang}" && depth == 1)
                {
                    translatableDisplayedName.ReplaceTranslation(lang, propertyValue.Trim('\"'));
                    JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({translatableDisplayedName.GetTranslation(lang)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                }
                if (propertyName == $"description_{lang}" && depth == 1)
                {
                    translatableDescription.ReplaceTranslation(lang, propertyValue.Trim('\"'));
                    JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({translatableDescription.GetTranslation(lang)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                }
                if (propertyName == $"defaultEvolutionName_{lang}" && depth == 1)
                {
                    translatableDefaultEvolutionName.ReplaceTranslation(lang, propertyValue.Trim('\"'));
                    JSONLoader3.FormatLogger("Verbose", "CardUtils", $"Found {propertyName} with value of ({translatableDefaultEvolutionName.GetTranslation(lang)}) successfully while parsing {typeof(Card).Name} from {Path.GetFileNameWithoutExtension(pluginName)} specifically {Path.GetFileNameWithoutExtension(file)}.");
                }
            }
        }
        
        translatables.Add(translatableDisplayedName);
        translatables.Add(translatableDescription);
        translatables.Add(translatableDefaultEvolutionName);

        return new CardObject(fieldsToEdit, name, modPrefix, displayedName, description, metaCategories, cardComplexity, temple, baseAttack, baseHealth, hideAttackAndHealth, bloodCost, bonesCost, energyCost, gemColors, specialStatIcon, tribes, traits, specialAbilities, abilities, customAbilities, customSpecialAbilities, evolution, defaultEvolutionName, tail, iceCube, flipPortraitForStrafe, onePerDeck, appearanceBehaviour, texture, altTexture, emissionTexture, titleGraphic, pixelTexture, decals, translatables, file, pluginName);
    }
}