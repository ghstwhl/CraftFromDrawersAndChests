using System;

namespace CraftFromDrawersAndChests.Logic
{
    /// <summary>
    /// The predicate that decides whether a vanilla <c>Container</c> joins the mod's raw trackable set.
    /// Pure, so the rule that admitted or rejected a container can be tested without a game.
    /// <para>
    /// <b>Why it changed in 2.2.2.</b> This was CraftFromContainers' verbatim predicate: a container was
    /// tracked when its GameObject name began <c>piece_</c> or <c>Container</c>, or when its ZDO carried a
    /// non-zero <c>creator</c>. MagicMike-CoreWoodExtras names its prefabs <c>mm_corewood_chest_public</c>,
    /// <c>mm_corewood_stackable_chest</c>, <c>mm_barrel_01</c> and so on, with a vanilla <c>Container</c> and
    /// <c>Piece</c> on the same object — so both tests failed and three placed chests full of SealBlubber were
    /// invisible to the crafting panel while a plain wooden chest worked (reported 2026-11-30, log evidence:
    /// the tracked set held only <c>piece_chest_blackmetal</c>, <c>piece_chest_grausten</c> and
    /// <c>piece_chest_wood</c> for the whole session).
    /// </para>
    /// <para>
    /// A container inside a built <c>Piece</c> is a storage piece whatever it is called, and
    /// <c>Eligibility</c> already refuses anything that is not inside one — so admitting it here cannot open
    /// the pull to loose containers.
    /// </para>
    /// </summary>
    public static class StorageTrackingRules
    {
        /// <summary>The prefixes CraftFromContainers' predicate accepted (a built piece, or a mod-named container).</summary>
        private const string BuiltPiecePrefix = "piece_";

        /// <summary>Second accepted prefix: a bare <c>Container</c> object.</summary>
        private const string ContainerNamePrefix = "Container";

        /// <summary>
        /// Whether a container may join the tracked set. The inventory and the ZDO are hard requirements — a
        /// container that early-returned from <c>Awake</c> has neither.
        /// </summary>
        /// <param name="hasInventory">The container exposes an inventory.</param>
        /// <param name="hasZdo">The container's <c>ZNetView</c> has a ZDO.</param>
        /// <param name="objectName">The container's <c>gameObject.name</c>; may be null.</param>
        /// <param name="hasCreator">The ZDO's <c>creator</c> is non-zero, i.e. a player placed it.</param>
        /// <param name="insidePiece">The container is part of a built <c>Piece</c>.</param>
        public static bool ShouldTrack(
            bool hasInventory, bool hasZdo, string objectName, bool hasCreator, bool insidePiece)
        {
            if (!hasInventory || !hasZdo)
                return false;

            return HasBuiltOrModName(objectName) || hasCreator || insidePiece;
        }

        /// <summary>
        /// The original name test, kept as its own step so the divergence from CraftFromContainers is visible in
        /// one place: a built vanilla piece (<c>piece_chest_wood(Clone)</c>) or a mod-named container
        /// (<c>Container</c>).
        /// </summary>
        public static bool HasBuiltOrModName(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
                return false;

            return objectName.StartsWith(BuiltPiecePrefix, StringComparison.Ordinal)
                || objectName.StartsWith(ContainerNamePrefix, StringComparison.Ordinal);
        }
    }
}
