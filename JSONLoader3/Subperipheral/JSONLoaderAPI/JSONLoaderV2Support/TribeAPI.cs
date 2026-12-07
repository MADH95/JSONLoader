using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using InscryptionAPI.Card;
using JSONLoader3.Cores.JSONLoaderV2Support.Schemas;
using JSONLoader3.Cores.JSONLoaderV2Support.Utilities;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Operations;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using JSONLoader3.Subperipheral.PostLoadUtils;
using System.Runtime.CompilerServices;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support;

/// <summary>
/// API related to Tribes.
/// </summary>
public class TribeAPI
{
    #region Internal Stuff

    /// <summary>
    /// Inserts the Tribe API Handlers.
    /// </summary>
    internal static void InsertHandlers()
    {
        OperationHandleMaker.RegisterHandler<Tribe>("JSONLoaderV2", "_tribe.jldr2", DefineConfiguration.OLDJsonAPICachePath.Value, DefineConfiguration.NEWJsonAPICachePath.Value);
        OperationHandleMaker.RegisterEntryHandler<TribeData>(reloadHandler: HandleReloading);
    }

    private static string GetTribeName(CallOperation operation)
    {
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = OperationHandleMaker.GetOperationInfo(operation);
        if (additionalInfo.Count == 0 || !(additionalInfo[0] is string name) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException($"No Valid Name provided for the {operation.Operation} Operation.");
        return name;
    }

    private static IOperationResult HandleReloading(CallOperation operation)
    {
        string name = GetTribeName(operation);
        TribeManager.TribeInfo existingInfo = InfoFetch.FetchInfo<TribeData>(name) as TribeManager.TribeInfo;
        if (existingInfo == null)
            return new OperationResult<TribeManager.TribeInfo>(false, null);
        string file = OperationHandleMaker.CacheOperation<Tribe>(operation, "JSONLoaderV2", ".API", DefineConfiguration.OLDJsonAPICachePath.Value, DefineConfiguration.NEWJsonAPICachePath.Value);
        (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = OperationHandleMaker.LintOperation<Tribe>(file, "JSONLoaderV2");
        if (!check)
            return new OperationResult<TribeManager.TribeInfo>(false, null);
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = OperationHandleMaker.GetOperationInfo(operation);
        TribeManager.TribeInfo info = TribeUtils.ReloadImmediate(validatedJSON, file, Path.GetDirectoryName(caller.Location), existingInfo);
        return new OperationResult<TribeManager.TribeInfo>(info != null, info);
    }

    #endregion Internal Stuff

    #region Public API

    /// <summary>
    /// Adds a tribe to the Loader via V2's Schema which can be found here: <see cref="Tribe"/>, this will load during the Startup/Reload phase of JSONLoader, not immediately.
    /// </summary>
    /// <param name="json">The JSON to register.</param>
    /// <returns>Whether the result of the <see cref="Operator.ADD"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool AddTribes(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Tribe>(
                Operator.ADD, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Modifies a tribe in the Loader via V2's Schema which can be found here: <see cref="Tribe"/>, this will load during the Startup/Reload phase of JSONLoader, not immediately.
    /// </summary>
    /// <param name="json">The JSON to register, to actually modify you need the <see cref="TribeData.fieldsToEdit"/> field.</param>
    /// <returns>Whether the result of the <see cref="Operator.MODIFY"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ModifyTribes(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Tribe>(
                Operator.MODIFY, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Adds a tribe to the Loader via V2's Schema which can be found here: <see cref="Tribe"/>, this will execute immediately and return the resultant <see cref="List{T}"/> specifically a List&lt;<see cref="TribeManager.TribeInfo"/>&gt;.
    /// </summary>
    /// <param name="json">The JSON to register.</param>
    /// <returns>Whether the result of the <see cref="Operator.PARSE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static List<TribeManager.TribeInfo> ParseTribes(string json)
    {
        return OperationManager.ExecuteOperation<List<TribeManager.TribeInfo>>(
            CallOperationMaker.CreateOperation<Tribe>(
                Operator.PARSE, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Validates a tribe through Loader via V2's Schema which can be found here: <see cref="Tribe"/>, this will execute immediately and return true if valid.
    /// </summary>
    /// <param name="json">The JSON to validate.</param>
    /// <returns>Whether the result of the <see cref="Operator.VALIDATE"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ValidateTribes(string json)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<Tribe>(
                Operator.VALIDATE, Assembly.GetCallingAssembly(), json
            )
        ).Result;
    }

    /// <summary>
    /// Fetches a tribe from the V2 Loader's <see cref="TribeUtils.allJLDR2TribesPublic"/> List, and returns the <see cref="TribeManager.TribeInfo"/> of the tribe.
    /// </summary>
    /// <param name="name">The Internal Name of the Tribe to fetch.</param>
    /// <returns>The result of the <see cref="Operator.FETCH"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static TribeManager.TribeInfo FetchTribe(string name)
    {
        return OperationManager.ExecuteOperation<TribeManager.TribeInfo>(
            CallOperationMaker.CreateOperation<TribeData>(
                Operator.FETCH, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Checks for the tribe's presence in the V2 Loader's <see cref="TribeUtils.allJLDR2TribesPublic"/> List, and returns true if present, and false if not present.
    /// </summary>
    /// <param name="name">The Internal Name of the Tribe to check.</param>
    /// <returns>The result of the <see cref="Operator.CONTAINS"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool ContainsTribe(string name)
    {
        return OperationManager.ExecuteOperation<bool>(
            CallOperationMaker.CreateOperation<TribeData>(
                Operator.CONTAINS, Assembly.GetCallingAssembly(),
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    /// <summary>
    /// Reloads the tribe's presence in the V2 Loader's <see cref="TribeUtils.allJLDR2TribesPublic"/> List and the Tribe from the current session.
    /// </summary>
    /// <param name="name">The Internal Name of the Tribe to reload.</param>
    /// <param name="json">The JSON to validate.</param>
    /// <returns>The result of the <see cref="Operator.RELOAD"/> operation.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static TribeManager.TribeInfo ReloadTribe(string name, string json)
    {
        return OperationManager.ExecuteOperation<TribeManager.TribeInfo>(
            CallOperationMaker.CreateOperation<TribeData>(
                Operator.RELOAD, Assembly.GetCallingAssembly(), json,
                additionalInfo: new List<object> { name }
            )
        ).Result;
    }

    #endregion Public API
}