#nullable enable

using System;
using System.Collections.Generic;
using UnityEngine;
using WildsEngine.Core.Abstractions;
using WildsEngine.Discoveries.Abstractions;
using WildsEngine.Discoveries.Base;
using WildsEngine.Discoveries.Concrete;
using WildsEngine.Discoveries.Evidences;
using WildsEngine.Discoveries.Policies;

namespace FrontierPress
{
    public sealed class ReporterKnowledge : EntityBase
    {
        public ReporterKnowledge(string slug)
            : base(slug)
        {
        }

        public bool ReceiveFact(IFact fact)
        {
            return AddFact(fact);
        }

        public bool ReceiveDiscovery(IDiscovery discovery)
        {
            return AddDiscovery(discovery);
        }
    }

    public abstract class FrontierSource
    {
        protected FrontierSource(
            string slug,
            string displayName,
            string location)
        {
            Slug = slug;
            DisplayName = displayName;
            Location = location;
        }

        public string Slug { get; }

        public string DisplayName { get; }

        public string Location { get; }
    }

    public sealed class BartenderSource : FrontierSource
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
            Venue = venue;
        }

        public string Venue { get; }

        public BartenderStatement GiveStatement()
        {
            return new BartenderStatement(
                DisplayName,
                Location,
                Venue,
                "Silas Crowe",
                "A visitor called himself Silas Crowe.");
        }
    }

    public sealed class StableKeeperSource : FrontierSource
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
            Stable = stable;
        }

        public string Stable { get; }

        public StableObservation GiveObservation()
        {
            return new StableObservation(
                DisplayName,
                Location,
                Stable,
                3,
                "north",
                "Three riders exchanged horses and departed north before dawn.");
        }
    }

    public sealed class StationAgentSource : FrontierSource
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
            Station = station;
        }

        public string Station { get; }

        public StationObservation GiveObservation()
        {
            return new StationObservation(
                DisplayName,
                Location,
                Station,
                3,
                "south",
                "Three riders boarded the southbound train before dawn.");
        }
    }

    public sealed class StationObservation
    {
        public StationObservation(
            string observer,
            string location,
            string station,
            int riderCount,
            string direction,
            string description)
        {
            Observer = observer;
            Location = location;
            Station = station;
            RiderCount = riderCount;
            Direction = direction;
            Description = description;
        }

        public string Observer { get; }

        public string Location { get; }

        public string Station { get; }

        public int RiderCount { get; }

        public string Direction { get; }

        public string Description { get; }
    }

    public sealed class BartenderStatement
    {
        public BartenderStatement(
            string speaker,
            string location,
            string venue,
            string claimedIdentity,
            string statement)
        {
            Speaker = speaker;
            Location = location;
            Venue = venue;
            ClaimedIdentity = claimedIdentity;
            Statement = statement;
        }

        public string Speaker { get; }

        public string Location { get; }

        public string Venue { get; }

        public string ClaimedIdentity { get; }

        public string Statement { get; }
    }

    public sealed class StableObservation
    {
        public StableObservation(
            string observer,
            string location,
            string stable,
            int riderCount,
            string direction,
            string description)
        {
            Observer = observer;
            Location = location;
            Stable = stable;
            RiderCount = riderCount;
            Direction = direction;
            Description = description;
        }

        public string Observer { get; }

        public string Location { get; }

        public string Stable { get; }

        public int RiderCount { get; }

        public string Direction { get; }

        public string Description { get; }
    }

    public sealed class BartenderStatementProof : ProofBase
    {
        protected override void ResolveEvidence(
            IDiscoveryEvidence evidence,
            out double believability,
            out bool isTrue,
            out string? reason)
        {
            var hasSpeaker =
                HasNonEmptyString(
                    evidence,
                    "speaker");

            var hasStatement =
                HasNonEmptyString(
                    evidence,
                    "statement");

            var hasClaimedIdentity =
                HasNonEmptyString(
                    evidence,
                    "claimedIdentity");

            var matchesOutcome =
                evidence.Outcome is string outcome &&
                string.Equals(
                    outcome,
                    "bartender-statement",
                    StringComparison.Ordinal);

            isTrue =
                hasSpeaker &&
                hasStatement &&
                hasClaimedIdentity &&
                matchesOutcome;

            believability =
                isTrue
                    ? 1.0
                    : 0.0;

            reason =
                isTrue
                    ? "The consumer supplied an attributable bartender statement."
                    : "The Evidence did not contain a valid bartender statement.";
        }

        private static bool HasNonEmptyString(
            IDiscoveryEvidence evidence,
            string key)
        {
            return
                evidence.Conditions.TryGetValue(
                    key,
                    out var value) &&
                value is string text &&
                !string.IsNullOrWhiteSpace(
                    text);
        }
    }

    public sealed class StableObservationProof : ProofBase
    {
        protected override void ResolveEvidence(
            IDiscoveryEvidence evidence,
            out double believability,
            out bool isTrue,
            out string? reason)
        {
            var hasObserver =
                evidence.Conditions.TryGetValue(
                    "observer",
                    out var observerValue) &&
                observerValue is string observer &&
                !string.IsNullOrWhiteSpace(
                    observer);

            var hasRiders =
                evidence.Conditions.TryGetValue(
                    "riderCount",
                    out var riderCountValue) &&
                riderCountValue is int riderCount &&
                riderCount > 0;

            var hasDirection =
                evidence.Conditions.TryGetValue(
                    "direction",
                    out var directionValue) &&
                directionValue is string direction &&
                !string.IsNullOrWhiteSpace(
                    direction);

            var matchesOutcome =
                evidence.Outcome is string outcome &&
                string.Equals(
                    outcome,
                    "riders-departed",
                    StringComparison.Ordinal);

            isTrue =
                hasObserver &&
                hasRiders &&
                hasDirection &&
                matchesOutcome;

            believability =
                isTrue
                    ? 1.0
                    : 0.0;

            reason =
                isTrue
                    ? "The consumer supplied an attributable stable observation."
                    : "The Evidence did not contain a valid stable observation.";
        }
    }

    public sealed class StationObservationProof : ProofBase
    {
        protected override void ResolveEvidence(
            IDiscoveryEvidence evidence,
            out double believability,
            out bool isTrue,
            out string? reason)
        {
            var hasObserver =
                evidence.Conditions.TryGetValue(
                    "observer",
                    out var observerValue) &&
                observerValue is string observer &&
                !string.IsNullOrWhiteSpace(
                    observer);

            var hasRiders =
                evidence.Conditions.TryGetValue(
                    "riderCount",
                    out var riderCountValue) &&
                riderCountValue is int riderCount &&
                riderCount > 0;

            var isSouthbound =
                evidence.Conditions.TryGetValue(
                    "direction",
                    out var directionValue) &&
                directionValue is string direction &&
                string.Equals(
                    direction,
                    "south",
                    StringComparison.Ordinal);

            var matchesOutcome =
                evidence.Outcome is string outcome &&
                string.Equals(
                    outcome,
                    "riders-boarded-train",
                    StringComparison.Ordinal);

            isTrue =
                hasObserver &&
                hasRiders &&
                isSouthbound &&
                matchesOutcome;

            believability =
                isTrue
                    ? 1.0
                    : 0.0;

            reason =
                isTrue
                    ? "The consumer supplied an attributable station observation."
                    : "The Evidence did not contain a valid station observation.";
        }
    }

    public sealed class FrontierPressFirstStory : MonoBehaviour
    {
        private readonly BartenderStatementProof _bartenderProof =
            new BartenderStatementProof();

        private readonly StableObservationProof _stableProof =
            new StableObservationProof();

        private readonly StationObservationProof _stationProof =
            new StationObservationProof();

        private Discovery _croweStory = null!;

        private bool _bartenderInterviewed;

        private bool _stableKeeperInterviewed;

        private bool _stationAgentInterviewed;

        private Fact? _northboundFact;

        private Fact? _southboundFact;

        private Discovery? _northboundDiscovery;

        private Discovery? _southboundDiscovery;

        private FrontierNarrativeEvaluation? _narrativeEvaluation;

        public ReporterKnowledge Reporter { get; private set; } = null!;

        public BartenderSource Bartender { get; private set; } = null!;

        public StableKeeperSource StableKeeper { get; private set; } = null!;

        public StationAgentSource StationAgent { get; private set; } = null!;

        public bool StoryAvailable =>
            _croweStory != null &&
            _croweStory.IsAvailable;

        public bool BartenderInterviewed =>
            _bartenderInterviewed;

        public bool StableKeeperInterviewed =>
            _stableKeeperInterviewed;

        public bool StationAgentInterviewed =>
            _stationAgentInterviewed;

        public bool StoryConflicting =>
            _narrativeEvaluation != null &&
            _narrativeEvaluation.HasCompetingNarratives;

        public string StoryStatus
        {
            get
            {
                if (StoryConflicting)
                {
                    return "CONFLICTING";
                }

                if (_croweStory != null &&
                    _croweStory.IsAvailable)
                {
                    return "STRONG";
                }

                if (_bartenderInterviewed ||
                    _stableKeeperInterviewed)
                {
                    return "DEVELOPING";
                }

                return "RUMOR";
            }
        }

        public string StorySummary
        {
            get
            {
                if (StoryConflicting)
                {
                    return
                        "The reporter's developed knowledge now contains competing northbound and southbound narratives.";
                }

                if (StoryAvailable)
                {
                    return
                        "A Crowe identity claim and independent northbound rider evidence now support the developing story.";
                }

                if (_bartenderInterviewed)
                {
                    return
                        "Bartender reports that a visitor claimed to be Silas Crowe.";
                }

                if (_stableKeeperInterviewed)
                {
                    return
                        "Stable keeper reports three riders exchanged horses and departed north.";
                }

                return
                    "No attributable source information collected.";
            }
        }

        private void Awake()
        {
            Initialize();
        }

        public void InterviewBartender()
        {
            if (_bartenderInterviewed)
            {
                return;
            }

            var statement =
                Bartender.GiveStatement();

            var conditions =
                new Dictionary<string, object?>
                {
                    { "sourceSlug", Bartender.Slug },
                    { "speaker", statement.Speaker },
                    { "location", statement.Location },
                    { "venue", statement.Venue },
                    { "claimedIdentity", statement.ClaimedIdentity },
                    { "statement", statement.Statement }
                };

            var evidence =
                new DiscoveryEvidence(
                    Reporter,
                    conditions,
                    "bartender-statement",
                    1.0,
                    1.0,
                    Array.Empty<IBaseObject>(),
                    null,
                    "silver-spur-crowe-claim-evidence",
                    statement.Statement);

            var proofResult =
                _bartenderProof.Validate(
                    evidence);

            if (!evidence.ApplyProof(
                    proofResult))
            {
                throw new InvalidOperationException(
                    "Bartender Evidence rejected its Proof.");
            }

            var fact =
                new Fact(
                    Reporter,
                    "Bartender reported a Crowe identity claim",
                    statement,
                    1,
                    new TrueEvidencePolicy(),
                    "silver-spur-crowe-claim-fact");

            if (!fact.ReceiveEvidence(
                    evidence) ||
                !fact.IsProven)
            {
                throw new InvalidOperationException(
                    "Bartender statement did not become a proven Fact.");
            }

            if (!_croweStory.ReceiveFact(
                    fact))
            {
                throw new InvalidOperationException(
                    "Crowe Story rejected the bartender Fact.");
            }

            if (!Reporter.ReceiveFact(
                    fact))
            {
                throw new InvalidOperationException(
                    "Reporter did not retain the bartender Fact.");
            }

            _bartenderInterviewed =
                true;

            Debug.Log(
                "[FrontierPress FP-02 SOURCE] " +
                "Bartender interviewed | " +
                $"Fact: {fact.Name} | " +
                $"StoryAvailable: {_croweStory.IsAvailable}");
        }

        public void InterviewStableKeeper()
        {
            if (_stableKeeperInterviewed)
            {
                return;
            }

            var observation =
                StableKeeper.GiveObservation();

            var conditions =
                new Dictionary<string, object?>
                {
                    { "sourceSlug", StableKeeper.Slug },
                    { "observer", observation.Observer },
                    { "location", observation.Location },
                    { "stable", observation.Stable },
                    { "riderCount", observation.RiderCount },
                    { "direction", observation.Direction },
                    { "description", observation.Description }
                };

            var evidence =
                new DiscoveryEvidence(
                    Reporter,
                    conditions,
                    "riders-departed",
                    1.0,
                    1.0,
                    Array.Empty<IBaseObject>(),
                    null,
                    "red-creek-northbound-riders-evidence",
                    observation.Description);

            var proofResult =
                _stableProof.Validate(
                    evidence);

            if (!evidence.ApplyProof(
                    proofResult))
            {
                throw new InvalidOperationException(
                    "Stable Evidence rejected its Proof.");
            }

            var fact =
                new Fact(
                    Reporter,
                    "Three riders exchanged horses and departed north",
                    observation,
                    1,
                    new TrueEvidencePolicy(),
                    "red-creek-northbound-riders-fact");

            if (!fact.ReceiveEvidence(
                    evidence) ||
                !fact.IsProven)
            {
                throw new InvalidOperationException(
                    "Stable observation did not become a proven Fact.");
            }

            if (!_croweStory.ReceiveFact(
                    fact))
            {
                throw new InvalidOperationException(
                    "Crowe Story rejected the stable Fact.");
            }

            if (!Reporter.ReceiveFact(
                    fact))
            {
                throw new InvalidOperationException(
                    "Reporter did not retain the stable Fact.");
            }

            _northboundFact =
                fact;

            _northboundDiscovery =
                new Discovery(
                    Reporter,
                    1,
                    "Crowe party departed Red Creek northbound",
                    "red-creek-crowe-northbound-discovery");

            if (!_northboundDiscovery.ReceiveFact(
                    fact) ||
                !_northboundDiscovery.IsAvailable)
            {
                throw new InvalidOperationException(
                    "Northbound movement Discovery did not become available.");
            }

            if (!Reporter.ReceiveDiscovery(
                    _northboundDiscovery))
            {
                throw new InvalidOperationException(
                    "Reporter did not retain the northbound movement Discovery.");
            }

            _stableKeeperInterviewed =
                true;

            Debug.Log(
                "[FrontierPress FP-02 SOURCE] " +
                "Stable keeper interviewed | " +
                $"Fact: {fact.Name} | " +
                $"StoryAvailable: {_croweStory.IsAvailable}");
        }

        public void InterviewStationAgent()
        {
            if (_stationAgentInterviewed)
            {
                return;
            }

            var observation =
                StationAgent.GiveObservation();

            var conditions =
                new Dictionary<string, object?>
                {
                    { "sourceSlug", StationAgent.Slug },
                    { "observer", observation.Observer },
                    { "location", observation.Location },
                    { "station", observation.Station },
                    { "riderCount", observation.RiderCount },
                    { "direction", observation.Direction },
                    { "description", observation.Description }
                };

            var evidence =
                new DiscoveryEvidence(
                    Reporter,
                    conditions,
                    "riders-boarded-train",
                    1.0,
                    1.0,
                    Array.Empty<IBaseObject>(),
                    null,
                    "red-creek-southbound-train-evidence",
                    observation.Description);

            var proofResult =
                _stationProof.Validate(
                    evidence);

            if (!evidence.ApplyProof(
                    proofResult))
            {
                throw new InvalidOperationException(
                    "Station Evidence rejected its Proof.");
            }

            var fact =
                new Fact(
                    Reporter,
                    "Three riders boarded a southbound train",
                    observation,
                    1,
                    new TrueEvidencePolicy(),
                    "red-creek-southbound-train-fact");

            if (!fact.ReceiveEvidence(
                    evidence) ||
                !fact.IsProven)
            {
                throw new InvalidOperationException(
                    "Station observation did not become a proven Fact.");
            }

            if (!Reporter.ReceiveFact(
                    fact))
            {
                throw new InvalidOperationException(
                    "Reporter did not retain the station Fact.");
            }

            _southboundFact =
                fact;

            _southboundDiscovery =
                new Discovery(
                    Reporter,
                    1,
                    "Crowe party departed Red Creek southbound",
                    "red-creek-crowe-southbound-discovery");

            if (!_southboundDiscovery.ReceiveFact(
                    fact) ||
                !_southboundDiscovery.IsAvailable)
            {
                throw new InvalidOperationException(
                    "Southbound movement Discovery did not become available.");
            }

            if (!Reporter.ReceiveDiscovery(
                    _southboundDiscovery))
            {
                throw new InvalidOperationException(
                    "Reporter did not retain the southbound movement Discovery.");
            }

            EvaluateCompetingNarratives();

            _stationAgentInterviewed =
                true;

            Debug.Log(
                "[FrontierPress FP-04 CONFLICTING] " +
                "Station observation retained without deleting prior Facts.");
        }

        private void EvaluateCompetingNarratives()
        {
            if (_northboundFact == null ||
                _southboundFact == null ||
                _northboundDiscovery == null ||
                _southboundDiscovery == null)
            {
                return;
            }

            var evaluator =
                new FrontierCroweNarrativeEvaluator();

            _narrativeEvaluation =
                evaluator.Evaluate(
                    _northboundDiscovery,
                    _northboundFact,
                    _southboundDiscovery,
                    _southboundFact);

            Debug.Log(
                "[FrontierPress FP-05 NARRATIVE] " +
                $"Groups: {_narrativeEvaluation.GroupCount} | " +
                $"Decisions: {_narrativeEvaluation.DecisionCount} | " +
                $"Rejected: {_narrativeEvaluation.RejectedDecisionCount} | " +
                $"Competing: {_narrativeEvaluation.HasCompetingNarratives}");
        }

        private void Initialize()
        {
            Reporter =
                new ReporterKnowledge(
                    "frontier-press-reporter");

            Bartender =
                new BartenderSource(
                    "red-creek-silver-spur-bartender",
                    "Silas Bell",
                    "Red Creek",
                    "Silver Spur");

            StableKeeper =
                new StableKeeperSource(
                    "red-creek-livery-keeper",
                    "Clara Dunn",
                    "Red Creek",
                    "Red Creek Livery");

            StationAgent =
                new StationAgentSource(
                    "red-creek-station-agent",
                    "Elias Ward",
                    "Red Creek",
                    "Red Creek Station");

            _croweStory =
                new Discovery(
                    Reporter,
                    2,
                    "Possible Crowe party departed Red Creek northbound",
                    "red-creek-crowe-northbound-story");

            _bartenderInterviewed =
                false;

            _stableKeeperInterviewed =
                false;

            _stationAgentInterviewed =
                false;

            _northboundFact =
                null;

            _southboundFact =
                null;

            _northboundDiscovery =
                null;

            _southboundDiscovery =
                null;

            _narrativeEvaluation =
                null;
        }

        private void VerifyDevelopingState()
        {
            if (_croweStory.IsAvailable)
            {
                throw new InvalidOperationException(
                    "Crowe Story became available from the bartender alone.");
            }

            if (Reporter.Facts.Count != 1)
            {
                throw new InvalidOperationException(
                    "Reporter did not retain exactly one Fact after the bartender interview.");
            }

            Debug.Log(
                "[FrontierPress FP-02 DEVELOPING] " +
                "One proven source Fact retained; " +
                "the two-Fact Story remains unavailable.");
        }

        private void VerifyAvailableState()
        {
            if (!_croweStory.IsAvailable)
            {
                throw new InvalidOperationException(
                    "Crowe Story did not become available after both source Facts.");
            }

            if (Reporter.Facts.Count != 2)
            {
                throw new InvalidOperationException(
                    "Reporter did not retain exactly two independent source Facts.");
            }

            if (!Reporter.ReceiveDiscovery(
                    _croweStory))
            {
                throw new InvalidOperationException(
                    "Reporter did not retain the available Crowe Story.");
            }

            Debug.Log(
                "[FrontierPress FP-02 PASS] " +
                "Two asymmetric sources produced two proven Facts; " +
                $"Discovery: {_croweStory.Name}");
        }
    }
}










