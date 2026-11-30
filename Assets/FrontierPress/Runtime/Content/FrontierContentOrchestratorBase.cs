#nullable enable

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FrontierPress.Model;
using FrontierPress.Processing;
using FrontierPress.World;
using UnityEngine;
using WildsEngine.Core.Abstractions;

namespace FrontierPress.Content
{
    /// <summary>
    /// Reusable Unity lifecycle and world-service foundation for one
    /// FrontierPress content unit.
    ///
    /// Derived content owns its characters, locations, events, policies,
    /// interactions, and narrative meaning. This base owns only the
    /// repeatable relationship between that content and the persistent
    /// FrontierPress world.
    /// </summary>
    public abstract class FrontierContentOrchestratorBase :
        MonoBehaviour
    {
        private sealed class ReferenceIdentityComparer :
            IEqualityComparer<IFrontierObject>
        {
            public static readonly ReferenceIdentityComparer Instance =
                new ReferenceIdentityComparer();

            private ReferenceIdentityComparer()
            {
            }

            public bool Equals(
                IFrontierObject? left,
                IFrontierObject? right)
            {
                return
                    ReferenceEquals(
                        left,
                        right);
            }

            public int GetHashCode(
                IFrontierObject value)
            {
                return
                    RuntimeHelpers.GetHashCode(
                        value);
            }
        }

        private readonly Dictionary<IFrontierObject, IConsumerProcessingHandle>
            _consumerHandles =
                new Dictionary<IFrontierObject, IConsumerProcessingHandle>(
                    ReferenceIdentityComparer.Instance);

        private IFrontierWorldRuntime _world = null!;

        private IConsumerProcessingService _processing = null!;

        private bool _initialized;

        private bool _released;

        public bool IsContentReady =>
            _initialized &&
            !_released &&
            _world != null &&
            _world.IsReady &&
            _processing != null;

        public int WorldObjectCount =>
            HasActiveWorld
                ? _world.Objects.Count
                : 0;

        public int TimelineMomentCount =>
            HasActiveProcessing
                ? _processing.TimelineMomentCount
                : 0;

        public int EpochTimelineCount =>
            HasActiveProcessing
                ? _processing.EpochTimelineCount
                : 0;

        private bool HasActiveWorld =>
            !_released &&
            _world != null &&
            _world.IsReady;

        private bool HasActiveProcessing =>
            HasActiveWorld &&
            _processing != null;

        protected IFrontierWorldRuntime World
        {
            get
            {
                RequireInitializingOrReady();

                return
                    _world;
            }
        }

        protected IFrontierObjectRegistry Objects
        {
            get
            {
                RequireInitializingOrReady();

                return
                    _world.Objects;
            }
        }

        protected IConsumerProcessingService Processing
        {
            get
            {
                RequireInitializingOrReady();

                return
                    _processing;
            }
        }

        /// <summary>
        /// Called first after the persistent world has been resolved.
        ///
        /// Create or resolve the logical objects needed by this content.
        /// Do not bind consumers in this hook.
        /// </summary>
        protected abstract void CreateContent();

        /// <summary>
        /// Called after CreateContent.
        ///
        /// Register logical world objects and bind any objects that
        /// participate in QSL/Wilds processing.
        /// </summary>
        protected abstract void RegisterContent();

        /// <summary>
        /// Called after registration.
        ///
        /// Associate authored policies, establish legitimate authored
        /// initial state, and configure chapter/content relationships.
        /// </summary>
        protected virtual void ConfigureContent()
        {
        }

        /// <summary>
        /// Called after the complete reusable initialization sequence.
        /// </summary>
        protected virtual void OnContentReady()
        {
        }

        /// <summary>
        /// Called before chapter-local references are released.
        ///
        /// The persistent world and shared processing service remain alive.
        /// </summary>
        protected virtual void OnContentReleased()
        {
        }

        protected virtual IFrontierWorldRuntime ResolveWorld()
        {
            return
                FrontierWorldRuntime.Instance;
        }

        protected bool RegisterWorldObject(
            IFrontierObject value)
        {
            RequireInitializingOrReady();

            if (value == null)
            {
                throw new ArgumentNullException(
                    nameof(value));
            }

            if (_world.Objects.Register(
                    value))
            {
                return true;
            }

            if (!_world.Objects.TryGet(
                    value.Slug,
                    out var existing) ||
                !ReferenceEquals(
                    existing,
                    value))
            {
                throw new InvalidOperationException(
                    $"World object slug '{value.Slug}' is already registered " +
                    "to a different logical object.");
            }

            return false;
        }

        protected IConsumerProcessingHandle BindConsumer(
            IFrontierObject value,
            string bindingName,
            string? consumerType = null)
        {
            RequireInitializingOrReady();

            if (value == null)
            {
                throw new ArgumentNullException(
                    nameof(value));
            }

            if (string.IsNullOrWhiteSpace(
                    bindingName))
            {
                throw new ArgumentException(
                    "A QSL consumer binding name is required.",
                    nameof(bindingName));
            }

            RegisterWorldObject(
                value);

            var resolvedConsumerType =
                string.IsNullOrWhiteSpace(
                    consumerType)
                    ? value.GetType().Name
                    : consumerType.Trim();

            var handle =
                _processing.Bind(
                    value,
                    bindingName.Trim(),
                    resolvedConsumerType);

            if (_consumerHandles.TryGetValue(
                    value,
                    out var existing))
            {
                if (!ReferenceEquals(
                        existing,
                        handle))
                {
                    throw new InvalidOperationException(
                        $"World object '{value.Slug}' returned a different " +
                        "processing handle after it was already bound.");
                }

                return
                    existing;
            }

            _consumerHandles.Add(
                value,
                handle);

            return
                handle;
        }

        protected bool TryGetConsumerHandle(
            IFrontierObject value,
            out IConsumerProcessingHandle? handle)
        {
            RequireInitializingOrReady();

            if (value == null)
            {
                handle =
                    null;

                return false;
            }

            return
                _consumerHandles.TryGetValue(
                    value,
                    out handle);
        }

        protected IConsumerProcessingHandle GetConsumerHandle(
            IFrontierObject value)
        {
            if (!TryGetConsumerHandle(
                    value,
                    out var handle) ||
                handle == null)
            {
                throw new InvalidOperationException(
                    $"World object '{value.Slug}' has no processing handle " +
                    "in this content orchestrator.");
            }

            return
                handle;
        }

        protected bool AttachState(
            IFrontierObject value,
            IReadOnlyDictionary<string, object?> properties)
        {
            return
                Processing.Attach(
                    GetConsumerHandle(
                        value),
                    properties);
        }

        protected bool IsStateAttached(
            IFrontierObject value,
            string memberName)
        {
            return
                Processing.IsAttached(
                    GetConsumerHandle(
                        value),
                    memberName);
        }

        protected string ReadAttachedState(
            IFrontierObject value,
            string memberName)
        {
            return
                Processing.ReadAttached(
                    GetConsumerHandle(
                        value),
                    memberName);
        }

        protected System.Threading.Tasks.Task<IMoment> ProcessAsync(
            IFrontierObject value,
            string source)
        {
            return
                Processing.ExecuteAsync(
                    GetConsumerHandle(
                        value),
                    source);
        }

        private void Awake()
        {
            if (_initialized)
            {
                return;
            }

            _world =
                ResolveWorld()
                ?? throw new InvalidOperationException(
                    "Frontier content could not resolve a world runtime.");

            if (!_world.IsReady)
            {
                throw new InvalidOperationException(
                    "Frontier world runtime is not ready.");
            }

            _processing =
                _world.Processing;

            CreateContent();
            RegisterContent();
            ConfigureContent();

            _initialized =
                true;

            OnContentReady();
        }

        private void OnDestroy()
        {
            if (_released)
            {
                return;
            }

            _released =
                true;

            OnContentReleased();

            _consumerHandles.Clear();

            _processing =
                null!;

            _world =
                null!;

            _initialized =
                false;
        }

        private void RequireReady()
        {
            if (!IsContentReady)
            {
                throw new InvalidOperationException(
                    $"{GetType().Name} content orchestration is not ready.");
            }
        }

        private void RequireInitializingOrReady()
        {
            if (_released ||
                _world == null ||
                !_world.IsReady ||
                _processing == null)
            {
                throw new InvalidOperationException(
                    $"{GetType().Name} cannot register world content " +
                    "outside its active orchestration lifecycle.");
            }
        }
    }
}
