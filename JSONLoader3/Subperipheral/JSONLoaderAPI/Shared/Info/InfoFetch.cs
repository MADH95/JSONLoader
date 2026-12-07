using System;
using System.Collections.Generic;
using System.Linq;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;

/// <summary>
/// Handles getting the Info Fetch from a given Type.
/// </summary>
public class InfoFetch
{
    /// <summary>
    /// The Info to Fetch Associations
    /// </summary>
    private static readonly Dictionary<Type, Func<string, object>> InfoFetchAssociations = new Dictionary<Type, Func<string, object>>()
    {
        {
            typeof(Cores.JSONLoaderV1Support.Schemas.Card),
            name => Cores.JSONLoaderV1Support.Utilities.CardUtils.allJLDRCardsPublic.FirstOrDefault(x => x.name == name)
        },
        {
            typeof(Cores.JSONLoaderV2Support.Schemas.Card),
            name => Cores.JSONLoaderV2Support.Utilities.CardUtils.allJLDR2CardsPublic.FirstOrDefault(x => x.name == name)
        },
        {
            typeof(Cores.JSONLoaderV2Support.Schemas.DeckData),
            name => Cores.JSONLoaderV2Support.Utilities.DeckUtils.allJLDR2DecksPublic.FirstOrDefault(x => x.name == name)
        },
        {
            typeof(Cores.JSONLoaderV2Support.Schemas.TribeData),
            name => Cores.JSONLoaderV2Support.Utilities.TribeUtils.allJLDR2TribesPublic.FirstOrDefault(x => $"{x.guid}_{x.name}" == name)
        },
    };

    /// <summary>
    /// Fetches the Info from the Passed Name and Type.
    /// </summary>
    /// <param name="name">The name to fetch.</param>
    /// <typeparam name="T">The type of Info.</typeparam>
    /// <returns>The Info resulting from the fetch.</returns>
    /// <exception cref="NotSupportedException">Triggers when the given type is not supported by our system.</exception>
    public static object FetchInfo<T>(string name)
    {
        return FetchInfo(typeof(T), name);
    }
    
    /// <summary>
    /// Fetches the Info from the Passed Name and Type.
    /// </summary>
    /// <param name="name">The name to fetch.</param>
    /// <param name="type">The type of Info.</param>
    /// <returns>The Info resulting from the fetch.</returns>
    /// <exception cref="NotSupportedException">Triggers when the given type is not supported by our system.</exception>
    public static object FetchInfo(Type type, string name)
    {
        if (InfoFetchAssociations.TryGetValue(type, out Func<string, object> fetcher))
            return fetcher(name);
        throw new NotSupportedException($"No associated Info Fetch exists for {type.FullName}");
    }
}