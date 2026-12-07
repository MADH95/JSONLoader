using System.Collections.Generic;
using UnityEngine;

namespace JSONLoader3.Cores.JSONLoaderV2Support.Schemas;

/// <summary>
/// The main data Object for JSONLoader V2's Tribe system.
/// </summary>
public class Tribe
{
    /// <summary>
    /// A List of all Tribes this Object holds.
    /// </summary>
    [Tooltip("REQUIRED | AdditionalProperties(false) | Items(true) | ItemType(object) | UniqueItems(false)")]
    public List<TribeData> tribes;
}

/// <summary>
/// The Tribe Info Object.
/// </summary>
public class TribeData
{
    /// <summary>
    /// Any items applied within this field will be used for overwriting the In-Game tribe associated with the field 'name'.
    /// </summary>
    [Tooltip("Items(True) | ItemType(String) | UniqueItems(true) | Enums(tribeIcon, appearInTribeChoices, choiceCardBackTexture)")]
    public List<string> fieldsToEdit;
    /// <summary>
    /// The In-Code name for the Tribe, when referencing this Tribe, it is the piece that comes after the 'modPrefix' field.
    /// </summary>
    [Tooltip("REQUIRED | MinimumLength(1) | Pattern(^[a-zA-Z\\d_.]+$)")]
    public string name;
    /// <summary>
    /// The In-Code identifier for the Tribe, when referencing this Tribe, it is the piece that comes before the 'name' field.
    /// </summary>
    [Tooltip("ALTERNATIVES | AlternativeNames(guid) | MinimumLength(1) | Pattern(^[a-zA-Z\\d_.]+$)")]
    public string modPrefix;
    /// <summary>
    /// The Path to your tribes Icon, this is localized to your Plugins Folder. It's your job to keep it organized, do it as you would these 'JLDR' files. This must be a PNG File and must be a '109x149' image. This icon will appear on cards that have the tribe, as the icon in the reward back by default, and as the tribe totems head icon.
    /// </summary>
    [Tooltip("REQUIRED | Pattern(^(?:(?:\\.\\.\\/|[a-zA-Z\\d_\\s-]+\\/)*[a-zA-Z\\d_\\s-]+\\.png|data:image\\/png;base64,[A-Za-z0-9+/]+={0,2}|base64:[A-Za-z0-9+/]+={0,2})$)")]
    public string tribeIcon;
    /// <summary>
    /// Determines whether this tribe should appear in tribe related choices.
    /// </summary>
    [Tooltip("Default(false)")]
    public bool appearInTribeChoices;
    /// <summary>
    /// The Path to your tribes Choice Reward Back, this is localized to your Plugins Folder. It's your job to keep it organized, do it as you would these 'JLDR' files. This must be a PNG File and must be a '125x190' image. This will be used as the choice reward card back when you visit the Tribe Based Choice Node.
    /// </summary>
    [Tooltip("Pattern(^(?:(?:\\.\\.\\/|[a-zA-Z\\d_\\s-]+\\/)*[a-zA-Z\\d_\\s-]+\\.png|data:image\\/png;base64,[A-Za-z0-9+/]+={0,2}|base64:[A-Za-z0-9+/]+={0,2})$)")]
    public string choiceCardBackTexture;
}