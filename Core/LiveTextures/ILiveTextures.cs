using System;
using System.Collections.Generic;
using System.Threading;

namespace ModTether.Core.LiveTextures
{
    /// <summary>
    /// For watching a texture while it's changed in another program, such as Paint.NET: it reads what was saved, whichever format that's in, says if the game
    /// will be fine with it, and finds the models that use it. The forms only know this interface and the plain data it hands out, and get it from
    /// LiveTexturesFactory. It never changes a file. Whatever goes wrong comes out as a LiveTexturesException, or a cancel.
    /// </summary>
    public interface ILiveTextures
    {
        /// <param name="file">All of a .dds file.</param>
        /// <param name="most">The most that the picture can be, in each direction. The file itself can be bigger.</param>
        LiveTexture Read(byte[] file, int most);

        /// <summary>A simple .dds file with the picture of this one, for something that can't read all formats.</summary>
        byte[] Simplify(LiveTexture texture);

        /// <summary>What to choose in Paint.NET's window when it saves, to keep the file as it was.</summary>
        string DescribeSaving(LiveTexture original);

        /// <summary>What isn't right about how it was saved, and what to do about it, or null if it's fine.</summary>
        string Advise(LiveTexture original, LiveTexture now);

        /// <summary>The models in the game that a texture is on, the most useful one to look at first. Empty if none were found. This can take a while.</summary>
        /// <param name="texture">Its place in the Data folder, with forward slashes.</param>
        /// <param name="percent">Can be null.</param>
        List<LiveModel> FindModels(string texture, IProgress<int> percent, CancellationToken stop);
    }

    /// <summary>What the app lends to this: the game's files, with those of the user's project in place of them.</summary>
    public interface ILiveSource
    {
        /// <summary>A file, or null if there isn't one.</summary>
        /// <param name="name">Its place in the Data folder, with forward slashes. Capitals don't matter.</param>
        byte[] Read(string name);

        /// <summary>The names of all the files in a folder and the ones inside it.</summary>
        /// <param name="ending">Such as .nif</param>
        IEnumerable<string> List(string folder, string ending);
    }
}
