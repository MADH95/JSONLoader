using System;
using System.Collections.Generic;
using System.Linq;
using DiskCardGame;
using InscryptionAPI.Ascension;
using InscryptionAPI.Localizing;
using JSONLoader3.Subperipheral.ImageHandling;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;
using JSONLoader3.Subperipheral.JSONLoaderTranslatables;
using Sirenix.Utilities;
using UnityEngine;

namespace JSONLoader3.Cores.JSONLoaderV2Support.Objects;

/// <summary>
/// An Object resembling the StarterDeck List.
/// </summary>
public class DeckObject
{
    /// <summary>
    /// The List of Decks in the DeckObject.
    /// </summary>
    public List<DeckDataObject> decks {get; set;}
    /// <summary>
    /// The JSON File.
    /// </summary>
    internal string file { get; set; }
    /// <summary>
    /// The Plugin In Which the Starter Deck originates.
    /// </summary>
    internal string pluginName { get; set; }

    /// <summary>
    /// Creates the Deck Object.
    /// </summary>
    /// <param name="decks"><see cref="decks"/></param>
    /// <param name="file"><see cref="file"/></param>
    /// <param name="pluginName"><see cref="pluginName"/></param>
    public DeckObject(List<DeckDataObject> decks, string file, string pluginName)
    {
        this.decks = decks;
        this.file = file;
        this.pluginName = pluginName;
    }

    /// <summary>
    /// Converts the Deck Object to a List of <see cref="StarterDeckInfo"/>
    /// </summary>
    /// <returns>A List of <see cref="StarterDeckInfo"/></returns>
    public List<StarterDeckInfo> ConvertDeckObjectToStarterDeckInfo()
    {
        List<StarterDeckInfo> infos = new List<StarterDeckInfo>();
        foreach (DeckDataObject deck in decks)
        {
            StarterDeckInfo info = deck.ConvertDeckDataObjectToStarterDeckInfo();
            if (info == null)
            {
                JSONLoader3.FormatLogger("Error", "DeckObject", "Skipping Starter Deck Info because the resultant info was null. The error that caused this is on the previous line.");
                continue;
            }
            infos.Add(info);
        }

        if (infos.Count == 0)
        {
            JSONLoader3.FormatLogger("Error", "DeckObject", "Returning early because the resultant list of info was null. The error that caused this is on one of the the previous lines from the DeckObject class.");
            return null;
        }

        return infos;
    }
    
    /// <summary>
    /// Converts the given DeckObject into a List of StarterDeckInfo, moving the conversion to the <c>Return Call</c>, until the attempted modification becomes available, if necessary.
    /// </summary>
    /// <param name="onConverted">The callback invoked upon completion of the conversion, which will receive the resultant List of <see cref="StarterDeckInfo"/>.</param>
    /// <param name="priority">The Priority if the <c>Return Call</c> if the conversion ends up needing to be one, the default -1 represents highest priority.</param>
    public void ConvertDeckObjectToStarterDeckInfo(Action<StarterDeckInfo> onConverted, int priority = -1)
    {
        foreach (DeckDataObject deck in decks)
        {
            deck.ConvertDeckDataObjectToStarterDeckInfo(info =>
            {
                if (info == null)
                {
                    JSONLoader3.FormatLogger("Error", "DeckObject", "Skipping Starter Deck Info because the resultant info was null.");
                    return;
                }
                onConverted(info);
            }, priority);
        }
    }
}

/// <summary>
/// An Object resembling the Individual Starter Deck.
/// </summary>
public class DeckDataObject
{
    /// <summary>
    /// The Fields In Which Will be overwrote for the deck with the associated name.
    /// </summary>
    public List<string> fieldsToEdit { get; set; }
    /// <summary>
    /// The Starter Decks Name.
    /// </summary>
    public string name { get; set; }
    /// <summary>
    /// The Starter Decks Mod Prefix.
    /// </summary>
    public string modPrefix { get; set; }
    /// <summary>
    /// The Starter Decks title.
    /// </summary>
    public string title { get; set; }
    /// <summary>
    /// The Starter Decks Cards.
    /// </summary>
    public List<string> cards { get; set; }
    /// <summary>
    /// The Starter Decks IconTexture.
    /// </summary>
    public string iconTexture { get; set; }
    /// <summary>
    /// The Starter Decks UnlockLevel.
    /// </summary>
    public int unlockLevel { get; set; }
    /// <summary>
    /// A list of all TranslatableStrings.
    /// </summary>
    public List<TranslatableString> translatables { get; set; }
    /// <summary>
    /// The JSON File.
    /// </summary>
    internal string file { get; set; }
    /// <summary>
    /// The Plugin In Which the Starter Deck originates.
    /// </summary>
    internal string pluginName { get; set; }

