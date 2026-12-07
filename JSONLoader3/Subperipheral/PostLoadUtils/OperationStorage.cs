using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace JSONLoader3.Subperipheral.PostLoadUtils;

/// <summary>
/// This is the Operation Storage, e.g. what we need to run after the Main Load.
/// </summary>
public class OperationStorage
{
    /// <summary>
    /// All API Calls we received in Awake().
    /// </summary>
    private static List<CallOperation> allAPICalls = new List<CallOperation>();
    /// <summary>
    /// All API Calls we received in Awake() as a Publicized Collection.
    /// </summary>
    public static ReadOnlyCollection<CallOperation> allAPICallsPublic => allAPICalls.AsReadOnly();
    /// <summary>
    /// All Operations we must return to at a later point when a certain condition is met.
    /// </summary>
    private static List<CallOperation> allReturningCalls = new List<CallOperation>();
    /// <summary>
    /// All Operations we must return to at a later point when a certain condition is met as a Publicized Collection.
    /// </summary>
    public static ReadOnlyCollection<CallOperation> allReturningCallsPublic => allReturningCalls.AsReadOnly();

    /// <summary>
    /// Takes the Operation and hands it to the API Call List.
    /// </summary>
    /// <param name="operation">The Operation that will be added.</param>
    internal static void ImplementOperationAsAPICall(CallOperation operation)
    {
        if (!allAPICalls.Contains(operation))
            allAPICalls.Add(operation);
    }
    
    /// <summary>
    /// Takes the Operation and hands it to the Returning Call List.
    /// </summary>
    /// <param name="operation">The Operation that will be added.</param>
    internal static void ImplementOperationAsReturningCall(CallOperation operation)
    {
        if (!allReturningCalls.Contains(operation))
            allReturningCalls.Add(operation);
    }
    
    /// <summary>
    /// Takes the Operation and takes it out of the API Call List.
    /// </summary>
    /// <param name="operation">The Operation that will be removed.</param>
    internal static void DeplementOperationAsAPICall(CallOperation operation)
    {
        allAPICalls.Remove(operation);
    }
    
    /// <summary>
    /// Takes the Operation and takes it out of the Returning Call List.
    /// </summary>
    /// <param name="operation">The Operation that will be removed.</param>
    internal static void DeplementOperationAsReturningCall(CallOperation operation)
    {
        allReturningCalls.Remove(operation);
    }
    
    /// <summary>
    /// Takes the Operation and takes it out of the API Call List, and hands it to the Returning Call List.
    /// </summary>
    /// <param name="operation">The Operation that will be removed.</param>
    internal static void DeplementOperationAsAPICallImplementOperationAsReturningCall(CallOperation operation)
    {
        DeplementOperationAsAPICall(operation);
        ImplementOperationAsReturningCall(operation);
    }

    /// <summary>
    /// Takes the Operation and takes it out of the Returning Call List, and hands it to the API Call List.
    /// </summary>
    /// <param name="operation">The Operation that will be removed.</param>
    internal static void DeplementOperationAsReturningCallImplementOperationAsAPICall(CallOperation operation)
    {
        DeplementOperationAsReturningCall(operation);
        ImplementOperationAsAPICall(operation);
    }

    /// <summary>
    /// Gets all Queued API Calls.
    /// </summary>
    /// <returns>A List of CallOperation representing the API Call Operations.</returns>
    internal static List<CallOperation> GetQueuedAPICallOperations()
    {
        return allAPICallsPublic.OrderBy(x => x.Priority).ToList();
    }
    
    /// <summary>
    /// Gets all Queued Returning Calls.
    /// </summary>
    /// <returns>A List of CallOperation representing the Returning Call Operations.</returns>
    internal static List<CallOperation> GetQueuedReturningCallOperations()
    {
        return allReturningCallsPublic.OrderBy(x => x.Priority).ToList();
    }
    
    /// <summary>
    /// Clears all Queued API Calls.
    /// </summary>
    internal static void ClearAPICallOperations()
    {
        allAPICalls.Clear();
    }

    /// <summary>
    /// Clears all Queued Returning Calls.
    /// </summary>
    internal static void ClearReturningCallOperations()
    {
        allReturningCalls.Clear();
    }

    /// <summary>
    /// Clears all Queued Operations.
    /// </summary>
    internal static void ClearOperations()
    {
        ClearAPICallOperations();
        ClearReturningCallOperations();
    }
}