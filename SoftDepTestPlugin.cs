using BepInEx;
using BepInEx.Bootstrap;
using System.Linq;

namespace SoftDepTest;

// This class will always be loaded, so shouldn't know about any types that need benchwarp available
[BepInDependency("io.github.benchwarp", BepInDependency.DependencyFlags.SoftDependency)]
[BepInAutoPlugin(id: "io.github.flibber-hk.softdeptest")]
public partial class SoftDepTestPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) is loading");

        if (Chainloader.PluginInfos.Any(pair => pair.Key == "io.github.benchwarp"))
        {
            Logger.LogInfo("Benchwarp available");
            IntermediateClass.Activate();
        }
        else
        {
            // IntermediateClass.Activate();
        }

        PlayerData.CreateNewSingleton(false);

        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
