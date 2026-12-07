using BepInEx.Configuration;

namespace JSONLoader3.Subperipheral.JSONLoaderConfiguration;

/// <summary>
/// This class handles the defining of Configuration relevant to the JSONLoaders and CSVLoaders.
/// </summary>
public class DefineConfiguration
{
    /// <summary>
    /// This config determines the paths for JSON Based Loading in JSONLoader3+.
    /// </summary>
    public static ConfigEntry<string> JSONLoadingPaths;
    /// <summary>
    /// This config determines the paths for CSV Based Loading in CSVLoader.
    /// </summary>
    public static ConfigEntry<string> CSVLoadingPaths;
    /// <summary>
    /// This config determines where JSON Schemas will be saved to on boot.
    /// </summary>
    public static ConfigEntry<string> SchemaSavePath;
    /// <summary>
    /// This config determines where OLD Json API Cache will be saved to on boot.
    /// </summary>
    public static ConfigEntry<string> OLDJsonAPICachePath;
    /// <summary>
    /// This config determines where NEW Json API Cache will be saved to on boot.
    /// </summary>
    public static ConfigEntry<string> NEWJsonAPICachePath;
    /// <summary>
    /// This config determines whether DebugLogging is enabled by the user or not.
    /// </summary>
    public static ConfigEntry<bool> ShowDebugLogging;
    /// <summary>
    /// This config determines whether VerboseLogging is enabled by the user or not.
    /// </summary>
    public static ConfigEntry<bool> ShowVerboseLogging;
    /// <summary>
    /// This config determines whether AdditionalInformation is enabled by the user or not.
    /// </summary>
    public static ConfigEntry<bool> ShowAdditionalInformation;
    /// <summary>
    /// This config determines whether Linting Summary Information is enabled by the user or not.
    /// </summary>
    public static ConfigEntry<bool> ShowSummary;
    /// <summary>
    /// This config determines whether Linting Will output errors for Validation Path under Any Of's is enabled by the user or not.
    /// </summary>
    public static ConfigEntry<bool> HideValidationAnyOfErrors;
    /// <summary>
    /// Toggles Global Recursiveness from the Plugin Level.
    /// </summary>
    public static ConfigEntry<bool> toggleRecursiveOnPlugin;
    /// <summary>
    /// Determines whether JSONLoader API Integration Tests should be performed.
    /// </summary>
    public static ConfigEntry<bool> RunAPITests;
    /// <summary>
    /// The ConfigFile Variable referenced throughout this class.
    /// </summary>
    private static ConfigFile configFile;
    
    /// <summary>
    /// This function defines all of our Configurations into the Config associated with the API.
    /// </summary>
    /// <param name="config">(Arbitrary but represents this mods ConfigFile.)</param>
    public static void DefineConfigs(ConfigFile config)
    {
        configFile = config;
        
        JSONLoadingPaths = configFile.Bind("Configuration", "JSON Loading Origination Path", "Scripts, Plugins/Scripts, Cards, Plugins/Cards", "These paths are case insensitive, and determine where JSON Scripts may be sourced from in order to load. If your a mod maker shipping mods, make a 'plugins' folder in your mods folder, and put a folder in there called 'scripts' or 'cards', this is where your JSON scripts should reside. If you need another path, you can override this value with your mod, we'll provide a system for you to do so.");
        CSVLoadingPaths = configFile.Bind("Configuration", "CSV Loading Origination Path", "Sheets, Plugins/Sheets", "These paths are case insensitive, and determine where CSV Sheets may be sourced from in order to load. If your a mod maker shipping mods, make a 'plugins' folder in your mods folder, and put a folder in there called 'sheets', this is where your CSV Sheets should reside. If you need another path, you can override this value with your mod, we'll provide a system for you to do so.");
        SchemaSavePath = configFile.Bind("Configuration", "Schema Save Path", "/Schemas", "This determines where JSON Schemas will be saved to as we create them, this path will be localized to the DLL's folder. You can use '../' to mean go up a folder.");
        OLDJsonAPICachePath = configFile.Bind("Configuration", "OLD Json API Cache Path", "/Cache/Old", "This determines where Mod's using the OLD JSONLoader API will store their cache to.");
        NEWJsonAPICachePath = configFile.Bind("Configuration", "NEW Json API Cache Path", "/Cache/New", "This determines where Mod's using the NEW JSONLoader API will store their cache to.");
        JSONLoader3.FormatLogger("info", "Configuration","Finished adding configuration for the Loading Paths associated with this mod.");
        ShowDebugLogging = configFile.Bind("Logging", "Show Debug Logging", false, "While this value is set to true, this API will show what is happening when its happening.");
        ShowVerboseLogging = configFile.Bind("Logging", "Show Verbose Logging", false, "While this value is set to true, this API will output the Verbose building of your JSONs/CSVs.");
        ShowAdditionalInformation = configFile.Bind("Logging", "Show Additional Information", false, "While this value is set to true, this API will show a more in depth lense as to what went wrong, and try to help explain why its wrong with links to references.");
        ShowSummary = configFile.Bind("Logging", "Show Summary Information", false, "While this value is set to true, this API will show the Summary for each property being verified by the Linter and some Additional Debug Information.");
        HideValidationAnyOfErrors = configFile.Bind("Logging", "Hide AnyOf Validation Errors", true, "When this is true the Linter will not output all errors occuring during Validating an AnyOf, namely, all Validator Paths that may error, meaning its not necessarily an error. Setting this to false is useful when all ValidationPaths for a property have failed.");
        JSONLoader3.FormatLogger("info", "Configuration","Finished adding configuration for the Logging associated with this mod.");
        toggleRecursiveOnPlugin = configFile.Bind("Compatibility", "Recursively Scan At Plugin Level", false, "While this value is set to true, this API will recursively scan for JSONs and CSVs from the Plugins level, rather than the set folders. This is defaulted to false for the purposes of keeping Load Times fast, but if you have a mod that isn't structured for this toggle this setting to true.");
        JSONLoader3.FormatLogger("info", "Configuration","Finished adding configuration for the Compatibility associated with this mod.");
        RunAPITests = config.Bind("Testing", "Run API Tests", false, "Whether to perform JSONLoader API Integration Tests through the JSONLoader Shell during Startup.");
        JSONLoader3.FormatLogger("info", "Configuration","Finished adding configuration for the Testing associated with this mod.");
    }
}