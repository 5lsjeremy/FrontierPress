#nullable enable

using FrontierPress.Processing;

namespace FrontierPress.World
{
    /// <summary>
    /// Persistent world-level service boundary.
    ///
    /// Chapters consume this surface. They do not own or dispose
    /// the shared processing runtime or world registry.
    /// </summary>
    public interface IFrontierWorldRuntime
    {
        bool IsReady { get; }

        IFrontierObjectRegistry Objects { get; }

        IConsumerProcessingService Processing { get; }

        int TimelineMomentCount { get; }

        int EpochTimelineCount { get; }
    }
}
