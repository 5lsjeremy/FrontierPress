#nullable enable

using System;
using FrontierPress.World;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Services and authoritative world surfaces available during hydration.
    /// </summary>
    public sealed class FrontierHydrationContext
    {
        public FrontierHydrationContext(
            IFrontierWorldRuntime world)
        {
            World =
                world
                ?? throw new ArgumentNullException(
                    nameof(world));
        }

        public IFrontierWorldRuntime World { get; }
    }
}
