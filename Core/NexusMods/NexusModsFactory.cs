using System;
using System.Net.Http;

namespace ModTether.Core.NexusMods
{
    /// <summary>The one place that decides how Nexus Mods is asked for mods. To do that another way, return your own INexusMods here.</summary>
    public static class NexusModsFactory
    {
        public static INexusMods Create(INexusPass pass)
        {
            return Create(pass, new HttpClientHandler { AllowAutoRedirect = false });
        }

        /// <summary>For tests, with a pretend Nexus.</summary>
        internal static INexusMods Create(INexusPass pass, HttpMessageHandler handler)
        {
            return new NexusModsGuard(new Lazy<INexusMods>(() => new NexusModsEngine(pass, handler)));
        }
    }
}
