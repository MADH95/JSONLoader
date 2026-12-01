using System.Collections.Generic;
using InscryptionAPI.Localizing;

namespace JSONLoader3.Subperipheral.JSONLoaderTranslatables;

/// <summary>
/// This clas represents a Translatable string.
/// </summary>
public class TranslatableString
{
    /// <summary>
    /// What property this Translatable String is tied to.
    /// </summary>
    public string TiedTo { get; }
    /// <summary>
    /// The table of translations that should be tied to <see cref="TiedTo"/>.
    /// </summary>
    private Dictionary<string, string> TranslationTable { get; } = new();

    /// <summary>
    /// A function used to Initialize the Translations, also doubles as a reset.
    /// </summary>
    private void InitializeTranslations()
    {
        TranslationTable.Clear();
        foreach (LocalizationManager.CustomLanguage language in LocalizationManager.AllLanguages)
        {
            // We skip EN because that is our default language, thus it doesn't need a separate translation.
            if (language.LanguageCode != "en")
            {
                TranslationTable.Add(language.LanguageCode, "");
            }
        }
    }

    /// <summary>
    /// Use this to replace a translation to another one.
    /// </summary>
    /// <param name="key">The translation key e.g. the Language Code.</param>
    /// <param name="value">What the translation is tied to the Language Code.</param>
    public void ReplaceTranslation(string key, string value)
    {
        if (TranslationTable.ContainsKey(key))
        {
            TranslationTable.Remove(key);
            TranslationTable.Add(key, value);
        }
    }

    /// <summary>
    /// Get's the translation associated with the passed key.
    /// </summary>
    /// <param name="key">The Language Code in which you want the associated translation from.</param>
    /// <returns>A string representing the translation in the given language, null if the key was not found.</returns>
    public string GetTranslation(string key)
    {
        bool found = TranslationTable.TryGetValue(key, out string translation);
        if (found)
            return translation;

        return null;
    }

    /// <summary>
    /// Get's the Language associated with the passed key.
    /// </summary>
    /// <param name="key">The Language Code in which you want the associated Language from.</param>
    /// <returns>A <see cref="Language"/> representing the Language, <see cref="Language.NUM_LANGUAGES"/> is used as fallback.</returns>
    public Language GetLanguage(string key)
    {
        return LocalizationManager.CodeToLanguage(key);
    }

    /// <summary>
    /// Initializes a <see cref="TranslationTable"/> associated with the passed in property name.
    /// </summary>
    /// <param name="property">The property this TranslatableString is tied to.</param>
    public TranslatableString(string property)
    {
        TiedTo = property;
        InitializeTranslations();
    }
}