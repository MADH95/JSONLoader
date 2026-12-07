using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using JSONLoader3.Peripheral.JSON_SCHEMA;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using Sirenix.Utilities;
using UnityEngine.UIElements;

namespace JSONLoader3.Peripheral.JSON_LINT;

/// <summary>
/// This class handles JSON Linting.
/// </summary>
public class LintingTools
{
    /// <summary>
    /// A function intended to lint a JSON File against a JSON Schema.
    /// </summary>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="JSONSchema">A List of String Resembling the full Schema.</param>
    /// <param name="LoaderName">The Loaders Identifier, this is used in the Schema and File Name.</param>
    /// <typeparam name="Class">The Class in which the Schema is being made for.</typeparam>
    /// <returns>A Tuple (of a List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value), and a bool saying whether it was valid or not).</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static (List<(int depth, string propertyName, string propertyValue)> validatedJSON, bool check) LintAgainstSchema<Class>(string file, List<string> JSONSchema, string LoaderName)
    {
        List<string> JSONFile = LoadInJSONItem(file);

        char previousCharacter = '\0';
        int previousLine = -1;

        for (int i = 0; i < JSONFile.Count; i++)
        {
            foreach (char character in GetStructuralCharacters(JSONFile[i]))
            {
                if (char.IsWhiteSpace(character))
                    continue;

                if (previousCharacter == ',' && (character == '}' || character == ']'))
                {
                    JSONLoader3.FormatLogger("ERROR", "LintingTools", "Trailing Comma Detected in the JSON.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "This error occurs when the last Key in the JSON has a comma at the end prior to closing a brace.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix it just remove the comma at the end of line {previousLine+1}.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                    return (DisectedJSON(JSONFile), false);
                }

                previousCharacter = character;
                previousLine = i;
            }
        }

        List<(int depth, string propertyName, string propertyValue)> JSONProperties = DisectedJSON(JSONFile);
        List<(int depth, string propertyName, string propertyValue)> validationProperties = GetCompleteObjectProperties(string.Join("\n", JSONFile), 1);
        if (validationProperties == null)
        {
            JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Could not extract the JSON Object in {file}.");

            return (JSONProperties, false);
        }

        List<string> requiredFields = GetRequiredFromSchema(JSONSchema);
        List<List<string>> allOf = GetAllOf(JSONSchema);
        List<List<string>> alternativeNot = GetAlternativeNot(JSONSchema);
        List<(string field, bool checkedField)> requiredAllOfFieldTicks = new List<(string field, bool checkedField)>();
        List<(string field, bool checkedField)> requiredFieldTicks = new List<(string field, bool checkedField)>();

        foreach (string field in requiredFields)
        {
            requiredFieldTicks.Add((field, false));
        }

        foreach (List<string> oneOf in allOf)
        foreach (string item in oneOf)
            requiredAllOfFieldTicks.Add((item, false));

        JSONLoader3.FormatLogger("Debug", "LintingTools", $"Required Fields: {string.Join(", ", requiredFields)}");

        foreach (List<string> oneOf in allOf)
        {
            JSONLoader3.FormatLogger("Debug", "LintingTools", $"Having one of the following is also required: {string.Join(", ", oneOf)}");
        }
        
        foreach (List<string> alternatives in alternativeNot)
        {
            JSONLoader3.FormatLogger("Debug", "LintingTools", $"The following fields are mutually exclusive but optional: {string.Join(", ", alternatives)}");
        }


        foreach ((int depth, string propertyName, string propertyValue) prop in validationProperties)
        {
            List<string> PropertySchema = GetDeclaredPropertySchema(JSONSchema, prop.propertyName);
            if (PropertySchema.Count == 0)
            {
                if (GetDeclaredPropertySchema(JSONSchema, prop.propertyName.ToCamelCase()).Count > 0)
                {
                    JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The casing of {prop.propertyName} within {Path.GetFileNameWithoutExtension(file)} is not correct, it should be in camelCase.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Basically the Property needs to follow the correct convention which is first word in Lowercase, and the rest of the words first letters Capitalized.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "likeThis");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "In the JSON the KVP would look like: \"likeThis\": false");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                    return (JSONProperties, false);
                }
                else
                {
                    List<string> additionalPropertiesSchema = GetAdditionalPropertiesSchema(JSONSchema);

                    if (additionalPropertiesSchema.Count > 0)
                    {
                        if (!ValidatePropertyAgainstSchema(prop.propertyName, prop.propertyValue, additionalPropertiesSchema, file, Path.GetFullPath(LoadSchema.SchemaFolder + Path.DirectorySeparatorChar + LoaderName + Path.DirectorySeparatorChar + $"{LoaderName}_{typeof(Class).Name}_Schema.json")))
                        {
                            return (JSONProperties, false);
                        }
                    }
                    else if (!AllowExtraFieldsCheck(JSONSchema))
                    {
                        JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The Property of {prop.propertyName} is not apart of the JSON Schema, please remove it from the JSON entitled {Path.GetFileNameWithoutExtension(file)}.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"If you want to stop seeing these when you make your jsons, just cross check the JSON against the Schema saving it.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Theres a nifty site called JSONEditor that you may find useful, theres a guide in the README.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Additionally you can cross-reference against the Property List we provide in our API's documentation and WIKI's.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"You can also find the full Schema here: {Path.GetFullPath(LoadSchema.SchemaFolder + Path.DirectorySeparatorChar + LoaderName + Path.DirectorySeparatorChar + $"{LoaderName}_{typeof(Class).Name}_Schema.json")}");
                        return (JSONProperties, false);
                    }
                    else
                    {
                        JSONLoader3.FormatLogger("Warning", "LintingTools", $"The Property of {prop.propertyName} is not apart of the JSON Schema, please remove it from the JSON entitled {Path.GetFileNameWithoutExtension(file)}.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"You can also find the full Schema here: {Path.GetFullPath(LoadSchema.SchemaFolder + Path.DirectorySeparatorChar + LoaderName + Path.DirectorySeparatorChar + $"{LoaderName}_{typeof(Class).Name}_Schema.json")}");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "This is a warning because additionalProperties was enabled for this Object thus we're letting it slide.");
                    }
                }
            }

            if (requiredFields.Contains(prop.propertyName))
            {
                for (int i = 0; i < requiredFieldTicks.Count; i++)
                {
                    if (requiredFieldTicks[i].Item1 == prop.propertyName)
                    {
                        requiredFieldTicks[i] = (prop.propertyName, true);

                        JSONLoader3.FormatLogger("Debug", "LintingTools", $"Ticked \"{prop.propertyName}\" as checked for the Required Properties.");
                        
                        break;
                    }
                }
            }
            
            foreach (List<string> oneOf in allOf)
            {
                if (oneOf.Contains(prop.propertyName))
                {
                    for (int i = 0; i < requiredAllOfFieldTicks.Count; i++)
                    {
                        if (requiredAllOfFieldTicks[i].Item1 == prop.propertyName)
                        {
                            requiredAllOfFieldTicks[i] = (prop.propertyName, true);

                            JSONLoader3.FormatLogger("Debug", "LintingTools", $"Ticked \"{prop.propertyName}\" as checked for the Required Properties.");
                        }
                    }
                }
            }

            if (PropertySchema.Count > 0)
            {
                if (!ValidatePropertyAgainstSchema(prop.propertyName, prop.propertyValue, PropertySchema, file, Path.GetFullPath(LoadSchema.SchemaFolder + Path.DirectorySeparatorChar + LoaderName + Path.DirectorySeparatorChar + $"{LoaderName}_{typeof(Class).Name}_Schema.json")))
                {
                    return (JSONProperties, false);
                }
            }
        }

        foreach ((string field, bool check) in requiredFieldTicks)
        {
            if (!check)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Missing Required Field: {field} within {Path.GetFileNameWithoutExtension(file)}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "To Fix this, simply add the field mentioned in the error to the json with the appropriate value.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                return (JSONProperties, false);
            }
        }

