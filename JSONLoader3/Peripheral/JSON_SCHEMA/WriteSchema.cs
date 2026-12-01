using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using EasyFeedback.APIs;
using JSONLoader3.Peripheral.FILE_Loader;
using JSONLoader3.Peripheral.Tooltip_Parser;
using JSONLoader3.Peripheral.XML_Parser;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using JSONLoader3.Subperipheral.JSONLoaderTranslatables;
using Sirenix.Utilities;

namespace JSONLoader3.Peripheral.JSON_SCHEMA;

/// <summary>
/// This class handles the Writing of JSON Schemas.
/// </summary>
public class WriteSchema
{
    /// <summary>
    /// This resembles the Schema Folder Location.
    /// </summary>
    public static string SchemaFolder = FindFiles.DLLPath + Path.DirectorySeparatorChar + DefineConfiguration.SchemaSavePath.Value;

    /// <summary>
    /// A simple function to handle the creation of the Schema Directory
    /// </summary>
    /// <param name="LoaderName">The Loaders Identifier, this is used in the Schema and File Name.</param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void CreateSchemaDirectors(string LoaderName)
    {
        if (!Directory.Exists(SchemaFolder))
        {
            Directory.CreateDirectory(SchemaFolder);
        }
        if (!Directory.Exists(SchemaFolder + Path.DirectorySeparatorChar + LoaderName))
        {
            Directory.CreateDirectory(SchemaFolder + Path.DirectorySeparatorChar + LoaderName);
        }
    }

    /// <summary>
    /// A function to create and open the Schema.
    /// </summary>
    /// <param name="LoaderName">The Loaders Identifier, this is used in the Schema and File Name.</param>
    /// <typeparam name="Class">The Class in which the Schema is being made for.</typeparam>
    /// <returns>An opened <see cref="StreamWriter"/>.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static StreamWriter CreateAndOpenSchema<Class>(string LoaderName)
    {
        // Create the Schema File
        string SchemaPath = SchemaFolder + Path.DirectorySeparatorChar + LoaderName + Path.DirectorySeparatorChar + $"{LoaderName}_{typeof(Class).Name}_Schema.json";
        FileStream WritingStream = File.Create(SchemaPath);
        return new StreamWriter(WritingStream);
    }

    /// <summary>
    /// This function closes the passed in StreamWriter.
    /// </summary>
    /// <param name="Writer">The StreamWriter associated with <see cref="CreateAndOpenSchema"/></param>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void CloseWriterAndFile(StreamWriter Writer)
    {
        Writer.Dispose();
    }

    /// <summary>
    /// Extracts all the Tooltips and puts them in a tuple List.
    /// </summary>
    /// <param name="fields">All of the fieldInfo's relevant for the Tooltip List.</param>
    /// <returns>A List of (a Tuple of (a Field Info, and a List of String resembling the tooltips)).</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<(FieldInfo field, List<string> tooltips)> GetToolTips(List<FieldInfo> fields)
    {
        List<(FieldInfo field, List<string> tooltips)> fieldTooltipList = new List<(FieldInfo field, List<string> tooltips)>();
        foreach (FieldInfo field in fields)
        {
            fieldTooltipList.Add((field, TooltipDisector.GetTooltipProperties(field)));
        }

        return fieldTooltipList;
    }

    /// <summary>
    /// Gets all the Required fields from a passed in Field to Tooltip List.
    /// </summary>
    /// <param name="fieldTooltipList">The full Field to Tooltip List from <see cref="GetToolTips"/>.</param>
    /// <returns>A list of the required Fields.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<string> GetRequired(List<(FieldInfo field, List<string> tooltips)> fieldTooltipList)
    {
        return fieldTooltipList.Where(x => x.tooltips.Contains("REQUIRED", StringComparer.Ordinal) && !x.tooltips.Contains("EXCLUDED", StringComparer.Ordinal) && !x.tooltips.Contains("ALTERNATIVES", StringComparer.Ordinal)).Select(x => $"\"{x.field.Name}\"").ToList();
    }

    /// <summary>
    /// A function in which gets AllOf variant of Required Fields from a passed in Field to Tooltip List.
    /// </summary>
    /// <param name="fieldTooltipList">The full Field to Tooltip List from <see cref="GetToolTips"/>.</param>
    /// <returns>A list of the required AllOf Variant Fields.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<List<string>> GetAllOfRequired(List<(FieldInfo field, List<string> tooltips)> fieldTooltipList)
    {
        List<List<string>> allOf = new List<List<string>>();

        List<(FieldInfo field, List<string> tooltips)> alternatives = fieldTooltipList.Where(x => x.tooltips.Contains("REQUIRED", StringComparer.Ordinal) && !x.tooltips.Contains("EXCLUDED", StringComparer.Ordinal) && x.tooltips.Contains("ALTERNATIVES", StringComparer.Ordinal)).ToList();

        foreach ((FieldInfo field, List<string> tooltips) in alternatives)
        {
            List<string> AltNames = new List<string>();

            string alterNames = tooltips.FirstOrDefault(x => x.StartsWith("AlternativeNames(", StringComparison.Ordinal));

            if (!alterNames.IsNullOrWhitespace())
            {
                alterNames = alterNames.Substring(alterNames.IndexOf('(') + 1, alterNames.LastIndexOf(')') - alterNames.IndexOf('(') - 1);
                AltNames.AddRange(alterNames.Split(',').Select(x => x.Trim()));
            }

            AltNames.Add(field.Name);
            allOf.Add(AltNames);
        }

        return allOf;
    }
    
