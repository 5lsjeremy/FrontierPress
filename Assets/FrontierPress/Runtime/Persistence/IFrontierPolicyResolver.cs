#nullable enable

using FrontierPress.Model;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Resolves authored ScriptableObject policy definitions by stable slug.
    ///
    /// Save data references policy assets; it does not duplicate them.
    /// </summary>
    public interface IFrontierPolicyResolver
    {
        bool TryResolve(
            string slug,
            out IFrontierPolicy? policy);
    }
}
