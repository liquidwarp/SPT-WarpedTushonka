using System;
using EFT;

namespace Liquidwarp.WarpedTushonka.Client;

internal static class PartizanTargets
{
    public static Player? SelectTarget(GameWorld world, Random random)
    {
        var players = world.AllAlivePlayersList;
        if (players == null) return null;

        Player? selected = null;
        var hasBotPmc = false;
        var eligible = 0;
        for (int i = 0, count = players.Count; i < count; i++)
        {
            var player = players[i];
            if (player == null || player.Profile?.Info is not { } info) continue;

            if (player.IsAI)
            {
                if (info.Settings?.Role is not (WildSpawnType.pmcBEAR or WildSpawnType.pmcUSEC)) continue;
                hasBotPmc = true;
            }
            else if (info.Side is not (EPlayerSide.Bear or EPlayerSide.Usec)) continue;

            // Each PMC gets one chance, even when EFT already picked that PMC as the trigger.
            eligible++;
            if (eligible == 1 || random.Next(eligible) == 0) selected = player;
        }

        return hasBotPmc ? selected : null;
    }
}