    /// <summary>
    /// A function in which gets AnyOf variant of Alternative Names from a passed in Field to Tooltip List.
    /// </summary>
    /// <param name="fieldTooltipList">The full Field to Tooltip List from <see cref="GetToolTips"/>.</param>
    /// <returns>A list of the required AllOf Variant Fields.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<List<string>> GetAnyOfAlternativeNames(List<(FieldInfo field, List<string> tooltips)> fieldTooltipList)
    {
        List<List<string>> allOf = new List<List<string>>();

        List<(FieldInfo field, List<string> tooltips)> alternatives = fieldTooltipList.Where(x => !x.tooltips.Contains("REQUIRED", StringComparer.Ordinal) && !x.tooltips.Contains("EXCLUDED", StringComparer.Ordinal) && x.tooltips.Contains("ALTERNATIVES", StringComparer.Ordinal)).ToList();

        foreach ((FieldInfo field, List<string> tooltips) in alternatives)
        {
            List<string> AltNames = new List<string>();

            string alterNames = tooltips.FirstOrDefault(x => x.StartsWith("AlternativeNames(", StringComparison.Ordinal));

            if (!alterNames.IsNullOrWhitespace())
            {
                alterNames = alterNames.Substring(alterNames.IndexOf('(') + 1, alterNames.LastIndexOf(')') - alterNames.IndexOf('(') - 1);
                AltNames.AddRange(alterNames.Split(',').Select(x => x.Trim()));
            }

            AltNames.Add(field.Name);
            allOf.Add(AltNames);
        }

        return allOf;
    }

    /// <summary>
    /// Gets all the Writable fields from a passed in Field to Tooltip List.
    /// </summary>
    /// <param name="fieldTooltipList">The full Field to Tooltip List from <see cref="GetToolTips"/>.</param>
    /// <returns>All of the Writable fields in the format in which it came in.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<(FieldInfo field, List<string> tooltips)> GetWritable(List<(FieldInfo field, List<string> tooltips)> fieldTooltipList)
    {
        return fieldTooltipList.Where(x => !x.tooltips.Contains("EXCLUDED", StringComparer.Ordinal)).ToList();
    }
    
    /// <summary>
    /// Gets all the Writable fields from a passed in Field to Tooltip List, recursively expanding fields marked with EXTENDS.
    /// </summary>
    /// <param name="fieldTooltipList">The full Field to Tooltip List from <see cref="GetToolTips"/>.</param>
    /// <returns>All of the Writable fields, with EXTENDS fields recursively expanded.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<(FieldInfo field, List<string> tooltips)> GetWritableExtended(List<(FieldInfo field, List<string> tooltips)> fieldTooltipList)
    {
        List<(FieldInfo field, List<string> tooltips)> writableFields = new();

        foreach ((FieldInfo field, List<string> tooltips) in GetWritable(fieldTooltipList))
        {
            if (IsExtends(tooltips))
            {
                if (field.FieldType.IsClass && field.FieldType != typeof(string))
                {
                    List<(FieldInfo field, List<string> tooltips)> extendedFields =
                        GetToolTips(field.FieldType.GetFields().ToList());

                    writableFields.AddRange(GetWritableExtended(extendedFields));
                }

                continue;
            }

            writableFields.Add((field, tooltips));
        }

        return writableFields;
    }
    
    /// <summary>
    /// Determines whether a field extends the current Schema Level.
    /// </summary>
    /// <param name="tooltips">The list of tooltips associated with the field.</param>
    /// <returns>True if the field contains the EXTENDS tooltip.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static bool IsExtends(List<string> tooltips)
    {
        return tooltips.Contains("EXTENDS", StringComparer.Ordinal);
    }
    
    /// <summary>
    /// Determines whether a field translates  the current Schema Field.
    /// </summary>
    /// <param name="tooltips">The list of tooltips associated with the field.</param>
    /// <returns>True if the field contains the TRANSLATABLE tooltip.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static bool IsTranslatable(List<string> tooltips)
    {
        return tooltips.Contains("TRANSLATABLE", StringComparer.Ordinal);
    }

