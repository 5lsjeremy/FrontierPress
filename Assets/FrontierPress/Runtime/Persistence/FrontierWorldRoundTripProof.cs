#nullable enable

using System;
using System.Threading.Tasks;
using FrontierPress.World;
using UnityEngine;
using WildsEngine.Core.Abstractions;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Executes an in-memory capture/hydration proof without mutating
    /// the live global world.
    /// </summary>
    public static class FrontierWorldRoundTripProof
    {
        private const string ClaraSlug =
            "red-creek-livery-keeper";

        public static async Task<FrontierWorldRoundTripResult> RunAsync(
            IFrontierWorldRuntime sourceWorld,
            global::FrontierPress.StableKeeperSource sourceClara)
        {
            if (sourceWorld == null)
            {
                throw new ArgumentNullException(
                    nameof(sourceWorld));
            }

            if (sourceClara == null)
            {
                throw new ArgumentNullException(
                    nameof(sourceClara));
            }

            var snapshotService =
                new FrontierWorldSnapshotService(
                    new IFrontierObjectSnapshotAdapter[]
                    {
                        new FrontierSourceSnapshotAdapter()
                    },
                    new IFrontierObjectHydrator[]
                    {
                        new FrontierSourceHydrator()
                    });

            var snapshot =
                snapshotService.Capture(
                    sourceWorld);

            ValidateCapturedClara(
                snapshot,
                sourceClara);

            using (var destination =
                new FrontierIsolatedWorldRuntime(
                    "frontier-press.hydration-proof"))
            {
                var hydration =
                    snapshotService.Hydrate(
                        destination,
                        snapshot);

                if (hydration.ObjectCount !=
                    snapshot.Objects.Count)
                {
                    throw new InvalidOperationException(
                        "Hydration object count does not match the snapshot.");
                }

                if (!destination.Objects.TryGet<
                        global::FrontierPress.StableKeeperSource>(
                            ClaraSlug,
                            out var hydratedClara) ||
                    hydratedClara == null)
                {
                    throw new InvalidOperationException(
                        "Hydrated Clara was not available from the destination registry.");
                }

                ValidateHydratedClara(
                    sourceClara,
                    hydratedClara,
                    destination);

                if (!destination.Processing.TryGetHandle(
                        hydratedClara,
                        out var handle) ||
                    handle == null)
                {
                    throw new InvalidOperationException(
                        "Hydrated Clara has no destination processing handle.");
                }

                if (!string.Equals(
                        handle.BindingName,
                        "clara",
                        StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"Hydrated Clara binding alias was '{handle.BindingName}' " +
                        "instead of 'clara'.");
                }

                if (destination.TimelineMomentCount != 0)
                {
                    throw new InvalidOperationException(
                        "Hydration created Wilds Moments before verification.");
                }

                var moment =
                    await destination.Processing.ExecuteAsync(
                        handle,
                        "clara.Fear");

                ValidateFearMoment(
                    moment,
                    destination);

                var attached =
                    destination.Processing.GetAttachedState(
                        handle);

                if (!attached.TryGetValue(
                        "Fear",
                        out var restoredFear))
                {
                    throw new InvalidOperationException(
                        "Hydrated Clara Fear was not admitted into destination QSL state.");
                }

                if (!ValuesEqual(
                        restoredFear,
                        50.0))
                {
                    throw new InvalidOperationException(
                        $"Hydrated Clara Fear was '{restoredFear}' instead of '50'.");
                }

                var result =
                    new FrontierWorldRoundTripResult(
                        sourceClara.Id,
                        hydratedClara.Id,
                        hydratedClara.Slug,
                        restoredFear,
                        snapshot.Objects.Count,
                        destination.TimelineMomentCount);

                Debug.Log(
                    "[FrontierPress C3-A3C4 ROUND-TRIP PASS] " +
                    $"Objects: {result.CapturedObjectCount} | " +
                    $"Clara Id: {result.HydratedId} | " +
                    $"Slug: {result.Slug} | " +
                    $"Native: {hydratedClara.DisplayName}, " +
                    $"{hydratedClara.Location}, {hydratedClara.Stable} | " +
                    $"Fear: {result.RestoredFear} | " +
                    $"Destination Timeline: {result.DestinationTimelineMoments} | " +
                    $"Source Timeline unchanged: {sourceWorld.TimelineMomentCount}");

                return result;
            }
        }

        private static void ValidateCapturedClara(
            FrontierWorldSnapshot snapshot,
            global::FrontierPress.StableKeeperSource sourceClara)
        {
            FrontierObjectSnapshot? claraSnapshot =
                null;

            for (var index = 0;
                 index < snapshot.Objects.Count;
                 index++)
            {
                var item =
                    snapshot.Objects[index];

                if (string.Equals(
                        item.Slug,
                        ClaraSlug,
                        StringComparison.Ordinal))
                {
                    claraSnapshot =
                        item;

                    break;
                }
            }

            if (claraSnapshot == null)
            {
                throw new InvalidOperationException(
                    "Captured snapshot does not contain Clara.");
            }

            if (!string.Equals(
                    claraSnapshot.Id,
                    sourceClara.Id.ToString("D"),
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Captured Clara identity does not match the live object.");
            }

            if (!string.Equals(
                    claraSnapshot.BindingName,
                    "clara",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Captured Clara QSL binding alias was not preserved.");
            }

            if (claraSnapshot.AttachedProperties.Count == 0)
            {
                throw new InvalidOperationException(
                    "Captured Clara has no attached runtime state.");
            }
        }

        private static void ValidateHydratedClara(
            global::FrontierPress.StableKeeperSource sourceClara,
            global::FrontierPress.StableKeeperSource hydratedClara,
            IFrontierWorldRuntime destination)
        {
            if (ReferenceEquals(
                    sourceClara,
                    hydratedClara))
            {
                throw new InvalidOperationException(
                    "Round-trip hydration returned the original CLR object.");
            }

            if (sourceClara.Id !=
                hydratedClara.Id)
            {
                throw new InvalidOperationException(
                    "Hydrated Clara did not preserve the saved Guid.");
            }

            if (!string.Equals(
                    sourceClara.Slug,
                    hydratedClara.Slug,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    sourceClara.DisplayName,
                    hydratedClara.DisplayName,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    sourceClara.Role,
                    hydratedClara.Role,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    sourceClara.Status,
                    hydratedClara.Status,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    sourceClara.Location,
                    hydratedClara.Location,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    sourceClara.Stable,
                    hydratedClara.Stable,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Hydrated Clara native state does not match the live object.");
            }

            if (!destination.Objects.TryGet(
                    hydratedClara.Id,
                    out var registered) ||
                !ReferenceEquals(
                    registered,
                    hydratedClara))
            {
                throw new InvalidOperationException(
                    "Hydrated Clara is not the destination registry authority.");
            }
        }

        private static void ValidateFearMoment(
            IMoment moment,
            IFrontierWorldRuntime destination)
        {
            if (moment == null)
            {
                throw new InvalidOperationException(
                    "Hydrated Clara produced no verification Moment.");
            }

            if (moment.Exception != null ||
                moment.Outcome != MomentOutcome.Completed)
            {
                throw new InvalidOperationException(
                    "Hydrated Clara Fear verification failed.",
                    moment.Exception);
            }

            if (!ValuesEqual(
                    moment.Result,
                    50.0))
            {
                throw new InvalidOperationException(
                    $"Hydrated Clara Fear result was '{moment.Result}' instead of '50'.");
            }

            if (destination.TimelineMomentCount != 1)
            {
                throw new InvalidOperationException(
                    "Destination Timeline did not record exactly one verification Moment.");
            }
        }

        private static bool ValuesEqual(
            object? value,
            double expected)
        {
            if (value is double doubleValue)
            {
                return
                    Math.Abs(
                        doubleValue - expected) <
                    0.000001;
            }

            if (value is float floatValue)
            {
                return
                    Math.Abs(
                        floatValue - expected) <
                    0.000001;
            }

            if (value is long longValue)
            {
                return
                    Math.Abs(
                        longValue - expected) <
                    0.000001;
            }

            if (value is int intValue)
            {
                return
                    Math.Abs(
                        intValue - expected) <
                    0.000001;
            }

            return false;
        }
    }
}
