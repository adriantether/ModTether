using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace ModTether.Core.LiveTextures
{
    internal class LiveTexturesEngine : ILiveTextures
    {
        private readonly ModelFinder _finder;

        public LiveTexturesEngine(ILiveSource source)
        {
            _finder = new ModelFinder(source);
        }

        public LiveTexture Read(byte[] file, int most)
        {
            var dds = new DdsFile(file);
            int[] pixels = dds.Picture(most, out int wide, out int high);
            return new LiveTexture { Width = dds.Width, Height = dds.Height, Format = dds.Format, Sizes = dds.Sizes, Pixels = pixels, PictureWidth = wide, PictureHeight = high };
        }

        public byte[] Simplify(LiveTexture texture)
        {
            const int fourBytes = 87; // Blue, green, red and see-through, a byte each.
            var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes("DDS "));
                writer.Write(124);
                writer.Write(0x100F);
                writer.Write(texture.PictureHeight);
                writer.Write(texture.PictureWidth);
                writer.Write(texture.PictureWidth * 4);
                writer.Write(0);
                writer.Write(1);
                writer.Write(new byte[44]);
                writer.Write(32);
                writer.Write(4);
                writer.Write(Encoding.ASCII.GetBytes("DX10"));
                writer.Write(new byte[20]);
                writer.Write(0x1000);
                writer.Write(new byte[16]);
                writer.Write(fourBytes);
                writer.Write(3);
                writer.Write(0);
                writer.Write(1);
                writer.Write(0);
                var pixels = new byte[texture.Pixels.Length * 4];
                Buffer.BlockCopy(texture.Pixels, 0, pixels, 0, pixels.Length);
                writer.Write(pixels);
            }
            return stream.ToArray();
        }

        /// <summary>As Paint.NET calls them.</summary>
        private static string NameOf(LiveFormat format)
        {
            switch (format)
            {
                case LiveFormat.Bc1: return "BC1 (Linear, DXT1)";
                case LiveFormat.Bc2: return "BC2 (Linear, DXT3)";
                case LiveFormat.Bc3: return "BC3 (Linear, DXT5)";
                case LiveFormat.Bc4: return "BC4 (Linear, Unsigned)";
                case LiveFormat.Bc5: return "BC5 (Linear, Unsigned)";
                case LiveFormat.Bc7: return "BC7 (Linear, DX 11+)";
                default: return "B8G8R8A8 (Linear, A8R8G8B8)";
            }
        }

        public string DescribeSaving(LiveTexture original)
        {
            return "choose " + NameOf(original.Format) + (original.Sizes > 1 ? ", and tick Generate Mip Maps" : "");
        }

        public string Advise(LiveTexture original, LiveTexture now)
        {
            if (!IsRound(now.Width) || !IsRound(now.Height))
                return "It's " + now.Width + " by " + now.Height + " now, and the game can't use that. Make it " + original.Width + " by " + original.Height + " again, as it was.";
            if (now.Width * (long)original.Height != now.Height * (long)original.Width)
                return "It has another shape now: " + now.Width + " by " + now.Height + " in place of " + original.Width + " by " + original.Height + ". Everything in it will be in the wrong place on the model.";
            if (original.Sizes > 1 && now.Sizes == 1 && Math.Max(now.Width, now.Height) > 4)
                return "It was saved without Mip Maps, so it will shimmer from a distance. Save it again, and in Paint.NET's save window " + DescribeSaving(original) + ".";
            if (now.Format == original.Format)
                return null;
            if (IsForBumps(original.Format) || IsForBumps(now.Format))
                return "It's in another format now, and for this kind of texture that shows in the game. Save it again, and in Paint.NET's save window " + DescribeSaving(original) + ".";
            if (now.Format == LiveFormat.Plain)
                return "It works like this, but the file is a lot bigger than it has to be. Next time, in Paint.NET's save window, " + DescribeSaving(original) + ".";
            if (original.Format != LiveFormat.Bc1 && now.Format == LiveFormat.Bc1)
                return "This format can't keep what the original had for see-through or shiny places. If it looks wrong in the game, save it again, and in Paint.NET's save window " + DescribeSaving(original) + ".";
            return null;
        }

        /// <summary>1, 2, 4, 8 and so on.</summary>
        private static bool IsRound(int side)
        {
            return (side & side - 1) == 0;
        }

        private static bool IsForBumps(LiveFormat format)
        {
            return format == LiveFormat.Bc4 || format == LiveFormat.Bc5;
        }

        public List<LiveModel> FindModels(string texture, IProgress<int> percent, CancellationToken stop)
        {
            return _finder.Find(texture, percent, stop);
        }
    }
}
