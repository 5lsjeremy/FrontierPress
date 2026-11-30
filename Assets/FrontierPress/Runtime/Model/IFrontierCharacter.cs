#nullable enable

using System.Collections.Generic;

namespace FrontierPress.Model
{
    /// <summary>
    /// Consumer-owned character identity and composition surface.
    ///
    /// Role and Status are flexible FrontierPress classifications.
    /// Runtime experience remains QSL attached state.
    /// </summary>
    public interface IFrontierCharacter :
        IFrontierObject
    {
        string DisplayName { get; }

        string Role { get; }

        IReadOnlyList<IFrontierPolicy> Policies { get; }

        bool HasPolicy(
            string policySlug);
    }
}
