#nullable enable

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WildsEngine.Core.Abstractions;

namespace FrontierPress.Processing
{
    /// <summary>
    /// Immutable registration for one exact consumer-owned object.
    ///
    /// The handle exposes consumer identity needed by FrontierPress while
    /// hiding the underlying QSL binding implementation.
    /// </summary>
    public interface IConsumerProcessingHandle
    {
        object Consumer { get; }

        string BindingName { get; }

        string ConsumerType { get; }
    }

    /// <summary>
    /// Generic consumer processing boundary over Resonance.
    ///
    /// This contract contains no FrontierPress domain vocabulary. It can
    /// process sources, reporters, locations, interactions, editions, or
    /// any other consumer-owned object.
    /// </summary>
    public interface IConsumerProcessingService :
        IDisposable
    {
        int TimelineMomentCount { get; }

        int EpochTimelineCount { get; }

        IConsumerProcessingHandle Bind(
            object consumer,
            string bindingName,
            string consumerType);

        bool TryGetHandle(
            object consumer,
            out IConsumerProcessingHandle? handle);

        bool Attach(
            IConsumerProcessingHandle handle,
            IReadOnlyDictionary<string, object?> properties);

        bool IsQueued(
            IConsumerProcessingHandle handle,
            string memberName);

        bool IsAttached(
            IConsumerProcessingHandle handle,
            string memberName);

        string ReadAttached(
            IConsumerProcessingHandle handle,
            string memberName);

        IReadOnlyDictionary<string, object?> GetAttachedState(
            IConsumerProcessingHandle handle);

        Task<IMoment> ExecuteAsync(
            IConsumerProcessingHandle handle,
            string source,
            CancellationToken cancellationToken = default);
    }
}
