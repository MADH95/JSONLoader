using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DiskCardGame;
using InscryptionAPI.Card;
using JSONLoader3.Cores.JSONLoaderV2Support.Utilities;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Operations;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using JSONLoader3.Subperipheral.PostLoadUtils;
using Card = JSONLoader3.Cores.JSONLoaderV2Support.Schemas.Card;
using System.Runtime.CompilerServices;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support;

/// <summary>
/// API related to Cards.
/// </summary>
public class CardAPI
{
    #region Internal Stuff

    /// <summary>
    /// Inserts the Card API Handlers.
    /// </summary>
    internal static void InsertHandlers()
    {
        OperationHandleMaker.RegisterHandler<Card>("JSONLoaderV2", ".jldr2", DefineConfiguration.OLDJsonAPICachePath.Value, DefineConfiguration.NEWJsonAPICachePath.Value, HandleRemoval, HandleReloading);
    }

    private static string GetCardName(CallOperation operation)
    {
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = OperationHandleMaker.GetOperationInfo(operation);
        if (additionalInfo.Count == 0 || !(additionalInfo[0] is string name) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException($"No Valid Name provided for the {operation.Operation} Operation.");
        return name;
    }

    private static bool RemoveCardInternal(string name)
    {
        CardInfo info = InfoFetch.FetchInfo<Card>(name) as CardInfo;
        if (info == null || CardManager.BaseGameCards.Any(x => x.name == name))
            return false;
        CardManager.Remove(info);
        if (CardManager.AllCardsCopy.Any(x => x.name == name))
            return false;
        CardUtils.allJLDR2Cards.RemoveAll(x => x.name == name);
        return true;
    }

    private static IOperationResult HandleRemoval(CallOperation operation)
    {
        bool removed = RemoveCardInternal(GetCardName(operation));
        return new OperationResult<bool>(removed, removed);
    }

    private static IOperationResult HandleReloading(CallOperation operation)
    {
        string name = GetCardName(operation);
        CardInfo existingInfo = InfoFetch.FetchInfo<Card>(name) as CardInfo;
        if (existingInfo == null)
            return new OperationResult<CardInfo>(false, null);
        string file = OperationHandleMaker.CacheOperation<Card>(operation, "JSONLoaderV2", ".API", DefineConfiguration.OLDJsonAPICachePath.Value, DefineConfiguration.NEWJsonAPICachePath.Value);
        (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = OperationHandleMaker.LintOperation<Card>(file, "JSONLoaderV2");
        if (!check)
            return new OperationResult<CardInfo>(false, null);
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = OperationHandleMaker.GetOperationInfo(operation);
        CardInfo info = CardUtils.ReloadImmediate(validatedJSON, file, Path.GetDirectoryName(caller.Location), existingInfo);
        return new OperationResult<CardInfo>(info != null, info);
    }

    #endregion Internal Stuff

    #region Public API

    /// <summary>
    /// Adds a card to the Loader via V2's Schema which can be found here: <see cref="Card"/>, this will load during the Startup/Reload phase of JSONLoader, not immediately.
    /// </summary>
    /// <param name="json">The JSON to register.</param>
    /// <returns>Whether the result of the <see cref="Operator.ADD"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool AddCard(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.ADD, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Modifies a card in the Loader via V2's Schema which can be found here: <see cref="Card"/>, this will load during the Startup/Reload phase of JSONLoader, not immediately.
    /// </summary>
    /// <param name="json">The JSON to register, to actually modify you need the <see cref="Card.fieldsToEdit"/> field.</param>
    /// <returns>Whether the result of the <see cref="Operator.MODIFY"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ModifyCard(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.MODIFY, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Adds a card to the Loader via V2's Schema which can be found here: <see cref="Card"/>, this will execute immediately and return the resultant <see cref="CardInfo"/>.
    /// </summary>
    /// <param name="json">The JSON to register.</param>
    /// <returns>Whether the result of the <see cref="Operator.PARSE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static CardInfo ParseCard(string json)
    {
        return OperationManager.ExecuteOperation<CardInfo>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.PARSE, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Validates a card through Loader via V2's Schema which can be found here: <see cref="Card"/>, this will execute immediately and return true if valid.
    /// </summary>
    /// <param name="json">The JSON to validate.</param>
    /// <returns>Whether the result of the <see cref="Operator.VALIDATE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ValidateCard(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.VALIDATE, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Fetches a card from the V2 Loader's <see cref="CardUtils.allJLDR2CardsPublic"/> List, and returns the <see cref="CardInfo"/> of the card.
    /// </summary>
    /// <param name="name">The Internal Name of the Card to fetch.</param>
    /// <returns>The result of the <see cref="Operator.FETCH"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static CardInfo FetchCard(string name)
    {
        return OperationManager.ExecuteOperation<CardInfo>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.FETCH, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Checks for the card's presence in the V2 Loader's <see cref="CardUtils.allJLDR2CardsPublic"/> List, and returns true if present, and false if not present.
    /// </summary>
    /// <param name="name">The Internal Name of the Card to check.</param>
    /// <returns>The result of the <see cref="Operator.CONTAINS"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ContainsCard(string name)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.CONTAINS, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Removes the card's presence in the V2 Loader's <see cref="CardUtils.allJLDR2CardsPublic"/> List and the Card from the current session.
    /// </summary>
    /// <param name="name">The Internal Name of the Card to remove.</param>
    /// <returns>The result of the <see cref="Operator.REMOVE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool RemoveCard(string name)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.REMOVE, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Reloads the card's presence in the V2 Loader's <see cref="CardUtils.allJLDR2CardsPublic"/> List and the Card from the current session.
    /// </summary>
    /// <param name="name">The Internal Name of the Card to reload.</param>
    /// <param name="json">The JSON to validate.</param>
    /// <returns>The result of the <see cref="Operator.RELOAD"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static CardInfo ReloadCard(string name, string json)
    {
        return OperationManager.ExecuteOperation<CardInfo>(
            CallOperationMaker.CreateOperation<Card>(
                Operator.RELOAD, Assembly.GetCallingAssembly(), json,
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    #endregion Public API
}