    /// <summary>
    /// Handles writing an AllOf segment of the Schema
    /// </summary>
    /// <param name="allOf">The List of a List of String representing the AllOf Condition.</param>
    /// <param name="anyOfAlternates">The List of a List of String representing the AnyOfAlternatives Condition.</param>
    /// <param name="Indentation">The amount of additional Indentation.</param>
    /// <returns>A Multi-Lined string representing the Handled AllOf</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleAllOf(List<List<string>> allOf, List<List<string>> anyOfAlternates, int Indentation)
    {
        string toWrite = "";

        toWrite += $$"""

                         {{new string(' ', Indentation * 4)}}"allOf": [
                     """;

        foreach (List<string> oneOf in allOf)
        {
            toWrite += $$"""

                                 {{new string(' ', Indentation * 4)}}{
                                     {{new string(' ', Indentation * 4)}}"oneOf": [
                         """;

            foreach (string property in oneOf)
            {
                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}{
                                                 {{new string(' ', Indentation * 4)}}"required": [
                                                     {{new string(' ', Indentation * 4)}}"{{property}}"
                                                 {{new string(' ', Indentation * 4)}}]
                                             {{new string(' ', Indentation * 4)}}},
                             """;
            }

            toWrite = toWrite.TrimEnd();
            toWrite = toWrite.TrimEnd(',');

            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}]
                                 {{new string(' ', Indentation * 4)}}},
                         """;
        }

        foreach (List<string> names in anyOfAlternates)
        {
            for (int i = 0; i < names.Count; i++)
            {
                for (int j = i + 1; j < names.Count; j++)
                {
                    toWrite += $$"""

                                         {{new string(' ', Indentation * 4)}}{
                                             {{new string(' ', Indentation * 4)}}"not": {
                                                 {{new string(' ', Indentation * 4)}}"required": [
                                                     {{new string(' ', Indentation * 4)}}"{{names[i]}}",
                                                     {{new string(' ', Indentation * 4)}}"{{names[j]}}"
                                                 {{new string(' ', Indentation * 4)}}]
                                             {{new string(' ', Indentation * 4)}}}
                                         {{new string(' ', Indentation * 4)}}},
                                 """;
                }
            }
        }

        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');

        toWrite += $$"""

                         {{new string(' ', Indentation * 4)}}]
                     """;

        return toWrite;
    }


    /// <summary>
    /// This function handles the Schema Writing logic for AnyOf[] fields within JSON Schema.
    /// </summary>
    /// <param name="anyOf">The String Value associated with the AnyOf Tooltip.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <returns>A Multi-Line String representing the Handled AnyOf Array.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleAnyOf(string anyOf, int Indentation)
    {
        string toWrite = "";
        List<string> anyOfProps = anyOf.Replace('(', ' ').Replace(')', ' ').Split(';').ToList();
        foreach (string anyOfProp in anyOfProps)
        {
            toWrite += $$"""
                         
                                         {{new string(' ', Indentation * 4)}}{
                         """;
            List<string> anyOfPropProps = anyOfProp.Replace('[', ' ').Replace(']', ' ').Split(',').ToList();
            
            
            List<(string field, string value)> anyOfPropPropsFields = new List<(string field, string value)>();
            
            foreach (string item in anyOfPropProps)
            {
                int separatorIndex = item.IndexOf(':');

                if (separatorIndex >= 0)
                {
                    anyOfPropPropsFields.Add((
                        item.Substring(0, separatorIndex).Trim(),
                        item.Substring(separatorIndex + 1).Trim()
                    ));
                }
            }
            
            // Handle Title
            (string field, string value) title = anyOfPropPropsFields.FirstOrDefault(x => x.field == "Title");
            toWrite += $$"""
                         
                                             {{new string(' ', Indentation * 4)}}"title": "{{title.value}}",
                         """;
            
            // Handle Description
            (string field, string value) description = anyOfPropPropsFields.FirstOrDefault(x => x.field == "Description");
            toWrite += $$"""
                         
                                             {{new string(' ', Indentation * 4)}}"description": "{{description.value}}",
                         """;
            
            (string field, string value) type = anyOfPropPropsFields.FirstOrDefault(x => x.field == "Type");
            toWrite += $$"""
                         
                                             {{new string(' ', Indentation * 4)}}"type": "{{type.value.ToLower()}}",
                         """;

            if (type.value == "string")
            {
                // Optional Enums Values
                (string field, string value) enums = anyOfPropPropsFields.FirstOrDefault(x => x.field == "Enums");
                if (enums != (null, null))
                {
                    toWrite += $$"""

                                                     {{new string(' ', Indentation * 4)}}"enum": [
                                                         {{new string(' ', Indentation * 4)}}{{string.Join($", {Environment.NewLine}                        {new string(' ', Indentation * 4)}", enums.value.Split('>').Select(x => $"\"{x.Trim()}\""))}}
                                                     {{new string(' ', Indentation * 4)}}],
                                 """;
                }
            }

            toWrite = toWrite.TrimEnd();
            toWrite = toWrite.TrimEnd(',');
            toWrite += $$"""
                         
                                         {{new string(' ', Indentation * 4)}}},
                         """;
        }
        
        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');

        return toWrite;
    }

