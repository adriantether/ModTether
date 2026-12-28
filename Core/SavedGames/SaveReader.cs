using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ModTether.Core.SavedGames
{
    /// <summary>
    /// Reads the front of a Fallout 4 save, a .fos file: who, where and when, then a picture, then the plugins. The rest is the game's business.
    /// It never writes to one.
    /// </summary>
    internal static class SaveReader
    {
        private const string Mark = "FO4_SAVEGAME";
        private const int LongestHeader = 4096;
        private const int LargestSide = 4096;
        private const int FirstWithLightPlugins = 68;

        public static SavedGame Read(string path)
        {
            var file = new FileInfo(path);
            var save = new SavedGame
            {
                Path = path,
                FileName = file.Name,
                Kind = KindOf(file.Name),
                Saved = file.LastWriteTime,
                Size = file.Length
            };
            try
            {
                using (FileStream stream = Open(path))
                using (var reader = new BinaryReader(stream))
                    ReadInto(save, stream, reader);
            }
            catch (EndOfStreamException)
            {
                save.Problem = "The file is cut short. It may still be being saved, or be damaged.";
            }
            catch (Exception ex) when (ex is SavedGamesException || ex is IOException || ex is UnauthorizedAccessException)
            {
                save.Problem = ex.Message;
            }
            return save;
        }

        private static FileStream Open(string path)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        }

        private static void ReadInto(SavedGame save, FileStream stream, BinaryReader reader)
        {
            if (stream.Length < Mark.Length || Encoding.ASCII.GetString(reader.ReadBytes(Mark.Length)) != Mark)
                throw new SavedGamesException("It isn't a Fallout 4 save, or it's damaged.");
            uint length = reader.ReadUInt32();
            long start = stream.Position;
            if (length > LongestHeader)
                throw new SavedGamesException("The file is damaged.");
            reader.ReadUInt32(); // Version of the layout
            reader.ReadUInt32(); // Number of the save
            string character = ReadText(reader);
            uint level = reader.ReadUInt32();
            string place = ReadText(reader);
            string played = ReadText(reader);
            ReadText(reader); // Race
            reader.ReadBytes(10); // Sex, and experience
            long saved = reader.ReadInt64();
            uint width = reader.ReadUInt32();
            uint height = reader.ReadUInt32();
            if (stream.Position != start + length || width > LargestSide || height > LargestSide || level > ushort.MaxValue)
                throw new SavedGamesException("Its layout isn't one that ModTether knows.");

            save.Character = character;
            save.Level = (int)level;
            save.Place = place;
            save.Played = ParsePlayed(played);
            if (saved > 0 && saved < DateTime.MaxValue.ToFileTimeUtc())
                save.Saved = DateTime.FromFileTimeUtc(saved).ToLocalTime();
            save.PictureAt = stream.Position;
            save.PictureWidth = (int)width;
            save.PictureHeight = (int)height;

            stream.Position += (long)width * height * 4;
            int form = reader.ReadByte();
            save.GameVersion = ReadText(reader);
            reader.ReadUInt32();
            for (int left = reader.ReadByte(); left > 0; left--)
                save.Plugins.Add(ReadText(reader));
            if (form >= FirstWithLightPlugins)
            {
                for (int left = reader.ReadUInt16(); left > 0; left--)
                    save.Plugins.Add(ReadText(reader));
            }
        }

        private static string ReadText(BinaryReader reader)
        {
            int length = reader.ReadUInt16();
            byte[] bytes = reader.ReadBytes(length);
            if (bytes.Length < length)
                throw new EndOfStreamException();
            try
            {
                return new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (ArgumentException)
            {
                return Encoding.GetEncoding(28591).GetString(bytes); // Western European, in some languages of the game.
            }
        }

        /// <summary>From text such as "0d.4h.27m.0 days.4 hours.27 minutes".</summary>
        private static TimeSpan? ParsePlayed(string text)
        {
            Match match = Regex.Match(text, @"^(\d{1,5})d\.(\d{1,3})h\.(\d{1,3})m");
            return match.Success ? new TimeSpan(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value), 0) : (TimeSpan?)null;
        }

        private static SaveKind KindOf(string name)
        {
            Match match = Regex.Match(name, @"^(Save|Quicksave|Autosave|Exitsave)\d+_", RegexOptions.IgnoreCase);
            switch (match.Groups[1].Value.ToLowerInvariant())
            {
                case "save": return SaveKind.Manual;
                case "quicksave": return SaveKind.Quick;
                case "autosave": return SaveKind.Auto;
                case "exitsave": return SaveKind.Exit;
                default: return SaveKind.Named;
            }
        }

        public static SavePicture ReadPicture(SavedGame save)
        {
            if (save.PictureWidth == 0 || save.PictureHeight == 0)
                throw new SavedGamesException("There's no picture in this save.");
            var pixels = new byte[save.PictureWidth * save.PictureHeight * 4];
            using (FileStream stream = Open(save.Path))
            {
                stream.Position = save.PictureAt;
                for (int done = 0; done < pixels.Length;)
                {
                    int read = stream.Read(pixels, done, pixels.Length - done);
                    if (read == 0)
                        throw new SavedGamesException("The picture is cut short.");
                    done += read;
                }
            }
            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte red = pixels[i]; // The file has red first.
                pixels[i] = pixels[i + 2];
                pixels[i + 2] = red;
                pixels[i + 3] = 255;
            }
            return new SavePicture { Width = save.PictureWidth, Height = save.PictureHeight, Pixels = pixels };
        }
    }
}
