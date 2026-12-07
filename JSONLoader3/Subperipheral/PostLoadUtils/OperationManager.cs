using System;
using System.Collections.Generic;

namespace JSONLoader3.Subperipheral.PostLoadUtils;

/// <summary>
/// This class pretains of useful functionality related to Operation Management.
/// </summary>
public class OperationManager
{
    /// <summary>
    /// Queues an Operation to occur.
    /// </summary>
    /// <param name="operation">The Operation to be queued.</param>
    public static void QueueOperation (CallOperation operation)
    {
        OperationStorage.ImplementOperationAsAPICall(operation);
    }
    
    /// <summary>
    /// Queues an Operation to occur.
    /// </summary>
    /// <param name="operation">The Operation to be queued.</param>
    internal static void QueueReturningOperation (CallOperation operation)
    {
        OperationStorage.ImplementOperationAsReturningCall(operation);
    }

    /// <summary>
    /// Removes an Operation that would occur.
    /// </summary>
    /// <param name="operation">The Operation to be removed.</param>
    public static void RemoveOperationFromQueue (CallOperation operation)
    {
        OperationStorage.DeplementOperationAsAPICall(operation);
        OperationStorage.DeplementOperationAsReturningCall(operation);
    }

    /// <summary>
    /// Executes the Operation and returns the result.
    /// </summary>
    /// <param name="operation">The Operation to be Executed.</param>
    /// <returns>A <see cref="IOperationResult"/> representing the result.</returns>
    public static IOperationResult ExecuteOperation (CallOperation operation)
    {
        return OperationExecutor.ExecuteOperation(operation);
    }

    /// <summary>
    /// Executes the Operation and returns the result.
    /// </summary>
    /// <param name="operation">The Operation to be Executed.</param>
    /// <typeparam name="T">The type of the Execution, used to determine what is expected to be passed back.</typeparam>
    /// <returns>A <see cref="OperationResult{T}"/> representing the result.</returns>
    /// <exception cref="InvalidOperationException">Triggers when the Operation did not return the expected result.</exception>
    public static OperationResult<T> ExecuteOperation<T>(CallOperation operation)
    {
        IOperationResult result = ExecuteOperation(operation);

        if (result is OperationResult<T> typedResult)
            return typedResult;

        throw new System.InvalidOperationException($"The operation did not return the expected Result Type of {typeof(T).FullName}.");
    }

    internal static void ExecuteOrDeplementOperationAsAPICallImplementOperationAsReturningCall(Func<bool> condition, Action action, Operator operation = Operator.MODIFY, int priority = 0, Func<string> diagnostic = null)
    {
        if (condition == null || condition())
        {
            action.Invoke();
            return;
        }
        
        QueueReturningOperation(new CallOperation(operation, typeof(Action), new List<object> { action }, priority, condition, diagnostic));
    }
}