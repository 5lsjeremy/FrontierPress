#nullable enable

using FrontierPress.Model;
using FrontierPress.World;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Captures persistence data for a supported Frontier object family.
    ///
    /// Adapters are read-only and do not become sources of runtime truth.
    /// </summary>
    public interface IFrontierObjectSnapshotAdapter
    {
        bool CanCapture(
            IFrontierObject value);

        FrontierObjectSnapshot Capture(
            IFrontierWorldRuntime world,
            IFrontierObject value);
    }
}
