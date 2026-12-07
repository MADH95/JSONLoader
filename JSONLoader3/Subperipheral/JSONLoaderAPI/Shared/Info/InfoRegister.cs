using System;
using System.Collections.Generic;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;

/// <summary>
/// Handles registering the Info associated with a given Type.
/// </summary>
public class InfoRegister
{
    private static readonly Dictionary<Type, Func<List<(int depth, string propertyName, string propertyValue)>, string, string, object>> InfoRegisterAssociations = new()
    {
        {
            typeof(Cores.JSONLoaderV1Support.Schemas.Card),
            (JSON, file, pluginName) => Cores.JSONLoaderV1Support.Utilities.CardUtils.ParseImmediate(JSON, file, pluginName)
        },
        {
            typeof(Cores.JSONLoaderV2Support.Schemas.Card),
            (JSON, file, pluginName) => Cores.JSONLoaderV2Support.Utilities.CardUtils.ParseImmediate(JSON, file, pluginName)
        },
        {
            typeof(Cores.JSONLoaderV2Support.Schemas.Deck),
            (JSON, file, pluginName) => Cores.JSONLoaderV2Support.Utilities.DeckUtils.ParseImmediate(JSON, file, pluginName)
        },
        {
            typeof(Cores.JSONLoaderV2Support.Schemas.Tribe),
            (JSON, file, pluginName) => Cores.JSONLoaderV2Support.Utilities.TribeUtils.ParseImmediate(JSON, file, pluginName)
        }
    };

    /// <summary>
    /// Registers the Info through the given ParseImmediate of the passed Types Utils.
    /// </summary>
    /// <param name="JSON">The JSON to be registered.</param>
    /// <param name="file">The file the JSON is stored in.</param>
    /// <param name="pluginName">The Name of the Plugin.</param>
    /// <typeparam name="T">The Type in which to Register.</typeparam>
    /// <returns>A Registered Info resembling the passed in JSON.</returns>
    /// <exception cref="NotSupportedException">Occurs when the passed Type has no Registration attached to it.</exception>
    public static object RegisterInfo<T>(List<(int depth, string propertyName, string propertyValue)> JSON, string file, string pluginName)
    {
        return RegisterInfo(typeof(T), JSON, file, pluginName);
    }

    /// <summary>
    /// Registers the Info through the given ParseImmediate of the passed Types Utils.
    /// </summary>
    /// <param name="JSON">The JSON to be registered.</param>
    /// <param name="file">The file the JSON is stored in.</param>
    /// <param name="pluginName">The Name of the Plugin.</param>
    /// <param name="type">The Type in which to Register.</param>
    /// <returns>A Registered Info resembling the passed in JSON.</returns>
    /// <exception cref="NotSupportedException">Occurs when the passed Type has no Registration attached to it.</exception>
    public static object RegisterInfo(Type type, List<(int depth, string propertyName, string propertyValue)> JSON, string file, string pluginName)
    {
        if (InfoRegisterAssociations.TryGetValue(type, out var register))
            return register(JSON, file, pluginName);

        throw new NotSupportedException($"No associated Info Register exists for {type.FullName}.");
    }
}