    /// <summary>
    /// This function handles String related JSON Schema Components.
    /// </summary>
    /// <param name="writableFields">A list of all the writable fields, we namely use it here for comma assurance.</param>
    /// <param name="field">The specific field of the property in which needs to be Handled.</param>
    /// <param name="tooltips">The list of tooltips associated with that field.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <param name="Class">The class in which this property belongs.</param>
    /// <param name="propertyName">The name of the Property, primarily for fields with Alternative Names.</param>
    /// <param name="isTranslation">If this is called by translation it will be true, this is used to specify the language code in the returned description, as well as to allow it to be translated.</param>
    /// <param name="translationCode">The translation's specific code.</param>
    /// <param name="propertyBeingTranslated">The original pre-translated property definition from <c>writableFields</c>.</param>
    /// <returns>A Multi-Line String representing the Handled String Property.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleString(List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFields, FieldInfo field, List<string> tooltips, int Indentation, Type Class, string propertyName = null, bool isTranslation = false, string translationCode = "", (FieldInfo fieldT, List<string> tooltipsT, string propertyNameT) propertyBeingTranslated = new())
    {
        string toWrite = "";
        string Name = propertyName ?? field.Name;
        toWrite += $$"""

                              {{new string(' ', Indentation*4)}}"{{Name}}": {
                                  {{new string(' ', Indentation*4)}}"type": "string",
                                  {{new string(' ', Indentation*4)}}"description": "{{(isTranslation ? $"[{translationCode}]: " + ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class))) : ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class))))}}",
                      """;

        // Optional Minimum Length
        string minLength = tooltips.FirstOrDefault(x => x.StartsWith("MinimumLength(", StringComparison.Ordinal));
        if (minLength != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"minLength": {{minLength.Split('(').Last().Trim('(', ')')}},
                         """;

        // Optional Regex Pattern
        string pattern = tooltips.FirstOrDefault(x => x.StartsWith("Pattern(", StringComparison.Ordinal));
        if (pattern != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"pattern": "{{ReadDocumentationFile.EscapeJSON(pattern.Substring(pattern.IndexOf('(') + 1, pattern.LastIndexOf(')') - pattern.IndexOf('(') - 1))}}",
                         """;

        // Optional Default Value
        string @default = tooltips.FirstOrDefault(x => x.StartsWith("Default(", StringComparison.Ordinal));
        if (@default != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"default": "{{@default.Split('(').Last().Trim('(', ')')}}",
                         """;

        // Optional Enums Values
        string enums = tooltips.FirstOrDefault(x => x.StartsWith("Enums(", StringComparison.Ordinal));
        if (enums != null)
        {
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"enum": [
                                         {{new string(' ', Indentation * 4)}}{{string.Join($", {Environment.NewLine}                {new string(' ', Indentation * 4)}", enums.Split('(').Last().Trim('(', ')').Split(',').Select(x => $"\"{x.Trim()}\""))}}
                                     {{new string(' ', Indentation * 4)}}],
                         """;
        }
        
        // Optional AnyOf
        string anyOf = tooltips.FirstOrDefault(x => x.StartsWith("AnyOf(", StringComparison.Ordinal));
        if (anyOf != null)
        {
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"anyOf": [
                         """;

            toWrite += HandleAnyOf(anyOf, Indentation);

            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}],
                         """;
        }

        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');
        toWrite += $$"""

                             {{new string(' ', Indentation * 4)}}}
                     """;

        if (!isTranslation)
        {
            if (writableFields.IndexOf((field, tooltips, propertyName)) != writableFields.Count - 1)
            {
                toWrite += ",";
            }
        }

        if (isTranslation)
        {
            if (writableFields.IndexOf(propertyBeingTranslated) != writableFields.Count - 1)
            {
                toWrite += ",";
            }
        }

        if (IsTranslatable(tooltips))
        {
            List<string> newTooltips = tooltips.Where(x => x != "TRANSLATABLE").ToList();
            foreach (string lang in GetAllLanguageCodesUtil.TranslationCodes)
            {
                toWrite += HandleString(writableFields, field, newTooltips, Indentation, Class, Name + $"_{lang}", true, lang, (field, tooltips, propertyName));
            }
        }

        return toWrite;
    }

    /// <summary>
    /// This function handles Int related JSON Schema Components.
    /// </summary>
    /// <param name="writableFields">A list of all the writable fields, we namely use it here for comma assurance.</param>
    /// <param name="field">The specific field of the property in which needs to be Handled.</param>
    /// <param name="tooltips">The list of tooltips associated with that field.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <param name="Class">The class in which this property belongs.</param>
    /// <param name="propertyName">The name of the Property, primarily for fields with Alternative Names.</param>
    /// <returns>A Multi-Line String representing the Handled Int Property.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleInt(List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFields, FieldInfo field, List<string> tooltips, int Indentation, Type Class, string propertyName = null)
    {
        string toWrite = "";
        string Name = propertyName ?? field.Name;
        toWrite += $$"""

                             {{new string(' ', Indentation*4)}}"{{Name}}": {
                                 {{new string(' ', Indentation*4)}}"type": "integer",
                                 {{new string(' ', Indentation*4)}}"description": "{{ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class)))}}",
                     """;

        // Optional Default Value
        string @default = tooltips.FirstOrDefault(x => x.StartsWith("Default(", StringComparison.Ordinal));
        if (@default != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"default": {{@default.Split('(').Last().Trim('(', ')')}},
                         """;

        // Option Minimum Value
        string minimum = tooltips.FirstOrDefault(x => x.StartsWith("Minimum(", StringComparison.Ordinal));
        if (minimum != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"minimum": {{minimum.Split('(').Last().Trim('(', ')')}},
                         """;

        // Option Maximum Value
        string maximum = tooltips.FirstOrDefault(x => x.StartsWith("Maximum(", StringComparison.Ordinal));
        if (maximum != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"maximum": {{maximum.Split('(').Last().Trim('(', ')')}},
                         """;

        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');
        toWrite += $$"""

                             {{new string(' ', Indentation * 4)}}}
                     """;

        if (writableFields.IndexOf((field, tooltips, propertyName)) != writableFields.Count - 1)
        {
            toWrite += ",";
        }

        return toWrite;
    }

    /// <summary>
    /// This function handles Boolean related JSON Schema Components.
    /// </summary>
    /// <param name="writableFields">A list of all the writable fields, we namely use it here for comma assurance.</param>
    /// <param name="field">The specific field of the property in which needs to be Handled.</param>
    /// <param name="tooltips">The list of tooltips associated with that field.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <param name="Class">The class in which this property belongs.</param>
    /// <param name="propertyName">The name of the Property, primarily for fields with Alternative Names.</param>
    /// <returns>A Multi-Line String representing the Handled Boolean Property.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleBoolean(List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFields, FieldInfo field, List<string> tooltips, int Indentation, Type Class, string propertyName = null)
    {
        string toWrite = "";
        string Name = propertyName ?? field.Name;
        toWrite += $$"""

                             {{new string(' ', Indentation*4)}}"{{Name}}": {
                                 {{new string(' ', Indentation*4)}}"type": "boolean",
                                 {{new string(' ', Indentation*4)}}"description": "{{ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class)))}}",
                     """;
                
        // Optional Default Value
        string @default = tooltips.FirstOrDefault(x => x.StartsWith("Default(", StringComparison.Ordinal));
        if (@default != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation*4)}}"default": {{@default.Split('(').Last().Trim('(', ')').ToLower()}},
                         """;
                
        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');
        toWrite += $$"""

                             {{new string(' ', Indentation*4)}}}
                     """;

        if (writableFields.IndexOf((field, tooltips, propertyName)) != writableFields.Count - 1)
        {
            toWrite += ",";
        }

        return toWrite;
    }

    /// <summary>
    /// This function handles String Array related JSON Schema Components.
    /// </summary>
    /// <param name="writableFields">A list of all the writable fields, we namely use it here for comma assurance.</param>
    /// <param name="field">The specific field of the property in which needs to be Handled.</param>
    /// <param name="tooltips">The list of tooltips associated with that field.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <param name="Class">The class in which this property belongs.</param>
    /// <param name="propertyName">The name of the Property, primarily for fields with Alternative Names.</param>
    /// <returns>A Multi-Line String representing the Handled String Array Property.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleStringArray(List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFields, FieldInfo field, List<string> tooltips, int Indentation, Type Class, string propertyName = null)
    {
        string toWrite = "";
        string Name = propertyName ?? field.Name;
        toWrite += $$"""

                             {{new string(' ', Indentation*4)}}"{{Name}}": {
                                 {{new string(' ', Indentation*4)}}"type": "array",
                                 {{new string(' ', Indentation*4)}}"description": "{{ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class)))}}",
                     """;

        // Optional Items Value
        string items = tooltips.FirstOrDefault(x => x.StartsWith("Items(", StringComparison.Ordinal));
        if (items != null && items.Split('(').Last().Trim('(', ')').ToLower() == "true")
        {
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"items": {
                         """;

            // Optional ItemType Value
            string itemType = tooltips.FirstOrDefault(x => x.StartsWith("ItemType(", StringComparison.Ordinal));
            if (itemType != null)
                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"type": "{{itemType.Split('(').Last().Trim('(', ')').ToLower()}}",
                             """;

            // Optional Regex Pattern
            string pattern = tooltips.FirstOrDefault(x => x.StartsWith("Pattern(", StringComparison.Ordinal));
            if (pattern != null)
                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"pattern": "{{ReadDocumentationFile.EscapeJSON(pattern.Substring(pattern.IndexOf('(') + 1, pattern.LastIndexOf(')') - pattern.IndexOf('(') - 1))}}",
                             """;

            // Optional Enums Values
            string enums = tooltips.FirstOrDefault(x => x.StartsWith("Enums(", StringComparison.Ordinal));
            if (enums != null)
            {
                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"enum": [
                                                 {{new string(' ', Indentation * 4)}}{{string.Join($", {Environment.NewLine}                    {new string(' ', Indentation * 4)}", enums.Split('(').Last().Trim('(', ')').Split(',').Select(x => $"\"{x.Trim()}\""))}}
                                             {{new string(' ', Indentation * 4)}}],
                             """;
            }
            
            // Optional AnyOf
            string anyOf = tooltips.FirstOrDefault(x => x.StartsWith("AnyOf(", StringComparison.Ordinal));
            if (anyOf != null)
            {
                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"anyOf": [
                             """;

                toWrite += HandleAnyOf(anyOf, Indentation + 1);

                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}],
                             """;
            }

            toWrite = toWrite.TrimEnd();
            toWrite = toWrite.TrimEnd(',');
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}},
                         """;
        }

        // Optional UniqueItems Value
        string UniqueItems = tooltips.FirstOrDefault(x => x.StartsWith("UniqueItems(", StringComparison.Ordinal));
        if (UniqueItems != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"uniqueItems": {{UniqueItems.Split('(').Last().Trim('(', ')').ToLower()}},
                         """;

        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');
        toWrite += $$"""

                             {{new string(' ', Indentation * 4)}}}
                     """;

        if (writableFields.IndexOf((field, tooltips, propertyName)) != writableFields.Count - 1)
        {
            toWrite += ",";
        }

        return toWrite;
    }

    /// <summary>
    /// This function handles Object Array related JSON Schema Components.
    /// </summary>
    /// <param name="writableFields">A list of all the writable fields, we namely use it here for comma assurance.</param>
    /// <param name="field">The specific field of the property in which needs to be Handled.</param>
    /// <param name="tooltips">The list of tooltips associated with that field.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <param name="Class">The class in which this property belongs.</param>
    /// <param name="propertyName">The name of the Property, primarily for fields with Alternative Names.</param>
    /// <returns>A Multi-Line String representing the Handled Object Array Property.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleObjectArray(List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFields, FieldInfo field, List<string> tooltips, int Indentation, Type Class, string propertyName = null)
    {
        Type elementType = field.FieldType.GetGenericArguments()[0];
        string toWrite = "";
        string Name = propertyName ?? field.Name;
        toWrite += $$"""

                             {{new string(' ', Indentation * 4)}}"{{Name}}": {
                                 {{new string(' ', Indentation * 4)}}"type": "array",
                                 {{new string(' ', Indentation * 4)}}"description": "{{ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class)))}}",
                     """;

        // Optional Items Value
        string items = tooltips.FirstOrDefault(x => x.StartsWith("Items(", StringComparison.Ordinal));
        if (items != null && items.Split('(').Last().Trim('(', ')').ToLower() == "true")
        {
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"items": {
                         """;

            // Optional ItemType Value
            string itemType = tooltips.FirstOrDefault(x => x.StartsWith("ItemType(", StringComparison.Ordinal));
            if (itemType != null)
                toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"type": "{{itemType.Split('(').Last().Trim('(', ')').ToLower()}}",
                             """;

            // Optional AdditionalProperties Value
            string additionalProperties =
                tooltips.FirstOrDefault(x => x.StartsWith("AdditionalProperties(", StringComparison.Ordinal));
            if (additionalProperties != null)
            {
                string value = additionalProperties.Split('(').Last().Trim('(', ')').ToLower();
                if (value == "true" || value == "false")
                    toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"additionalProperties": {{value.ToLower()}},
                                 """;
                else
                    toWrite += $$"""

                                             {{new string(' ', Indentation * 4)}}"additionalProperties": {
                                                 {{new string(' ', Indentation * 4)}}"type": "{{value.ToLower()}}"
                                             {{new string(' ', Indentation * 4)}}},
                                 """;
            }

            if (elementType != typeof(object))
            {
                string returnedJSON = RecursiveWrite(elementType, Indentation + 3);

                toWrite += returnedJSON;
            }

            toWrite = toWrite.TrimEnd();
            toWrite = toWrite.TrimEnd(',');
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}},
                         """;
        }

        // Optional UniqueItems Value
        string UniqueItems = tooltips.FirstOrDefault(x => x.StartsWith("UniqueItems(", StringComparison.Ordinal));
        if (UniqueItems != null)
            toWrite += $$"""

                                     {{new string(' ', Indentation * 4)}}"uniqueItems": {{UniqueItems.Split('(').Last().Trim('(', ')').ToLower()}},
                         """;

        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');
        toWrite += $$"""

                             {{new string(' ', Indentation * 4)}}}
                     """;

        if (writableFields.IndexOf((field, tooltips, propertyName)) != writableFields.Count - 1)
        {
            toWrite += ",";
        }

        return toWrite;
    }

    /// <summary>
    /// This function handles Object related JSON Schema Components.
    /// </summary>
    /// <param name="writableFields">A list of all the writable fields, we namely use it here for comma assurance.</param>
    /// <param name="field">The specific field of the property in which needs to be Handled.</param>
    /// <param name="tooltips">The list of tooltips associated with that field.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <param name="Class">The class in which this property belongs.</param>
    /// <param name="propertyName">The name of the Property, primarily for fields with Alternative Names.</param>
    /// <returns>A Multi-Line String representing the Handled Object Property.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string HandleObject(List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFields, FieldInfo field, List<string> tooltips, int Indentation, Type Class, string propertyName = null)
    {
        string toWrite = "";
        string Name = propertyName ?? field.Name;
        toWrite += $$"""

                             {{new string(' ', Indentation*4)}}"{{Name}}": {
                                 {{new string(' ', Indentation*4)}}"type": "object",
                                 {{new string(' ', Indentation*4)}}"description": "{{ReadDocumentationFile.EscapeJSON(ReadDocumentationFile.GetJSONSummary(ReadDocumentationFile.GetInfo(field.Name, Class)))}}",
                     """;
            // Optional AdditionalProperties Value
            string additionalProperties = tooltips.FirstOrDefault(x => x.StartsWith("AdditionalProperties(", StringComparison.Ordinal));
            if (additionalProperties != null)
            {
                string value = additionalProperties.Split('(').Last().Trim('(', ')').ToLower();
                if (value == "true" || value == "false")
                    toWrite += $$"""

                                             {{new string(' ', Indentation*4)}}"additionalProperties": {{value.ToLower()}},
                                 """;
                else
                    toWrite += $$"""

                                             {{new string(' ', Indentation*4)}}"additionalProperties": {
                                                 {{new string(' ', Indentation*4)}}"type": "{{value.ToLower()}}"
                                             {{new string(' ', Indentation*4)}}},
                                 """;
            }

            if (field.FieldType != typeof(object))
            {
                string returnedJSON = RecursiveWrite(field.FieldType, Indentation + 2);

                toWrite += returnedJSON;
            } 

        toWrite = toWrite.TrimEnd();
        toWrite = toWrite.TrimEnd(',');
        toWrite += $$"""

                             {{new string(' ', Indentation*4)}}}
                     """;

        if (writableFields.IndexOf((field, tooltips, propertyName)) != writableFields.Count - 1)
        {
            toWrite += ",";
        }

        return toWrite;
    }

    /// <summary>
    /// Gets a List of all Writable Fields including Alternative Names for a field.
    /// </summary>
    /// <param name="writableCurrent">The current version of WritableFields after Extending.</param>
    /// <returns>The updated Writable Field in form of a List of a feildInfo, List of string, and string representing the PropertyName.</returns>
    public static List<(FieldInfo field, List<string> tooltips, string propertyName)> GetWritableWithAlternates(List<(FieldInfo field, List<string> tooltips)> writableCurrent)
    {
        List<(FieldInfo field, List<string> tooltips, string propertyName)> returnVal = new();

        foreach ((FieldInfo field, List<string> tooltips) in writableCurrent)
        {
            returnVal.Add((field, tooltips, field.Name));

            if (!tooltips.Contains("ALTERNATIVES", StringComparer.Ordinal))
            {
                continue;
            }

            string alternativeNames = tooltips.FirstOrDefault(x =>
                x.StartsWith("AlternativeNames(", StringComparison.Ordinal));

            if (alternativeNames.IsNullOrWhitespace())
            {
                continue;
            }

            alternativeNames = alternativeNames.Substring(
                alternativeNames.IndexOf('(') + 1,
                alternativeNames.LastIndexOf(')') - alternativeNames.IndexOf('(') - 1);

            foreach (string alternativeName in alternativeNames.Split(',').Select(x => x.Trim()))
            {
                if (!alternativeName.IsNullOrWhitespace())
                {
                    returnVal.Add((field, tooltips, alternativeName));
                }
            }
        }

        return returnVal;
    }

    /// <summary>
    /// The Non-Recursive JSON Schema Writer
    /// </summary>
    /// <param name="LoaderName">The Loaders Identifier, this is used in the Schema and File Name.</param>
    /// <typeparam name="Class">The Class in which the Schema is being made for.</typeparam>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static void WriteJSONSchema<Class>(string LoaderName)
    {
        CreateSchemaDirectors(LoaderName);
        StreamWriter WritingWriter = CreateAndOpenSchema<Class>(LoaderName);
        
        // Initiate the Schema
        WritingWriter.Write($$"""
                            {
                                "$schema": "http://json-schema.org/draft-04/schema#",
                                "$id": "https://github.com/MADH95/JSONLoader",
                                "title": "New {{LoaderName}} {{typeof(Class).Name}}",
                                "description": "Schema to verify the input data for a new {{LoaderName}} {{typeof(Class).Name}}.",
                                "type": "object",
                                "additionalProperties": false,
                            """);
        
        List<(FieldInfo field, List<string> tooltips)> fieldTooltipList = GetToolTips(typeof(Class).GetFields().ToList());
        List<(FieldInfo field, List<string> tooltips)> writableFields = GetWritableExtended(fieldTooltipList);
        List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFieldsWithAlternates = GetWritableWithAlternates(writableFields);
        
        // Handle Required Properties.
        List<string> required = GetRequired(writableFields);
        if (!required.IsNullOrEmpty())
            WritingWriter.Write($$"""
                                  
                                      "required": [
                                          {{string.Join($",{Environment.NewLine}        ", required)}}
                                      ],
                                  """);
        
        // Handle AllOf Properties.
        List<List<string>> allOf = GetAllOfRequired(writableFields);
        List<List<string>> anyOfAlternates = GetAnyOfAlternativeNames(writableFields);

        if (!allOf.IsNullOrEmpty() || !anyOfAlternates.IsNullOrEmpty())
        {
            WritingWriter.Write(HandleAllOf(allOf, anyOfAlternates, 0));
            WritingWriter.Write(",");
        }
        
        
        // Open the Objects Properties
        WritingWriter.Write($$"""
                              
                                  "properties": {
                              """);
        
        // Get All Non-Excluded Fields and Write them to the Schema
        foreach ((FieldInfo field, List<string> tooltips, string propertyName) in writableFieldsWithAlternates)
        {
            // Handles String JSON Schema Types
            if (field.FieldType == typeof(string))
            {
                WritingWriter.Write(HandleString(writableFieldsWithAlternates, field, tooltips, 0, field.DeclaringType, propertyName));
            }

            // Handles Int JSON Schema Types
            else if (field.FieldType == typeof(int))
            {
                WritingWriter.Write(HandleInt(writableFieldsWithAlternates, field, tooltips, 0, field.DeclaringType, propertyName));
            }
            
            // Handles Boolean JSON Schema Types
            else if (field.FieldType == typeof(bool))
            {
                WritingWriter.Write(HandleBoolean(writableFieldsWithAlternates, field, tooltips, 0, field.DeclaringType, propertyName));
            }
            
            // Handles Array JSON Schema Types
            else if (field.FieldType == typeof(List<string>))
            {
                WritingWriter.Write(HandleStringArray(writableFieldsWithAlternates, field, tooltips, 0, field.DeclaringType, propertyName));
            }

            // Handles Object Array JSON Schema Types
            else if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>))
            {
                WritingWriter.Write(HandleObjectArray(writableFieldsWithAlternates, field, tooltips, 0, field.DeclaringType, propertyName));
            }
            
            // Handles Object JSON Schema Types
            else if (field.FieldType.IsClass)
            {
                WritingWriter.Write(HandleObject(writableFieldsWithAlternates, field, tooltips, 0, field.DeclaringType, propertyName));
            }
        }

        WritingWriter.Write($$"""
                              
                                  }
                              }
                              """);

        CloseWriterAndFile(WritingWriter);
    }

    /// <summary>
    /// The Recursive JSON Schema Writer
    /// </summary>
    /// <param name="Class">The Class in which the Object Schema Extension is being made for.</param>
    /// <param name="Indentation">The amount of excess indentation needed.</param>
    /// <returns>A Multi-Line String resembling the Object.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static string RecursiveWrite(Type Class, int Indentation)
    {
        string toSendOut = "";
        
         // Get All the Fields of the Class, and get their associated Tooltips.
        List<FieldInfo> fields = Class.GetFields().ToList();
        List<(FieldInfo field, List<string> tooltips)> fieldTooltipList = GetToolTips(fields);
        List<(FieldInfo field, List<string> tooltips)> writableFields = GetWritableExtended(fieldTooltipList);
        List<(FieldInfo field, List<string> tooltips, string propertyName)> writableFieldsWithAlternates = GetWritableWithAlternates(writableFields);
        
        // Handle Required Properties.
        List<string> required = GetRequired(writableFields);
        if (!required.IsNullOrEmpty())
            toSendOut += $$"""
                           
                               {{new string(' ', Indentation*4)}}"required": [
                                   {{new string(' ', Indentation*4)}}{{string.Join($",{Environment.NewLine}        {new string(' ', Indentation*4)}", required)}}
                               {{new string(' ', Indentation*4)}}],
                           """;
        
        // Handle AllOf Properties.
        List<List<string>> allOf = GetAllOfRequired(writableFields);
        List<List<string>> anyOfAlternates = GetAnyOfAlternativeNames(writableFields);

        if (!allOf.IsNullOrEmpty() || !anyOfAlternates.IsNullOrEmpty())
        {
            toSendOut += HandleAllOf(allOf, anyOfAlternates, 0);
            toSendOut += ",";
        }
        
        // Open the Objects Properties
        toSendOut += $$"""
                       
                           {{new string(' ', Indentation*4)}}"properties": {
                       """;
        
        // Get All Non-Excluded Fields and Write them to the Schema
        foreach ((FieldInfo field, List<string> tooltips, string propertyName) in writableFieldsWithAlternates)
        {
            // Handles String JSON Schema Types
            if (field.FieldType == typeof(string))
            {
                toSendOut += HandleString(writableFieldsWithAlternates, field, tooltips, Indentation, field.DeclaringType, propertyName);
            }

            // Handles Int JSON Schema Types
            else if (field.FieldType == typeof(int))
            {
                toSendOut += HandleInt(writableFieldsWithAlternates, field, tooltips, Indentation, field.DeclaringType, propertyName);
            }
            
            // Handles Boolean JSON Schema Types
            else if (field.FieldType == typeof(bool))
            {
                toSendOut += HandleBoolean(writableFieldsWithAlternates, field, tooltips, Indentation, field.DeclaringType, propertyName);
            }
            
            // Handles Array JSON Schema Types
            else if (field.FieldType == typeof(List<string>))
            {
                toSendOut += HandleStringArray(writableFieldsWithAlternates, field, tooltips, Indentation, field.DeclaringType, propertyName);
            }

            // Handles Object Array JSON Schema Types
            else if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>))
            {
                toSendOut += HandleObjectArray(writableFieldsWithAlternates, field, tooltips, Indentation, field.DeclaringType, propertyName);
            }
            
            // Handles Object JSON Schema Types
            else if (field.FieldType.IsClass)
            {
                toSendOut += HandleObject(writableFieldsWithAlternates, field, tooltips, Indentation, field.DeclaringType, propertyName);
            }
        }

        toSendOut += $$"""
                       
                           {{new string(' ', Indentation*4)}}},
                       """;
        
        return toSendOut;
    }
}