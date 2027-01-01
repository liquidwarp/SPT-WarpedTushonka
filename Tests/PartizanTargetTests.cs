using EFT;
using Liquidwarp.WarpedTushonka.Client;
using NUnit.Framework;

// Compile the client selector against a small roster without starting Unity.
namespace EFT
{
    internal record GameWorld(List<Player?> AllAlivePlayersList);
    internal record Player(bool IsAI, Profile? Profile);
    internal record Profile(ProfileInfo Info);
    internal record ProfileInfo(EPlayerSide Side, ProfileSettings? Settings);
    internal record ProfileSettings(WildSpawnType Role);
    internal enum EPlayerSide { Bear, Usec, Savage }
    internal enum WildSpawnType { pmcBEAR, pmcUSEC, assault, pmcBot }
}

namespace Liquidwarp.WarpedTushonka.Tests
{
    [TestFixture]
    public class PartizanTargetTests
    {
        private static Player Human(EPlayerSide side) => new(false, new(new(side, null)));
        private static Player Bot(EPlayerSide side, WildSpawnType role) => new(true, new(new(side, new(role))));

        [Test]
        public void NoBotPmcKeepsEftsPosition()
        {
            var world = new GameWorld([
                Human(EPlayerSide.Bear), Human(EPlayerSide.Usec), Human(EPlayerSide.Savage),
                Bot(EPlayerSide.Savage, WildSpawnType.assault), Bot(EPlayerSide.Usec, WildSpawnType.pmcBot)
            ]);
            Assert.That(PartizanTargets.SelectTarget(world, new Random(1)), Is.Null);
        }

        [Test]
        public void OnlyBotPmcCanBeSelectedInAScavRaid()
        {
            var bot = Bot(EPlayerSide.Bear, WildSpawnType.pmcBEAR);
            var world = new GameWorld([null, new Player(true, null), Human(EPlayerSide.Savage), bot]);
            Assert.That(PartizanTargets.SelectTarget(world, new Draws()), Is.SameAs(bot));
        }

        [Test]
        public void EveryPmcHasEqualOddsEvenWhenABotEnteredFirst()
        {
            var bear = Bot(EPlayerSide.Bear, WildSpawnType.pmcBEAR);
            var usec = Bot(EPlayerSide.Usec, WildSpawnType.pmcUSEC);
            var world = new GameWorld([
                bear, Human(EPlayerSide.Savage), Human(EPlayerSide.Usec),
                Bot(EPlayerSide.Savage, WildSpawnType.assault), usec, Human(EPlayerSide.Bear)
            ]);

            // Exhaust all 2 × 3 × 4 equally likely draws instead of checking a random sample.
            var counts = new int[world.AllAlivePlayersList.Count];
            for (var second = 0; second < 2; second++)
            for (var third = 0; third < 3; third++)
            for (var fourth = 0; fourth < 4; fourth++)
            {
                var pick = PartizanTargets.SelectTarget(world, new Draws(second, third, fourth));
                Assert.That(pick, Is.Not.Null);
                counts[world.AllAlivePlayersList.IndexOf(pick)]++;
            }
            Assert.That(counts, Is.EqualTo(new[] { 6, 0, 6, 0, 6, 6 }));
        }

        private sealed class Draws(params int[] draws) : Random
        {
            private int _index;

            public override int Next(int maxValue)
            {
                Assert.That(maxValue, Is.EqualTo(_index + 2));
                return draws[_index++];
            }
        }
    }
}
