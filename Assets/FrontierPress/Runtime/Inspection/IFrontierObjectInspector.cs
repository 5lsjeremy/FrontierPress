#nullable enable

using FrontierPress.Model;
using FrontierPress.World;

namespace FrontierPress.Inspection
{
    public interface IFrontierObjectInspector
    {
        FrontierObjectInspection Inspect(
            IFrontierWorldRuntime world,
            IFrontierObject value);
    }
}
