using System;
using System.Collections.Generic;
using DiskCardGame;
using InscryptionAPI.Card;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;

/// <summary>
/// Handles getting the Info from a given Type.
/// </summary>
public class TypeToInfo
{
    /// <summary>
    /// The Type to Info Associations.
    /// </summary>
    private static readonly Dictionary<Type, Type> LoaderTypeAssociations = new Dictionary<Type, Type>
    {
        { typeof(Cores.JSONLoaderV1Support.Schemas.Card), typeof(CardInfo) },
        { typeof(Cores.JSONLoaderV2Support.Schemas.Card), typeof(CardInfo) },
        { typeof(Cores.JSONLoaderV2Support.Schemas.Deck), typeof(List<StarterDeckInfo>) },
        { typeof(Cores.JSONLoaderV2Support.Schemas.DeckData), typeof(StarterDeckInfo) },
        { typeof(Cores.JSONLoaderV2Support.Schemas.Tribe), typeof(List<TribeManager.TribeInfo>) },
        { typeof(Cores.JSONLoaderV2Support.Schemas.TribeData), typeof(TribeManager.TribeInfo) }
    };

    /// <summary>
    /// Gets the Info from the Type.
    /// </summary>
    /// <typeparam name="T">The Type to get the Info from.</typeparam>
    /// <returns>The Info associated with the Type.</returns>
    /// <exception cref="NotSupportedException">Triggers when the given type is not supported by our system.</exception>
    public static Type GetInfoFromType<T>()
    {
        return GetInfoFromType(typeof(T));
    }

    /// <summary>
    /// Gets the Info from the Type.
    /// </summary>
    /// <param name="type">The Type to get the Info from</param>
    /// <returns>The Info associated with the Type.</returns>
    /// <exception cref="NotSupportedException">Triggers when the given type is not supported by our system.</exception>
    public static Type GetInfoFromType(Type type)
    {
        if (LoaderTypeAssociations.TryGetValue(type, out Type infoType))
            return infoType;
        throw new NotSupportedException($"No associated Info Type exists for {type.FullName}.");
    }
}