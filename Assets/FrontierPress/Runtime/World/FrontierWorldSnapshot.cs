#nullable enable

using System;
using System.Collections.Generic;
using FrontierPress.Persistence;

namespace FrontierPress.World
{
    /// <summary>
    /// Serializable persistence envelope for one logical FrontierPress world.
    ///
    /// Unity presentation objects are intentionally excluded. Prefab-backed
    /// GameObjects can be created after the logical world has been hydrated.
    /// </summary>
    [Serializable]
    public sealed class FrontierWorldSnapshot
    {
        public const int CurrentVersion =
            1;

        public int Version =
            CurrentVersion;

        public string WorldId =
            string.Empty;

        public string CapturedAtUtc =
            string.Empty;

        public List<FrontierObjectSnapshot> Objects =
            new List<FrontierObjectSnapshot>();
    }

    /// <summary>
    /// Serializable identity and reconstruction record for one logical
    /// FrontierPress object.
    /// </summary>
    [Serializable]
    public sealed class FrontierObjectSnapshot
    {
        public string Id =
            string.Empty;

        public string Slug =
            string.Empty;

        public int PrimaryType;

        public List<int> Types =
            new List<int>();

        public string Status =
            string.Empty;

        /// <summary>
        /// Stable key used to choose an object hydrator or authored asset.
        /// Examples: bartender-source, stable-keeper-source, policy asset key.
        /// </summary>
        public string MaterializationKey =
            string.Empty;

        /// <summary>
        /// Stable, QSL-safe consumer alias.
        ///
        /// This is deliberately separate from Slug because world slugs may
        /// contain punctuation that is not valid QSL identifier syntax.
        /// </summary>
        public string BindingName =
            string.Empty;

        public FrontierPersistenceKind PersistenceKind =
            FrontierPersistenceKind.LivingObject;

        /// <summary>
        /// Persisted consumer-owned native state required to reconstruct
        /// the logical object.
        /// </summary>
        public List<FrontierPropertySnapshot> NativeProperties =
            new List<FrontierPropertySnapshot>();

        /// <summary>
        /// Runtime vocabulary restored through the existing Resonance
        /// state-attachment route after object registration and binding.
        /// </summary>
        public List<FrontierPropertySnapshot> AttachedProperties =
            new List<FrontierPropertySnapshot>();

        /// <summary>
        /// Stable policy slugs. Authored policy assets are resolved rather
        /// than duplicated into save data.
        /// </summary>
        public List<string> PolicySlugs =
            new List<string>();

        /// <summary>
        /// Optional stable presentation key used later to resolve a prefab.
        /// Presentation is downstream from logical world hydration.
        /// </summary>
        public string PresentationKey =
            string.Empty;
    }
}
