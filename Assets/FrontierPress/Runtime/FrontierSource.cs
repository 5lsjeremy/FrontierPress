#nullable enable

using System;
using FrontierPress.Model;

namespace FrontierPress
{
    /// <summary>
    /// Consumer-owned character capable of acting as an attributable source.
    ///
    /// Source is an additional classification. Character remains the stable
    /// primary object type.
    /// </summary>
    public abstract class FrontierSource :
        FrontierCharacterBase
    {
        protected FrontierSource(
            string slug,
            string displayName,
            string location,
            string role = "source",
            string status = "available")
            : base(
                slug,
                displayName,
                role,
                status)
        {
            Location =
                RequireText(
                    location,
                    nameof(location));

            AddCharacterType(
                FrontierObjectType.Source);
        }

        protected FrontierSource(
            Guid id,
            string slug,
            string displayName,
            string location,
            string role = "source",
            string status = "available")
            : base(
                id,
                slug,
                displayName,
                role,
                status)
        {
            Location =
                RequireText(
                    location,
                    nameof(location));

            AddCharacterType(
                FrontierObjectType.Source);
        }

        public string Location { get; }

        public bool ChangeRole(
            string role)
        {
            return
                SetRole(
                    role);
        }

        public bool ChangeStatus(
            string status)
        {
            return
                SetCharacterStatus(
                    status);
        }

        public bool RegisterPolicy(
            IFrontierPolicy policy)
        {
            return
                AddPolicy(
                    policy);
        }

        /// <summary>
        /// Restores or introduces an explicit world classification.
        ///
        /// Primary identity remains Character and Source remains the
        /// source capability classification.
        /// </summary>
        public bool RegisterClassification(
            FrontierObjectType type)
        {
            return
                AddCharacterType(
                    type);
        }
    }

    public sealed class BartenderSource :
        FrontierSource
    {
        public BartenderSource(
            string slug,
            string displayName,
            string location,
            string venue)
            : base(
                slug,
                displayName,
                location)
        {
            Venue =
                RequireText(
                    venue,
                    nameof(venue));
        }

        public BartenderSource(
            Guid id,
            string slug,
            string displayName,
            string location,
            string venue,
            string role = "source",
            string status = "available")
            : base(
                id,
                slug,
                displayName,
                location,
                role,
                status)
        {
            Venue =
                RequireText(
                    venue,
                    nameof(venue));
        }

        public string Venue { get; }

        public BartenderStatement GiveStatement()
        {
            return
                new BartenderStatement(
                    DisplayName,
                    Location,
                    Venue,
                    "Silas Crowe",
                    "A visitor called himself Silas Crowe.");
        }
    }

    public sealed class StableKeeperSource :
        FrontierSource
    {
        public StableKeeperSource(
            string slug,
            string displayName,
            string location,
            string stable)
            : base(
                slug,
                displayName,
                location)
        {
            Stable =
                RequireText(
                    stable,
                    nameof(stable));
        }

        public StableKeeperSource(
            Guid id,
            string slug,
            string displayName,
            string location,
            string stable,
            string role = "source",
            string status = "available")
            : base(
                id,
                slug,
                displayName,
                location,
                role,
                status)
        {
            Stable =
                RequireText(
                    stable,
                    nameof(stable));
        }

        public string Stable { get; }

        public StableObservation GiveObservation()
        {
            return
                new StableObservation(
                    DisplayName,
                    Location,
                    Stable,
                    3,
                    "north",
                    "Three riders exchanged horses and departed north before dawn.");
        }
    }

    public sealed class StationAgentSource :
        FrontierSource
    {
        public StationAgentSource(
            string slug,
            string displayName,
            string location,
            string station)
            : base(
                slug,
                displayName,
                location)
        {
            Station =
                RequireText(
                    station,
                    nameof(station));
        }

        public StationAgentSource(
            Guid id,
            string slug,
            string displayName,
            string location,
            string station,
            string role = "source",
            string status = "available")
            : base(
                id,
                slug,
                displayName,
                location,
                role,
                status)
        {
            Station =
                RequireText(
                    station,
                    nameof(station));
        }

        public string Station { get; }

        public StationObservation GiveObservation()
        {
            return
                new StationObservation(
                    DisplayName,
                    Location,
                    Station,
                    3,
                    "south",
                    "Three riders boarded the southbound train before dawn.");
        }
    }
}
