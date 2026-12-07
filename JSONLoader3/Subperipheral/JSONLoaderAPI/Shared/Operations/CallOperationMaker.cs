using System;
using System.Collections.Generic;
using System.Reflection;
using JSONLoader3.Subperipheral.PostLoadUtils;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Operations;

/// <summary>
/// This class handles the creation of Operations.
/// </summary>
public class CallOperationMaker
{
    /// <summary>
    /// Creates the Operation.
    /// </summary>
    /// <param name="operation"><see cref="CallOperation.Operation"/>.</param>
    /// <param name="caller">The Assembly calling the API.</param>
    /// <param name="json">The JSON to pass into the API.</param>
    /// <param name="legacyAPI">Determines whether the Legacy API or Modern API is being used.</param>
    /// <param name="priority"><see cref="CallOperation.Priority"/></param>
    /// <param name="condition"><see cref="CallOperation.Condition"/></param>
    /// <param name="additionalInfo">Additional Information needed for the Operation.</param>
    /// <typeparam name="T">The Type of the Operation.</typeparam>
    /// <returns>The created Operation.</returns>
    public static CallOperation CreateOperation<T>(Operator operation, Assembly caller, string json = null, bool legacyAPI = false, int priority = 0, Func<bool> condition = null, List<object> additionalInfo = null)
    {
        return new CallOperation(operation, typeof(T), new List<object> { string.IsNullOrWhiteSpace(json) ? new List<string>() : JSONPrettify.PrettifiedJSON(json), caller, legacyAPI, additionalInfo ?? new List<object>() }, priority, condition, () => $"{operation} Operation for {typeof(T).Name} received from {caller.GetName().Name}.");
    }
}