#nullable enable

using System;
using FrontierPress.Processing;

namespace FrontierPress.World
{
    /// <summary>
    /// Non-Unity, non-singleton logical world used by hydration,
    /// tooling, tests, previews, and isolated content processing.
    ///
    /// The instance owns its registry and processing runtime.
    /// </summary>
    public sealed class FrontierIsolatedWorldRuntime :
        IFrontierWorldRuntime,
        IDisposable
    {
        private readonly IFrontierObjectRegistry _objects;
        private readonly IConsumerProcessingService _processing;

        private bool _disposed;

        public FrontierIsolatedWorldRuntime(
            string processingLayer)
        {
            if (string.IsNullOrWhiteSpace(
                    processingLayer))
            {
                throw new ArgumentException(
                    "An isolated processing layer is required.",
                    nameof(processingLayer));
            }

            _objects =
                new FrontierObjectRegistry();

            var factory =
                new ResonanceConsumerProcessingServiceFactory();

            _processing =
                factory.Create(
                    processingLayer.Trim());
        }

        public bool IsReady =>
            !_disposed;

        public IFrontierObjectRegistry Objects
        {
            get
            {
                ThrowIfDisposed();

                return _objects;
            }
        }

        public IConsumerProcessingService Processing
        {
            get
            {
                ThrowIfDisposed();

                return _processing;
            }
        }

        public int TimelineMomentCount =>
            Processing.TimelineMomentCount;

        public int EpochTimelineCount =>
            Processing.EpochTimelineCount;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _processing.Dispose();
            _objects.Clear();

            _disposed =
                true;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    nameof(FrontierIsolatedWorldRuntime));
            }
        }
    }
}
