using System;
using System.IO;
using System.Security.Cryptography;
using InscryptionAPI.Helpers;
using UnityEngine;

namespace JSONLoader3.Subperipheral.ImageHandling;

/// <summary>
/// This class represents the Image.
/// </summary>
public class Image
{
    /// <summary>
    /// The Image's Name.
    /// </summary>
    public string ImageName { get; }
    /// <summary>
    /// The Filepath to the Image.
    /// </summary>
    public string FilePath { get; }
    /// <summary>
    /// The Image's Originating Plugin.
    /// </summary>
    public string PluginOrigin { get; }
    /// <summary>
    /// The Texture associated with the Image.
    /// </summary>
    private Texture2D texture2D { get; set; }
    /// <summary>
    /// The Sprite associated with the Image.
    /// </summary>
    private Sprite sprite { get; set; }
    /// <summary>
    /// Whether the Image is Loaded or not.
    /// </summary>
    public bool IsLoaded => texture2D != null && sprite != null;
    /// <summary>
    /// Whether the Image is Base64 or not.
    /// </summary>
    public bool IsBase64 => string.IsNullOrEmpty(FilePath);
    /// <summary>
    /// The Hash of the Image.
    /// </summary>
    public string ContentHash { get; private set; }

    /// <summary>
    /// Constructs a new Image from the passed Info
    /// </summary>
    /// <param name="imageName"><see cref="ImageName"/></param>
    /// <param name="filePath"><see cref="FilePath"/></param>
    /// <param name="pluginOrigin"><see cref="PluginOrigin"/></param>
    public Image(string imageName, string filePath, string pluginOrigin)
    {
        ImageName = imageName;
        FilePath = filePath;
        PluginOrigin = pluginOrigin;
    }
    
    /// <summary>
    /// Gets the Texture from the Image.
    /// </summary>
    /// <returns>The <see cref="Texture2D"/></returns>
    public Texture2D GetTexture()
    {
        return texture2D;
    }
    
    /// <summary>
    /// Gets the Sprite from the Image.
    /// </summary>
    /// <returns>The <see cref="Sprite"/></returns>
    public Sprite GetSprite()
    {
        return sprite;
    }
    
