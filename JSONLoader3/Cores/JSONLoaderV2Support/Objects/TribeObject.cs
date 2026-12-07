using System;
using System.Collections.Generic;
using System.Linq;
using DiskCardGame;
using InscryptionAPI.Card;
using JSONLoader3.Subperipheral.ImageHandling;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;
using Sirenix.Utilities;
using UnityEngine;

namespace JSONLoader3.Cores.JSONLoaderV2Support.Objects;

/// <summary>
/// An Object resembling the TribeInfo List.
/// </summary>
public class TribeObject
{
    /// <summary>
    /// The List of Tribes in the TribeObject.
    /// </summary>
    public List<TribeDataObject> tribes { get; set; }
    /// <summary>
    /// The JSON File.
    /// </summary>
    internal string file { get; set; }
    /// <summary>
    /// The Plugin In Which the Tribe originates.
    /// </summary>
    internal string pluginName { get; set; }

    /// <summary>
    /// Creates the Tribe Object.
    /// </summary>
    /// <param name="tribes"><see cref="tribes"/></param>
    /// <param name="file"><see cref="file"/></param>
    /// <param name="pluginName"><see cref="pluginName"/></param>
    public TribeObject(List<TribeDataObject> tribes, string file = "", string pluginName = "")
    {
        this.tribes = tribes;
        this.file = file;
        this.pluginName = pluginName;
    }

    /// <summary>
    /// Converts the TribeObject into a List of <see cref="TribeManager.TribeInfo"/>.
    /// </summary>
    /// <returns>A List of <see cref="TribeManager.TribeInfo"/>.</returns>
    public List<TribeManager.TribeInfo> ConvertTribeObjectToTribeInfo()
    {
        List<TribeManager.TribeInfo> infos = new List<TribeManager.TribeInfo>();

        foreach (TribeDataObject tribe in tribes)
        {
            TribeManager.TribeInfo info = tribe.ConvertTribeDataObjectIntoTribeInfo();

            if (info == null)
            {
                JSONLoader3.FormatLogger("Error", "TribeObject", "Skipping Tribe Info because the resultant info was null. The error that caused this is on the previous line.");
                continue;
            }

            infos.Add(info);
        }

        if (infos.Count == 0)
        {
            JSONLoader3.FormatLogger("Error", "TribeObject", "Returning early because the resultant list of info was null. The error that caused this is on one of the previous lines from the TribeObject class.");
            return null;
        }

        return infos;
    }

    /// <summary>
    /// Converts the given TribeObject into a List of TribeInfo, moving the conversion to the <c>Return Call</c>, until the attempted modification becomes available, if necessary.
    /// </summary>
    /// <param name="onConverted">The callback invoked upon completion of the conversion, which will receive the resultant List of <see cref="TribeManager.TribeInfo"/>.</param>
    /// <param name="priority">The Priority if the <c>Return Call</c> if the conversion ends up needing to be one, the default -1 represents highest priority.</param>
    public void ConvertTribeObjectToTribeInfo(Action<TribeManager.TribeInfo> onConverted, int priority = -1)
    {
        foreach (TribeDataObject tribe in tribes)
        {
            tribe.ConvertTribeDataObjectIntoTribeInfo(info =>
            {
                if (info == null)
                {
                    JSONLoader3.FormatLogger("Error", "TribeObject", "Skipping Tribe Info because the resultant info was null.");
                    return;
                }
                onConverted(info);
            }, priority);
        }
    }
}

/// <summary>
/// An Object resembling the TribeInfo.
/// </summary>
public class TribeDataObject
{
    /// <summary>
    /// The Fields In Which Will be overwrote for the tribe with the associated name.
    /// </summary>
    public List<string> fieldsToEdit { get; set; }
    /// <summary>
    /// The Tribes Name.
    /// </summary>
    public string name { get; set; }
    /// <summary>
    /// The Tribes Mod Prefix.
    /// </summary>
    public string modPrefix { get; set; }
    /// <summary>
    /// The Tribes Icon Texture.
    /// </summary>
    public string tribeIcon { get; set; }
    /// <summary>
    /// Whether the tribe appears in Tribe Related Choices.
    /// </summary>
    public bool appearInTribeChoices { get; set; }
    /// <summary>
    /// The Tribes Choice Card Back Texture.
    /// </summary>
    public string choiceCardBackTexture { get; set; }
    /// <summary>
    /// The JSON File.
    /// </summary>
    internal string file { get; set; }
    /// <summary>
    /// The Plugin In Which the Tribe originates.
    /// </summary>
    internal string pluginName { get; set; }

