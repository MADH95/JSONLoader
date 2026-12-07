namespace JSONLoader3.Subperipheral.PostLoadUtils;

/// <summary>
/// This class handles the Post Load logic.
/// </summary>
public class PostLoadHandler
{
    /// <summary>
    /// The Function called to enact Post Loading.
    /// </summary>
    public static bool PostLoad()
    {
        try
        {
            JSONLoader3.FormatLogger("Info", "PostLoadHandler", "Now Handling any straggling API Based Operations, or any Return Calls we needed to delay in order to accurately add the item to the game. We are going to start with API Calls.");

            OperationExecutor.ProcessAPICallOperations();

            JSONLoader3.FormatLogger("Info", "PostLoadHandler", "Now Handling any Returning Calls that still need to run.");

            int passes = 0;
            const int maxPasses = 100;

            while (passes < maxPasses)
            {
                passes++;

                if (OperationExecutor.ProcessReturningCallOperations() == 0)
                    break;
            }
            
            bool success = true;

            if (OperationStorage.allReturningCallsPublic.Count > 0)
            {
                success = false;
                
                JSONLoader3.FormatLogger("Warning", "PostLoadHandler", $"{OperationStorage.allReturningCallsPublic.Count} Returning Calls remain unresolved after {passes} processing passes.");

                foreach (CallOperation operation in OperationStorage.GetQueuedReturningCallOperations())
                {
                    JSONLoader3.FormatLogger("Warning", "PostLoadHandler", $"Unresolved Returning Call (Priority: {operation.Priority}, Operator: {operation.Operation}): {operation.GetDiagnostic()}");
                }
            }
            return success;
        } finally
        {
            OperationStorage.ClearOperations();

            JSONLoader3.FormatLogger("Debug", "PostLoadHandler", "Finished Clearing the Operation Queues.");
        }
    }
}