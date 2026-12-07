using System;
using System.IO;
using UnityEngine;

namespace JSONLoader3.Subperipheral.ImageHandling;

/// <summary>
/// A class to handle the scanning of Images into the Game.
/// </summary>
public class ScanImages
{
    /// <summary>
    /// Parses the Image from the Plugin and Image Path.
    /// </summary>
    /// <param name="plugin">The Plugin the request originates from.</param>
    /// <param name="imagePath">The Path, Name or Base64 of the Image.</param>
    /// <returns>The Parsed Sprite.</returns>
    public static Sprite ParseImage(string plugin, string imagePath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                JSONLoader3.FormatLogger("Error", "ScanImages", "No valid Image Path was provided.");
                return GetFallbackSprite();
            }

            if (imagePath.StartsWith("data:image/png;base64,") || imagePath.StartsWith("base64:"))
            {
                JSONLoader3.FormatLogger("Info", "ScanImages", "Using the Base64 path for this item.");
                Image image = new Image("Base64 Image", null, plugin);
                return Corkboard.GetOrLoadImage(image, imagePath)?.GetSprite() ?? GetFallbackSprite();
            }

            if (!imagePath.Contains("/") && !imagePath.Contains("\\"))
            {
                JSONLoader3.FormatLogger("Info", "ScanImages", "Using the Filename-Based path for this item.");
                return GetSpriteFromFileName(imagePath, plugin);
            }

            JSONLoader3.FormatLogger("Info", "ScanImages", "Using the Relative Path for this item.");
            return GetTextureFromPluginAndPath(plugin, imagePath);
        }
        catch (Exception e)
        {
            JSONLoader3.FormatLogger("Error", "ScanImages", $"An unexpected Error occurred whilst Parsing an Image associated with: {plugin}");
            JSONLoader3.FormatLogger("Debug", "ScanImages", e.ToString());
            return GetFallbackSprite();
        }
    }
    
    /// <summary>
    /// Used to Get the Texture from the Plugin and File Path.
    /// </summary>
    /// <param name="plugin">The Plugin the request originates from.</param>
    /// <param name="filePath">The Path of the Image.</param>
    /// <returns>The Parsed Sprite.</returns>
    public static Sprite GetTextureFromPluginAndPath(string plugin, string filePath)
    {
        filePath = filePath.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
        string fullPath = Path.GetFullPath(Path.Combine(plugin, filePath));

        if (!File.Exists(fullPath))
        {
            fullPath = Path.GetFullPath(Path.Combine(plugin, "plugins", filePath));

            if (!File.Exists(fullPath))
            {
                JSONLoader3.FormatLogger("Error", "ScanImages", $"File not found at path: {filePath} when appended onto the Plugins Path.");
                JSONLoader3.FormatLogger("AdditionalInformation", "ScanImages", "We tried the following 2 paths: ");
                JSONLoader3.FormatLogger("AdditionalInformation", "ScanImages", Path.GetFullPath(Path.Combine(plugin, filePath)));
                JSONLoader3.FormatLogger("AdditionalInformation", "ScanImages", Path.GetFullPath(Path.Combine(plugin, "plugins", filePath)));
                JSONLoader3.FormatLogger("AdditionalInformation", "ScanImages", "To resolve this, just make sure the Path leads to where your asset is located, we don't recursively scan in this case.");

                return GetFallbackSprite();
            }
        }

        Image image = new Image(Path.GetFileNameWithoutExtension(fullPath), fullPath, plugin);
        return Corkboard.GetOrLoadImage(image)?.GetSprite() ?? GetFallbackSprite();
    }
    
    /// <summary>
    /// Used to Get the Texture from the Plugin and File Name.
    /// </summary>
    /// <param name="fileName">The name of the Image.</param>
    /// <param name="pluginPath">The Path to the Plugin the request originates from.</param>
    /// <returns>The Parsed Sprite.</returns>
    public static Sprite GetSpriteFromFileName(string fileName, string pluginPath)
    {
        if (string.IsNullOrWhiteSpace(pluginPath) || !Directory.Exists(pluginPath))
        {
            JSONLoader3.FormatLogger("Error", "ScanImages", $"Invalid Plugin Path: {pluginPath}");
            return GetFallbackSprite();
        }
        
        foreach (string file in Directory.EnumerateFiles(pluginPath, "*", SearchOption.AllDirectories))
        {
            if (file.EndsWith(".png"))
            {
                if (string.Equals(Path.GetFileName(file), fileName))
                {
                    Image image = new Image(Path.GetFileNameWithoutExtension(file), Path.GetFullPath(file), pluginPath);
                    return Corkboard.GetOrLoadImage(image)?.GetSprite() ?? GetFallbackSprite();
                }
            }
        }

        JSONLoader3.FormatLogger("Error", "ScanImages", $"File not found for {fileName} with associated path of: {pluginPath}.");
        JSONLoader3.FormatLogger("AdditionalInformation", "ScanImages", $"We tried recursively looking for a png file with the File Name of {fileName}, and failed.");
        JSONLoader3.FormatLogger("AdditionalInformation", "ScanImages", $"To resolve this, just make sure a texture exists with {fileName} and ensure its a png file.");

        return GetFallbackSprite();
    }
    
    /// <summary>
    /// Used to Get the Fallback Texture.
    /// </summary>
    /// <returns>The Fallback Texture.</returns>
    public static Texture2D GetFallbackTexture()
    {
        return Image.GetFallbackTexture();
    }

    /// <summary>
    /// Used to Get the Fallback Sprite.
    /// </summary>
    /// <returns>The Fallback Sprite.</returns>
    public static Sprite GetFallbackSprite()
    {
        return Image.GetFallbackSprite();
    }
}