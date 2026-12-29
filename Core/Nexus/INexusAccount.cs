using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.Nexus
{
    /// <summary>
    /// Being signed in to Nexus Mods. The forms only know this interface, and get it from NexusFactory. When the app is registered
    /// with Nexus and gets their own login page, only what is behind this has to change.
    /// Whatever goes wrong comes out as a NexusException (or a cancel), and the properties never throw.
    /// </summary>
    public interface INexusAccount
    {
        /// <summary>Who is signed in, or null.</summary>
        NexusUser User { get; }

        /// <summary>True if there is a key on this PC to log in with.</summary>
        bool HasSavedKey { get; }

        /// <summary>True if there is a saved key and the user didn't sign out, so the app can log in by itself.</summary>
        bool CanResume { get; }

        /// <summary>How many requests are left, as Nexus said in its last answer. Null until it has answered.</summary>
        NexusAllowance Allowance { get; }

        /// <summary>How many requests this app sent in the last 24 hours, whichever account it was with.</summary>
        int UsedLastDay { get; }

        /// <summary>Checks a key with Nexus and signs in with it. Throws NexusException, with a message for the user.</summary>
        /// <param name="remember">Keep the key on this PC, encrypted. If false, any that was kept before is removed.</param>
        Task<NexusUser> SignInAsync(string key, bool remember, CancellationToken stop);

        /// <summary>Signs in with the saved key. A key that Nexus no longer accepts is removed.</summary>
        Task<NexusUser> ResumeAsync(CancellationToken stop);

        /// <summary>Signs out, and stays out until the user logs in again. A saved key is kept.</summary>
        void SignOut();

        /// <summary>Removes the saved key from this PC. The key itself still works until it is cancelled on the Nexus site.</summary>
        void ForgetKey();

        /// <summary>For another part of the app that asks Nexus something itself: puts the key on its request, if somebody is signed in. The key only goes to Nexus's own API.</summary>
        void Sign(HttpRequestMessage request);

        /// <summary>Counts a request that was signed that way, and reads from the answer how many are left.</summary>
        void Count(HttpRequestMessage request, HttpResponseMessage reply);

        /// <summary>Which of the game's mods had a new file lately, all in one request. Null if Nexus doesn't have the list.</summary>
        Task<NexusUpdatedList> GetUpdatedAsync(NexusPeriod period, CancellationToken stop);

        /// <summary>What a mod's page says about it. Takes one request. Null if the page is hidden or was removed.</summary>
        Task<NexusModInfo> GetModAsync(int modId, CancellationToken stop);

        /// <summary>Every file on a mod's page, old ones too, and which replaced which. Takes one request. Null if the page is hidden or was removed.</summary>
        Task<NexusModFiles> GetFilesAsync(int modId, CancellationToken stop);

        /// <summary>Where a file can be downloaded from. The address only works for a while. Takes one request.
        /// Nexus only gives it to Premium accounts, or to somebody with a ticket for that file, and for others this throws.</summary>
        /// <param name="ticket">Null if there is none.</param>
        Task<Uri> GetDownloadAddressAsync(int modId, long fileId, NexusTicket ticket, CancellationToken stop);
    }
}
