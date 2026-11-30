#nullable enable

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Supported structured values in FrontierPress save snapshots.
    ///
    /// The snapshot format is intentionally explicit rather than depending
    /// on polymorphic object serialization.
    /// </summary>
    public enum FrontierSnapshotValueKind
    {
        Null = 0,
        String = 1,
        Boolean = 2,
        Int64 = 3,
        Double = 4,
        Guid = 5
    }
}
