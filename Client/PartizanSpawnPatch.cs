using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace Liquidwarp.WarpedTushonka.Client;

public sealed class PartizanSpawnPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(BossSpawnScenario), nameof(BossSpawnScenario.ActivateWave), [typeof(BossLocationSpawn)]);

    // OnPlayerEnter sometimes uses the entrant directly and sometimes calls PlayerWithWorstKarma.
    // Both paths have set PerfectPos by activation. Leave the trigger and visited players to EFT.
    [PatchPrefix]
    public static void Prefix(BossLocationSpawn wave)
    {
        if (wave is not { BossType: WildSpawnType.bossPartisan, ShallSpawn: true, Activated: false }
            || !Plugin.PartizanNearBotPmcs.Value || wave.TriggerId != "PARTISAN_TRIGGER"
            || !wave.PerfectPos.HasValue) return;

        var world = Singleton<GameWorld>.Instance;
        if (world == null) return;

        var selected = PartizanTargets.SelectTarget(world, System.Random.Shared);
        if (selected == null) return;

        // Match AIPlaceLogicPartisan.RndCoord on both horizontal axes.
        var position = selected.Position + MyExtensions.RandomHorizontalSing(35f, 50f);
        wave.PerfectPos = new Il2CppSystem.Nullable<Vector3>(position);
    }
}
