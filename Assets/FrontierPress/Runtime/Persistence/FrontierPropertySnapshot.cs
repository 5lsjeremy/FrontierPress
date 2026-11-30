#nullable enable

using System;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Serializable representation of one persisted property value.
    ///
    /// Runtime dictionaries are converted into lists of these records.
    /// </summary>
    [Serializable]
    public sealed class FrontierPropertySnapshot
    {
        public string Name =
            string.Empty;

        public FrontierSnapshotValueKind Kind =
            FrontierSnapshotValueKind.Null;

        public string StringValue =
            string.Empty;

        public bool BooleanValue;

        public long Int64Value;

        public double DoubleValue;
    }
}