    /// <summary>
    /// Creates A DeckDataObject.
    /// </summary>
    /// <param name="fieldsToEdit"><see cref="fieldsToEdit"/></param>
    /// <param name="name"><see cref="name"/></param>
    /// <param name="modPrefix"><see cref="modPrefix"/></param>
    /// <param name="title"><see cref="title"/></param>
    /// <param name="cards"><see cref="cards"/></param>
    /// <param name="iconTexture"><see cref="iconTexture"/></param>
    /// <param name="unlockLevel"><see cref="unlockLevel"/></param>
    /// <param name="translatables"><see cref="translatables"/></param>
    /// <param name="file"><see cref="file"/></param>
    /// <param name="pluginName"><see cref="pluginName"/></param>
    public DeckDataObject(List<string> fieldsToEdit, string name, string modPrefix = "", string title = "", List<string> cards = null, string iconTexture = "", int unlockLevel = 0, List<TranslatableString> translatables = null, string file = "", string pluginName = "")
    {
        this.fieldsToEdit = fieldsToEdit;
        this.name = (modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_" + name;
        this.modPrefix = (modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix);
        this.title = title;
        this.cards = cards;
        this.iconTexture = iconTexture;
        this.unlockLevel = unlockLevel;
        this.translatables = translatables;
        this.file = file;
        this.pluginName = pluginName;
    }
    
    /// <summary>
    /// Converts the DeckDataObject into a <see cref="StarterDeckInfo"/>.
    /// </summary>
    /// <returns>A <see cref="StarterDeckInfo"/>.</returns>
    public StarterDeckInfo ConvertDeckDataObjectToStarterDeckInfo()
    {
        return ConvertDeckDataObjectToStarterDeckInfo((StarterDeckInfo)null);
    }

    /// <summary>
    /// Converts the DeckDataObject into a <see cref="StarterDeckInfo"/>.
    /// </summary>
    /// <returns>A <see cref="StarterDeckInfo"/>.</returns>
    internal StarterDeckInfo ConvertDeckDataObjectToStarterDeckInfo(StarterDeckInfo reloadTarget)
    {
        StarterDeckInfo info = null;

        if (reloadTarget != null)
            fieldsToEdit ??= new List<string>();
        if (reloadTarget != null || !fieldsToEdit.IsNullOrEmpty())
        {
            StarterDeckInfo infoTemp = reloadTarget ?? StarterDeckManager.AllDeckInfos.FirstOrDefault(x => x.name == name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", ""));
            if (infoTemp == null)
            {
                JSONLoader3.FormatLogger("Error", "DeckObject", $"Failed to find the specified StarterDeckInfo associated with {name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", "")}");
                return null;
            }
            if (infoTemp != null)
            {
                info = infoTemp;

                if (fieldsToEdit.Contains("title"))
                {
                    if (!string.IsNullOrEmpty(title))
                    {
                        JSONLoader3.FormatLogger("Debug", "DeckObject", $"Modifying Deck '{info.name}' Title from '{info.title}' to '{title}'. " + $"Explicit Reload Target: {reloadTarget != null}.");
                        info.title = title;

                        foreach (string lang in GetAllLanguageCodesUtil.TranslationCodes)
                        {
                            TranslatableString translatable = translatables.Where(x => x.TiedTo == "title").First();
                            string translation = translatable.GetTranslation(lang);
                            Language language = translatable.GetLanguage(lang);
                            if (string.IsNullOrEmpty(translation) || language == Language.NUM_LANGUAGES)
                                continue;
                            LocalizationManager.Translate((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix), name + "_title", title, translation, language);
                        }
                    }
                }

                if (fieldsToEdit.Contains("cards"))
                {
                    if (cards != null)
                    {
                        ReferenceResolver.ResolveCardReferences(cards.Where(x => !string.IsNullOrEmpty(x)).ToList(), references => info.cards = references, context: $"Starter Deck '{info.name}' [Card List Modification] from the following file: {file}");
                    }
                }

                if (fieldsToEdit.Contains("iconTexture"))
                {
                    if (!string.IsNullOrEmpty(iconTexture))
                    {
                        Sprite sprite = ScanImages.ParseImage(pluginName, iconTexture);

                        if (sprite != null)
                            info.SetIconTexture(sprite);
                    }
                }

                if (fieldsToEdit.Contains("unlockLevel"))
                {
                    info.SetUnlockLevel(unlockLevel);
                }
            }
        }
        else
        {
            StarterDeckManager.FullStarterDeck info2 = StarterDeckManager.New((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix), name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", ""), title, ScanImages.ParseImage(pluginName, iconTexture).texture, cards.ToArray(), unlockLevel);

            foreach (string lang in GetAllLanguageCodesUtil.TranslationCodes)
            {
                TranslatableString translatable = translatables.Where(x => x.TiedTo == "title").First();
                string translation = translatable.GetTranslation(lang);
                Language language = translatable.GetLanguage(lang);
                if (string.IsNullOrEmpty(translation) || language == Language.NUM_LANGUAGES)
                    continue;
                LocalizationManager.Translate((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix), name + "_title", title, translation, language);
            }
            
            info = info2.Info;
        }

        return info;
    }
    
    /// <summary>
    /// Converts the given DeckDataObject into a StarterDeckInfo, moving the conversion to the <c>Return Call</c>, until the attempted modification becomes available, if necessary.
    /// </summary>
    /// <param name="onConverted">The callback invoked upon completion of the conversion, which will receive the resultant <see cref="StarterDeckInfo"/>.</param>
    /// <param name="priority">The Priority if the <c>Return Call</c> if the conversion ends up needing to be one, the default -1 represents highest priority.</param>
    public void ConvertDeckDataObjectToStarterDeckInfo(Action<StarterDeckInfo> onConverted, int priority = -1)
    {
        if (!fieldsToEdit.IsNullOrEmpty())
        {
            string rawName = name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", "");
            ReferenceResolver.ResolveStarterDeckReference(rawName, reference => onConverted(ConvertDeckDataObjectToStarterDeckInfo(reference)), priority, context: $"Starter Deck '{name}' [Modification Target] from the following file: {file}");
            return;
        }

        if (cards == null || cards.Any(string.IsNullOrEmpty))
        {
            JSONLoader3.FormatLogger("Error", "DeckObject", $"Invalid card list associated with {name}.");
            onConverted(null);
            return;
        }

        ReferenceResolver.ResolveCardReferences(cards, references => onConverted(ConvertDeckDataObjectToStarterDeckInfo()), priority, context: $"Starter Deck '{name}' [Creation] from the following file: {file}");
    }
}