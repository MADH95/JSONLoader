using System;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using Cecil_Libraries.ANSI_Utils.Lists;
using Cecil_Libraries.ANSI_Utils.Objects;
using DiskCardGame;
using HarmonyLib;
using JSONLoader3.Peripheral.FILE_Loader;
using JSONLoader3.Subperipheral.Hotkeys;
using JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using JSONLoader3.Subperipheral.JSONLoaderStartupPhase;
using JSONLoader3.Subperipheral.ReloadUtils;
using UnityEngine;
using UnityEngine.LowLevel;
using Color = Cecil_Libraries.ANSI_Utils.Objects.Color;

namespace JSONLoader3
{
    /// <summary>
    /// This class is the Origin Point of the JSONLoader3 and CSVLoader API's.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("cyantist.inscryption.api", BepInDependency.DependencyFlags.HardDependency)]
    public class JSONLoader3 : BaseUnityPlugin
    {
        /// <summary>
        /// This is the PluginGuid for the API, it will be hardcoded to this, if anything changes it will be addressed in the Changelog so you can fix any C# Dependencies you have upon it.
        /// </summary>
        public const string PluginGuid = "Chaosyr.MADH95.Inscryption.JSON.CSVLoader";
        /// <summary>
        /// This is the PluginName for the API, note it may change over time.
        /// </summary>
        public const string PluginName = "JSON_and_CSV_Loader";
        /// <summary>
        /// This resembles the Version of the API, when this is updated make sure to update the value.
        /// </summary>
        public const string PluginVersion = "3.0.0.00002000";
        // Major, Minor, Patch - Nightly - Major (00), Minor (00), Patch (05), the (0) between indicate dash separators.

        /// <summary>
        /// This color is associated with the Error Logging Level.
        /// </summary>
        private static Color Error = new Color("Doubleline", "Red", highIntensity: true);
        /// <summary>
        /// This color is associated with the Warning Logging Level.
        /// </summary>
        private static Color Warning = new Color("Underlined", "Yellow", highIntensity: true);
        /// <summary>
        /// This color is associated with the Information Logging Level.
        /// </summary>
        private static Color256 Information = new Color256("Bold", 230);
        /// <summary>
        /// This color is associated with the Verbose Logging Level.
        /// </summary>
        private static Color256 Verbose = new Color256("Overlined", 248);
        /// <summary>
        /// This color is associated with the Debug Logging Level.
        /// </summary>
        private static Color256 Debug = new Color256("Dulled", 248);
        /// <summary>
        /// This color is associated with the AdditionalInformation Logging Level.
        /// </summary>
        private static Color256 AdditionalInformation = new Color256("Italic", 228);
        /// <summary>
        /// This color is associated with the SummaryInformation Logging Level.
        /// </summary>
        private static Color256 SummaryInformation = new Color256("Framed", 219);
        
        private static ManualLogSource BepInExLogger;
        private static bool StartupCompleted = false;

        /// <summary>
        /// Sets up some of the API including making our Startup Phase.
        /// </summary>
        public void Awake()
        {
            BepInExLogger = Logger;
            DefineConfiguration.DefineConfigs(Config);
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Creating JSONLoader3 and CSVLoader Configuration");
            HotkeyHelper.Instantiate();
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Inserting Keys to HotkeyHelper");
            HotkeyInserter.RegisterConfigConverter();
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Registering our Hotkey Configuration Type.");
            ReloadableHotkey.InsertReloadableHotkey(Config);
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Registering our Reload Keybind.");
            Subperipheral.JSONLoaderAPI.JSONLoaderV1Support.CardAPI.InsertHandlers();
            Subperipheral.JSONLoaderAPI.JSONLoaderV2Support.CardAPI.InsertHandlers();
            Subperipheral.JSONLoaderAPI.JSONLoaderV2Support.StarterDeckAPI.InsertHandlers();
            Subperipheral.JSONLoaderAPI.JSONLoaderV2Support.TribeAPI.InsertHandlers();
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Initializing JSONLoader API.");
            Cacher.ClearCache(DefineConfiguration.OLDJsonAPICachePath.Value);
            Cacher.ClearCache(DefineConfiguration.NEWJsonAPICachePath.Value);
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Cleaning JSONLoader API Cache.");
            FormatLogger("Info", "JSONLoaderShell", $"Note you will see a new cache folder for the OLD API located at: {Cacher.ResolveCacheDirectory(DefineConfiguration.OLDJsonAPICachePath.Value)}");
            FormatLogger("Info", "JSONLoaderShell", $"Note you will see a new cache folder for the NEW API located at: {Cacher.ResolveCacheDirectory(DefineConfiguration.NEWJsonAPICachePath.Value)}");
            AddJSONLoaderStartupPhase.OnStartupPhaseExecuted = JSONLoaderStartupPhase;
            AddJSONLoaderStartupPhase.Install();
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader", "Finished Installing custom Startup Phase.");
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader", $"If you find the errors unhelpful, toggle on AdditionalInformation in: {Config.ConfigFilePath}");
        }
        
