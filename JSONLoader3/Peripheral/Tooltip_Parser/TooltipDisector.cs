using System.Collections.Generic;
using System.Reflection;
using System.Text;
using JSONLoader3.Peripheral.XML_Parser;
using UnityEngine;

namespace JSONLoader3.Peripheral.Tooltip_Parser;

/// <summary>
/// This class handles Tooltip Dissection for our JSON Objects.<br/>
///<br/>
/// This supports the following terms:<br/>
/// * REQUIRED - Mark this field as a Required field in the Schema.<br/>
/// * EXCLUDED - Mark this field as something to not include in the Schema.<br/>
/// * EXTENDS - Mark this field as extending the current Schema Level.<br/>
/// * ALTERNATIVES - Mark this field as having Alternatives.<br/>
/// * TRANSLATABLE - Mark this field as having Translation Capabilities. This will enable the Property with automatic translation variants of the Property.<br/>
///<br/>
/// VARIABLES!!!<br/>
///<br/>
/// All Variables will work as follows: VariableName(Definition), kinda like a KeyPairValue.<br/>
///<br/>
/// The following is a list of all Variables:<br/>
/// * MinimumLength - Int - Used in String and String Array - Mandates a Minimum Length.<br/>
/// * Pattern - Raw Regex - Used in String and String Array - Mandates a Pattern the Value must follow.<br/>
/// * Items - Boolean - Used in String Array and Object Array - Marks the fact the Array has items as true.<br/>
/// * ItemType - Type - Used in String Array and Object Array - Used to define the type of Array in which the items belong. (e.g. string or object)<br/>
/// * Enums - A List of Predefined Values - Used in String and String Array - This provides a Pre-Defined list of items users may use for defining the value.<br/>
/// * UniqueItems - Boolean - Used in String Array and Object Array - This mandates uniqueness among the values.<br/>
/// * Default - Value - Used in String, Int, and Boolean - This provides a default for Schema Validators.<br/>
/// * Minimum - Int - Used in Int - This mandates a Minimum Number.<br/>
/// * Maximum - Int - Used in Int - This mandates a Maximum Number.<br/>
/// * AdditionalProperties - Boolean - Used in Object and Object Array - Determines whether additional properties are valid.<br/>
/// * AnyOf - WOAH SEE THE SECTION BY THE SAME NAME - Used in String Array - Defines whether other variations are okay for this array.<br/>
/// * AlternativeNames - String Array - Used by any Property - Indicates Alternative Names for a Given Property.<br/>
///<br/>
/// If you inevitably need more as of present you'll need to code handling into the Schema and Linter.<br/>
///<br/>
/// MULTI-VAR!!!!<br/>
///
/// To use more than one variable all you need to do is add a '|' between each Variable, this acts as a Delimiter.<br/>
///<br/>
/// An example of such would be: [Tooltip("REQUIRED | MinimumLength(1) | Pattern(^[a-zA-Z\\d_]+$)")]<br/>
///<br/>
/// Notice the '\\' in the Regex? That's because C# needs it to be escaped in quotes, but don't worry we properly escape it for JSON in <see cref="ReadDocumentationFile.EscapeJSON"/><br/>
///<br/>
/// AnyOf Variable<br/>
///
/// To use this we need to define some special syntaxes, it kinda has its own language within the language.<br/>
///
/// First things first, any valid AnyOf Items should be surrounded in '[]' and than after that split by the ';' delimitor.<br/>
///
/// Next up to define the properties we have our own set of vars, with their own definitions:<br/>
///<br/>
/// * Title - The Title of the Validator Set for the Array.<br/>
/// * Description - The Description of the Validator Set for the Array.<br/>
/// * Type - The Type in which the Validator is used to Validate.<br/>
/// * Enums - A list of options which are valid under that validator.<br/>
///<br/>
/// To define it would be for example "AnyOf([Title: Base Game Meta Category, Description: A Meta Category from the Base Game, Type: string, Enums: ChoiceNode > TraderOffer > Part3Random > Rare > GBCPack > GBCPlayable > AscensionUnlock];[Title: Modded Meta Category, Description: Format is {Mod GUID}.{Meta Category Name}, Type: string])"<br/>
///<br/>
/// Each variable is delimited by ',' within the AnyOf Validator Set, and the ':' acts as delimiter between field and value. Lastly within Enums because we delimit our fields with ',' the delimiter is '>'.
/// </summary>
/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
/// <example>Hey, please go to the Original Class to view this properly.</example>
public class TooltipDisector
{
    /// <summary>
    /// This function returns A list of all tooltip properties on the Field.
    /// </summary>
    /// <param name="field">The Field to fetch the Tooltips off of.</param>
    /// <returns>A List of String. It returns an Empty List if there are no Tooltips.</returns>
    /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
    public static List<string> GetTooltipProperties(FieldInfo field)
    {
        List<string> tooltips = new List<string>();
        TooltipAttribute tooltipAttr = field.GetCustomAttribute<TooltipAttribute>();

        if (tooltipAttr == null)
            return tooltips;

        foreach (string tooltip in tooltipAttr.tooltip.Split('|'))
        {
            StringBuilder current = new StringBuilder();
            int depth = 0;

            foreach (char c in tooltipAttr.tooltip)
            {
                if (c == '(') depth++;
                if (c == ')') depth--;

                if (c == '|' && depth == 0)
                {
                    tooltips.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.Length > 0)
                tooltips.Add(current.ToString().Trim());
        }

        return tooltips;
    }
}