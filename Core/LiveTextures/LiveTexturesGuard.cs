using System;
using System.Collections.Generic;
using System.Threading;

namespace ModTether.Core.LiveTextures
{
    /// <summary>Stands in front of the real one, so that every error in there comes out as a LiveTexturesException. A file that's still being saved can go wrong anywhere.</summary>
    internal class LiveTexturesGuard : ILiveTextures
    {
        private readonly ILiveTextures _textures;

        public LiveTexturesGuard(ILiveTextures textures)
        {
            _textures = textures;
        }

        public LiveTexture Read(byte[] file, int most)
        {
            return Run(() => _textures.Read(file, most));
        }

        public byte[] Simplify(LiveTexture texture)
        {
            return Run(() => _textures.Simplify(texture));
        }

        public string DescribeSaving(LiveTexture original)
        {
            return Run(() => _textures.DescribeSaving(original));
        }

        public string Advise(LiveTexture original, LiveTexture now)
        {
            return Run(() => _textures.Advise(original, now));
        }

        public List<LiveModel> FindModels(string texture, IProgress<int> percent, CancellationToken stop)
        {
            return Run(() => _textures.FindModels(texture, percent, stop));
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is LiveTexturesException) && !(ex is OperationCanceledException))
            {
                throw new LiveTexturesException("Something went wrong with reading it. " + ex.Message, ex);
            }
        }
    }
}