    /// <summary>
    /// This function is used to Generate the Content Hash associated with the Image.
    /// </summary>
    /// <param name="data">The Byte Data of the Image.</param>
    /// <returns>The string Content Hash of the Image.</returns>
    internal static string GenerateContentHash(byte[] data)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            return BitConverter.ToString(sha256.ComputeHash(data)).Replace("-", "");
        }
    }
    
    /// <summary>
    /// Reads the Image Data.
    /// </summary>
    /// <param name="base64">The Base64 to get the Data of.</param>
    /// <returns>The Byte[] array associated with the Image.</returns>
    /// <exception cref="ArgumentException">Thrown when no valid Base64 or Prefix was provided.</exception>
    internal byte[] ReadImageData(string base64 = null)
    {
        if (!IsBase64)
            return File.ReadAllBytes(FilePath);

        if (string.IsNullOrWhiteSpace(base64))
            throw new ArgumentException("No Valid Base64 Data was provided.");

        string contents;

        if (base64.StartsWith("data:image/png;base64,"))
            contents = base64.Substring("data:image/png;base64,".Length);
        else if (base64.StartsWith("base64:"))
            contents = base64.Substring("base64:".Length);
        else
            throw new ArgumentException("No Valid Base64 Prefix was provided.");

        return Convert.FromBase64String(contents);
    }
    
    /// <summary>
    /// Loads an Image from its Source.
    /// </summary>
    /// <param name="base64">The Base64 to Load.</param>
    /// <returns>True if it is Loaded, false if it failed.</returns>
    private bool LoadFromSource(string base64 = null)
    {
        if (IsLoaded)
            return true;

        try
        {
            byte[] data = ReadImageData(base64);
            return LoadFromBytes(data, GenerateContentHash(data));
        }
        catch (Exception e)
        {
            JSONLoader3.FormatLogger("Error", "Image", $"Failed to Load Image: {ImageName} associated with {PluginOrigin}");
            JSONLoader3.FormatLogger("Debug", "Image", e.ToString());

            return false;
        }
    }
    
    /// <summary>
    /// A function used to Get the Fallback Texture, used when an Image fails to laod.
    /// </summary>
    /// <returns>An empty Texture2D</returns>
    public static Texture2D GetFallbackTexture()
    {
        Texture2D fallbackTexture = new Texture2D(114, 94);
        fallbackTexture.filterMode = FilterMode.Point;

        return fallbackTexture;
    }
    
    /// <summary>
    /// A function used to Get the Fallback Sprite, used when an Image fails to load.
    /// </summary>
    /// <returns>An empty Sprite.</returns>
    public static Sprite GetFallbackSprite()
    {
        Texture2D fallbackTexture = GetFallbackTexture();

        return Sprite.Create(fallbackTexture, new Rect(0f, 0f, fallbackTexture.width, fallbackTexture.height), new Vector2(0.5f, 0.5f));
    }
    
    /// <summary>
    /// Used to Load the Image from a File.
    /// </summary>
    /// <returns>The result of <see cref="LoadFromSource"/>.</returns>
    public bool LoadFromFile()
    {
        if (IsBase64)
            return false;

        return LoadFromSource();
    }

    /// <summary>
    /// Used to Load the Image from a Base64.
    /// </summary>
    /// <param name="base64">The Base64 to be loaded.</param>
    /// <returns>The result of <see cref="LoadFromSource"/>.</returns>
    public bool LoadFromBase64(string base64)
    {
        if (!IsBase64)
            return false;

        return LoadFromSource(base64);
    }

    /// <summary>
    /// Used to Assign the Texture.
    /// </summary>
    /// <param name="loadedTexture">The Texture in which was loaded.</param>
    /// <param name="isBase64">Whether the Texture is Base64</param>
    /// <returns>false if we fail, and true if successful.</returns>
    /// <exception cref="InvalidOperationException">Thrown when we fail to create the Sprite associated with the Image.</exception>
    private bool AssignTexture(Texture2D loadedTexture, bool isBase64 = false)
    {
        if (loadedTexture == null)
            return false;

        Sprite loadedSprite = null;

        try
        {
            loadedSprite = isBase64 ? loadedTexture.ConvertTexture() : Sprite.Create(loadedTexture, new Rect(0f, 0f, loadedTexture.width, loadedTexture.height), new Vector2(0.5f, 0.5f));

            if (loadedSprite == null) 
                throw new InvalidOperationException("Failed to create the Sprite associated with the Image.");

            loadedSprite.name = ImageName;
            texture2D = loadedTexture;
            sprite = loadedSprite;

            return true;
        }
        catch (Exception e)
        {
            if (loadedSprite != null)
                UnityEngine.Object.Destroy(loadedSprite);

            UnityEngine.Object.Destroy(loadedTexture);
            JSONLoader3.FormatLogger("Error", "Image", $"Failed to create Sprite for: {ImageName} associated with {PluginOrigin}");
            JSONLoader3.FormatLogger("Debug", "Image", e.ToString());

            return false;
        }
    }
    
    /// <summary>
    /// Loads the Image from its associated Byte Data.
    /// </summary>
    /// <param name="data">The Byte Data associated with the Image.</param>
    /// <param name="contentHash">The Hash associated with the Byte Data.</param>
    /// <returns>Whether the Image was successfully Loaded.</returns>
    internal bool LoadFromBytes(byte[] data, string contentHash)
    {
        if (IsLoaded)
            return ContentHash == contentHash;

        Texture2D loadedTexture = null;

        try
        {
            loadedTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            loadedTexture.filterMode = FilterMode.Point;

            if (!loadedTexture.LoadImage(data))
                throw new InvalidOperationException("Failed to Load the Image into a Texture.");
        }
        catch (Exception e)
        {
            if (loadedTexture != null)
                UnityEngine.Object.Destroy(loadedTexture);

            JSONLoader3.FormatLogger("Error", "Image", $"Failed to Load Image: {ImageName} associated with {PluginOrigin}");
            JSONLoader3.FormatLogger("Debug", "Image", e.ToString());

            return false;
        }

        if (!AssignTexture(loadedTexture, IsBase64))
            return false;

        ContentHash = contentHash;

        return true;
    }
}