    /// <summary>
    /// Creates A TribeDataObject.
    /// </summary>
    /// <param name="fieldsToEdit"><see cref="fieldsToEdit"/>.</param>
    /// <param name="name"><see cref="name"/>.</param>
    /// <param name="modPrefix"><see cref="modPrefix"/>.</param>
    /// <param name="tribeIcon"><see cref="tribeIcon"/>.</param>
    /// <param name="appearInTribeChoices"><see cref="appearInTribeChoices"/>.</param>
    /// <param name="choiceCardBackTexture"><see cref="choiceCardBackTexture"/></param>
    /// <param name="file"><see cref="file"/>.</param>
    /// <param name="pluginName"><see cref="pluginName"/>.</param>
    public TribeDataObject (List<string> fieldsToEdit, string name, string tribeIcon, string modPrefix = "", bool appearInTribeChoices = false, string choiceCardBackTexture = "", string file = "", string pluginName = "")
    {
        this.fieldsToEdit = fieldsToEdit;
        this.name = (modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_" + name;
        this.modPrefix = (modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix);
        this.tribeIcon = tribeIcon;
        this.appearInTribeChoices = appearInTribeChoices;
        this.choiceCardBackTexture = choiceCardBackTexture;
        this.file = file;
        this.pluginName = pluginName;
    }
    
    /// <summary>
    /// Converts the TribeDataObject into a <see cref="TribeManager.TribeInfo"/>.
    /// </summary>
    /// <returns>A <see cref="TribeManager.TribeInfo"/>.</returns>
    public TribeManager.TribeInfo ConvertTribeDataObjectIntoTribeInfo()
    {
        return ConvertTribeDataObjectIntoTribeInfo((TribeManager.TribeInfo)null);
    }

    /// <summary>
    /// Converts the TribeDataObject into a <see cref="TribeManager.TribeInfo"/>.
    /// </summary>
    /// <returns>A <see cref="TribeManager.TribeInfo"/>.</returns>
    internal TribeManager.TribeInfo ConvertTribeDataObjectIntoTribeInfo(TribeManager.TribeInfo reloadTarget)
    {
        TribeManager.TribeInfo info = null;

        if (reloadTarget != null)
            fieldsToEdit ??= new List<string>();
        if (reloadTarget != null || !fieldsToEdit.IsNullOrEmpty())
        {
            TribeManager.TribeInfo infoTemp = reloadTarget ?? TribeManager.NewTribes.FirstOrDefault(x => x.name == name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", ""));
            if (infoTemp == null)
            {
                JSONLoader3.FormatLogger("Error", "TribeObject", $"Failed to find the specified TribeInfo associated with {name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", "")}");
                return null;
            }
            if (infoTemp != null)
            {
                info = infoTemp;
                if (fieldsToEdit.Contains("tribeIcon"))
                {
                    info.icon = ScanImages.ParseImage(pluginName, tribeIcon);
                }

                if (fieldsToEdit.Contains("appearInTribeChoices"))
                {
                    info.tribeChoice = appearInTribeChoices;
                }

                if (fieldsToEdit.Contains("choiceCardBackTexture") && !string.IsNullOrEmpty(choiceCardBackTexture))
                {
                    info.cardback = ScanImages.ParseImage(pluginName, choiceCardBackTexture).texture;
                }
            }
        } else
        {
            Texture2D cardback = null;
            if (!string.IsNullOrEmpty(choiceCardBackTexture))
            {
                cardback = ScanImages.ParseImage(pluginName, choiceCardBackTexture).texture;
            }

            Tribe tribe = TribeManager.Add((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix), name.Replace(modPrefix + "_", ""), ScanImages.ParseImage(pluginName, tribeIcon).texture, appearInTribeChoices, cardback);
            info = TribeManager.GetCustomTribeInfo(tribe);
        }

        return info;
    }
    
    /// <summary>
    /// Converts the given TribeDataObject into a TribeInfo, moving the conversion to the <c>Return Call</c>, until the attempted modification becomes available, if necessary.
    /// </summary>
    /// <param name="onConverted">The callback invoked upon completion of the conversion, which will receive the resultant <see cref="TribeManager.TribeInfo"/>.</param>
    /// <param name="priority">The Priority if the <c>Return Call</c> if the conversion ends up needing to be one, the default -1 represents highest priority.</param>
    public void ConvertTribeDataObjectIntoTribeInfo(Action<TribeManager.TribeInfo> onConverted, int priority = -1)
    {
        if (fieldsToEdit.IsNullOrEmpty())
        {
            onConverted(ConvertTribeDataObjectIntoTribeInfo());
            return;
        }

        string rawName = name.Replace((modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix) + "_", "");
        ReferenceResolver.ResolveTribeReference(rawName, reference => onConverted(ConvertTribeDataObjectIntoTribeInfo()), priority, context: $"Tribe '{name}' [Modification Target] from the following file: {file}");
    }
}