using System;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.NexusMods
{
    /// <summary>Stands in front of the real one, so that every error in there comes out as a NexusModsException, and can't upset the rest of the app.</summary>
    internal class NexusModsGuard : INexusMods
    {
        private readonly Lazy<INexusMods> _mods;

        public NexusModsGuard(Lazy<INexusMods> mods)
        {
            _mods = mods;
        }

        public Task<ModPage> FindAsync(ModSearch search, CancellationToken stop)
        {
            return RunAsync(m => m.FindAsync(search, stop));
        }

        public Task<byte[]> GetPictureAsync(NexusMod mod, IProgress<int> percent, CancellationToken stop)
        {
            return RunAsync(m => m.GetPictureAsync(mod, percent, stop));
        }

        private async Task<T> RunAsync<T>(Func<INexusMods, Task<T>> job)
        {
            try
            {
                return await job(_mods.Value);
            }
            catch (Exception ex) when (!(ex is NexusModsException) && !(ex is OperationCanceledException))
            {
                throw new NexusModsException("Something went wrong with asking Nexus Mods." + Environment.NewLine + ex.Message, ex);
            }
        }
    }
}
