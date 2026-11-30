#nullable enable

using System;
using System.IO;
using System.Threading.Tasks;
using FrontierPress.World;
using UnityEngine;
using WildsEngine.Core.Abstractions;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Certifies the complete durable persistence route:
    ///
    /// live world
    /// -> snapshot
    /// -> JSON file
    /// -> loaded snapshot
    /// -> isolated logical world
    /// -> restored QSL state
    /// -> Wilds verification Moment
    ///
    /// The certification slot is deleted after the proof.
    /// </summary>
    public static class FrontierWorldDiskRoundTripProof
    {
        private const string CertificationSlot =
            "frontierpress-c3-a3d2-certification";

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

            var store =
                new FrontierJsonSaveStore();

            var sourceTimelineBefore =
                sourceWorld.TimelineMomentCount;

            store.Delete(
                CertificationSlot);

            try
            {
                var captured =
                    snapshotService.Capture(
                        sourceWorld);

                ValidateCapturedSnapshot(
                    captured,
                    sourceClara);

                store.Save(
                    CertificationSlot,
                    captured);

                if (!store.Exists(
                        CertificationSlot))
                {
                    throw new InvalidOperationException(
                        "Certification save file was not created.");
                }

                var loaded =
                    store.Load(
                        CertificationSlot);

                if (ReferenceEquals(
                        captured,
                        loaded))
                {
                    throw new InvalidOperationException(
                        "Disk proof reused the in-memory snapshot instance.");
                }

                ValidateLoadedSnapshot(
                    captured,
                    loaded,
                    sourceClara);

                using (var destination =
                    new FrontierIsolatedWorldRuntime(
                        "frontier-press.disk-hydration-proof"))
                {
                    var hydration =
                        snapshotService.Hydrate(
                            destination,
                            loaded);

                    if (hydration.ObjectCount !=
                        loaded.Objects.Count)
                    {
                        throw new InvalidOperationException(
                            "Hydrated object count does not match the disk-loaded snapshot.");
                    }

                    if (!destination.Objects.TryGet<
                            global::FrontierPress.StableKeeperSource>(
                                ClaraSlug,
                                out var hydratedClara) ||
                        hydratedClara == null)
                    {
                        throw new InvalidOperationException(
                            "Disk-hydrated Clara was not available from the registry.");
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
                            "Disk-hydrated Clara has no processing handle.");
                    }

                    if (!string.Equals(
                            handle.BindingName,
                            "clara",
                            StringComparison.Ordinal))
                    {
                        throw new InvalidOperationException(
                            $"Disk-hydrated Clara binding was " +
                            $"'{handle.BindingName}' instead of 'clara'.");
                    }

                    if (destination.TimelineMomentCount != 0)
                    {
                        throw new InvalidOperationException(
                            "Disk hydration created simulation Moments.");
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
                            "Disk-hydrated Clara Fear was not restored.");
                    }

                    if (!ValuesEqual(
                            restoredFear,
                            50.0))
                    {
                        throw new InvalidOperationException(
                            $"Disk-hydrated Clara Fear was " +
                            $"'{restoredFear}' instead of '50'.");
                    }

                    if (sourceWorld.TimelineMomentCount !=
                        sourceTimelineBefore)
                    {
                        throw new InvalidOperationException(
                            "Disk round-trip changed the live world Timeline.");
                    }

                    var result =
                        new FrontierWorldRoundTripResult(
                            sourceClara.Id,
                            hydratedClara.Id,
                            hydratedClara.Slug,
                            restoredFear,
                            loaded.Objects.Count,
                            destination.TimelineMomentCount);

                    Debug.Log(
                        "[FrontierPress C3-A3D2 DISK ROUND-TRIP PASS] " +
                        $"Slot: {CertificationSlot} | " +
                        $"Objects: {result.CapturedObjectCount} | " +
                        $"Clara Id: {result.HydratedId} | " +
                        $"Slug: {result.Slug} | " +
                        $"Native: {hydratedClara.DisplayName}, " +
                        $"{hydratedClara.Location}, {hydratedClara.Stable} | " +
                        $"Fear: {result.RestoredFear} | " +
                        $"Destination Timeline: " +
                        $"{result.DestinationTimelineMoments} | " +
                        $"Source Timeline unchanged: " +
                        $"{sourceWorld.TimelineMomentCount} | " +
                        $"Save root: {store.RootPath}");

                    return result;
                }
            }
            finally
            {
                if (!store.Delete(
                        CertificationSlot) &&
                    store.Exists(
                        CertificationSlot))
                {
                    Debug.LogWarning(
                        "[FrontierPress C3-A3D2] " +
                        "Certification save slot could not be deleted.");
                }
            }
        }

        private static void ValidateCapturedSnapshot(
            FrontierWorldSnapshot snapshot,
            global::FrontierPress.StableKeeperSource sourceClara)
        {
            if (snapshot.Version !=
                FrontierWorldSnapshot.CurrentVersion)
            {
                throw new InvalidOperationException(
                    "Captured snapshot uses an unexpected version.");
            }

            if (snapshot.Objects.Count != 3)
            {
                throw new InvalidOperationException(
                    $"Expected 3 captured world objects but found " +
                    $"{snapshot.Objects.Count}.");
            }

            var clara =
                FindClara(
                    snapshot);

            if (!string.Equals(
                    clara.Id,
                    sourceClara.Id.ToString("D"),
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Captured Clara identity does not match the live object.");
            }

            if (!string.Equals(
                    clara.BindingName,
                    "clara",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Captured Clara binding alias is invalid.");
            }

            if (clara.AttachedProperties.Count == 0)
            {
                throw new InvalidOperationException(
                    "Captured Clara has no attached state.");
            }
        }

        private static void ValidateLoadedSnapshot(
            FrontierWorldSnapshot captured,
            FrontierWorldSnapshot loaded,
            global::FrontierPress.StableKeeperSource sourceClara)
        {
            if (loaded.Version !=
                FrontierWorldSnapshot.CurrentVersion)
            {
                throw new InvalidDataException(
                    $"Loaded snapshot version was '{loaded.Version}'.");
            }

            if (loaded.Objects.Count !=
                captured.Objects.Count)
            {
                throw new InvalidDataException(
                    "Loaded snapshot object count differs from capture.");
            }

            var loadedClara =
                FindClara(
                    loaded);

            if (!string.Equals(
                    loadedClara.Id,
                    sourceClara.Id.ToString("D"),
                    StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Disk-loaded Clara identity is incorrect.");
            }

            if (!string.Equals(
                    loadedClara.MaterializationKey,
                    FrontierSourceMaterialization.StableKeeper,
                    StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Disk-loaded Clara materialization key is incorrect.");
            }

            if (!string.Equals(
                    loadedClara.BindingName,
                    "clara",
                    StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Disk-loaded Clara binding alias is incorrect.");
            }

            if (loadedClara.AttachedProperties.Count == 0)
            {
                throw new InvalidDataException(
                    "Disk-loaded Clara lost attached properties.");
            }
        }

        private static FrontierObjectSnapshot FindClara(
            FrontierWorldSnapshot snapshot)
        {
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
                    return item;
                }
            }

            throw new InvalidOperationException(
                "Snapshot does not contain Clara.");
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
                    "Disk hydration returned the live Clara reference.");
            }

            if (sourceClara.Id !=
                hydratedClara.Id)
            {
                throw new InvalidOperationException(
                    "Disk-hydrated Clara did not preserve the saved Guid.");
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
                    "Disk-hydrated Clara native state is incorrect.");
            }

            if (!destination.Objects.TryGet(
                    hydratedClara.Id,
                    out var registered) ||
                !ReferenceEquals(
                    registered,
                    hydratedClara))
            {
                throw new InvalidOperationException(
                    "Disk-hydrated Clara is not registry-authoritative.");
            }
        }

        private static void ValidateFearMoment(
            IMoment moment,
            IFrontierWorldRuntime destination)
        {
            if (moment == null)
            {
                throw new InvalidOperationException(
                    "Disk-hydrated Clara produced no verification Moment.");
            }

            if (moment.Exception != null ||
                moment.Outcome != MomentOutcome.Completed)
            {
                throw new InvalidOperationException(
                    "Disk-hydrated Clara Fear verification failed.",
                    moment.Exception);
            }

            if (!ValuesEqual(
                    moment.Result,
                    50.0))
            {
                throw new InvalidOperationException(
                    $"Disk-hydrated Clara Fear result was " +
                    $"'{moment.Result}' instead of '50'.");
            }

            if (destination.TimelineMomentCount != 1)
            {
                throw new InvalidOperationException(
                    "Destination Timeline did not record exactly one Moment.");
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
