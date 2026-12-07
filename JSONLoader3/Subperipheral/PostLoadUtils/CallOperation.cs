using System;
using System.Collections.Generic;

namespace JSONLoader3.Subperipheral.PostLoadUtils;

/// <summary>
/// The Type of Operation that can be done.
/// </summary>
public enum Operator
{
    /// <summary>
    /// Represents Addition to a Registry.
    /// </summary>
    ADD = 0,
    /// <summary>
    /// Represents Removal from a Registry.
    /// </summary>
    REMOVE,
    /// <summary>
    /// Represents Parsing, which is <see cref="ADD"/> + <see cref="FETCH"/>
    /// </summary>
    PARSE,
    /// <summary>
    /// Representing Fetching from a Registry.
    /// </summary>
    FETCH,
    /// <summary>
    /// Represents a Bool determining whether X was in the Registry.
    /// </summary>
    CONTAINS,
    /// <summary>
    /// Represents Modifiying an Entry of the Registry.
    /// </summary>
    MODIFY,
    /// <summary>
    /// Represents Reloading an Entry of the Registry.
    /// </summary>
    RELOAD,
    /// <summary>
    /// Represents Validating an Entry without Registering it.
    /// </summary>
    VALIDATE
}

/// <summary>
/// The CallOperation Object which is the Interface for how we handle Post Loading.
/// </summary>
public class CallOperation
{
    /// <summary>
    /// The Operation Type.
    /// </summary>
    public Operator Operation { get; }
    /// <summary>
    /// The Type in which the Operation is associated with.
    /// </summary>
    public Type OperationType { get; }
    /// <summary>
    /// Info related to the Operation that may be needed.
    /// </summary>
    public List<object> OperationInfo { get; }
    /// <summary>
    /// The Priority of the Operation, which will determine whether X is done before Y.
    /// </summary>
    public int Priority { get; }
    /// <summary>
    /// The condition that must be met before the Operation can execute.
    /// </summary>
    public Func<bool> Condition { get; }
    /// <summary>
    /// Provides Diagnostics for the Operation.
    /// </summary>
    public Func<string> Diagnostic { get; }
    /// <summary>
    /// Whether the operation can execute.
    /// </summary>
    public bool CanExecute => Condition?.Invoke() ?? true;

    /// <summary>
    /// Instantiates the Call Operation.
    /// </summary>
    /// <param name="Operation"><see cref="Operation"/></param>
    /// <param name="OperationType"><see cref="OperationType"/></param>
    /// <param name="OperationInfo"><see cref="OperationInfo"/></param>
    /// <param name="Priority"><see cref="Priority"/></param>
    /// <param name="Condition"><see cref="Condition"/></param>
    /// <param name="Diagnostic"><see cref="Diagnostic"/></param>
    public CallOperation(Operator Operation, Type OperationType, List<object> OperationInfo, int Priority = 0, Func<bool> Condition = null, Func<string> Diagnostic = null)
    {
        this.Operation = Operation;
        this.OperationType = OperationType;
        this.OperationInfo = new List<object>(OperationInfo);
        this.Priority = Priority;
        this.Condition = Condition;
        this.Diagnostic = Diagnostic;
    }

    /// <summary>
    /// A function used to get the Diagnostic of the CallOperation.
    /// </summary>
    /// <returns>A String representing the Full Diagnostic Information.</returns>
    public string GetDiagnostic()
    {
        string fallback = $"{Operation} Operation for {OperationType.Name} with Priority {Priority}.";
        try
        {
            string diagnostic = Diagnostic?.Invoke();

            return string.IsNullOrEmpty(diagnostic) ? fallback : diagnostic;
        }
        catch (Exception ex)
        {
            return $"{fallback} Failed to retrieve diagnostic information: {ex.Message}";
        }
    }
}

/// <summary>
/// An underlying Interface for Operation Results.
/// </summary>
public interface IOperationResult
{
    /// <summary>
    /// Whether the result was given back successfully.
    /// </summary>
    bool Success { get; }
    /// <summary>
    /// The Result of the Operation.
    /// </summary>
    object Result { get; }
}

/// <summary>
/// The Operations Result.
/// </summary>
/// <typeparam name="T">The Return Type of the Operation.</typeparam>
public class OperationResult<T> : IOperationResult
{
    /// <summary>
    /// Whether the result was given back successfully.
    /// </summary>
    public bool Success { get; }
    /// <summary>
    /// The Result of the Operation.
    /// </summary>
    public T Result { get; }
    
    /// <summary>
    /// Exposes the Result through the underlying Interface.
    /// </summary>
    object IOperationResult.Result => Result;

    /// <summary>
    /// Initializes the Operations Result.
    /// </summary>
    /// <param name="Success"><see cref="Success"/></param>
    /// <param name="Result"><see cref="Result"/></param>
    public OperationResult(bool Success, T Result)
    {
        this.Success = Success;
        this.Result = Result;
    }
}