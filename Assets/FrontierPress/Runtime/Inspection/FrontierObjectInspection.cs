#nullable enable

using System.Collections.Generic;
using FrontierPress.Model;

namespace FrontierPress.Inspection
{
    /// <summary>
    /// Read-only inspection snapshot of one exact living world object.
    ///
    /// The inspection is a view, not an alternate source of truth.
    /// </summary>
    public sealed class FrontierObjectInspection
    {
        public FrontierObjectInspection(
            IFrontierObject value,
            IReadOnlyList<FrontierPropertyInspection> nativeProperties,
            IReadOnlyList<FrontierPropertyInspection> attachedProperties,
            IReadOnlyList<IFrontierPolicy> policies)
        {
            Object =
                value;

            NativeProperties =
                nativeProperties;

            AttachedProperties =
                attachedProperties;

            Policies =
                policies;
        }

        public IFrontierObject Object { get; }

        public IReadOnlyList<FrontierPropertyInspection> NativeProperties
        {
            get;
        }

        public IReadOnlyList<FrontierPropertyInspection> AttachedProperties
        {
            get;
        }

        public IReadOnlyList<IFrontierPolicy> Policies { get; }
    }
}
