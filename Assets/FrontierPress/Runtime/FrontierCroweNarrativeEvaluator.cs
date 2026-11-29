#nullable enable

using System;
using System.Collections.Generic;
using WildsEngine.Discoveries.Abstractions;
using WildsEngine.Discoveries.Abstractions.Clusters;
using WildsEngine.Discoveries.Abstractions.Narratives;
using WildsEngine.Discoveries.Clusters;
using WildsEngine.Discoveries.Motion;
using WildsEngine.Discoveries.Narratives;
using WildsEngine.Discoveries.Policies;
using WildsEngine.Discoveries.Surface;
using WildsEngine.Discoveries.Vectors;

namespace FrontierPress
{
    public sealed class FrontierDirectionMetric :
        IDiscoveryVectorMetric
    {
        public double GetMagnitude(
            IDiscoveryVectorPoint point)
        {
            if (point == null)
            {
                throw new ArgumentNullException(
                    nameof(point));
            }

            var sum =
                0.0;

            foreach (var component in point.Components)
            {
                sum +=
                    component.Value *
                    component.Value;
            }

            return
                Math.Sqrt(
                    sum);
        }
    }

    public sealed class FrontierNarrativeEvaluation
    {
        public FrontierNarrativeEvaluation(
            IDiscoveryNarrativeCompositionResult composition)
        {
            Composition =
                composition ??
                throw new ArgumentNullException(
                    nameof(composition));

            var rejectedDecisionCount =
                0;

            foreach (var decision in composition.Decisions)
            {
                if (!decision.CanCompose)
                {
                    rejectedDecisionCount++;
                }
            }

            RejectedDecisionCount =
                rejectedDecisionCount;
        }

        public IDiscoveryNarrativeCompositionResult Composition
        {
            get;
        }

        public int GroupCount =>
            Composition.Groups.Count;

        public int DecisionCount =>
            Composition.Decisions.Count;

        public int RejectedDecisionCount
        {
            get;
        }

        public bool HasCompetingNarratives =>
            GroupCount > 1 &&
            RejectedDecisionCount > 0;
    }

    public sealed class FrontierCroweNarrativeEvaluator
    {
        private const string Scope =
            "frontier-press.red-creek.crowe-movement";

        private const string DirectionDimension =
            "direction";

        private const string NorthboundSemanticKey =
            "crowe-movement-northbound";

        private const string SouthboundSemanticKey =
            "crowe-movement-southbound";

        private const string ConflictRelationshipKey =
            "conflicts-with";

        private const string CompatibleRelationshipKey =
            "compatible-with";

        private readonly FrontierDirectionMetric _metric =
            new FrontierDirectionMetric();

