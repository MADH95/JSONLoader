using System.Collections;
using System.IO;
using System.Reflection;
using BepInEx;
using JSONLoader.API;
using JSONLoader3.Peripheral.FILE_Loader;
using JSONLoader3.Subperipheral.JSONLoaderConfiguration;
using Nightly = JSONLoader3.JSONLoader3;

namespace JLPlugin
{
    /// <summary>
    /// The Stubbed Plugin.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("cyantist.inscryption.api", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("Chaosyr.MADH95.Inscryption.JSON.CSVLoader", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        /// <summary>
        /// The Plugins GUID
        /// </summary>
        public const string PluginGuid = "MADH.inscryption.JSONLoader";
        /// <summary>
        /// The Plugins Name
        /// </summary>
        public const string PluginName = "JSONLoader";
        /// <summary>
        /// The Plugins Version.
        /// </summary>
        public const string PluginVersion = "3.0.0";

        /// <summary>
        /// A stubbed Awake function thats called during load.
        /// </summary>
        public void Awake()
        {
            Nightly.FormatLogger("Info", "JSONLoaderShell", $"Hey we are writing this to inform you that the OLD JSONLoader will not load while you have Nightly Installed.");
            Nightly.FormatLogger("Info", "JSONLoaderShell", $"However we will still pass OLD API Operations to Nightly through this DLL.");

            if (DefineConfiguration.RunAPITests.Value)
                APITests.RunTests();
        }
        
        public IEnumerator Start()
        {
            if (!DefineConfiguration.RunAPITests.Value)
                yield break;

            while (!APITests.StartupTestsCompleted)
                yield return null;

            yield return null;

            APITests.RunReloadTests();
        }
    }
}
