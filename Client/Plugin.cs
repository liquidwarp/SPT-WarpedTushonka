using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;

namespace Liquidwarp.WarpedTushonka.Client;

[BepInPlugin(MyModInfo.MOD_GUID, MyModInfo.MOD_NAME, MyModInfo.MOD_VERSION)]
[BepInDependency("com.sptushonka.custom", MyModInfo.CLIENT_SPT_VERSION)]
public class Plugin : BasePlugin
{
    internal static ConfigEntry<bool> PartizanNearBotPmcs { get; private set; } = null!;

    public override void Load()
    {
        PartizanNearBotPmcs = Config.Bind("Raids", "Partizan near bot PMCs", true,
            "Give every living human and bot PMC an equal chance to have Partizan spawn nearby.");
        new PatchManager(this, autoPatch: true).EnablePatches();
    }
}
