#nullable enable

using FrontierPress.Persistence;

namespace FrontierPress.World
{
    /// <summary>
    /// Compatibility name for the logical world snapshot boundary.
    ///
    /// New implementations should normally depend on
    /// IFrontierWorldSnapshotService directly.
    /// </summary>
    public interface IFrontierWorldPersistence :
        IFrontierWorldSnapshotService
    {
    }
}
