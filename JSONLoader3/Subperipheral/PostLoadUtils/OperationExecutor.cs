using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace JSONLoader3.Subperipheral.PostLoadUtils;

/// <summary>
/// A Class that acts as a Handler for Operations.
/// </summary>
public class OperationExecutor
{
    /// <summary>
    /// All Operation Handlers.
    /// </summary>
    private static readonly Dictionary<Type, Func<CallOperation, IOperationResult>> allOperationHandlers = new Dictionary<Type, Func<CallOperation, IOperationResult>>();
    /// <summary>
    /// All Operation Handlers as a Publicized Collection.
    /// </summary>
    public static readonly IReadOnlyDictionary<Type, Func<CallOperation, IOperationResult>> allOperationHandlersPublic = new ReadOnlyDictionary<Type, Func<CallOperation, IOperationResult>>(allOperationHandlers);

    internal static void RegisterOperationHandler(Type operationType, Func<CallOperation, IOperationResult> operationHandler)
    {
        if (!allOperationHandlers.ContainsKey(operationType))
            allOperationHandlers.Add(operationType, operationHandler);
    }

    internal static void DeregisterOperationHandler(Type operationType)
    {
        allOperationHandlers.Remove(operationType);
    }

    internal static IOperationResult ExecuteOperation(CallOperation operation)
    {
        if (!operation.CanExecute)
            throw new InvalidOperationException("The Operation's Condition has not been met.");
        return InvokeOperationHandler(operation);
    }

    private static IOperationResult InvokeOperationHandler(CallOperation operation)
    {
        if (!allOperationHandlers.TryGetValue(operation.OperationType, out Func<CallOperation, IOperationResult> operationHandler))
            throw new InvalidOperationException($"No Operation Handler exists for {operation.OperationType.FullName}.");
        return operationHandler(operation);
    }

    internal static void ProcessAPICallOperations()
    {
        foreach (CallOperation operation in OperationStorage.GetQueuedAPICallOperations())
        {
            try
            {
                if (!OperationStorage.allAPICallsPublic.Contains(operation))
                    continue;

                if (!operation.CanExecute)
                {
                    OperationStorage.DeplementOperationAsAPICallImplementOperationAsReturningCall(operation);
                    continue;
                }

                OperationStorage.DeplementOperationAsAPICall(operation);
                IOperationResult result = InvokeOperationHandler(operation);

                if (!result.Success)
                    JSONLoader3.FormatLogger("ERROR", "OperationExecutor", $"Failed to execute {operation.Operation} for {operation.OperationType.Name}.");
            }
            catch (Exception ex)
            {
                OperationManager.RemoveOperationFromQueue(operation);
                JSONLoader3.FormatLogger("ERROR", "OperationExecutor", $"Failed to process API Call: {operation.GetDiagnostic()}\n{ex}");
            }
        }
    }
    
    internal static int ProcessReturningCallOperations()
    {
        int processedOperations = 0;
        foreach (CallOperation operation in OperationStorage.GetQueuedReturningCallOperations())
        {
            try
            {
                if (!OperationStorage.allReturningCallsPublic.Contains(operation))
                    continue;

                if (!operation.CanExecute)
                    continue;

                OperationStorage.DeplementOperationAsReturningCall(operation);
                processedOperations++;
                IOperationResult result = InvokeOperationHandler(operation);

                if (!result.Success)
                    JSONLoader3.FormatLogger("ERROR", "OperationExecutor", $"Failed to execute returning {operation.Operation} for {operation.OperationType.Name}.");
            }
            catch (Exception ex)
            {
                OperationManager.RemoveOperationFromQueue(operation);
                JSONLoader3.FormatLogger("ERROR", "OperationExecutor", $"Failed to process Returning Call: {operation.GetDiagnostic()}\n{ex}");
            }
        }
        return processedOperations;
    }

    static OperationExecutor()
    {
        RegisterOperationHandler(typeof(Action), HandleActionOperation);
    }
    
    private static IOperationResult HandleActionOperation(CallOperation operation)
    {
        Action action = (Action)operation.OperationInfo[0];
        action.Invoke();
        return new OperationResult<bool>(true, true);
    }
}