using System;
using System.Collections.Generic;

namespace JSONLoader3.Subperipheral.ImageHandling;

/// <summary>
/// This class resembles our Central Image Database
/// </summary>
public class Corkboard
{
    /// <summary>
    /// All Registered Images.
    /// </summary>
    private static List<Image> allRegisteredImages = new List<Image>();
    /// <summary>
    /// All Registered Images as a Public Collection.
    /// </summary>
    public static IReadOnlyCollection<Image> allRegisteredImagesPublic => allRegisteredImages.AsReadOnly();

    /// <summary>
    /// A Function used to Get the Registered Image.
    /// </summary>
    /// <param name="image">The Image to Get.</param>
    /// <param name="contentHash">The Hash of the Image.</param>
    /// <returns>The Image from the passed Information.</returns>
    public static Image GetRegisteredImage(Image image, string contentHash)
    {
        return allRegisteredImages.Find(x => x.IsLoaded && x.IsBase64 == image.IsBase64 && string.Equals(x.PluginOrigin, image.PluginOrigin, StringComparison.Ordinal) && string.Equals(x.FilePath, image.FilePath, StringComparison.Ordinal) && string.Equals(x.ContentHash, contentHash, StringComparison.Ordinal));
    }

    /// <summary>
    /// Implements the Passed Image to <see cref="allRegisteredImages"/>.
    /// </summary>
    /// <param name="image">The Image to Implement.</param>
    internal static void ImplementImage(Image image)
    {
        if (image == null || !image.IsLoaded)
            return;
        if (!allRegisteredImages.Contains(image))
            allRegisteredImages.Add(image);
    }

    /// <summary>
    /// This function is used to Get or Load the given Image. Loading adds it to the Registry while Getting reuses the existing.
    /// </summary>
    /// <param name="image">The Image to Get or Load.</param>
    /// <param name="base64">The Base64 of the Image.</param>
    /// <returns>The Loaded Image if successful, otherwise null.</returns>
    public static Image GetOrLoadImage(Image image, string base64 = null)
    {
        try
        {
            byte[] data = image.ReadImageData(base64);
            string contentHash = Image.GenerateContentHash(data);

            Image presentImage = GetRegisteredImage(image, contentHash);
            if (presentImage != null)
            {
                JSONLoader3.FormatLogger("Debug", "Corkboard", $"Reusing Registered Image: {image.ImageName}");
                return presentImage;
            }

            if (!image.LoadFromBytes(data, contentHash))
                return null;

            ImplementImage(image);
            JSONLoader3.FormatLogger("Debug", "Corkboard", $"Registered Image: {image.ImageName}. The Corkboard now contains {allRegisteredImages.Count} Registered Images.");
            return image;
        }
        catch (Exception exception)
        {
            JSONLoader3.FormatLogger("Error", "Corkboard", $"Failed to Load or Retrieve Image: {image?.ImageName} associated with {image?.PluginOrigin}.");
            JSONLoader3.FormatLogger("Debug", "Corkboard", exception.ToString());
            return null;
        }
    }
}