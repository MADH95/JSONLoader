using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using JSONLoader3.Peripheral.JSON_LINT;
using JSONLoader3.Peripheral.JSON_SCHEMA;
using JSONLoader3.Subperipheral.PostLoadUtils;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Info;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Operations;

/// <summary>
/// Creates the Operation Handler.
/// </summary>
public class OperationHandleMaker
{
    /// <summary>
    /// Registers an Operation Handler.
    /// </summary>
    /// <param name="LoaderName">The Loader behind the Operation Handler.</param>
    /// <param name="fileExtension">The File Extension to use for Caching.</param>
    /// <param name="oldCacheDirectory">The Old Cache Directory to use.</param>
    /// <param name="newCacheDirectory">The New Cache Directory to use.</param>
    /// <param name="removeHandler">An Optional Handler specific to Removal.</param>
    /// <param name="reloadHandler">An Optional Handler specific to Reloading.</param>
    /// <typeparam name="T">The Type of Handler being Registered.</typeparam>
    public static void RegisterHandler<T> (string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory, Func<CallOperation, IOperationResult> removeHandler = null, Func<CallOperation, IOperationResult> reloadHandler = null)
    {
        OperationExecutor.RegisterOperationHandler(typeof(T), operation =>
        {
            switch (operation.Operation)
            {
                case Operator.REMOVE when removeHandler != null:
                    return removeHandler(operation);
                case Operator.RELOAD when reloadHandler != null:
                    return reloadHandler(operation);
                default:
                    return HandleOperation<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
            }
        });
    }
    
    /// <summary>
    /// Registers an Operation Handler.
    /// </summary>
    /// <param name="removeHandler">An Optional Handler specific to Removal.</param>
    /// <param name="reloadHandler">An Optional Handler specific to Reloading.</param>
    /// <typeparam name="T">The Type of Handler being Registered.</typeparam>
    public static void RegisterEntryHandler<T>(Func<CallOperation, IOperationResult> removeHandler = null, Func<CallOperation, IOperationResult> reloadHandler = null)
    {
        OperationExecutor.RegisterOperationHandler(typeof(T), operation =>
        {
            switch (operation.Operation)
            {
                case Operator.FETCH:
                    return HandleFetch<T>(operation);
                case Operator.CONTAINS:
                    return HandleContains<T>(operation);
                case Operator.REMOVE when removeHandler != null:
                    return removeHandler(operation);
                case Operator.RELOAD when reloadHandler != null:
                    return reloadHandler(operation);
                default:
                    throw new NotSupportedException($"{operation.Operation} is not supported for {typeof(T).Name}.");
            }
        });
    }

    private static IOperationResult HandleOperation<T> (CallOperation operation, string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory)
    {
        switch (operation.Operation)
        {
            case Operator.ADD:
                return HandleAdd<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
            case Operator.VALIDATE:
                return HandleValidate<T>(operation, LoaderName, ".API", oldCacheDirectory, newCacheDirectory);
            case Operator.FETCH:
                return HandleFetch<T>(operation);
            case Operator.CONTAINS:
                return HandleContains<T>(operation);
            case Operator.PARSE:
                return HandleParse<T>(operation, LoaderName, ".API", oldCacheDirectory, newCacheDirectory);
            case Operator.MODIFY:
                return HandleModify<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
            default:
                throw new NotSupportedException($"{operation.Operation} is not supported for {typeof(T).Name}.");
        }
    }

    internal static (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) GetOperationInfo(CallOperation operation)
    {
        return ((List<string>)operation.OperationInfo[0], (Assembly)operation.OperationInfo[1], (bool)operation.OperationInfo[2], (List<object>)operation.OperationInfo[3]);
    }

    internal static string CacheOperation<T> (CallOperation operation, string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory)
    {
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = GetOperationInfo(operation);
        if (JSON.Count == 0)
            throw new ArgumentException($"No JSON was provided for the {operation.Operation} Operation.");
        string cachedDirectory = legacy ? oldCacheDirectory : newCacheDirectory;
        return Cacher.CacheJSON<T>(JSON, caller, cachedDirectory, LoaderName, fileExtension);
    }

    internal static (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) LintOperation<T>(string file, string LoaderName)
    {
        WriteSchema.WriteJSONSchema<T>(LoaderName);
        List<string> Schema = LoadSchema.FindAndLoadSchema<T>(LoaderName);
        return LintingTools.LintAgainstSchema<T>(file, Schema, LoaderName);
    }
    
    private static Type GetOperationResultFromType<T>()
    {
        return GetOperationResultFromType(typeof(T));
    }

    private static Type GetOperationResultFromType (Type type)
    {
        Type infoType = TypeToInfo.GetInfoFromType(type);
        return typeof(OperationResult<>).MakeGenericType(infoType);
    }
    
    private static IOperationResult CreateOperationResult<T> (bool success, object result)
    {
        Type resultType = GetOperationResultFromType<T>();
        return (IOperationResult)Activator.CreateInstance(resultType, success, result);
    }
    
    internal static object RegisterOperationInfo<T>(CallOperation operation, List<(int depth, string propertyName, string propertyValue)> validatedJSON, string file)
    {
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = GetOperationInfo(operation);
        string pluginName = Path.GetDirectoryName(caller.Location);
        return InfoRegister.RegisterInfo<T>(validatedJSON, file, pluginName);
    }

    private static OperationResult<bool> HandleAdd<T> (CallOperation operation, string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory)
    {
        CacheOperation<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
        return new OperationResult<bool>(true, true);
    }

    private static OperationResult<bool> HandleValidate<T> (CallOperation operation, string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory)
    {
        string file = CacheOperation<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
        (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = LintOperation<T>(file, LoaderName);
        return new OperationResult<bool>(check, check);
    }

    private static IOperationResult HandleFetch<T> (CallOperation operation)
    {
        (List<string> JSON, Assembly caller, bool legacy, List<object> additionalInfo) = GetOperationInfo(operation);
        if (additionalInfo.Count == 0 || !(additionalInfo[0] is string name))
            throw new ArgumentException("No Valid Name was provide for the FETCH Operation.");
        object info = InfoFetch.FetchInfo<T>(name);
        return CreateOperationResult<T>(info != null, info);
    }

    private static OperationResult<bool> HandleContains<T>(CallOperation operation)
    {
        IOperationResult result = HandleFetch<T>(operation);
        return new OperationResult<bool>(true, result.Success);
    }
    
    private static IOperationResult HandleParse<T> (CallOperation operation, string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory)
    {
        string file = CacheOperation<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
        (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) = LintOperation<T>(file, LoaderName);
        if (!check)
            return CreateOperationResult<T>(false, null);
        object info = RegisterOperationInfo<T>(operation, validatedJSON, file);
        return CreateOperationResult<T>(info != null, info);
    }
    
    private static OperationResult<bool> HandleModify<T>(CallOperation operation, string LoaderName, string fileExtension, string oldCacheDirectory, string newCacheDirectory)
    {
        return HandleAdd<T>(operation, LoaderName, fileExtension, oldCacheDirectory, newCacheDirectory);
    }
}