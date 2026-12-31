using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace AutoDeposit;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        Settings.Init(Config);

        new AddInventoryButtonsPatch().Enable();
        new AddTransferButtonPatch().Enable();
    }
}
