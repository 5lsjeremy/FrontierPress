#nullable enable

using System;

namespace FrontierPress.Persistence
{
    public sealed class FrontierWorldRoundTripResult
    {
        public FrontierWorldRoundTripResult(
            Guid sourceId,
            Guid hydratedId,
            string slug,
            object? restoredFear,
            int capturedObjectCount,
            int destinationTimelineMoments)
        {
            SourceId =
                sourceId;

            HydratedId =
                hydratedId;

            Slug =
                slug;

            RestoredFear =
                restoredFear;

            CapturedObjectCount =
                capturedObjectCount;

            DestinationTimelineMoments =
                destinationTimelineMoments;
        }

        public Guid SourceId { get; }

        public Guid HydratedId { get; }

        public string Slug { get; }

        public object? RestoredFear { get; }

        public int CapturedObjectCount { get; }

        public int DestinationTimelineMoments { get; }
    }
}