        foreach (List<string> oneOf in allOf)
        {
            int foundFields = oneOf.Count(field => requiredAllOfFieldTicks.Any(x => x.field == field && x.checkedField));

            if (foundFields != 1)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Exactly one of the required fields must be present: {string.Join(", ", oneOf)} within {Path.GetFileNameWithoutExtension(file)}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Found {foundFields} matching alternatives, but exactly one is required.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                return (JSONProperties, false);
            }
        }
        
        foreach (List<string> alternatives in alternativeNot)
        {
            List<string> foundFields = validationProperties.Where(x => x.depth == 1 && alternatives.Contains(x.propertyName)).Select(x => x.propertyName).Distinct().ToList();

            if (foundFields.Count > 1)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Multiple mutually exclusive fields were found: {string.Join(", ", foundFields)} within {Path.GetFileNameWithoutExtension(file)}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Only one of the following fields may be present at a time: {string.Join(", ", alternatives)}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");

                return (JSONProperties, false);
            }
        }

        return (validationProperties, true);
    }

    /// <summary>
    /// A function which dissects the JSON into the format expected by several functions.
    /// </summary>
    /// <param name="JSONFile">The List of String representing the JSON File.</param>
    /// <returns>List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value)</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<(int depth, string propertyName, string propertyValue)> DisectedJSON(List<string> JSONFile)
    {
        List<(int depth, string propertyName, string propertyValue)> JSONProperty = new List<(int depth, string propertyName, string propertyValue)>();

        int currentDepth = 0;

        foreach (string line in JSONFile)
        {
            int priorDepth = currentDepth;

            foreach (char character in GetStructuralCharacters(line))
            {
                if (character == '{' || character == '[')
                    currentDepth++;
                else if (character == '}' || character == ']')
                    currentDepth--;
            }

            string trimmedLine = line.Trim();
            Match propertyMatch = GetPropertyMatch(trimmedLine);

            if (propertyMatch.Success)
            {
                JSONProperty.Add((priorDepth, propertyMatch.Groups[1].Value, trimmedLine.Substring(propertyMatch.Length).Trim().TrimEnd(',')));
            }
        }

        return JSONProperty;
    }
    
    private static Match GetPropertyMatch(string line)
    {
        return Regex.Match(
            line.Trim(),
            "^\"((?:\\\\.|[^\"\\\\])*)\"\\s*:"
        );
    }


    /// <summary>
    /// Loads a JSON File into a List of String representing the JSON File.
    /// </summary>
    /// <param name="file">The full path to the JSON File.</param>
    /// <returns>A List of String representing the JSON File.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<string> LoadInJSONItem(string file)
    {
        return File.ReadAllLines(file).ToList();
    }

    /// <summary>
    /// A function that gets all of the Required Properties from the passed in JSON Schema.
    /// </summary>
    /// <param name="JSONSchema">A List of String representing the JSON Schema.</param>
    /// <returns>A List of String representing all of the Required Properties for the Object.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<string> GetRequiredFromSchema(List<string> JSONSchema)
    {
        List<string> toRequire = new List<string>();

        int requiredIndex = GetSchemaPropertyIndex(
            JSONSchema, "required"
        );

        if (requiredIndex == -1)
            return toRequire;

        int start = requiredIndex + 1;
        int end = -1;

        for (int i = start; i < JSONSchema.Count; i++)
        {
            if (JSONSchema[i].Trim().TrimEnd(',') == "]")
            {
                end = i;
                break;
            }
        }

        if (end == -1)
            return toRequire;

        for (int i = start; i < end; i++)
        {
            string field = JSONSchema[i].Trim().Trim('"', ',');

            if (!field.IsNullOrWhitespace() && !toRequire.Contains(field))
            {
                toRequire.Add(field);
            }
        }

        return toRequire;
    }
    
    private static int GetSchemaPropertyIndex(List<string> JSONSchema, string propertyName)
    {
        int currentDepth = 0;

        for (int i = 0; i < JSONSchema.Count; i++)
        {
            string line = JSONSchema[i];
            Match match = GetPropertyMatch(line);

            if (currentDepth == 1 && match.Success && match.Groups[1].Value == propertyName)
            {
                return i;
            }

            foreach (char character in GetStructuralCharacters(line))
            {
                if (character == '{' || character == '[')
                    currentDepth++;
                else if (character == '}' || character == ']')
                    currentDepth--;
            }
        }

        return -1;
    }
    
    private static string GetSchemaPropertyValue(List<string> JSONSchema, string propertyName)
    {
        int index = GetSchemaPropertyIndex(JSONSchema, propertyName);

        if (index == -1)
            return null;

        string line = JSONSchema[index].Trim();

        return line.Substring(GetPropertyMatch(line).Length).Trim().TrimEnd(',').Trim();
    }

    /// <summary>
    /// A function that gets all of the AllOf Properties from the passed in JSON Schema.
    /// </summary>
    /// <param name="JSONSchema">A List of String representing the JSON Schema.</param>
    /// <returns>A List of a List of String representing all of the OneOf Properties contained within each AllOf.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<List<string>> GetAllOf(List<string> JSONSchema)
    {
        List<List<string>> allOfProperties = new List<List<string>>();

        int currentDepth = 0;
        int allOfDepth = -1;
        int oneOfDepth = -1;

        List<string> currentOneOf = null;

        for (int i = 0; i < JSONSchema.Count; i++)
        {
            string line = JSONSchema[i].Trim();

            // Enter an AllOf section.
            if (currentDepth == 1 && line.StartsWith("\"allOf\": ["))
            {
                allOfDepth = currentDepth;
            }
            // Enter a OneOf section contained within an AllOf.
            else if (allOfDepth != -1 && currentDepth == allOfDepth + 2 && line.StartsWith("\"oneOf\": ["))
            {
                oneOfDepth = currentDepth;
                currentOneOf = new List<string>();
            }
            // Find Required Properties contained within the current OneOf.
            else if (oneOfDepth != -1 && currentDepth == oneOfDepth + 2 && line.StartsWith("\"required\": ["))
            {
                for (int requiredLine = i + 1; requiredLine < JSONSchema.Count; requiredLine++)
                {
                    string requiredLineValue = JSONSchema[requiredLine].Trim();

                    if (requiredLineValue.TrimEnd(',') == "]")
                    {
                        break;
                    }

                    string requiredProperty = requiredLineValue.Trim('"', ',');

                    if (!requiredProperty.IsNullOrWhitespace())
                    {
                        currentOneOf?.Add(requiredProperty);
                    }
                }
            }

            // Keep track of the JSON nesting depth.
            foreach (char character in GetStructuralCharacters(line))
            {
                if (character == '{' || character == '[')
                {
                    currentDepth++;
                }
                else if (character == '}' || character == ']')
                {
                    currentDepth--;
                }
            }

            // Leave the OneOf section.
            if (oneOfDepth != -1 && currentDepth <= oneOfDepth)
            {
                if (currentOneOf != null && currentOneOf.Count > 0)
                {
                    allOfProperties.Add(currentOneOf);
                }

                currentOneOf = null;
                oneOfDepth = -1;
            }

            // Leave the AllOf section.
            if (allOfDepth != -1 && currentDepth <= allOfDepth)
            {
                allOfDepth = -1;
            }
        }

        return allOfProperties;
    }

    /// <summary>
    /// A function that gets all of the optional Alternative Properties from the passed in JSON Schema.
    /// </summary>
    /// <param name="JSONSchema">A List of String representing the JSON Schema.</param>
    /// <returns>A List of a List of String representing the mutually exclusive Properties contained within each Not.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<List<string>> GetAlternativeNot(List<string> JSONSchema)
    {
        List<List<string>> alternativeProperties = new List<List<string>>();

        int currentDepth = 0;
        int allOfDepth = -1;
        int notDepth = -1;

        List<string> currentNot = null;

        for (int i = 0; i < JSONSchema.Count; i++)
        {
            string line = JSONSchema[i].Trim();

            // Enter an AllOf section.
            if (currentDepth == 1 && line.StartsWith("\"allOf\": ["))
            {
                allOfDepth = currentDepth;
            }
            // Enter a Not section contained within an AllOf.
            else if (allOfDepth != -1 && currentDepth == allOfDepth + 2 && line.StartsWith("\"not\": {"))
            {
                notDepth = currentDepth;
                currentNot = new List<string>();
            }
            // Find Required Properties contained within the current Not.
            else if (notDepth != -1 && currentDepth == notDepth + 1 && line.StartsWith("\"required\": ["))
            {
                for (int requiredLine = i + 1; requiredLine < JSONSchema.Count; requiredLine++)
                {
                    string requiredLineValue = JSONSchema[requiredLine].Trim();

                    if (requiredLineValue.TrimEnd(',') == "]")
                    {
                        break;
                    }

                    string requiredProperty = requiredLineValue.Trim('"', ',');

                    if (!requiredProperty.IsNullOrWhitespace())
                    {
                        currentNot?.Add(requiredProperty);
                    }
                }
            }

            // Keep track of the JSON nesting depth.
            foreach (char character in GetStructuralCharacters(line))
            {
                if (character == '{' || character == '[')
                {
                    currentDepth++;
                }
                else if (character == '}' || character == ']')
                {
                    currentDepth--;
                }
            }

            // Leave the Not section.
            if (notDepth != -1 && currentDepth <= notDepth)
            {
                if (currentNot != null && currentNot.Count > 0)
                {
                    alternativeProperties.Add(currentNot);
                }

                currentNot = null;
                notDepth = -1;
            }

            // Leave the AllOf section.
            if (allOfDepth != -1 && currentDepth <= allOfDepth)
            {
                allOfDepth = -1;
            }
        }

        return alternativeProperties;
    }

    /// <summary>
    /// A Boolean for whether or not Extra Fields are Allowed for the Object by the Schema.
    /// </summary>
    /// <param name="JSONSchema">A List of String representing the JSON Schema.</param>
    /// <returns>A true if allowed, and a false if disallowed</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool AllowExtraFieldsCheck(List<string> JSONSchema)
    {
        string value = GetSchemaPropertyValue(JSONSchema, "additionalProperties");

        if (value == null || value.StartsWith("{"))
            return true;

        return bool.Parse(value);
    }

    /// <summary>
    /// Gets the AdditionalProperties in a Schema Variant.
    /// </summary>
    /// <param name="JSONSchema">A List of String representing the JSON Schema.</param>
    /// <returns>A true if allowed, and a false if disallowed</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<string> GetAdditionalPropertiesSchema(List<string> JSONSchema)
    {
        return DigThroughSchemaFindRelevant("additionalProperties", JSONSchema);
    }

    /// <summary>
    /// Digs Through an Array, Finds all of the Arrays Contents, and Sends it back.
    /// </summary>
    /// <param name="jsonArray">A string representing the JSON Array.</param>
    /// <returns>A List of String representing the JSON Arrays Contents. An empty string is returned if the Array has no Items.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<string> DigThroughArrayFindRelevant(string jsonArray)
    {
        if (!jsonArray.Trim().StartsWith("[") || !jsonArray.Trim().EndsWith("]"))
        {
            return new List<string>();
        }

        string newJSONArray = jsonArray.Trim().Substring(1, jsonArray.Trim().Length - 2).Trim();

        List<string> arrayData = new List<string>();

        int pointA = 0;
        int depth = 0;
        bool isInString = false;
        bool isEscaped = false;

        for (int i = 0; i < newJSONArray.Length; i++)
        {
            char character = newJSONArray[i];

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

            if (character == '{' || character == '[')
            {
                depth++;
            }
            else if (character == '}' || character == ']')
            {
                depth--;
            }

            if (character == ',' && depth == 0)
            {
                arrayData.Add(
                    newJSONArray.Substring(pointA, i - pointA).Trim()
                );

                pointA = i + 1;
            }
        }

        if (pointA < newJSONArray.Length)
        {
            arrayData.Add(newJSONArray.Substring(pointA).Trim());
        }

        return arrayData;
    }

    /// <summary>
    /// A function that Digs through the JSON Schema and finds all Lines Relevant to a specific Property.
    /// </summary>
    /// <param name="propertyToFind">The Property in which you want to find in the Schema Sample passed in.</param>
    /// <param name="JSONSchema">A List Of String resembling the Schema Segment to Dig Through.</param>
    /// <returns>A List of String of all the Content related to the Property your after.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<string> DigThroughSchemaFindRelevant(string propertyToFind, List<string> JSONSchema)
    {
        int pointA = GetSchemaPropertyIndex(JSONSchema, propertyToFind);

        if (pointA != -1)
        {
            string value = GetSchemaPropertyValue(JSONSchema, propertyToFind);

            if (value == null || !value.StartsWith("{"))
                pointA = -1;
        }

        List<string> SchemaPeice = new List<string>();
        if (pointA == -1)
        {
            return SchemaPeice;
        }

        int braceDepth = 0;
        bool startedObject = false;

        for (int i = pointA; i < JSONSchema.Count; i++)
        {
            string currentLine = JSONSchema[i];

            SchemaPeice.Add(currentLine);

            foreach (char character in GetStructuralCharacters(currentLine))
            {
                if (character == '{')
                {
                    braceDepth++;
                    startedObject = true;
                }
                else if (character == '}')
                {
                    braceDepth--;
                }
            }

            if (startedObject && braceDepth == 0)
            {
                break;
            }
        }

        return SchemaPeice;
    }
    
    private static List<string> GetDeclaredPropertySchema(List<string> JSONSchema, string propertyName)
    {
        List<string> propertiesSchema = DigThroughSchemaFindRelevant("properties", JSONSchema);

        if (propertiesSchema.Count == 0)
            return new List<string>();

        return DigThroughSchemaFindRelevant(propertyName, propertiesSchema);
    }
    
    private static List<(int depth, string propertyName, string propertyValue)> GetCompleteObjectProperties(string jsonObject, int depth = 2)
    {
        var properties = new List<(int depth, string propertyName, string propertyValue)>();

        string trimmedObject = jsonObject.Trim();

        if (!trimmedObject.StartsWith("{") || !trimmedObject.EndsWith("}"))
        {
            return null;
        }

        string contents = trimmedObject.Substring(1, trimmedObject.Length - 2);

        List<string> entries = DigThroughArrayFindRelevant("[" + contents + "]");
        
        HashSet<string> encounteredProperties = new HashSet<string>(StringComparer.Ordinal);

        foreach (string entry in entries)
        {
            string trimmedEntry = entry.Trim();
            Match match = GetPropertyMatch(trimmedEntry);

            if (!match.Success)
                return null;

            string propertyValue = trimmedEntry.Substring(match.Length).Trim();

            if (string.IsNullOrWhiteSpace(propertyValue))
                return null;

            if (!encounteredProperties.Add(match.Groups[1].Value))
                return null;
            
            properties.Add((depth, match.Groups[1].Value, propertyValue));
        }

        return properties;
    }

    /// <summary>
    /// This is a helper unused in this class directly, but useful if you need to GetProperties related to an Object in your Items Utilities.
    /// </summary>
    /// <param name="jsonObject">A String representing the JSON Object.</param>
    /// <returns>List (of a int resembling JSON depth, a string resembling the field Name, a string resembling the string Value)</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    internal static List<(int depth, string propertyName, string propertyValue)> GetObjectProperties(string jsonObject)
    {
        return GetCompleteObjectProperties(jsonObject) ?? new List<(int depth, string propertyName, string propertyValue)>();
    }
    
    /// <summary>
    /// Gets The Schemas under the AnyOf Type.
    /// </summary>
    /// <param name="JSONSchema">A List Of String resembling the Schema Segment to Dig Through.</param>
    /// <returns>A List of Schemas associated with the AnyOf Type.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static List<List<string>> GetAnyOfSchemas(List<string> JSONSchema)
    {
        List<List<string>> anyOfSchemas = new List<List<string>>();

        int anyOfIndex = GetSchemaPropertyIndex(JSONSchema, "anyOf");

        if (anyOfIndex == -1)
        {
            return anyOfSchemas;
        }

        List<string> currentSchema = null;
        int braceDepth = 0;

        for (int i = anyOfIndex + 1; i < JSONSchema.Count; i++)
        {
            string line = JSONSchema[i];
            string trimmedLine = line.Trim();

            if (braceDepth == 0 &&
                trimmedLine.TrimEnd(',') == "]")
            {
                break;
            }

            if (currentSchema == null)
            {
                if (!trimmedLine.StartsWith("{"))
                    continue;

                currentSchema = new List<string>();
            }

            currentSchema.Add(line);

            foreach (char character in GetStructuralCharacters(line))
            {
                if (character == '{')
                    braceDepth++;
                else if (character == '}')
                    braceDepth--;
            }

            if (braceDepth == 0)
            {
                anyOfSchemas.Add(currentSchema);
                currentSchema = null;
            }
        }

        return anyOfSchemas;
    }

    /// <summary>
    /// See <see cref="DigThroughArrayFindRelevant"/> for more details.
    /// </summary>
    /// <param name="jsonArray">A String representing the JSON Array.</param>
    /// <returns>A List of String based on the results of <see cref="DigThroughArrayFindRelevant"/>.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    internal static List<string> GetArrayItems(string jsonArray)
    {
        return DigThroughArrayFindRelevant(jsonArray);
    }

    /// <summary>
    /// This is the JSON Validator's core, it handles ensuring the JSON Itself is valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidatePropertyAgainstSchema(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        string type = GetSchemaPropertyValue(PropertySchema, "type")?.Trim('"') ?? "";
        string description = GetSchemaPropertyValue(PropertySchema, "description")?.Trim('"') ?? "";
        bool hasAnyOf = GetSchemaPropertyIndex(PropertySchema, "anyOf") != -1;

        JSONLoader3.FormatLogger("Summary", "LintingTools", $"Property Description for {jsonPropertyName} for ease of access.");

        foreach (string line in description.Split('|'))
        {
            JSONLoader3.FormatLogger("Summary", "LintingTools", line.Trim().Replace("\\\"", "\""));
        }

        bool valid = true;

        if (type == "string")
        {
            valid = ValidateString(jsonPropertyName, jsonPropertyValue, PropertySchema, file, schemaFile, validateAnyOf);
        }
        else if (type == "integer")
        {
            valid = ValidateInteger(jsonPropertyName, jsonPropertyValue, PropertySchema, file, schemaFile, validateAnyOf);
        }
        else if (type == "boolean")
        {
            valid = ValidateBoolean(jsonPropertyName, jsonPropertyValue, PropertySchema, file, schemaFile, validateAnyOf);
        }
        else if (type == "object")
        {
            valid = ValidateObject(jsonPropertyName, jsonPropertyValue, PropertySchema, file, schemaFile, validateAnyOf);
        }
        else if (type == "array")
        {
            valid = ValidateArray(jsonPropertyName, jsonPropertyValue, PropertySchema, file, schemaFile, validateAnyOf);
        }
        else if (type != "" || !hasAnyOf)
        {
            JSONLoader3.FormatLogger("Warning", "LintingTools", $"Could not find {type} support for validating {jsonPropertyName} within this Item Type for validating against the Schema, notify a maintainer if this is not intentional.");
        }

        if (!valid)
            return false;

        return !hasAnyOf || ValidateAnyOf(jsonPropertyName, jsonPropertyValue, PropertySchema, file, schemaFile, validateAnyOf);
    }

    /// <summary>
    /// This is the JSON Validator's AnyOf Handler, it handles ensuring the String Property is Valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidateAnyOf(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        List<List<string>> anyOfSchema = GetAnyOfSchemas(PropertySchema);

        JSONLoader3.FormatLogger("Debug", "LintingTools", $"Found {anyOfSchema.Count} Branches worth of Validators for validating {jsonPropertyName}. Attempting to validate against all of them, only one needs to pass to succeed.");

        foreach (List<string> validator in anyOfSchema)
        {
            if (ValidatePropertyAgainstSchema(jsonPropertyName, jsonPropertyValue, validator, file, schemaFile, validateAnyOf || DefineConfiguration.HideValidationAnyOfErrors.Value))
            {
                JSONLoader3.FormatLogger("Debug", "LintingTools", $"This Validator has succeeded in validating {jsonPropertyName} with value of ({jsonPropertyValue})");
                return true;
            }
            JSONLoader3.FormatLogger("Debug", "LintingTools", $"This Validator has failed in validating {jsonPropertyName} with value of ({jsonPropertyValue})");
        }

        if (!validateAnyOf)
        {
            JSONLoader3.FormatLogger("ERROR", "LintingTools", $"We could not validate {jsonPropertyName} against any of the Validators available for {jsonPropertyName} ensure your value is valid. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
            JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"This error triggers when none of the validators for {jsonPropertyName} returned errorless.");
            JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"If you want to fix this, check how the Schema is trying to validate {jsonPropertyName} and ensure ({jsonPropertyValue} is valid against at least one of them.");
            JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"You can also find the full Schema here: {schemaFile}");
        }

        return false;
    }

    /// <summary>
    /// This is the JSON Validator's String Handler, it handles ensuring the String Property is Valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidateString(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        string minLengthValue = GetSchemaPropertyValue(PropertySchema, "minLength");
        string patternValue = GetSchemaPropertyValue(PropertySchema, "pattern");
        string defaultValue = GetSchemaPropertyValue(PropertySchema, "default");
        int minLength = minLengthValue != null ? int.Parse(minLengthValue) : -1;
        Regex pattern = patternValue != null ? new Regex(Regex.Unescape(patternValue.Trim('"'))) : null;
        string @default = defaultValue != null ? defaultValue.Replace(" ", "D").Trim('"') : "";
        List<string> enums = new List<string>();
        int enumIndex = GetSchemaPropertyIndex(PropertySchema, "enum");

        if (enumIndex != -1)
        {
            for (int j = enumIndex + 1; j < PropertySchema.Count; j++)
            {
                string enumLine = PropertySchema[j].Trim();

                if (enumLine.TrimEnd(',') == "]")
                    break;

                string enumValue = enumLine.Trim('"', ',');

                if (!enumValue.IsNullOrWhitespace())
                    enums.Add(enumValue);
            }
        }

        if (!(jsonPropertyValue.StartsWith("\"") && jsonPropertyValue.EndsWith("\"")))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Invalid String was Found. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "To fix this ensure the Value for this item is properly encases in Quotation marks.");
            }

            return false;
        }

        if (minLength != -1 && jsonPropertyValue.Trim('"').Length < minLength)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The string is shorter than the Minimum Length ({minLength}) for {jsonPropertyName} according to the Schema for this Item. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this just simply extend the length of {jsonPropertyValue} above {minLength}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (pattern != null && !pattern.IsMatch(jsonPropertyValue.Trim('"')))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The string value for {jsonPropertyName} is invalid based on the Regex specified by the Schema for this item ({pattern}). The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this copy the regex shown above and paste it into the expression box of https://regexr.com/.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Now take your value ({jsonPropertyValue}) and put it in the Text Box below it.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"The Regex will be described under tools, so now just edit your value for {jsonPropertyName} until it is valid.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Now just paste that value back into your JSON Key associated with {jsonPropertyName}, than your set for the next boot.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Keep in mind if it was an image, ensure the image matches that exact name. P.S. If your trying to route folders use '/' after the folders name to go in, and '../' to go in.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (@default.IsNullOrWhitespace() && jsonPropertyValue.Trim('"').IsNullOrWhitespace())
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The string is empty and there is no default value for {jsonPropertyName} either define it or remove it. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this simply as the error states remove the KVP for {jsonPropertyName}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Alternatively define a value for {jsonPropertyName} you can toggle on Summary in The Config to show the Properties Description for further Information about it..");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (enums.Count > 0 && !enums.Any(enumValue => string.Equals(enumValue.Trim(), jsonPropertyValue.Trim().Trim('"'), StringComparison.Ordinal)))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The string does not match any of the required Enums for {jsonPropertyName} according to the Schema. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this just ensure the {jsonPropertyName} matches the actual Enums applicable for this field.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Look at the Description for {jsonPropertyName} for a list of possible values for this field.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        return true;
    }

    /// <summary>
    /// This is the JSON Validator's Integer Handler, it handles ensuring the String Property is Valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidateInteger(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        string minimumValue = GetSchemaPropertyValue(PropertySchema, "minimum");
        string maximumValue = GetSchemaPropertyValue(PropertySchema, "maximum");
        string defaultValue = GetSchemaPropertyValue(PropertySchema, "default");

        bool hasMinimum = minimumValue != null;
        bool hasMaximum = maximumValue != null;
        bool hasDefault = defaultValue != null;

        int minimum = hasMinimum ? int.Parse(minimumValue) : -1;
        int maximum = hasMaximum ? int.Parse(maximumValue) : -1;
        int @default = hasDefault ? int.Parse(defaultValue) : -1;

        if ((jsonPropertyValue.StartsWith("\"") && jsonPropertyValue.EndsWith("\"")))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Invalid Int was Found. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "To fix this ensure the Value for this item is NOT encased in Quotation marks.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (jsonPropertyValue.IsNullOrWhitespace() && !hasDefault)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The value is empty and there is no default value for {jsonPropertyName} either define it or remove it. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this simply as the error states remove the KVP for {jsonPropertyName}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Alternatively define a value for {jsonPropertyName} you can toggle on Summary in The Config to show the Properties Description for further Information about it..");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (!Regex.IsMatch(jsonPropertyValue.Trim(), @"\A-?(0|[1-9][0-9]*)\z") || !int.TryParse(jsonPropertyValue, out int value))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The Value passed in with {jsonPropertyName} is not a valid Integer. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"The value associated with {jsonPropertyName} did not parse correctly as an Integer, the value being ({jsonPropertyValue})");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (value > maximum && hasMaximum)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The value of {jsonPropertyName} is Greater than the Maximum allowed by the Schema for this item, the maximum being {maximum}. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this simply set the value of {jsonPropertyName} to a Integer less than {maximum}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (value < minimum && hasMinimum)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The value of {jsonPropertyName} is Less than the Minimum allowed by the Schema for this item, the minimum being {minimum}. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this simply set the value of {jsonPropertyName} to a Integer greater than {minimum}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        return true;
    }

    /// <summary>
    /// This is the JSON Validator's Boolean Handler, it handles ensuring the String Property is Valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidateBoolean(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        string defaultValue = GetSchemaPropertyValue(PropertySchema, "default");

        bool hasDefault = defaultValue != null;
        bool @default = hasDefault && bool.Parse(defaultValue);

        if ((jsonPropertyValue.StartsWith("\"") && jsonPropertyValue.EndsWith("\"")))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Invalid Boolean was Found. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "To fix this ensure the Value for this item is NOT encased in Quotation marks.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (jsonPropertyValue.IsNullOrWhitespace() && !hasDefault)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The value is empty and there is no default value for {jsonPropertyName} either define it or remove it. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this simply as the error states remove the KVP for {jsonPropertyName}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Alternatively define a value for {jsonPropertyName} you can toggle on Summary in The Config to show the Properties Description for further Information about it..");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (!bool.TryParse(jsonPropertyValue, out bool value))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The Value passed in with {jsonPropertyName} is not a valid Boolean. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"The value associated with {jsonPropertyName} did not parse correctly as an Boolean, the value being ({jsonPropertyValue})");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        if (jsonPropertyValue != jsonPropertyValue.ToLower())
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The Value passed in with {jsonPropertyName} did not have the correct casing, the Value ({jsonPropertyValue}) must be all lowercase. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this just make sure the value associated with {jsonPropertyName} is in full lowercase.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        return true;
    }

    /// <summary>
    /// This is the JSON Validator's Object Handler, it handles ensuring the String Property is Valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidateObject(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        string trimmedValue = jsonPropertyValue.Trim();

        if (!(trimmedValue.StartsWith("{") && trimmedValue.EndsWith("}")))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Invalid Object was Found for {jsonPropertyName}.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }
        List<(int depth, string propertyName, string propertyValue)> JSONProperties = GetCompleteObjectProperties(trimmedValue);

        if (JSONProperties == null || JSONProperties.Count == 0)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Could not dissect object for {jsonPropertyName}. " + $"The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
            }

            return false;
        }

        List<string> requiredFields = GetRequiredFromSchema(PropertySchema);
        List<List<string>> allOf = GetAllOf(PropertySchema);
        List<List<string>> alternativeNot = GetAlternativeNot(PropertySchema);
        List<(string field, bool checkedField)> requiredAllOfFieldTicks = new List<(string field, bool checkedField)>();
        List<(string field, bool checkedField)> requiredFieldTicks = new List<(string field, bool checkedField)>();

        foreach (string field in requiredFields)
            requiredFieldTicks.Add((field, false));
        
        foreach (List<string> oneOf in allOf)
            foreach (string item in oneOf)
                requiredAllOfFieldTicks.Add((item, false));

        JSONLoader3.FormatLogger("Debug", "LintingTools", $"Required Fields: {string.Join(", ", requiredFields)}");

        foreach (List<string> oneOf in allOf)
        {
            JSONLoader3.FormatLogger("Debug", "LintingTools", $"Having one of the following is also required: {string.Join(", ", oneOf)}");
        }
        
        foreach (List<string> alternatives in alternativeNot)
        {
            JSONLoader3.FormatLogger("Debug", "LintingTools", $"The following fields are mutually exclusive but optional: {string.Join(", ", alternatives)}");
        }

        foreach ((int depth, string propertyName, string propertyValue) prop in JSONProperties)
        {
            List<string> propSchema = GetDeclaredPropertySchema(PropertySchema, prop.propertyName);

            if (propSchema.Count == 0)
            {
                if (GetDeclaredPropertySchema(PropertySchema, prop.propertyName.ToCamelCase()).Count > 0)
                {
                    if (!validateAnyOf)
                    {
                        JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The casing of {prop.propertyName} within {Path.GetFileNameWithoutExtension(file)} is not correct, it should be in camelCase.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Basically the Property needs to follow the correct convention which is first word in Lowercase, and the rest of the words first letters Capitalized.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "likeThis");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"In the JSON the KVP would look like: \"likeThis\": false");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                    }

                    return false;
                }
                
                List<string> additionalPropertiesSchema = GetAdditionalPropertiesSchema(PropertySchema);
                
                
                if (additionalPropertiesSchema.Count > 0)
                {
                    if (!ValidatePropertyAgainstSchema(prop.propertyName, prop.propertyValue, additionalPropertiesSchema, file, schemaFile, validateAnyOf))
                    {
                        return false;
                    }
                }
                else if (!AllowExtraFieldsCheck(PropertySchema))
                {
                    if (!validateAnyOf)
                    {
                        JSONLoader3.FormatLogger("ERROR", "LintingTools", $"The Property of {prop.propertyName} is not apart of the JSON Schema, please remove it from the JSON entitled {Path.GetFileNameWithoutExtension(file)}.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"If you want to stop seeing these when you make your jsons, just cross check the JSON against the Schema saving it.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Theres a nifty site called JSONEditor that you may find useful, theres a guide in the README.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Additionally you can cross-reference against the Property List we provide in our API's documentation and WIKI's.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"You can also find the full Schema here: {schemaFile}");
                    }

                    return false;
                }
                else
                {
                    if (!validateAnyOf)
                    {
                        JSONLoader3.FormatLogger("Warning", "LintingTools", $"The Property of {prop.propertyName} is not apart of the JSON Schema, please remove it from the JSON entitled {Path.GetFileNameWithoutExtension(file)}.");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"You can also find the full Schema here: {schemaFile}");
                        JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "This is a warning because additionalProperties was enabled for this Object thus we're letting it slide.");
                    }
                }
            }

            if (requiredFields.Contains(prop.propertyName))
            {
                for (int i = 0; i < requiredFieldTicks.Count; i++)
                {
                    if (requiredFieldTicks[i].Item1 == prop.propertyName)
                    {
                        requiredFieldTicks[i] = (prop.propertyName, true);

                        JSONLoader3.FormatLogger("Debug", "LintingTools", $"Ticked \"{prop.propertyName}\" as checked for the Required Properties.");

                        break;
                    }
                }
            }

            foreach (List<string> oneOf in allOf)
            {
                if (oneOf.Contains(prop.propertyName))
                {
                    for (int i = 0; i < requiredAllOfFieldTicks.Count; i++)
                    {
                        if (requiredAllOfFieldTicks[i].Item1 == prop.propertyName)
                        {
                            requiredAllOfFieldTicks[i] = (prop.propertyName, true);

                            JSONLoader3.FormatLogger("Debug", "LintingTools", $"Ticked \"{prop.propertyName}\" as checked for the Required Properties.");
                        }
                    }
                }
            }
            
            if (propSchema.Count > 0)
            {
                if (!ValidatePropertyAgainstSchema(prop.propertyName, prop.propertyValue, propSchema, file, schemaFile, validateAnyOf))
                    return false;
            }
        }

        foreach ((string field, bool check) in requiredFieldTicks)
        {
            if (!check)
            {
                if (!validateAnyOf)
                {
                    JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Missing Required Field: {field} within {Path.GetFileNameWithoutExtension(file)}.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "To Fix this, simply add the field mentioned in the error to the json with the appropriate value.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                }

                return false;
            }
        }
        
        foreach (List<string> oneOf in allOf)
        {
            int foundFields = 0;

            foreach (string field in oneOf)
            {
                if (requiredAllOfFieldTicks.Any(x => x.field == field && x.checkedField))
                {
                    foundFields++;
                }
            }

            if (foundFields == 0)
            {
                if (!validateAnyOf)
                {
                    JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Missing one of the required fields: {string.Join(", ", oneOf)} within {Path.GetFileNameWithoutExtension(file)}." );
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Exactly one of the following fields must be present: {string.Join(", ", oneOf)}." );
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}" );
                }

                return false;
            }

            if (foundFields > 1)
            {
                if (!validateAnyOf)
                {
                    JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Multiple mutually exclusive required fields were found: {string.Join(", ", oneOf)} within {Path.GetFileNameWithoutExtension(file)}.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Exactly one of the following fields may be present: {string.Join(", ", oneOf)}.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                }

                return false;
            }
        }
        
        foreach (List<string> alternatives in alternativeNot)
        {
            List<string> foundFields = JSONProperties.Where(x => alternatives.Contains(x.propertyName)).Select(x => x.propertyName).Distinct().ToList();

            if (foundFields.Count > 1)
            {
                if (!validateAnyOf)
                {
                    JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Multiple mutually exclusive fields were found: {string.Join(", ", foundFields)} within {Path.GetFileNameWithoutExtension(file)}.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Only one of the following fields may be present at a time: {string.Join(", ", alternatives)}.");
                    JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
                }

                return false;
            }
        }

        return true;
    }
    
    private static IEnumerable<char> GetStructuralCharacters(string value)
    {
        bool isInString = false;
        bool isEscaped = false;

        foreach (char character in value)
        {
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

                if (isInString)
                    yield return '"';

                continue;
            }

            if (!isInString)
                yield return character;
        }
    }

    /// <summary>
    /// This is the JSON Validator's Array Handler, it handles ensuring the String Property is Valid.
    /// </summary>
    /// <param name="jsonPropertyName">The Property we are Validating.</param>
    /// <param name="jsonPropertyValue">The Property Value we are Validating.</param>
    /// <param name="PropertySchema">The List of String representing the Schema.</param>
    /// <param name="file">The Full Path to the JSON File.</param>
    /// <param name="schemaFile">The Full Path to the JSON Schema File.</param>
    /// <param name="validateAnyOf">Determines whether errors should log or not.</param>
    /// <returns>A true if valid, a false if invalid.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    private static bool ValidateArray(string jsonPropertyName, string jsonPropertyValue, List<string> PropertySchema, string file, string schemaFile, bool validateAnyOf = false)
    {
        string trimmedValue = jsonPropertyValue.Trim();

        if (!(trimmedValue.StartsWith("[") && trimmedValue.EndsWith("]")))
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Invalid Array was Found for {jsonPropertyName}.");

                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }
        List<string> arrayItems = GetArrayItems(trimmedValue);

        if (arrayItems.Count == 0)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("Warning", "LintingTools", $"The Array is empty for {jsonPropertyName} either define it or remove it. The JSON this warming occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"To fix this simply as the error states remove the KVP for {jsonPropertyName}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Alternatively define a value for {jsonPropertyName} you can toggle on Summary in The Config to show the Properties Description for further Information about it..");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "This is a warning because we have never been strict about this, but if you want to stop seeing this warning do the above.");
            }

            return true;
        }

        bool uniqueItems = GetSchemaPropertyValue(PropertySchema, "uniqueItems") == "true";

        if (uniqueItems && arrayItems.Distinct().Count() != arrayItems.Count)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"There is duplicated Array Items in the Array {jsonPropertyName}, according to the Schema for this Item, all Array Items must be Unique for {jsonPropertyName}. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "To fix this error just ensure all Items of the Array are Unique, e.g. No Repeats within it.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Sadly as it broke here, I'm going to have to call a break, meaning we are going to stop proccessing this item and move on to the next one.");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", "Hopefully you'll have it fixed for next load up!!");
                JSONLoader3.FormatLogger("AdditionalInformation", "LintingTools", $"Here's the full path to the file the issue takes root in: {file}");
            }

            return false;
        }

        List<string> itemSchema = DigThroughSchemaFindRelevant("items", PropertySchema);
        
        if (itemSchema.Count == 0 && GetSchemaPropertyIndex(PropertySchema, "items") == -1 && GetSchemaPropertyIndex(PropertySchema, "anyOf") != -1)
        {
            return true;
        }

        if (itemSchema.Count == 0)
        {
            if (!validateAnyOf)
            {
                JSONLoader3.FormatLogger("ERROR", "LintingTools", $"Array {jsonPropertyName} has no item schema defined. The JSON this error occured in: {Path.GetFileNameWithoutExtension(file)}");
                JSONLoader3.FormatLogger("Warning", "LintingTools", $"Could not find any Schema for validating the Items of the Array {jsonPropertyName}, notify a maintainer if you ever receive this, with a copy of your JSON file.");
            }
            return false;
        }

        foreach (string item in arrayItems)
        {
            if (!ValidatePropertyAgainstSchema(jsonPropertyName, item, itemSchema, file, schemaFile, validateAnyOf))
            {
                return false;
            }
        }

        return true;
    }
}