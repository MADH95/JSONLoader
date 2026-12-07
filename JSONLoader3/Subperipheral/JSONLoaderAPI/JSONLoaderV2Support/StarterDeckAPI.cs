using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using DiskCardGame;
using JSONLoader3.Cores.JSONLoaderV2Support.Schemas;
using JSONLoader3.Cores.JSONLoaderV2Support.Utilities;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Operations;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using JSONLoader3.Subperipheral.PostLoadUtils;
using Deck = JSONLoader3.Cores.JSONLoaderV2Support.Schemas.Deck;
using System.Runtime.CompilerServices;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support;

/// <summary>
/// API related to Starter Decks.
/// </summary>
public class StarterDeckAPI
{
    #region Internal Stuff

    /// <summary>
    /// Inserts the Starter Deck API Handlers.
    /// </summary>
    internal static void InsertHandlers()
    {
        OperationHandleMaker.RegisterHandler<Deck>("JSONLoaderV2", "_deck.jldr2", DefineConfiguration.OLDJsonAPICachePath.Value, DefineConfiguration.NEWJsonAPICachePath.Value);
        OperationHandleMaker.RegisterEntryHandler<DeckData>(reloadHandler: HandleReloading);
    }

    private static string GetDeckName(CallOperation operation)
    {
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = OperationHandleMaker.GetOperationInfo(operation);
        if (additionalInfo.Count == 0 || !(additionalInfo[0] is string name) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException($"No Valid Name provided for the {operation.Operation} Operation.");
        return name;
    }

    private static IOperationResult HandleReloading(CallOperation operation)
    {
        string name = GetDeckName(operation);
        StarterDeckInfo existingInfo = InfoFetch.FetchInfo<DeckData>(name) as StarterDeckInfo;
        if (existingInfo == null)
            return new OperationResult<StarterDeckInfo>(false, null);
        string file = OperationHandleMaker.CacheOperation<Deck>(operation, "JSONLoaderV2", ".API", DefineConfiguration.OLDJsonAPICachePath.Value, DefineConfiguration.NEWJsonAPICachePath.Value);
        (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = OperationHandleMaker.LintOperation<Deck>(file, "JSONLoaderV2");
        if (!check)
            return new OperationResult<StarterDeckInfo>(false, null);
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = OperationHandleMaker.GetOperationInfo(operation);
        StarterDeckInfo info = DeckUtils.ReloadImmediate(validatedJSON, file, Path.GetDirectoryName(caller.Location), existingInfo);
        return new OperationResult<StarterDeckInfo>(info != null, info);
    }

    #endregion Internal Stuff

    #region Public API

    /// <summary>
    /// Adds a deck to the Loader via V2's Schema which can be found here: <see cref="Deck"/>, this will load during the Startup/Reload phase of JSONLoader, not immediately.
    /// </summary>
    /// <param name="json">The JSON to register.</param>
    /// <returns>Whether the result of the <see cref="Operator.ADD"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool AddDecks(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Deck>(
                Operator.ADD, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Modifies a deck in the Loader via V2's Schema which can be found here: <see cref="Deck"/>, this will load during the Startup/Reload phase of JSONLoader, not immediately.
    /// </summary>
    /// <param name="json">The JSON to register, to actually modify you need the <see cref="DeckData.fieldsToEdit"/> field.</param>
    /// <returns>Whether the result of the <see cref="Operator.MODIFY"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ModifyDecks(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Deck>(
                Operator.MODIFY, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Adds a deck to the Loader via V2's Schema which can be found here: <see cref="Deck"/>, this will execute immediately and return the resultant <see cref="List{T}"/> specifically a List&lt;<see cref="StarterDeckInfo"/>&gt;.
    /// </summary>
    /// <param name="json">The JSON to register.</param>
    /// <returns>Whether the result of the <see cref="Operator.PARSE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static List<StarterDeckInfo> ParseDecks(string json)
    {
        return OperationManager.ExecuteOperation<List<StarterDeckInfo>>(
            CallOperationMaker.CreateOperation<Deck>(
                Operator.PARSE, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Validates a deck through Loader via V2's Schema which can be found here: <see cref="Deck"/>, this will execute immediately and return true if valid.
    /// </summary>
    /// <param name="json">The JSON to validate.</param>
    /// <returns>Whether the result of the <see cref="Operator.VALIDATE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ValidateDecks(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Deck>(
                Operator.VALIDATE, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Fetches a deck from the V2 Loader's <see cref="DeckUtils.allJLDR2DecksPublic"/> List, and returns the <see cref="StarterDeckInfo"/> of the deck.
    /// </summary>
    /// <param name="name">The Internal Name of the Deck to fetch.</param>
    /// <returns>The result of the <see cref="Operator.FETCH"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static StarterDeckInfo FetchDeck(string name)
    {
        return OperationManager.ExecuteOperation<StarterDeckInfo>(
            CallOperationMaker.CreateOperation<DeckData>(
                Operator.FETCH, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Checks for the deck's presence in the V2 Loader's <see cref="DeckUtils.allJLDR2DecksPublic"/> List, and returns true if present, and false if not present.
    /// </summary>
    /// <param name="name">The Internal Name of the Deck to check.</param>
    /// <returns>The result of the <see cref="Operator.CONTAINS"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ContainsDeck(string name)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<DeckData>(
                Operator.CONTAINS, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Reloads the deck's presence in the V2 Loader's <see cref="DeckUtils.allJLDR2DecksPublic"/> List and the Deck from the current session.
    /// </summary>
    /// <param name="name">The Internal Name of the Deck to reload.</param>
    /// <param name="json">The JSON to validate.</param>
    /// <returns>The result of the <see cref="Operator.RELOAD"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static StarterDeckInfo ReloadDeck(string name, string json)
    {
        return OperationManager.ExecuteOperation<StarterDeckInfo>(
            CallOperationMaker.CreateOperation<DeckData>(
                Operator.RELOAD, Assembly.GetCallingAssembly(), json,
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    #endregion Public API
}