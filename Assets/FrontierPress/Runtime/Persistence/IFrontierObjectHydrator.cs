#nullable enable

using FrontierPress.Model;
using FrontierPress.World;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Reconstructs one supported logical object family from persisted data.
    ///
    /// Hydrators create logical world objects only. They do not instantiate
    /// Unity GameObjects or prefabs.
    /// </summary>
    public interface IFrontierObjectHydrator
    {
        bool CanHydrate(
            FrontierObjectSnapshot snapshot);

        IFrontierObject Hydrate(
            FrontierHydrationContext context,
            FrontierObjectSnapshot snapshot);
    }
}
