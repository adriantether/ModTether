using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ModTether.Forms
{
    /// <summary>Something that goes in the album. SavePhoto is a saved game, and ScreenshotPhoto a picture that the user took.</summary>
    internal abstract class Photo
    {
        public abstract string Path { get; }
        public abstract DateTime Taken { get; }
        public abstract long Size { get; }
        /// <summary>What it can be picked out by: the character, or how it was taken. Empty for none.</summary>
        public abstract string Group { get; }

        // The words on the card, from the top.
        public abstract string Title { get; }
        public abstract string Line { get; }
        public abstract string Small { get; }
        /// <summary>In red, or empty.</summary>
        public abstract string Warning { get; }
        /// <summary>On the picture itself, or empty.</summary>
        public abstract string Label { get; }

        /// <summary>The picture, full size. Null if there isn't one that can be read. It's called in the background.</summary>
        public abstract Bitmap Read();

        public static string DayOf(DateTime time)
        {
            int days = (DateTime.Today - time.Date).Days;
            return days == 0 ? "Today" : days == 1 ? "Yesterday" : time.ToString("dddd d MMMM yyyy");
        }

        /// <summary>A small copy that fills the given size. What sticks out on a picture of another shape is cut off.</summary>
        public static Bitmap Shrink(Image picture, Size size)
        {
            var small = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(small))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(picture, new Rectangle(Point.Empty, size), MiddleOf(picture, (float)size.Width / size.Height), GraphicsUnit.Pixel);
            }
            return small;
        }

        /// <summary>The largest part of a picture that has a certain shape.</summary>
        public static Rectangle MiddleOf(Image picture, float shape)
        {
            int width = Math.Min(picture.Width, (int)Math.Round(picture.Height * shape));
            int height = Math.Min(picture.Height, (int)Math.Round(picture.Width / shape));
            return new Rectangle((picture.Width - width) / 2, (picture.Height - height) / 2, width, height);
        }
    }
}
