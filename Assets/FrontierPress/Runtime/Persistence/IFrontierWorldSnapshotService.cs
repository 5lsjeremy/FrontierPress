#nullable enable

using FrontierPress.World;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Captures and hydrates the logical FrontierPress world.
    ///
    /// File storage, save slots, and Unity presentation are separate.
    /// </summary>
    public interface IFrontierWorldSnapshotService
    {
        FrontierWorldSnapshot Capture(
            IFrontierWorldRuntime world);

        FrontierWorldHydrationResult Hydrate(
            IFrontierWorldRuntime world,
            FrontierWorldSnapshot snapshot);
    }
}
