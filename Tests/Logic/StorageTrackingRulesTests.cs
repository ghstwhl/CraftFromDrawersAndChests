using CraftFromDrawersAndChests.Logic;
using NUnit.Framework;

namespace CraftFromDrawersAndChests.Tests.Logic
{
    /// <summary>
    /// Pins the tracking predicate that admitted a container to the mod's storage set. The 2.2.2 row is the
    /// regression: a CoreWoodExtras chest (<c>mm_corewood_chest_public</c>, vanilla <c>Container</c> inside a
    /// built <c>Piece</c>) was rejected by the name/creator test and stayed invisible to crafting.
    /// </summary>
    [TestFixture]
    public class StorageTrackingRulesTests
    {
        [Test]
        public void AVanillaBuiltChestIsTracked()
        {
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: true, hasZdo: true, objectName: "piece_chest_wood(Clone)",
                    hasCreator: false, insidePiece: true),
                Is.True);
        }

        [Test]
        public void AModNamedContainerIsTracked()
        {
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: true, hasZdo: true, objectName: "Container",
                    hasCreator: false, insidePiece: false),
                Is.True);
        }

        [Test]
        public void AForeignNamedChestInsideABuiltPieceIsTracked()
        {
            // The 2.2.2 fix. CoreWoodExtras names its chests mm_* and never sets a creator on them.
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: true, hasZdo: true, objectName: "mm_corewood_chest_public(Clone)",
                    hasCreator: false, insidePiece: true),
                Is.True);
        }

        [Test]
        public void APlacedContainerWithACreatorIsTrackedEvenWithoutTheNameConvention()
        {
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: true, hasZdo: true, objectName: "mm_barrel_01(Clone)",
                    hasCreator: true, insidePiece: false),
                Is.True);
        }

        [Test]
        public void ALooseForeignContainerIsStillRejected()
        {
            // Not inside a piece, no creator, no recognised name: a dynamic spawn, not storage.
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: true, hasZdo: true, objectName: "mm_barrel_01(Clone)",
                    hasCreator: false, insidePiece: false),
                Is.False);
        }

        [Test]
        public void AContainerWithNoInventoryIsRejected()
        {
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: false, hasZdo: true, objectName: "piece_chest_wood(Clone)",
                    hasCreator: true, insidePiece: true),
                Is.False);
        }

        [Test]
        public void AContainerWithNoZdoIsRejected()
        {
            Assert.That(
                StorageTrackingRules.ShouldTrack(
                    hasInventory: true, hasZdo: false, objectName: "piece_chest_wood(Clone)",
                    hasCreator: true, insidePiece: true),
                Is.False);
        }
    }
}
