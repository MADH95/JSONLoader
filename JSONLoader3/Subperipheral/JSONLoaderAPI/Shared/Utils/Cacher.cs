using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using System;
using System.Linq;
using JSONLoader3.Peripheral.FILE_Loader;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;

/// <summary>
/// A shared handler for handling cache.
/// </summary>
public class Cacher
{
    /// <summary>
    /// Counter used to ensure files keep unique names.
    /// </summary>
    private static int counter = 0;
    private static readonly Dictionary<string, (string pluginOrigin, int sequence)> cachedFileOrigins = new();
    
    /// <summary>
    /// Caches the JSON File.
    /// </summary>
    /// <param name="JSON">The List of String resembling the JSON.</param>
    /// <param name="caller">The calling Assembly.</param>
    /// <param name="cachedDirectory">The Cache Directory to put the cache into.</param>
    /// <param name="LoaderName">The LoaderName for the given Loader.</param>
    /// <param name="fileExtension">The extension of the file.</param>
    /// <typeparam name="T">The type of the JSON.</typeparam>
    /// <returns>The path to the JSON File.</returns>
    public static string CacheJSON<T>(List<string> JSON, Assembly caller, string cachedDirectory, string LoaderName, string fileExtension)
    {
        string directory = Path.Combine(ResolveCacheDirectory(cachedDirectory), caller.GetName().Name, LoaderName, typeof(T).Name);
        Directory.CreateDirectory(directory);

        if (!fileExtension.StartsWith(".") && !fileExtension.StartsWith("_")) fileExtension = "." + fileExtension;

        int sequence = Interlocked.Increment(ref counter);

        string file = Path.GetFullPath(Path.Combine(directory, caller.GetName().Name + $"_{sequence}" + fileExtension));

        File.WriteAllLines(file, JSON);

        string extension = Path.GetExtension(file);

        if (string.Equals(extension, ".jldr", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".jldr2", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".jldr3", StringComparison.OrdinalIgnoreCase))
        {
            cachedFileOrigins[file] = (Path.GetDirectoryName(caller.Location), sequence);
        }

        return file;
    }

    /// <summary>
    /// Clears the Cache folder.
    /// </summary>
    /// <param name="cachedDirectory">The cache directory to be cleared.</param>
    public static void ClearCache(string cachedDirectory)
    {
        cachedDirectory = ResolveCacheDirectory(cachedDirectory);

        if (Directory.Exists(cachedDirectory))
            Directory.Delete(cachedDirectory, true);

        Directory.CreateDirectory(cachedDirectory);
        string directoryPrefix = cachedDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

        foreach (string file in new List<string>(cachedFileOrigins.Keys))
        {
            if (file.StartsWith(directoryPrefix, StringComparison.Ordinal)) cachedFileOrigins.Remove(file);
        }
    }
    
    internal static string ResolveCacheDirectory(string cachedDirectory)
    {
        cachedDirectory = cachedDirectory.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);

        if (string.IsNullOrWhiteSpace(cachedDirectory))
            throw new ArgumentException("No Valid Cache Directory was provided.");

        return Path.GetFullPath(Path.Combine(FindFiles.DLLPath, cachedDirectory));
    }
    
    internal static bool TryGetPluginOrigin(string file, out string pluginOrigin)
    {
        if (cachedFileOrigins.TryGetValue(Path.GetFullPath(file), out var entry))
        {
            pluginOrigin = entry.pluginOrigin;
            return true;
        }

        pluginOrigin = null;
        return false;
    }

    internal static List<KeyValuePair<string, string>> GetCachedJSONFiles()
    {
        return cachedFileOrigins.OrderBy(x => x.Value.sequence).Select(x => new KeyValuePair<string, string>(x.Key, x.Value.pluginOrigin)).ToList();
    }
}