using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.NexusMods
{
    /// <summary>
    /// Looks through the mods on Nexus Mods. The forms only know this interface and the plain data it hands out, and get it from NexusModsFactory. It has
    /// nothing to do with being signed in, which is in Core/Nexus. Nothing is asked of Nexus until one of these is called, so only call them when the user
    /// chose something. Whatever goes wrong comes out as a NexusModsException, or a cancel.
    /// </summary>
    public interface INexusMods
    {
        /// <summary>One page of mods. Takes one request.</summary>
        Task<ModPage> FindAsync(ModSearch search, CancellationToken stop);

        /// <summary>The main picture on a mod's page, as the file that it is, or null if it has none. It's the smaller copy, if Nexus has one.</summary>
        /// <param name="percent">Told how much of it has arrived, if Nexus says how big it is. Can be null.</param>
        Task<byte[]> GetPictureAsync(NexusMod mod, IProgress<int> percent, CancellationToken stop);
    }

    /// <summary>What the app lends to this: the user's account, if there is one, so that every request is counted.</summary>
    public interface INexusPass
    {
        /// <summary>Puts the user's key on a request, if they're signed in.</summary>
        void Sign(HttpRequestMessage request);

        /// <summary>Called with every answer from Nexus. Pictures aren't requests, so they don't count.</summary>
        void Count(HttpRequestMessage request, HttpResponseMessage reply);
    }
}
