using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using ModTether.Core.SavedGames;

namespace ModTether.Forms
{
    /// <summary>A save as Flashback shows it: with what is wrong with its mods now, and the words to describe it.</summary>
    internal class SavePhoto : Photo
    {
        public readonly SavedGame Save;
        /// <summary>From each plugin that isn't there or on now, to what is wrong with it.</summary>
        public readonly List<KeyValuePair<string, string>> Problems;

        private readonly ISavedGames _saves;

        public SavePhoto(SavedGame save, ISavedGames saves, Func<string, string> check)
        {
            _saves = saves;
            Save = save;
            Problems = save.Plugins.Select(p => new KeyValuePair<string, string>(p, check(p))).Where(p => p.Value != null).ToList();
        }

        public override string Path { get { return Save.Path; } }
        public override DateTime Taken { get { return Save.Saved; } }
        public override long Size { get { return Save.Size; } }
        public override string Group { get { return Save.Character ?? ""; } }
        public override string Title { get { return Place; } }
        public override string Line { get { return Taken.ToString("HH:mm") + "   " + Who; } }
        public override string Small { get { return Played; } }
        public override string Warning { get { return Missing; } }
        public override string Label { get { return Kind; } }

        public override Bitmap Read()
        {
            try
            {
                return Save.Problem != null ? null : ToBitmap(_saves.ReadPicture(Save));
            }
            catch (SavedGamesException)
            {
                return null;
            }
        }

        public string Place
        {
            get { return Save.Problem != null ? Save.FileName : string.IsNullOrEmpty(Save.Place) ? "Somewhere" : Save.Place; }
        }

        public string Who
        {
            get { return Save.Problem != null ? "Can't be read" : (string.IsNullOrEmpty(Save.Character) ? "No name yet" : Save.Character) + ", level " + Save.Level; }
        }

        public string Played
        {
            get
            {
                if (Save.Played == null)
                    return "";
                int hours = (int)Save.Played.Value.TotalHours;
                int minutes = Save.Played.Value.Minutes;
                return hours == 0 ? minutes + " min" : hours + " h " + minutes + " min";
            }
        }

        public string Kind
        {
            get
            {
                switch (Save.Kind)
                {
                    case SaveKind.Auto: return "Autosave";
                    case SaveKind.Quick: return "Quicksave";
                    case SaveKind.Exit: return "On exit";
                    case SaveKind.Named: return "Named";
                    default: return "";
                }
            }
        }

        public string Missing
        {
            get { return Problems.Count == 0 ? "" : Problems.Count == 1 ? "1 plugin missing" : Problems.Count + " plugins missing"; }
        }

        public static Bitmap ToBitmap(SavePicture picture)
        {
            var bitmap = new Bitmap(picture.Width, picture.Height, PixelFormat.Format32bppRgb);
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, picture.Width, picture.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
            for (int y = 0; y < picture.Height; y++)
                Marshal.Copy(picture.Pixels, y * picture.Width * 4, data.Scan0 + y * data.Stride, picture.Width * 4);
            bitmap.UnlockBits(data);
            return bitmap;
        }
    }
}
