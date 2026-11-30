#nullable enable

using System;

namespace FrontierPress.Persistence
{
    public static class FrontierSnapshotValueCodec
    {
        public static FrontierPropertySnapshot Encode(
            string name,
            object? value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Snapshot property name cannot be empty.",
                    nameof(name));
            }

            var snapshot =
                new FrontierPropertySnapshot
                {
                    Name = name.Trim()
                };

            if (value == null)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Null;

                return snapshot;
            }

            if (value is string text)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.String;

                snapshot.StringValue =
                    text;

                return snapshot;
            }

            if (value is bool boolean)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Boolean;

                snapshot.BooleanValue =
                    boolean;

                return snapshot;
            }

            if (value is Guid guid)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Guid;

                snapshot.StringValue =
                    guid.ToString("D");

                return snapshot;
            }

            if (value is double doubleValue)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Double;

                snapshot.DoubleValue =
                    doubleValue;

                return snapshot;
            }

            if (value is float floatValue)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Double;

                snapshot.DoubleValue =
                    floatValue;

                return snapshot;
            }

            if (value is int intValue)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Int64;

                snapshot.Int64Value =
                    intValue;

                return snapshot;
            }

            if (value is long longValue)
            {
                snapshot.Kind =
                    FrontierSnapshotValueKind.Int64;

                snapshot.Int64Value =
                    longValue;

                return snapshot;
            }

            throw new NotSupportedException(
                $"Snapshot value '{name}' has unsupported type " +
                $"'{value.GetType().FullName}'.");
        }

        public static object? Decode(
            FrontierPropertySnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(
                    nameof(snapshot));
            }

            switch (snapshot.Kind)
            {
                case FrontierSnapshotValueKind.Null:
                    return null;

                case FrontierSnapshotValueKind.String:
                    return snapshot.StringValue;

                case FrontierSnapshotValueKind.Boolean:
                    return snapshot.BooleanValue;

                case FrontierSnapshotValueKind.Int64:
                    return snapshot.Int64Value;

                case FrontierSnapshotValueKind.Double:
                    return snapshot.DoubleValue;

                case FrontierSnapshotValueKind.Guid:
                    if (!Guid.TryParse(
                            snapshot.StringValue,
                            out var guid) ||
                        guid == Guid.Empty)
                    {
                        throw new InvalidOperationException(
                            $"Snapshot property '{snapshot.Name}' " +
                            "contains an invalid Guid.");
                    }

                    return guid;

                default:
                    throw new NotSupportedException(
                        $"Snapshot property '{snapshot.Name}' " +
                        $"uses unsupported value kind '{snapshot.Kind}'.");
            }
        }
    }
}
