#nullable enable

using System;
using System.Collections.Generic;
using UnityEngine;
using FrontierPress.Processing;
using FrontierPress.World;
using FrontierPress.Persistence;
using FrontierPress.Content;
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

    public sealed class FrontierPressFirstStory :
        FrontierContentOrchestratorBase
    {
        private readonly BartenderStatementProof _bartenderProof =
            new BartenderStatementProof();

        private readonly StableObservationProof _stableProof =
            new StableObservationProof();

        private readonly StationObservationProof _stationProof =
            new StationObservationProof();


        private IConsumerProcessingHandle _bartenderHandle = null!;

        private IConsumerProcessingHandle _stableKeeperHandle = null!;

        private IConsumerProcessingHandle _stationAgentHandle = null!;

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

        public bool WorldReady =>
            IsContentReady;

        public int ProcessingTimelineMoments =>
            TimelineMomentCount;

        public int ProcessingEpochTimelines =>
            EpochTimelineCount;

        public bool ProcessingReady =>
            IsContentReady &&
            _bartenderHandle != null &&
            _stableKeeperHandle != null &&
            _stationAgentHandle != null;

        public bool ProcessingProbeComplete { get; private set; }

        public bool AsymmetricStateProbeComplete { get; private set; }

        public bool PersistenceRoundTripComplete { get; private set; }

        public string SilasPressure =>
            ProcessingReady
                ? Processing.ReadAttached(
                    _bartenderHandle,
                    "Pressure")
                : "not attached";

        public string SilasFear =>
            ProcessingReady
                ? Processing.ReadAttached(
                    _bartenderHandle,
                    "Fear")
                : "not attached";

        public string ClaraPressure =>
            ProcessingReady
                ? Processing.ReadAttached(
                    _stableKeeperHandle,
                    "Pressure")
                : "not attached";

        public string ClaraFear =>
            ProcessingReady
                ? Processing.ReadAttached(
                    _stableKeeperHandle,
                    "Fear")
                : "not attached";

        public string EliasPressure =>
            ProcessingReady
                ? Processing.ReadAttached(
                    _stationAgentHandle,
                    "Pressure")
                : "not attached";

        public string EliasFear =>
            ProcessingReady
                ? Processing.ReadAttached(
                    _stationAgentHandle,
                    "Fear")
                : "not attached";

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

        public async void RunAsymmetricStateProbe()
        {
            if (!ProcessingReady ||
                AsymmetricStateProbeComplete)
            {
                return;
            }

            try
            {
                var timelineBaseline =
                    TimelineMomentCount;

                var silasAttached =
                    Processing.Attach(
                        _bartenderHandle,
                        new Dictionary<string, object?>
                        {
                            { "Pressure", 20.0 }
                        });

                var claraAttached =
                    Processing.Attach(
                        _stableKeeperHandle,
                        new Dictionary<string, object?>
                        {
                            { "Pressure", 70.0 },
                            { "Fear", 40.0 }
                        });

                if (!silasAttached ||
                    !claraAttached)
                {
                    throw new InvalidOperationException(
                        "Expected asymmetric runtime vocabulary could not be queued.");
                }

                if (Processing.IsQueued(
                        _stationAgentHandle,
                        "Pressure") ||
                    Processing.IsQueued(
                        _stationAgentHandle,
                        "Fear"))
                {
                    throw new InvalidOperationException(
                        "Elias received runtime vocabulary implicitly.");
                }

                var silasMoment =
                    await Processing.ExecuteAsync(
                        _bartenderHandle,
                        "silas.Pressure = silas.Pressure + 5");

                VerifyCompletedMoment(
                    silasMoment,
                    timelineBaseline + 1,
                    "Silas Pressure");

                var claraMoment =
                    await Processing.ExecuteAsync(
                        _stableKeeperHandle,
                        "clara.Pressure = clara.Pressure + 5");

                VerifyCompletedMoment(
                    claraMoment,
                    timelineBaseline + 2,
                    "Clara Pressure");

                var claraFearMoment =
                    await Processing.ExecuteAsync(
                        _stableKeeperHandle,
                        "clara.Fear = clara.Fear + 10");

                VerifyCompletedMoment(
                    claraFearMoment,
                    timelineBaseline + 3,
                    "Clara Fear");

                var silasFearMoment =
                    await Processing.ExecuteAsync(
                        _bartenderHandle,
                        "silas.Fear");

                if (silasFearMoment.Exception == null)
                {
                    throw new InvalidOperationException(
                        "Silas unexpectedly resolved Fear without native or attached vocabulary.");
                }

                if (TimelineMomentCount !=
                    timelineBaseline + 4)
                {
                    throw new InvalidOperationException(
                        "Silas missing-state failure was not recorded as the fourth Moment.");
                }

                if (Processing.IsAttached(
                        _bartenderHandle,
                        "Fear"))
                {
                    throw new InvalidOperationException(
                        "Failed QSL processing invented Fear for Silas.");
                }

                if (Processing.IsAttached(
                        _stationAgentHandle,
                        "Pressure") ||
                    Processing.IsAttached(
                        _stationAgentHandle,
                        "Fear"))
                {
                    throw new InvalidOperationException(
                        "Elias received attached state from another character.");
                }

                AsymmetricStateProbeComplete =
                    true;

                Debug.Log(
                    "[FrontierPress FP-06C2 ASYMMETRY PASS] " +
                    $"Silas Pressure: {SilasPressure} | " +
                    $"Silas Fear: {SilasFear} | " +
                    $"Clara Pressure: {ClaraPressure} | " +
                    $"Clara Fear: {ClaraFear} | " +
                    $"Elias Pressure: {EliasPressure} | " +
                    $"Elias Fear: {EliasFear} | " +
                    $"Added moments: 4 | " +
                    $"Timeline total: {TimelineMomentCount}");

                await FrontierWorldDiskRoundTripProof.RunAsync(
                    World,
                    StableKeeper);

                PersistenceRoundTripComplete =
                    true;
            }
            catch (Exception exception)
            {
                Debug.LogException(
                    exception);
            }
        }

        private void VerifyCompletedMoment(
            IMoment moment,
            int expectedTimelineCount,
            string label)
        {
            if (moment == null)
            {
                throw new InvalidOperationException(
                    $"{label} returned no Wilds Moment.");
            }

            if (moment.Exception != null)
            {
                throw new InvalidOperationException(
                    $"{label} processing failed.",
                    moment.Exception);
            }

            if (TimelineMomentCount !=
                expectedTimelineCount)
            {
                throw new InvalidOperationException(
                    $"{label} expected Timeline count " +
                    $"{expectedTimelineCount} but observed " +
                    $"{TimelineMomentCount}.");
            }

            Debug.Log(
                "[FrontierPress FP-06C2 MOMENT] " +
                $"{label} | " +
                $"Outcome: {moment.Outcome} | " +
                $"Result: {moment.Result ?? "(null)"} | " +
                $"Moment: {moment.Id} | " +
                $"Timeline: {TimelineMomentCount}");
        }
        public async void RunCharacterProcessingProbe()
        {
            if (!ProcessingReady ||
                ProcessingProbeComplete)
            {
                return;
            }

            try
            {
                var timelineBaseline =
                    TimelineMomentCount;

                await VerifyNativeCharacterRead(
                    _bartenderHandle,
                    "silas.DisplayName",
                    Bartender.DisplayName,
                    timelineBaseline + 1,
                    "Silas");

                await VerifyNativeCharacterRead(
                    _stableKeeperHandle,
                    "clara.DisplayName",
                    StableKeeper.DisplayName,
                    timelineBaseline + 2,
                    "Clara");

                await VerifyNativeCharacterRead(
                    _stationAgentHandle,
                    "elias.DisplayName",
                    StationAgent.DisplayName,
                    timelineBaseline + 3,
                    "Elias");

                ProcessingProbeComplete =
                    true;

                Debug.Log(
                    "[FrontierPress FP-06C1 PROCESSING PASS] " +
                    $"Added moments: 3 | " +
                    $"Timeline total: {TimelineMomentCount} | " +
                    $"Epoch timelines: {Processing.EpochTimelineCount}");
            }
            catch (Exception exception)
            {
                Debug.LogException(
                    exception);
            }
        }

        private async System.Threading.Tasks.Task VerifyNativeCharacterRead(
            IConsumerProcessingHandle handle,
            string source,
            string expected,
            int expectedTimelineCount,
            string label)
        {
            var moment =
                await Processing.ExecuteAsync(
                    handle,
                    source);

            if (moment == null)
            {
                throw new InvalidOperationException(
                    $"{label} processing returned no Wilds Moment.");
            }

            if (moment.Exception != null)
            {
                throw new InvalidOperationException(
                    $"{label} processing failed.",
                    moment.Exception);
            }

            var actual =
                moment.Result?.ToString()
                ?? string.Empty;

            if (!string.Equals(
                    actual,
                    expected,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"{label} native read returned '{actual}' " +
                    $"instead of '{expected}'.");
            }

            if (TimelineMomentCount !=
                expectedTimelineCount)
            {
                throw new InvalidOperationException(
                    $"{label} expected Timeline count " +
                    $"{expectedTimelineCount} but observed " +
                    $"{TimelineMomentCount}.");
            }

            Debug.Log(
                "[FrontierPress FP-06C1 PROCESSING] " +
                $"{label} | " +
                $"Binding: {handle.BindingName} | " +
                $"Result: {actual} | " +
                $"Moment: {moment.Id} | " +
                $"Outcome: {moment.Outcome} | " +
                $"Timeline: {TimelineMomentCount}");
        }
        protected override void RegisterContent()
        {
            var timelineBaseline =
                TimelineMomentCount;

            _bartenderHandle =
                BindConsumer(
                    Bartender,
                    "silas",
                    nameof(BartenderSource));

            _stableKeeperHandle =
                BindConsumer(
                    StableKeeper,
                    "clara",
                    nameof(StableKeeperSource));

            _stationAgentHandle =
                BindConsumer(
                    StationAgent,
                    "elias",
                    nameof(StationAgentSource));

            VerifyProcessingBindings(
                timelineBaseline);

            Debug.Log(
                "[FrontierPress WORLD STORY READY] " +
                $"Objects: {WorldObjectCount} | " +
                $"Timeline moments: {TimelineMomentCount} | " +
                $"Epoch timelines: {EpochTimelineCount}");
        }
        private void VerifyProcessingBindings(
            int timelineBaseline)
        {
            if (!ReferenceEquals(
                    _bartenderHandle.Consumer,
                    Bartender))
            {
                throw new InvalidOperationException(
                    "Silas processing handle lost the exact bartender object.");
            }

            if (!ReferenceEquals(
                    _stableKeeperHandle.Consumer,
                    StableKeeper))
            {
                throw new InvalidOperationException(
                    "Clara processing handle lost the exact stable keeper object.");
            }

            if (!ReferenceEquals(
                    _stationAgentHandle.Consumer,
                    StationAgent))
            {
                throw new InvalidOperationException(
                    "Elias processing handle lost the exact station agent object.");
            }

            if (ReferenceEquals(
                    _bartenderHandle,
                    _stableKeeperHandle) ||
                ReferenceEquals(
                    _bartenderHandle,
                    _stationAgentHandle) ||
                ReferenceEquals(
                    _stableKeeperHandle,
                    _stationAgentHandle))
            {
                throw new InvalidOperationException(
                    "Different Red Creek characters unexpectedly share a processing handle.");
            }

            VerifyRetrievedHandle(
                Bartender,
                _bartenderHandle,
                "Silas");

            VerifyRetrievedHandle(
                StableKeeper,
                _stableKeeperHandle,
                "Clara");

            VerifyRetrievedHandle(
                StationAgent,
                _stationAgentHandle,
                "Elias");

            if (TimelineMomentCount !=
                timelineBaseline)
            {
                throw new InvalidOperationException(
                    "Binding characters unexpectedly changed the persistent " +
                    "world Timeline.");
            }

            Debug.Log(
                "[FrontierPress FP-06C1 BINDING] " +
                $"Silas {Bartender.Id} -> {_bartenderHandle.BindingName} | " +
                $"Clara {StableKeeper.Id} -> {_stableKeeperHandle.BindingName} | " +
                $"Elias {StationAgent.Id} -> {_stationAgentHandle.BindingName} | " +
                $"Timeline moments: {TimelineMomentCount}");
        }

        private void VerifyRetrievedHandle(
            object consumer,
            IConsumerProcessingHandle expected,
            string label)
        {
            if (!Processing.TryGetHandle(
                    consumer,
                    out var retrieved) ||
                retrieved == null ||
                !ReferenceEquals(
                    retrieved,
                    expected))
            {
                throw new InvalidOperationException(
                    $"{label} processing handle could not be retrieved by exact consumer.");
            }
        }
        protected override void CreateContent()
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
        }

        protected override void ConfigureContent()
        {
            ProcessingProbeComplete =
                false;

            AsymmetricStateProbeComplete =
                false;

            PersistenceRoundTripComplete =
                false;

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










