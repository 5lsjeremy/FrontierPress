#nullable enable

namespace FrontierPress.Model
{
    /// <summary>
    /// Consumer-owned rule or configuration associated with a
    /// FrontierPress object.
    ///
    /// A policy supplies FrontierPress meaning. It does not replace QSL
    /// evaluation, Wilds lifecycle processing, or Discoveries knowledge.
    /// </summary>
    public interface IFrontierPolicy :
        IFrontierObject
    {
        string PolicyKind { get; }
    }
}
