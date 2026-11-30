#nullable enable

using FrontierPress.Model;
using FrontierPress.World;
using UnityEngine;

namespace FrontierPress.Presentation
{
    /// <summary>
    /// Materializes Unity presentation for an already-existing logical
    /// world object.
    ///
    /// Destroying the returned GameObject does not destroy or unregister
    /// the logical world object.
    /// </summary>
    public interface IFrontierPresentationResolver
    {
        bool CanMaterialize(
            IFrontierObject value);

        GameObject Materialize(
            IFrontierWorldRuntime world,
            IFrontierObject value,
            Transform? parent = null);
    }
}
