#nullable enable

using System;

namespace FrontierPress.Persistence
{
    public static class FrontierSourceMaterialization
    {
        public const string Bartender =
            "source.bartender";

        public const string StableKeeper =
            "source.stable-keeper";

        public const string StationAgent =
            "source.station-agent";

        public static string GetKey(
            global::FrontierPress.FrontierSource source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(
                    nameof(source));
            }

            if (source is global::FrontierPress.BartenderSource)
            {
                return Bartender;
            }

            if (source is global::FrontierPress.StableKeeperSource)
            {
                return StableKeeper;
            }

            if (source is global::FrontierPress.StationAgentSource)
            {
                return StationAgent;
            }

            throw new NotSupportedException(
                $"Unsupported Frontier source type '{source.GetType().FullName}'.");
        }
    }
}
