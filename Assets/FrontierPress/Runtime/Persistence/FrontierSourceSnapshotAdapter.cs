#nullable enable

using System;
using FrontierPress.Model;
using FrontierPress.World;

namespace FrontierPress.Persistence
{
    public sealed class FrontierSourceSnapshotAdapter :
        IFrontierObjectSnapshotAdapter
    {
        public bool CanCapture(
            IFrontierObject value)
        {
            return
                value is global::FrontierPress.FrontierSource;
        }

        public FrontierObjectSnapshot Capture(
            IFrontierWorldRuntime world,
            IFrontierObject value)
        {
            if (world == null)
            {
                throw new ArgumentNullException(
                    nameof(world));
            }

            if (value is not global::FrontierPress.FrontierSource source)
            {
                throw new ArgumentException(
                    "FrontierSourceSnapshotAdapter requires a FrontierSource.",
                    nameof(value));
            }

            var snapshot =
                new FrontierObjectSnapshot
                {
                    Id =
                        source.Id.ToString("D"),

                    Slug =
                        source.Slug,

                    PrimaryType =
                        (int)source.Type,

                    Status =
                        source.Status,

                    MaterializationKey =
                        FrontierSourceMaterialization.GetKey(
                            source),

                    PersistenceKind =
                        FrontierPersistenceKind.LivingObject
                };

            for (var index = 0;
                 index < source.Types.Count;
                 index++)
            {
                snapshot.Types.Add(
                    (int)source.Types[index]);
            }

            snapshot.NativeProperties.Add(
                FrontierSnapshotValueCodec.Encode(
                    nameof(source.DisplayName),
                    source.DisplayName));

            snapshot.NativeProperties.Add(
                FrontierSnapshotValueCodec.Encode(
                    nameof(source.Role),
                    source.Role));

            snapshot.NativeProperties.Add(
                FrontierSnapshotValueCodec.Encode(
                    nameof(source.Location),
                    source.Location));

            AddConcreteNativeProperties(
                source,
                snapshot);

            for (var index = 0;
                 index < source.Policies.Count;
                 index++)
            {
                var policy =
                    source.Policies[index];

                if (string.IsNullOrWhiteSpace(
                        policy.Slug))
                {
                    throw new InvalidOperationException(
                        $"Source '{source.Slug}' has a policy without a stable slug.");
                }

                snapshot.PolicySlugs.Add(
                    policy.Slug);
            }

            if (world.Processing.TryGetHandle(
                    source,
                    out var handle) &&
                handle != null)
            {
                snapshot.BindingName =
                    handle.BindingName;

                var attached =
                    world.Processing.GetAttachedState(
                        handle);

                var names =
                    new System.Collections.Generic.List<string>(
                        attached.Keys);

                names.Sort(
                    StringComparer.Ordinal);

                for (var index = 0;
                     index < names.Count;
                     index++)
                {
                    var name =
                        names[index];

                    snapshot.AttachedProperties.Add(
                        FrontierSnapshotValueCodec.Encode(
                            name,
                            attached[name]));
                }
            }

            return snapshot;
        }

        private static void AddConcreteNativeProperties(
            global::FrontierPress.FrontierSource source,
            FrontierObjectSnapshot snapshot)
        {
            if (source is global::FrontierPress.BartenderSource bartender)
            {
                snapshot.NativeProperties.Add(
                    FrontierSnapshotValueCodec.Encode(
                        nameof(bartender.Venue),
                        bartender.Venue));

                return;
            }

            if (source is global::FrontierPress.StableKeeperSource stableKeeper)
            {
                snapshot.NativeProperties.Add(
                    FrontierSnapshotValueCodec.Encode(
                        nameof(stableKeeper.Stable),
                        stableKeeper.Stable));

                return;
            }

            if (source is global::FrontierPress.StationAgentSource stationAgent)
            {
                snapshot.NativeProperties.Add(
                    FrontierSnapshotValueCodec.Encode(
                        nameof(stationAgent.Station),
                        stationAgent.Station));

                return;
            }

            throw new NotSupportedException(
                $"Unsupported Frontier source type '{source.GetType().FullName}'.");
        }
    }
}
