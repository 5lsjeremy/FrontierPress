#nullable enable

using System;
using System.Collections.Generic;

namespace FrontierPress.Model
{
    /// <summary>
    /// Stable identity and broad classification for one meaningful
    /// FrontierPress consumer-owned object.
    /// </summary>
    public interface IFrontierObject
    {
        Guid Id { get; }

        string Slug { get; }

        FrontierObjectType Type { get; }

        IReadOnlyList<FrontierObjectType> Types { get; }

        string Status { get; }
    }
}
