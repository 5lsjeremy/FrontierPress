#nullable enable

using System;
using FrontierPress.Processing;
using UnityEngine;

namespace FrontierPress.World
{
    /// <summary>
    /// Persistent FrontierPress world composition root.
    ///
    /// Owns the living object registry and the shared Resonance-backed
    /// processing runtime. Chapter and presentation lifecycles are
    /// downstream from this world lifetime.
    /// </summary>
    [DefaultExecutionOrder(-10000)]
    public sealed class FrontierWorldRuntime :
        MonoBehaviour,
        IFrontierWorldRuntime
    {
        private const string RuntimeObjectName =
            "[FrontierPress World Runtime]";

        private const string ProcessingLayer =
            "frontier-press.world";

        private static FrontierWorldRuntime? _instance;

        private IFrontierObjectRegistry _objects = null!;

        private IConsumerProcessingService _processing = null!;

        private bool _ownsProcessing;

        private bool _initialized;

        private bool _quitting;

        public static bool HasInstance =>
            _instance != null;

        public static FrontierWorldRuntime Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                var existing =
                    FindFirstObjectByType<FrontierWorldRuntime>();

                if (existing != null)
                {
                    existing.EnsureInitialized();

                    return existing;
                }

                var host =
                    new GameObject(
                        RuntimeObjectName);

                var created =
                    host.AddComponent<FrontierWorldRuntime>();

                created.EnsureInitialized();

                return created;
            }
        }

        public bool IsReady =>
            _initialized &&
            _objects != null &&
            _processing != null;

        public IFrontierObjectRegistry Objects
        {
            get
            {
                EnsureInitialized();

                return _objects;
            }
        }

        public IConsumerProcessingService Processing
        {
            get
            {
                EnsureInitialized();

                return _processing;
            }
        }

        public int TimelineMomentCount =>
            Processing.TimelineMomentCount;

        public int EpochTimelineCount =>
            Processing.EpochTimelineCount;

        private void Awake()
        {
            if (_instance != null &&
                !ReferenceEquals(
                    _instance,
                    this))
            {
                Destroy(
                    gameObject);

                return;
            }

            _instance =
                this;

            DontDestroyOnLoad(
                gameObject);

            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            if (_quitting)
            {
                throw new InvalidOperationException(
                    "Frontier world runtime cannot initialize while quitting.");
            }

            if (_instance == null)
            {
                _instance =
                    this;
            }

            _objects =
                new FrontierObjectRegistry();

            var factory =
                new ResonanceConsumerProcessingServiceFactory();

            _processing =
                factory.Create(
                    ProcessingLayer);

            _ownsProcessing =
                true;

            _initialized =
                true;

            Debug.Log(
                "[FrontierPress WORLD READY] " +
                $"Objects: {_objects.Count} | " +
                $"Timeline moments: {_processing.TimelineMomentCount} | " +
                $"Epoch timelines: {_processing.EpochTimelineCount}");
        }

        /// <summary>
        /// Allows controlled tooling/tests to supply a processing runtime
        /// before initialization.
        ///
        /// The world does not dispose externally-owned processing.
        /// </summary>
        public void UseExternalProcessing(
            IConsumerProcessingService processing)
        {
            if (processing == null)
            {
                throw new ArgumentNullException(
                    nameof(processing));
            }

            if (_initialized)
            {
                throw new InvalidOperationException(
                    "Processing must be supplied before world initialization.");
            }

            _objects =
                new FrontierObjectRegistry();

            _processing =
                processing;

            _ownsProcessing =
                false;

            _initialized =
                true;
        }

        private void OnApplicationQuit()
        {
            _quitting =
                true;
        }

        private void OnDestroy()
        {
            if (!ReferenceEquals(
                    _instance,
                    this))
            {
                return;
            }

            if (_ownsProcessing &&
                _processing != null)
            {
                _processing.Dispose();
            }

            _initialized =
                false;

            _ownsProcessing =
                false;

            _processing =
                null!;

            _objects =
                null!;

            _instance =
                null;
        }
    }
}
