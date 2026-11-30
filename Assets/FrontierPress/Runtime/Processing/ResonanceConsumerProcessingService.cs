#nullable enable

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using QSL.Core;
using QSL.Core.Runtime;
using QSL.Core.Runtime.Context;
using QSL.Core.Runtime.Packages;
using WildsEngine.Core.Abstractions;
using WildsEngine.Qsl;
using WildsCoreEngine = WildsEngine.Core.WildsEngine;
using WildsCoreOptions = WildsEngine.Core.WildsEngineOptions;

namespace FrontierPress.Processing
{
    /// <summary>
    /// Resonance-backed implementation of generic consumer processing.
    ///
    /// QSL owns binding, runtime state, evaluation, diagnostics, and
    /// provenance. Wilds owns the processing and temporal lifecycle.
    /// This service only coordinates those existing public surfaces.
    /// </summary>
    internal sealed class ResonanceConsumerProcessingService :
        IConsumerProcessingService
    {
        private sealed class ConsumerProcessingHandle :
            IConsumerProcessingHandle
        {
            public ConsumerProcessingHandle(
                object consumer,
                string bindingName,
                string consumerType,
                QslConsumerBinding binding)
            {
                Consumer =
                    consumer
                    ?? throw new ArgumentNullException(
                        nameof(consumer));

                BindingName =
                    bindingName
                    ?? throw new ArgumentNullException(
                        nameof(bindingName));

                ConsumerType =
                    consumerType
                    ?? throw new ArgumentNullException(
                        nameof(consumerType));

                Binding =
                    binding
                    ?? throw new ArgumentNullException(
                        nameof(binding));
            }

            public object Consumer { get; }

            public string BindingName { get; }

            public string ConsumerType { get; }

            internal QslConsumerBinding Binding { get; }
        }

        private sealed class Attachment
        {
            public Attachment(
                object target,
                QslStatePackage package,
                IReadOnlyCollection<string> memberNames)
            {
                Target =
                    target;

                Package =
                    package;

                MemberNames =
                    memberNames;
            }

            public object Target { get; }

            public QslStatePackage Package { get; }

            public IReadOnlyCollection<string> MemberNames { get; }
        }

        /// <summary>
        /// Dictionary comparer that treats consumer identity as exact
        /// reference identity, even when a consumer overrides equality.
        /// </summary>
        private sealed class ReferenceIdentityComparer :
            IEqualityComparer<object>
        {
            public static readonly ReferenceIdentityComparer Instance =
                new ReferenceIdentityComparer();

            private ReferenceIdentityComparer()
            {
            }

            public new bool Equals(
                object? left,
                object? right)
            {
                return
                    ReferenceEquals(
                        left,
                        right);
            }

            public int GetHashCode(
                object value)
            {
                return
                    RuntimeHelpers.GetHashCode(
                        value);
            }
        }

        private readonly QslRuntimeContext _context;
        private readonly QslEngine _qsl;
        private readonly WildsCoreEngine _wilds;
        private readonly WildsQslExecutor _executor;

        private readonly Dictionary<object, ConsumerProcessingHandle> _handles =
            new Dictionary<object, ConsumerProcessingHandle>(
                ReferenceIdentityComparer.Instance);

        private readonly Dictionary<object, HashSet<string>> _queuedMembers =
            new Dictionary<object, HashSet<string>>(
                ReferenceIdentityComparer.Instance);

        private readonly List<Attachment> _attachments =
            new List<Attachment>();

        private bool _disposed;

        public ResonanceConsumerProcessingService(
            string layer)
        {
            if (string.IsNullOrWhiteSpace(
                    layer))
            {
                throw new ArgumentException(
                    "A processing layer is required.",
                    nameof(layer));
            }

            var registry =
                new QslRuntimeRegistry();

            registry.RegisterDefaultEvaluators();

            _context =
                new QslRuntimeContext(
                    registry);

            _qsl =
                new QslEngine(
                    _context);

            var component =
                new FrontierWildsComponent(
                    layer);

            var options =
                new WildsCoreOptions
                {
                    Layer = layer
                };

            _wilds =
                new WildsCoreEngine(
                    component,
                    options);

            var initialized =
                _wilds.Initialize();

            if (!initialized &&
                !_wilds.IsInitialized)
            {
                _wilds.Dispose();

                throw new InvalidOperationException(
                    "The FrontierPress Wilds runtime failed to initialize.");
            }

            _executor =
                new WildsQslExecutor(
                    _qsl,
                    _wilds);
        }

        public int TimelineMomentCount
        {
            get
            {
                ThrowIfDisposed();

                return
                    _wilds.Timeline.Count;
            }
        }

        public int EpochTimelineCount
        {
            get
            {
                ThrowIfDisposed();

                return
                    _wilds.Epoch.Count;
            }
        }

        public IConsumerProcessingHandle Bind(
            object consumer,
            string bindingName,
            string consumerType)
        {
            ThrowIfDisposed();

            if (consumer == null)
            {
                throw new ArgumentNullException(
                    nameof(consumer));
            }

            if (_handles.TryGetValue(
                    consumer,
                    out var existing))
            {
                if (!string.Equals(
                        existing.BindingName,
                        bindingName,
                        StringComparison.Ordinal) ||
                    !string.Equals(
                        existing.ConsumerType,
                        consumerType,
                        StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "The exact consumer object is already bound with " +
                        "different binding identity.");
                }

                return
                    existing;
            }

            var binding =
                new QslConsumerBinding(
                    bindingName,
                    consumerType,
                    consumer);

            var handle =
                new ConsumerProcessingHandle(
                    consumer,
                    bindingName,
                    consumerType,
                    binding);

            _handles.Add(
                consumer,
                handle);

            return
                handle;
        }

        public bool TryGetHandle(
            object consumer,
            out IConsumerProcessingHandle? handle)
        {
            ThrowIfDisposed();

            if (consumer != null &&
                _handles.TryGetValue(
                    consumer,
                    out var existing))
            {
                handle =
                    existing;

                return true;
            }

            handle =
                null;

            return false;
        }

        public bool Attach(
            IConsumerProcessingHandle handle,
            IReadOnlyDictionary<string, object?> properties)
        {
            ThrowIfDisposed();

            var registered =
                RequireRegisteredHandle(
                    handle);

            if (properties == null)
            {
                throw new ArgumentNullException(
                    nameof(properties));
            }

            if (properties.Count == 0)
            {
                throw new ArgumentException(
                    "At least one runtime property is required.",
                    nameof(properties));
            }

            if (!_queuedMembers.TryGetValue(
                    registered.Consumer,
                    out var names))
            {
                names =
                    new HashSet<string>(
                        StringComparer.Ordinal);

                _queuedMembers.Add(
                    registered.Consumer,
                    names);
            }

            foreach (var memberName in properties.Keys)
            {
                if (string.IsNullOrWhiteSpace(
                        memberName))
                {
                    throw new ArgumentException(
                        "Runtime property names cannot be empty.",
                        nameof(properties));
                }

                if (names.Contains(
                        memberName))
                {
                    return false;
                }
            }

            var memberNames =
                new List<string>();

            foreach (var memberName in properties.Keys)
            {
                names.Add(
                    memberName);

                memberNames.Add(
                    memberName);
            }

            var package =
                new QslStatePackage(
                    registered.Consumer,
                    properties);

            _attachments.Add(
                new Attachment(
                    registered.Consumer,
                    package,
                    memberNames));

            return true;
        }

        public bool IsQueued(
            IConsumerProcessingHandle handle,
            string memberName)
        {
            ThrowIfDisposed();

            var registered =
                RequireRegisteredHandle(
                    handle);

            return
                _queuedMembers.TryGetValue(
                    registered.Consumer,
                    out var names) &&
                names.Contains(
                    memberName);
        }

        public bool IsAttached(
            IConsumerProcessingHandle handle,
            string memberName)
        {
            ThrowIfDisposed();

            var registered =
                RequireRegisteredHandle(
                    handle);

            return
                _context.AttachedState.Contains(
                    registered.Consumer,
                    memberName);
        }

        public string ReadAttached(
            IConsumerProcessingHandle handle,
            string memberName)
        {
            ThrowIfDisposed();

            var registered =
                RequireRegisteredHandle(
                    handle);

            if (!_context.AttachedState.TryGet(
                    registered.Consumer,
                    memberName,
                    out var value))
            {
                return
                    "not attached";
            }

            return
                value?.ToString()
                ?? "null";
        }

        public IReadOnlyDictionary<string, object?> GetAttachedState(
            IConsumerProcessingHandle handle)
        {
            ThrowIfDisposed();

            var registered =
                RequireRegisteredHandle(
                    handle);

            var values =
                new Dictionary<string, object?>(
                    StringComparer.Ordinal);

            if (!_queuedMembers.TryGetValue(
                    registered.Consumer,
                    out var memberNames))
            {
                return values;
            }

            foreach (var memberName in memberNames)
            {
                if (_context.AttachedState.TryGet(
                        registered.Consumer,
                        memberName,
                        out var value))
                {
                    values.Add(
                        memberName,
                        value);
                }
            }

            return values;
        }

        public async Task<IMoment> ExecuteAsync(
            IConsumerProcessingHandle handle,
            string source,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            var registered =
                RequireRegisteredHandle(
                    handle);

            var statePackages =
                new List<QslStatePackage>();

            for (var index = 0;
                 index < _attachments.Count;
                 index++)
            {
                var attachment =
                    _attachments[index];

                if (ReferenceEquals(
                        attachment.Target,
                        registered.Consumer))
                {
                    statePackages.Add(
                        attachment.Package);
                }
            }

            var request =
                new WildsQslRequest(
                    source,
                    new[]
                    {
                        registered.Binding
                    },
                    statePackages);

            return
                await _executor.ExecuteAsync(
                    request,
                    cancellationToken);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            foreach (var consumer in _handles.Keys)
            {
                _context.RemoveState(
                    consumer);
            }

            _attachments.Clear();
            _queuedMembers.Clear();
            _handles.Clear();

            _wilds.Dispose();

            _disposed =
                true;
        }

        private ConsumerProcessingHandle RequireRegisteredHandle(
            IConsumerProcessingHandle handle)
        {
            if (handle == null)
            {
                throw new ArgumentNullException(
                    nameof(handle));
            }

            if (handle is not ConsumerProcessingHandle concrete)
            {
                throw new InvalidOperationException(
                    "The processing handle was not created by this service.");
            }

            if (!_handles.TryGetValue(
                    concrete.Consumer,
                    out var registered) ||
                !ReferenceEquals(
                    registered,
                    concrete))
            {
                throw new InvalidOperationException(
                    "The processing handle is not registered with this service.");
            }

            return
                registered;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    nameof(ResonanceConsumerProcessingService));
            }
        }
    }
}
