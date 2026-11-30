#nullable enable

using System.Collections.Generic;
using FrontierPress.Model;

namespace FrontierPress.Persistence
{
    public sealed class FrontierWorldHydrationResult
    {
        public FrontierWorldHydrationResult(
            IReadOnlyList<IFrontierObject> objects)
        {
            Objects =
                objects;
        }

        public IReadOnlyList<IFrontierObject> Objects { get; }

        public int ObjectCount =>
            Objects.Count;
    }
}
