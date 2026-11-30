#nullable enable

using System;

namespace FrontierPress.Inspection
{
    /// <summary>
    /// Read-only view of one property currently available on a living
    /// FrontierPress object.
    /// </summary>
    public sealed class FrontierPropertyInspection
    {
        public FrontierPropertyInspection(
            string name,
            object? value,
            Type valueType,
            FrontierPropertyOrigin origin)
        {
            Name =
                name
                ?? throw new ArgumentNullException(
                    nameof(name));

            Value =
                value;

            ValueType =
                valueType
                ?? throw new ArgumentNullException(
                    nameof(valueType));

            Origin =
                origin;
        }

        public string Name { get; }

        public object? Value { get; }

        public Type ValueType { get; }

        public FrontierPropertyOrigin Origin { get; }
    }
}
