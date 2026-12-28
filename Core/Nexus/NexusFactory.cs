using System;
using System.IO;
using System.Net.Http;

namespace ModTether.Core.Nexus
{
    /// <summary>
    /// The one place that decides how the app signs in to Nexus Mods. Create does no work and never throws: the account is made the
    /// first time it is used, behind NexusGuard.
    /// </summary>
    public static class NexusFactory
    {
        /// <summary>Where a user makes a personal API key.</summary>
        public const string KeyPage = "https://next.nexusmods.com/settings/api-keys";

        public static INexusAccount Create()
        {
            return new NexusGuard(CreateKeyAccount);
        }

        private static INexusAccount CreateKeyAccount()
        {
            // Not next to the app, as that folder gets zipped and shared.
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ModTether");
            // A redirect could take the key to another site, so none is followed.
            return new NexusKeyAccount(new HttpClientHandler { AllowAutoRedirect = false }, new KeyStore(Path.Combine(folder, "nexus-key.bin"), new WindowsProtector()),
                new RequestLog(Path.Combine(folder, "nexus-requests.txt")));
        }

        /// <summary>For tests, with a pretend Nexus.</summary>
        internal static INexusAccount Create(HttpMessageHandler handler, string keyPath, IProtector protector)
        {
            return new NexusGuard(() => new NexusKeyAccount(handler, new KeyStore(keyPath, protector), new RequestLog(keyPath + ".requests.txt")));
        }
    }
}
