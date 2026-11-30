#nullable enable

using FrontierPress.World;

namespace FrontierPress.Persistence
{
    /// <summary>
    /// Save-slot/file boundary.
    ///
    /// Implementations may serialize structured snapshots to JSON under
    /// Unity's persistent-data location.
    /// </summary>
    public interface IFrontierSaveStore
    {
        bool Exists(
            string slot);

        void Save(
            string slot,
            FrontierWorldSnapshot snapshot);

        FrontierWorldSnapshot Load(
            string slot);

        bool Delete(
            string slot);
    }
}
