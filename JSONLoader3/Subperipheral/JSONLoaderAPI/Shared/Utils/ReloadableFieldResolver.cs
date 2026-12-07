using System.Collections.Generic;
using System.Linq;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;

/// <summary>
/// Handles the Logic related to Reloadable Fields.
/// </summary>
public class ReloadableFieldResolver
{
    /// <summary>
    /// This function Determines what can be reloaded.
    /// </summary>
    /// <param name="JSON">The JSON being reloaded.</param>
    /// <param name="targetDepth">The taget depth needed for the reload.</param>
    /// <param name="alternativeNames">The alternate names in which should be handled to prevent both from being used.</param>
    /// <returns>The List of String representing the Fields to be Reloaded.</returns>
    public static List<string> GetReloadFields(List<(int depth, string propertyName, string propertyValue)> JSON, int targetDepth = 1, Dictionary<string, string> alternativeNames = null)
    {
        return JSON.Where(x => x.depth == targetDepth).Select(x => x.propertyName).Where(x => !string.IsNullOrEmpty(x) && x != "name" && x != "modPrefix" && x != "guid" && x != "fieldsToEdit").Select(x => alternativeNames != null && alternativeNames.TryGetValue(x, out string canonicalName) ? canonicalName : x).Distinct().ToList();
    }
}