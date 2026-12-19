using BepInEx.Preloader.Core.Patching;
using System.Globalization;

namespace CrabTemplate;

[PatcherPluginInfo(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public sealed class CrabTemplate : BasePatcher
{
    internal static CrabTemplate Instance { get; private set; }

    public override void Initialize()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        Instance = this;

        Log.LogInfo($"Initialized [{MyPluginInfo.PLUGIN_NAME} {BuildInfo.VERSION}]");
    }
}