        /// <summary>
        /// This serves as the Starting Point for the entire API, whatever is put here will be done first and foremost in startup.
        /// </summary>
        public void JSONLoaderStartupPhase()
        {
            FindFiles.FindFilesToLoad();
            LoadFiles.LoadFoundFiles();
            foreach (CardInfo info in Cores.JSONLoaderV1Support.Utilities.CardUtils.allJLDRCardsPublic)
            {
                FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader",$"Successfully Loaded JSONLoaderV1 {typeof(Cores.JSONLoaderV1Support.Schemas.Card).Name}: {info.name}");
            }
            foreach (CardInfo info in Cores.JSONLoaderV2Support.Utilities.CardUtils.allJLDR2CardsPublic)
            {
                FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader",$"Successfully Loaded JSONLoaderV2 {typeof(Cores.JSONLoaderV2Support.Schemas.Card).Name}: {info.name}");
            }
            FormatLogger("info", "Initialization for JSONLoader3 and CSVLoader","Finished Loading JSONLoader, JSONLoader2, JSONLoader3 and CSVLoader.");
            StartupCompleted = true;
        }
        
        /// <summary>
        /// Handles the Updating of JSONLoader's Runtime Systems.
        /// </summary>
        public void Update()
        {
            if (!StartupCompleted)
                return;

            HotkeyExecutor.ExecuteHotkeys();
        }

        /// <summary>
        /// This is a nifty function which will help automate and keep tidy our Logging System across our API. Below defines all of the levels, and what Message and Source reference.
        /// </summary>
        /// <param name="level">The following are all of the levels in which apply to our Logger.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Level</term>
        ///             <description>What It Is Meant For</description>
        ///         </listheader>
        ///         <item>
        ///             <term>Error</term>
        ///             <description>This is meant for any Errors in which this API may spit out.</description>
        ///         </item>
        ///         <item>
        ///             <term>Warning</term>
        ///             <description>This is meant for any Warnings in which this API may spit out (something that isn't quite right, but may still work).</description>
        ///         </item>
        ///         <item>
        ///             <term>Information (Info)</term>
        ///             <description>This is meant for any General Details in which this API may spit out.</description>
        ///         </item>
        ///         <item>
        ///             <term>AdditionalInformation (AdditionalInfo)</term>
        ///             <description>This is meant for any Additional Details in which this API may spit out.</description>
        ///         </item>
        ///         <item>
        ///             <term>Debug</term>
        ///             <description>This is meant for any Details in which this API usually would keep BTS but may spit out.</description>
        ///         </item>
        ///         <item>
        ///             <term>Summary</term>
        ///             <description>This is used Exclusively by the Linter to Output Schema Property Descriptions.</description>
        ///         </item>
        ///         <item>
        ///             <term>Verbose</term>
        ///             <description>This is meant for showing exactly what a card is being defined with in Live Logging.</description>
        ///         </item>
        ///     </list>
        /// </param>
        /// <param name="message">This is the message in which is to be spit out.</param>
        /// <param name="source">This is where the message came from, so we can indentify the stemming point of the error.</param>
        /// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
        public static void FormatLogger(string level, string source, string message)
        {
            if (level.ToLower() == "error")
            {
                Console.WriteLine(Error.Format() + $"[({source}) Error]: " + message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Error, "Error", source, message);
            } else if (level.ToLower() == "warning")
            {
                Console.WriteLine(Warning.Format() + $"[({source}) Warning]: "+ message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Warning, "Warning", source, message);
            } else if (level.ToLower() == "info" || level.ToLower() == "information")
            {
                Console.WriteLine(Information.Format() + $"[({source}) Information]: "+ message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Info, "Information", source, message);
            } else if (level.ToLower() == "debug" && DefineConfiguration.ShowDebugLogging.Value)
            {
                Console.WriteLine(Debug.Format() + $"[({source}) Debug]: "+ message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Debug, "Debug", source, message);
            } else if ((level.ToLower() == "additionalinfo" || level.ToLower() == "additionalinformation") && DefineConfiguration.ShowAdditionalInformation.Value)
            {
                Console.WriteLine(AdditionalInformation.Format() + $"[({source}) Additional Information]: "+ message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Message, "Additional Information", source, message);
            } else if (level.ToLower() == "summary" && DefineConfiguration.ShowSummary.Value)
            {
                Console.WriteLine(SummaryInformation.Format() + $"[({source}) Summary Information]: "+ message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Message, "Summary Information", source, message);
            } else if (level.ToLower() == "verbose" && DefineConfiguration.ShowVerboseLogging.Value)
            {
                Console.WriteLine(Verbose.Format() + $"[({source}) Verbose Logging]: "+ message + ANSICodeLists.ResetColor);
                LogToBepInExFile(LogLevel.Message, "Verbose Logging", source, message);
            }
        }

        private static void LogToBepInExFile(LogLevel level, string displayLevel, string source, string message)
        {
            ManualLogSource logSource = new ManualLogSource(JSONLoader3.PluginGuid);

            LogEventArgs logEvent = new LogEventArgs(
                $"[({source}) {displayLevel}]: {message}",
                level,
                logSource
            );

            foreach (ILogListener listener in BepInEx.Logging.Logger.Listeners)
            {
                if (listener is DiskLogListener)
                {
                    listener.LogEvent(typeof(JSONLoader3), logEvent);
                }
            }
        }
    }
}