        public FrontierNarrativeEvaluation Evaluate(
            IDiscovery northboundDiscovery,
            IFact northboundFact,
            IDiscovery southboundDiscovery,
            IFact southboundFact)
        {
            if (northboundDiscovery == null)
            {
                throw new ArgumentNullException(
                    nameof(northboundDiscovery));
            }

            if (northboundFact == null)
            {
                throw new ArgumentNullException(
                    nameof(northboundFact));
            }

            if (southboundDiscovery == null)
            {
                throw new ArgumentNullException(
                    nameof(southboundDiscovery));
            }

            if (southboundFact == null)
            {
                throw new ArgumentNullException(
                    nameof(southboundFact));
            }

            var discoveries =
                new WildsDiscoveries();

            var profileId =
                Guid.NewGuid();

            var version =
                "1.0";

            var northboundMapping =
                new DiscoveryClusterMapping(
                    Guid.NewGuid(),
                    "crowe-northbound-cluster",
                    profileId,
                    "frontier-press-crowe-movement",
                    version,
                    NorthboundSemanticKey,
                    "hypersphere",
                    new Dictionary<string, double>
                    {
                        { DirectionDimension, 1.0 }
                    },
                    0.25);

            var southboundMapping =
                new DiscoveryClusterMapping(
                    Guid.NewGuid(),
                    "crowe-southbound-cluster",
                    profileId,
                    "frontier-press-crowe-movement",
                    version,
                    SouthboundSemanticKey,
                    "hypersphere",
                    new Dictionary<string, double>
                    {
                        { DirectionDimension, -1.0 }
                    },
                    0.25);

            var persistencePolicy =
                new MinimumClusterPersistencePolicy(
                    "frontier-press-single-observation-persistence",
                    1,
                    1.0,
                    1.0);

            var stabilityMetric =
                new BoundaryVarianceClusterStabilityMetric(
                    "frontier-press-boundary-variance");

            var recognitionPolicy =
                new PersistentClusterRecognitionPolicy(
                    "frontier-press-persistent-cluster");

            var geometryProfile =
                new DiscoveryGeometryProfile(
                    profileId,
                    "frontier-press-crowe-movement",
                    version,
                    Scope,
                    new IDiscoveryClusterMapping[]
                    {
                        northboundMapping,
                        southboundMapping
                    },
                    persistencePolicy,
                    stabilityMetric,
                    recognitionPolicy);

            var geometryRegistration =
                discoveries.Geometry.Register(
                    geometryProfile);

            var northboundRecognition =
                ObserveDirection(
                    discoveries,
                    northboundDiscovery,
                    northboundFact,
                    1.0,
                    NorthboundSemanticKey,
                    "frontier-press.crowe.northbound");

            var southboundRecognition =
                ObserveDirection(
                    discoveries,
                    southboundDiscovery,
                    southboundFact,
                    -1.0,
                    SouthboundSemanticKey,
                    "frontier-press.crowe.southbound");

            if (!northboundRecognition.IsRecognized ||
                !southboundRecognition.IsRecognized)
            {
                throw new InvalidOperationException(
                    "Both directional Discoveries must be recognized before narrative composition.");
            }

            var population =
                discoveries.Narratives.CreatePopulation(
                    geometryRegistration.Id,
                    new IDiscoveryClusterRecognitionResult[]
                    {
                        northboundRecognition,
                        southboundRecognition
                    });

            var conflictRelationship =
                new DiscoveryNarrativeRelationshipDefinition(
                    Guid.NewGuid(),
                    "crowe-direction-conflict",
                    NorthboundSemanticKey,
                    SouthboundSemanticKey,
                    ConflictRelationshipKey);

            var narrativeProfile =
                new DiscoveryNarrativeProfile(
                    "frontier-press-crowe-narratives",
                    Scope,
                    new RelationshipKeyNarrativeCompositionPolicy(
                        CompatibleRelationshipKey,
                        "frontier-press-compatible-narratives"),
                    new RecognitionCentroidDistanceNarrativeMetric(
                        "frontier-press-direction-distance"),
                    new IDiscoveryNarrativeRelationshipDefinition[]
                    {
                        conflictRelationship
                    });

            var narrativeRegistration =
                discoveries.Narratives.Register(
                    narrativeProfile);

            var composition =
                discoveries.Narratives.Compose(
                    population,
                    narrativeRegistration.Id);

            return
                new FrontierNarrativeEvaluation(
                    composition);
        }

        private IDiscoveryClusterRecognitionResult ObserveDirection(
            WildsDiscoveries discoveries,
            IDiscovery discovery,
            IFact fact,
            double direction,
            string semanticKey,
            string historyKey)
        {
            if (!ReferenceEquals(
                    discovery.Entity,
                    fact.Entity))
            {
                throw new InvalidOperationException(
                    "Directional Discovery and contributing Fact must belong to the exact same Entity.");
            }

            var input =
                new DiscoveryVectorInput(
                    discovery,
                    fact);

            var component =
                new DiscoveryVectorComponent(
                    DirectionDimension,
                    direction);

            var contribution =
                new DiscoveryVectorContribution(
                    input,
                    DirectionDimension,
                    direction,
                    1.0,
                    fact);

            var vector =
                new DiscoveryVector(
                    new IDiscoveryVectorComponent[]
                    {
                        component
                    },
                    new IDiscoveryVectorContribution[]
                    {
                        contribution
                    },
                    Array.Empty<IDiscoveryVectorMotion>(),
                    _metric,
                    DateTimeOffset.UtcNow);

            var evaluation =
                new DiscoveryVectorEvaluation(
                    vector,
                    Guid.NewGuid(),
                    DateTimeOffset.UtcNow);

            var observation =
                discoveries.Geometry.Observe(
                    evaluation,
                    semanticKey,
                    historyKey);

            return
                observation.Recognition;
        }
    }
}
