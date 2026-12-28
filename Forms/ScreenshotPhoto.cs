using System;
using System.Drawing;
using System.IO;
using ModTether.Core.Screenshots;

namespace ModTether.Forms
{
    /// <summary>A picture that the user took while playing, as Flashback shows it.</summary>
    internal class ScreenshotPhoto : Photo
    {
        public readonly Screenshot Screenshot;

        public ScreenshotPhoto(Screenshot screenshot)
        {
            Screenshot = screenshot;
        }

        public override string Path { get { return Screenshot.Path; } }
        public override DateTime Taken { get { return Screenshot.Taken; } }
        public override long Size { get { return Screenshot.Size; } }

        public override string Group
        {
            get { return Screenshot.Source == ScreenshotSource.Steam ? "Steam" : Screenshot.Source == ScreenshotSource.Windows ? "Videos folder" : "Print Screen"; }
        }

        public override string Title { get { return Taken.ToString("HH:mm"); } }
        public override string Line { get { return System.IO.Path.GetFileName(Path); } }
        public override string Small { get { return Group; } }
        public override string Warning { get { return ""; } }
        public override string Label { get { return ""; } }

        public override Bitmap Read()
        {
            try
            {
                using (var stream = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (Image picture = Image.FromStream(stream))
                    return new Bitmap(picture); // A copy, as the first one needs the file to stay open.
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is OutOfMemoryException || ex is System.Runtime.InteropServices.ExternalException)
            {
                return null; // OutOfMemoryException is what Windows says about a damaged picture too.
            }
        }
    }
}
