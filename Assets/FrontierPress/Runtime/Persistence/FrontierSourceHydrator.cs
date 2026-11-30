#nullable enable

using System;
using System.Collections.Generic;
using FrontierPress.Model;
using FrontierPress.World;

namespace FrontierPress.Persistence
{
    public sealed class FrontierSourceHydrator :
        IFrontierObjectHydrator
    {
        public bool CanHydrate(
            FrontierObjectSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return false;
            }

            return
                snapshot.MaterializationKey ==
                    FrontierSourceMaterialization.Bartender ||
                snapshot.MaterializationKey ==
                    FrontierSourceMaterialization.StableKeeper ||
                snapshot.MaterializationKey ==
                    FrontierSourceMaterialization.StationAgent;
        }

        public IFrontierObject Hydrate(
            FrontierHydrationContext context,
            FrontierObjectSnapshot snapshot)
        {
            if (context == null)
            {
                throw new ArgumentNullException(
                    nameof(context));
            }

            if (snapshot == null)
            {
                throw new ArgumentNullException(
                    nameof(snapshot));
            }

            if (!CanHydrate(
                    snapshot))
            {
                throw new ArgumentException(
                    $"Unsupported source materialization key " +
                    $"'{snapshot.MaterializationKey}'.",
                    nameof(snapshot));
            }

            var id =
                ParseId(
                    snapshot.Id);

            var displayName =
                GetRequiredString(
                    snapshot,
                    "DisplayName");

            var role =
                GetRequiredString(
                    snapshot,
                    "Role");

            var location =
                GetRequiredString(
                    snapshot,
                    "Location");

            var status =
                RequireText(
                    snapshot.Status,
                    nameof(snapshot.Status));

            if (snapshot.MaterializationKey ==
                FrontierSourceMaterialization.Bartender)
            {
                return
                    new global::FrontierPress.BartenderSource(
                        id,
                        snapshot.Slug,
                        displayName,
                        location,
                        GetRequiredString(
                            snapshot,
                            "Venue"),
                        role,
                        status);
            }

            if (snapshot.MaterializationKey ==
                FrontierSourceMaterialization.StableKeeper)
            {
                return
                    new global::FrontierPress.StableKeeperSource(
                        id,
                        snapshot.Slug,
                        displayName,
                        location,
                        GetRequiredString(
                            snapshot,
                            "Stable"),
                        role,
                        status);
            }

            return
                new global::FrontierPress.StationAgentSource(
                    id,
                    snapshot.Slug,
                    displayName,
                    location,
                    GetRequiredString(
                        snapshot,
                        "Station"),
                    role,
                    status);
        }

        private static Guid ParseId(
            string value)
        {
            if (!Guid.TryParse(
                    value,
                    out var id) ||
                id == Guid.Empty)
            {
                throw new InvalidOperationException(
                    $"Snapshot contains invalid object Id '{value}'.");
            }

            return id;
        }

        private static string GetRequiredString(
            FrontierObjectSnapshot snapshot,
            string name)
        {
            var property =
                FindProperty(
                    snapshot.NativeProperties,
                    name);

            var value =
                FrontierSnapshotValueCodec.Decode(
                    property) as string;

            return
                RequireText(
                    value,
                    name);
        }

        private static FrontierPropertySnapshot FindProperty(
            IReadOnlyList<FrontierPropertySnapshot> properties,
            string name)
        {
            for (var index = 0;
                 index < properties.Count;
                 index++)
            {
                var property =
                    properties[index];

                if (string.Equals(
                        property.Name,
                        name,
                        StringComparison.Ordinal))
                {
                    return property;
                }
            }

            throw new InvalidOperationException(
                $"Required snapshot property '{name}' was not found.");
        }

        private static string RequireText(
            string? value,
            string name)
        {
            if (string.IsNullOrWhiteSpace(
                    value))
            {
                throw new InvalidOperationException(
                    $"Snapshot value '{name}' cannot be empty.");
            }

            return value.Trim();
        }
    }
}
