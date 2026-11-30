#nullable enable

namespace FrontierPress.Processing
{
    /// <summary>
    /// Construction boundary for a consumer processing service.
    ///
    /// FrontierPress gameplay depends on this abstraction rather than
    /// constructing QSL or Wilds runtime objects directly.
    /// </summary>
    public interface IConsumerProcessingServiceFactory
    {
        IConsumerProcessingService Create(
            string layer);
    }
}
