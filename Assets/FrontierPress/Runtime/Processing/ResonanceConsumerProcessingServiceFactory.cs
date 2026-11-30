#nullable enable

using System;

namespace FrontierPress.Processing
{
    /// <summary>
    /// Creates the production Resonance-backed processing service.
    /// </summary>
    public sealed class ResonanceConsumerProcessingServiceFactory :
        IConsumerProcessingServiceFactory
    {
        public IConsumerProcessingService Create(
            string layer)
        {
            if (string.IsNullOrWhiteSpace(
                    layer))
            {
                throw new ArgumentException(
                    "A processing layer is required.",
                    nameof(layer));
            }

            return
                new ResonanceConsumerProcessingService(
                    layer);
        }
    }
}
