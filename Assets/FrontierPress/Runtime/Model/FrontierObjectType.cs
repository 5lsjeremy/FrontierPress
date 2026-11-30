#nullable enable

namespace FrontierPress.Model
{
    /// <summary>
    /// Stable, coarse-grained classifications for meaningful
    /// FrontierPress consumer-owned objects.
    ///
    /// Primary type identifies the object's fundamental category.
    /// Additional types may identify other legitimate capabilities or
    /// classifications discovered during play.
    /// </summary>
    public enum FrontierObjectType
    {
        Unknown = 0,

        Character = 1,
        Source = 2,
        Location = 3,
        Organization = 4,

        Story = 5,
        Event = 6,
        Interaction = 7,
        Edition = 8,

        Policy = 9
    }
}
