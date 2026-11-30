#nullable enable

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Describes how an object represented in a world snapshot returns
    /// to the living world.
    /// </summary>
    public enum FrontierPersistenceKind
    {
        LivingObject = 0,

        /// <summary>
        /// The snapshot stores a stable reference to an authored asset.
        /// Hydration resolves the asset rather than reconstructing it.
        /// </summary>
        AuthoredAsset = 1
    }
}
