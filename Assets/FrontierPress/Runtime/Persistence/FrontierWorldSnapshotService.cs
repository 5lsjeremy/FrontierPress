#nullable enable

using System;
using System.Collections.Generic;
using FrontierPress.Model;
using FrontierPress.World;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Captures and reconstructs the logical FrontierPress world.
    ///
    /// Hydration order:
    /// validate -> reconstruct -> register -> bind -> restore
    /// classifications/policies -> restore attached QSL state.
    ///
    /// Unity presentation is intentionally downstream.
    /// </summary>
    public sealed class FrontierWorldSnapshotService :
        IFrontierWorldSnapshotService
    {
        private readonly IReadOnlyList<IFrontierObjectSnapshotAdapter>
            _adapters;

        private readonly IReadOnlyList<IFrontierObjectHydrator>
            _hydrators;

        private readonly IFrontierPolicyResolver? _policies;

        public FrontierWorldSnapshotService(
            IEnumerable<IFrontierObjectSnapshotAdapter> adapters,
            IEnumerable<IFrontierObjectHydrator> hydrators,
            IFrontierPolicyResolver? policies = null)
        {
            _adapters =
                CopyRequired(
                    adapters,
                    nameof(adapters));

            _hydrators =
                CopyRequired(
                    hydrators,
                    nameof(hydrators));

            _policies =
                policies;
        }

        public FrontierWorldSnapshot Capture(
            IFrontierWorldRuntime world)
        {
            if (world == null)
            {
                throw new ArgumentNullException(
                    nameof(world));
            }

            var snapshot =
                new FrontierWorldSnapshot
                {
                    CapturedAtUtc =
                        DateTime.UtcNow.ToString("O")
                };

            var objects =
                world.Objects.Objects;

            for (var index = 0;
                 index < objects.Count;
                 index++)
            {
                var value =
                    objects[index];

                var adapter =
                    FindAdapter(
                        value);

                snapshot.Objects.Add(
                    adapter.Capture(
                        world,
                        value));
            }

            ValidateSnapshot(
                snapshot);

            return snapshot;
        }

        public FrontierWorldHydrationResult Hydrate(
            IFrontierWorldRuntime world,
            FrontierWorldSnapshot snapshot)
        {
            if (world == null)
            {
                throw new ArgumentNullException(
                    nameof(world));
            }

            ValidateSnapshot(
                snapshot);

            if (world.Objects.Count != 0)
            {
                throw new InvalidOperationException(
                    "Hydration requires an empty destination world registry.");
            }

            var context =
                new FrontierHydrationContext(
                    world);

            var hydrated =
                new List<HydratedObject>();

            // Phase 1: reconstruct all logical objects.
            for (var index = 0;
                 index < snapshot.Objects.Count;
                 index++)
            {
                var objectSnapshot =
                    snapshot.Objects[index];

                if (objectSnapshot.PersistenceKind ==
                    FrontierPersistenceKind.AuthoredAsset)
                {
                    throw new NotSupportedException(
                        "Authored asset hydration is resolved through catalogs " +
                        "and is not yet a living-object path.");
                }

                var hydrator =
                    FindHydrator(
                        objectSnapshot);

                var value =
                    hydrator.Hydrate(
                        context,
                        objectSnapshot);

                ValidateHydratedIdentity(
                    value,
                    objectSnapshot);

                hydrated.Add(
                    new HydratedObject(
                        value,
                        objectSnapshot));
            }

            // Phase 2: register every logical object before relationships
            // or runtime state are restored.
            for (var index = 0;
                 index < hydrated.Count;
                 index++)
            {
                var item =
                    hydrated[index];

                if (!world.Objects.Register(
                        item.Value))
                {
                    throw new InvalidOperationException(
                        $"Hydrated object '{item.Value.Slug}' could not be registered.");
                }
            }

            // Phase 3: bind consumers and restore classifications,
            // authored policy references, and attached QSL vocabulary.
            for (var index = 0;
                 index < hydrated.Count;
                 index++)
            {
                RestoreObject(
                    world,
                    hydrated[index]);
            }

            var results =
                new List<IFrontierObject>();

            for (var index = 0;
                 index < hydrated.Count;
                 index++)
            {
                results.Add(
                    hydrated[index].Value);
            }

            return
                new FrontierWorldHydrationResult(
                    results.ToArray());
        }

        private void RestoreObject(
            IFrontierWorldRuntime world,
            HydratedObject item)
        {
            var value =
                item.Value;

            var snapshot =
                item.Snapshot;

            if (value is not global::FrontierPress.FrontierSource source)
            {
                throw new NotSupportedException(
                    $"No restoration path exists for '{value.GetType().FullName}'.");
            }

            RestoreClassifications(
                source,
                snapshot);

            RestorePolicies(
                source,
                snapshot);

            if (string.IsNullOrWhiteSpace(
                    snapshot.BindingName))
            {
                throw new InvalidOperationException(
                    $"Source '{snapshot.Slug}' has no persisted QSL binding alias.");
            }

            var handle =
                world.Processing.Bind(
                    source,
                    snapshot.BindingName,
                    source.GetType().Name);

            if (snapshot.AttachedProperties.Count == 0)
            {
                return;
            }

            var properties =
                new Dictionary<string, object?>(
                    StringComparer.Ordinal);

            for (var index = 0;
                 index < snapshot.AttachedProperties.Count;
                 index++)
            {
                var property =
                    snapshot.AttachedProperties[index];

                if (string.IsNullOrWhiteSpace(
                        property.Name))
                {
                    throw new InvalidOperationException(
                        $"Source '{snapshot.Slug}' has an attached property " +
                        "without a name.");
                }

                if (properties.ContainsKey(
                        property.Name))
                {
                    throw new InvalidOperationException(
                        $"Source '{snapshot.Slug}' contains duplicate attached " +
                        $"property '{property.Name}'.");
                }

                properties.Add(
                    property.Name,
                    FrontierSnapshotValueCodec.Decode(
                        property));
            }

            if (!world.Processing.Attach(
                    handle,
                    properties))
            {
                throw new InvalidOperationException(
                    $"Attached state for '{snapshot.Slug}' could not be restored.");
            }
        }

        private static void RestoreClassifications(
            global::FrontierPress.FrontierSource source,
            FrontierObjectSnapshot snapshot)
        {
            for (var index = 0;
                 index < snapshot.Types.Count;
                 index++)
            {
                var raw =
                    snapshot.Types[index];

                if (!Enum.IsDefined(
                        typeof(FrontierObjectType),
                        raw))
                {
                    throw new InvalidOperationException(
                        $"Object '{snapshot.Slug}' contains unknown type '{raw}'.");
                }

                source.RegisterClassification(
                    (FrontierObjectType)raw);
            }
        }

        private void RestorePolicies(
            global::FrontierPress.FrontierSource source,
            FrontierObjectSnapshot snapshot)
        {
            if (snapshot.PolicySlugs.Count == 0)
            {
                return;
            }

            if (_policies == null)
            {
                throw new InvalidOperationException(
                    $"Object '{snapshot.Slug}' requires authored policies, " +
                    "but no policy resolver was supplied.");
            }

            for (var index = 0;
                 index < snapshot.PolicySlugs.Count;
                 index++)
            {
                var slug =
                    snapshot.PolicySlugs[index];

                if (!_policies.TryResolve(
                        slug,
                        out var policy) ||
                    policy == null)
                {
                    throw new InvalidOperationException(
                        $"Authored policy '{slug}' could not be resolved.");
                }

                source.RegisterPolicy(
                    policy);
            }
        }

        private IFrontierObjectSnapshotAdapter FindAdapter(
            IFrontierObject value)
        {
            IFrontierObjectSnapshotAdapter? selected =
                null;

            for (var index = 0;
                 index < _adapters.Count;
                 index++)
            {
                var candidate =
                    _adapters[index];

                if (!candidate.CanCapture(
                        value))
                {
                    continue;
                }

                if (selected != null)
                {
                    throw new InvalidOperationException(
                        $"Multiple snapshot adapters support '{value.Slug}'.");
                }

                selected =
                    candidate;
            }

            return
                selected
                ?? throw new NotSupportedException(
                    $"No snapshot adapter supports '{value.GetType().FullName}'.");
        }

        private IFrontierObjectHydrator FindHydrator(
            FrontierObjectSnapshot snapshot)
        {
            IFrontierObjectHydrator? selected =
                null;

            for (var index = 0;
                 index < _hydrators.Count;
                 index++)
            {
                var candidate =
                    _hydrators[index];

                if (!candidate.CanHydrate(
                        snapshot))
                {
                    continue;
                }

                if (selected != null)
                {
                    throw new InvalidOperationException(
                        $"Multiple hydrators support " +
                        $"'{snapshot.MaterializationKey}'.");
                }

                selected =
                    candidate;
            }

            return
                selected
                ?? throw new NotSupportedException(
                    $"No hydrator supports " +
                    $"'{snapshot.MaterializationKey}'.");
        }

        private static void ValidateSnapshot(
            FrontierWorldSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(
                    nameof(snapshot));
            }

            if (snapshot.Version !=
                FrontierWorldSnapshot.CurrentVersion)
            {
                throw new InvalidOperationException(
                    $"Unsupported world snapshot version '{snapshot.Version}'.");
            }

            if (snapshot.Objects == null)
            {
                throw new InvalidOperationException(
                    "World snapshot object collection is null.");
            }

            var ids =
                new HashSet<Guid>();

            var slugs =
                new HashSet<string>(
                    StringComparer.Ordinal);

            for (var index = 0;
                 index < snapshot.Objects.Count;
                 index++)
            {
                var item =
                    snapshot.Objects[index];

                if (item == null)
                {
                    throw new InvalidOperationException(
                        "World snapshot contains a null object record.");
                }

                if (!Guid.TryParse(
                        item.Id,
                        out var id) ||
                    id == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        $"Snapshot object '{item.Slug}' has an invalid Id.");
                }

                if (!ids.Add(
                        id))
                {
                    throw new InvalidOperationException(
                        $"World snapshot contains duplicate Id '{id}'.");
                }

                if (string.IsNullOrWhiteSpace(
                        item.Slug) ||
                    !slugs.Add(
                        item.Slug))
                {
                    throw new InvalidOperationException(
                        $"World snapshot contains an empty or duplicate slug " +
                        $"'{item.Slug}'.");
                }

                if (string.IsNullOrWhiteSpace(
                        item.MaterializationKey))
                {
                    throw new InvalidOperationException(
                        $"Snapshot object '{item.Slug}' has no materialization key.");
                }
            }
        }

        private static void ValidateHydratedIdentity(
            IFrontierObject value,
            FrontierObjectSnapshot snapshot)
        {
            if (value.Id.ToString("D") !=
                snapshot.Id)
            {
                throw new InvalidOperationException(
                    $"Hydrated identity mismatch for '{snapshot.Slug}'.");
            }

            if (!string.Equals(
                    value.Slug,
                    snapshot.Slug,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Hydrated slug mismatch for '{snapshot.Slug}'.");
            }
        }

        private static IReadOnlyList<T> CopyRequired<T>(
            IEnumerable<T> values,
            string parameterName)
            where T : class
        {
            if (values == null)
            {
                throw new ArgumentNullException(
                    parameterName);
            }

            var copy =
                new List<T>();

            foreach (var value in values)
            {
                if (value == null)
                {
                    throw new ArgumentException(
                        "Collections cannot contain null.",
                        parameterName);
                }

                copy.Add(
                    value);
            }

            if (copy.Count == 0)
            {
                throw new ArgumentException(
                    "At least one implementation is required.",
                    parameterName);
            }

            return
                copy.ToArray();
        }

        private sealed class HydratedObject
        {
            public HydratedObject(
                IFrontierObject value,
                FrontierObjectSnapshot snapshot)
            {
                Value =
                    value;

                Snapshot =
                    snapshot;
            }

            public IFrontierObject Value { get; }

            public FrontierObjectSnapshot Snapshot { get; }
        }
    }
}
