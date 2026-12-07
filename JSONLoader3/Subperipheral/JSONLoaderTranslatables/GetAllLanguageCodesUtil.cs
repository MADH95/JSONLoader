using System.Collections.Generic;
using EasyFeedback.APIs;
using InscryptionAPI.Localizing;

namespace JSONLoader3.Subperipheral.JSONLoaderTranslatables;

/// <summary>
/// A small utility to get all the Language Codes that we can use in JSON's.
/// </summary>
public class GetAllLanguageCodesUtil
{
    /// <summary>
    /// A list of all Translation Codes, excluding <c>en</c>.
    /// </summary>
    public static List<string> TranslationCodes => GetAllLanguageCodes();
    
    /// <summary>
    /// Gets All The Language Codes provided in <see cref="LocalizationManager.AllLanguages"/>
    /// </summary>
    /// <returns>A List of String Language Codes.</returns>
    public static List<string> GetAllLanguageCodes ()
    {
        List<string> toReturn = new List<string>();
        foreach (LocalizationManager.CustomLanguage lang in LocalizationManager.AllLanguages)
        {
            if (lang.LanguageCode != "en")
            {
                toReturn.Add(lang.LanguageCode);
            }
        }

        return toReturn;
    }
}