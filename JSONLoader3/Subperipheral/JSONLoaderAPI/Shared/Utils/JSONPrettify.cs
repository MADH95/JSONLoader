using System;
using System.Collections.Generic;
using System.Text;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;

/// <summary>
/// This class handles the prettification of JSONs.
/// </summary>
public class JSONPrettify
{
    /// <summary>
    /// This function Prettifies the String JSON Passed into it.
    /// </summary>
    /// <param name="json">The JSON to Prettify.</param>
    /// <returns>A List of String resembling the Prettified JSON.</returns>
    public static List<string> PrettifiedJSON(string json)
    {
        List<string> commaSplitFixedJSON = new List<string>();
        StringBuilder current = new StringBuilder();
        bool isInString = false;
        bool isEscaped = false;
        int indent = 0;

        foreach (char character in json)
        {
            if (!isInString && current.Length == 0 && (character == ' ' || character == '\t' || character == '\r' || character == '\n'))
                continue;

            if (!isInString && (character == '\r' || character == '\n'))
            {
                current.Append(' ');
                continue;
            }

            if (!isInString && (character == '}' || character == ']'))
            {
                (commaSplitFixedJSON, current) = CleanLine(current, commaSplitFixedJSON, isInString, indent);
                indent = Math.Max(0, indent - 1);
            }
            
            current.Append(character);

            if (isEscaped)
            {
                isEscaped = false;
                continue;
            }

            if (character == '\\' && isInString)
            {
                isEscaped = true;
                continue;
            }

            if (character == '"')
            {
                isInString = !isInString;
                continue;
            }

            if (isInString)
                continue;

            if (character == ',' || character == '{' || character == '[')
            {
                (commaSplitFixedJSON, current) = CleanLine(current, commaSplitFixedJSON, isInString, indent);
                if (character == '{' || character == '[')
                    indent++;
            }
        }

        (commaSplitFixedJSON, current) = CleanLine(current, commaSplitFixedJSON, isInString, indent);

        return commaSplitFixedJSON;
    }
    
    private static (List<string> currentJSONPrettified, StringBuilder current) CleanLine(StringBuilder current, List<string> currentJSONPrettified, bool isInString, int indent)
    {
        if (current.Length == 0)
            return (currentJSONPrettified, current);

        string line = current.ToString();

        if (!isInString)
            line = line.TrimEnd(' ', '\t', '\r', '\n');
        
        if (line.Length > 0)
            currentJSONPrettified.Add(new string ('\t', indent) + line);

        current.Clear();

        return (currentJSONPrettified, current);
    }
}