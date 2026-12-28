using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ModTether.Core
{
    /// <summary>One mod in an exported modpack: enough to recognise it and to find it on Nexus.</summary>
    public class PackFileMod
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public int NexusId { get; set; }
        public string ArchiveFile { get; set; }
        public List<string> Plugins { get; set; } = new List<string>();
        public List<string> Needs { get; set; } = new List<string>();
    }

    /// <summary>What modpack.json holds in an exported modpack.</summary>
    public class PackFileContents
    {
        public string Format { get; set; }
        public int FormatVersion { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public string Description { get; set; }
        public string GameVersion { get; set; }
        public DateTime ExportedOn { get; set; }
        public List<string> History { get; set; } = new List<string>();
        /// <summary>In install order.</summary>
        public List<PackFileMod> Mods { get; set; } = new List<PackFileMod>();
    }

    /// <summary>
    /// Writes a modpack to a zip, and reads it back. The zip holds information only, never the mods' own files.
    ///   modpack.json   the pack, starting with a marker that says it came from this app
    ///   checksum.txt   the SHA-256 of modpack.json, which shows up any damage or editing
    ///   readme.txt     the same for people to read; not used when importing
    /// The checksum proves that a file is whole, not who made it, so nothing read here is trusted: files in the zip
    /// are never unpacked to disk, and every value is checked before it is used.
    /// </summary>
    public static class PackFile
    {
        public const string Extension = ".f4modpack.zip";
        /// <summary>From before the app was called ModTether. Changing it would stop older modpack files from being read.</summary>
        private const string Marker = "Fallout4ModManager.Modpack";
        private const int CurrentFormat = 1;
        private const string JsonName = "modpack.json";
        private const string ChecksumName = "checksum.txt";
        private const int LargestEntry = 10 * 1024 * 1024;
        private const int MostMods = 5000;

        public static bool IsPackFile(string path)
        {
            return path.EndsWith(Extension, StringComparison.OrdinalIgnoreCase);
        }

        // ---------------------------------------------------------------- writing

        public static PackFileContents Describe(Modpack pack, IEnumerable<ModEntry> mods, string gameVersion)
        {
            return new PackFileContents
            {
                Format = Marker,
                FormatVersion = CurrentFormat,
                Name = pack.Name,
                Version = pack.Version,
                Description = pack.Description,
                GameVersion = gameVersion,
                ExportedOn = DateTime.UtcNow,
                History = pack.History,
                // The user's own notes on each mod are private, so they are left out.
                Mods = mods.Select(m => new PackFileMod
                {
                    Name = m.Name,
                    Version = m.Version,
                    Author = m.Author,
                    Category = m.Category,
                    NexusId = m.NexusId,
                    ArchiveFile = m.ArchiveFile,
                    Plugins = m.Plugins.Count > 0 || m.Needs == null ? m.Plugins : m.Needs.Provides,
                    Needs = DescribeNeeds(m.Needs)
                }).ToList()
            };
        }

        /// <summary>True if two exports are the same pack, version and mods, whenever they were made.</summary>
        public static bool IsSame(PackFileContents a, PackFileContents b)
        {
            return IsSameVersion(a, b)
                && Tidy(a.Description) == Tidy(b.Description)
                && a.Mods.Select(Fingerprint).SequenceEqual(b.Mods.Select(Fingerprint), StringComparer.OrdinalIgnoreCase);
        }

        public static bool IsSameVersion(PackFileContents a, PackFileContents b)
        {
            return string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(Tidy(a.Version), Tidy(b.Version), StringComparison.OrdinalIgnoreCase);
        }

        private static string Fingerprint(PackFileMod mod)
        {
            return Tidy(mod.Name) + "|" + Tidy(mod.Version) + "|" + Tidy(mod.ArchiveFile);
        }

        private static string Tidy(string text)
        {
            return (text ?? "").Replace("\r\n", "\n").Trim();
        }

        /// <summary>The exported modpacks in a folder, by file. Anything that isn't a good one is passed over.</summary>
        public static Dictionary<string, PackFileContents> ReadFolder(string folder)
        {
            var packs = new Dictionary<string, PackFileContents>();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                return packs;
            foreach (string file in Directory.GetFiles(folder).Where(IsPackFile))
            {
                try
                {
                    packs[file] = Read(file);
                }
                catch (Exception ex) when (ex is ModException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Not a modpack, or not readable just now.
                }
            }
            return packs;
        }

        public static void Write(string path, PackFileContents contents)
        {
            byte[] json = new UTF8Encoding(false).GetBytes(JsonStore.ToText(contents));

            string temp = path + ".tmp";
            try
            {
                using (var file = new FileStream(temp, FileMode.Create))
                using (var zip = new ZipArchive(file, ZipArchiveMode.Create))
                {
                    AddEntry(zip, JsonName, json);
                    AddEntry(zip, ChecksumName, Encoding.ASCII.GetBytes(Checksum(json)));
                    // With the mark that makes older versions of Notepad read it as UTF-8.
                    AddEntry(zip, "readme.txt", new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(BuildReadme(contents))).ToArray());
                }
                if (File.Exists(path))
                    File.Delete(path);
                File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
        }

        private static List<string> DescribeNeeds(ModNeeds needs)
        {
            var list = new List<string>();
            if (needs == null)
                return list;
            if (needs.ScriptExtender)
                list.Add("Fallout 4 Script Extender (F4SE)");
            if (needs.AddressLibrary)
                list.Add("Address Library for F4SE Plugins");
            list.AddRange(needs.Masters.Where(m => !m.Equals("Fallout4.esm", StringComparison.OrdinalIgnoreCase)));
            return list;
        }

        private static void AddEntry(ZipArchive zip, string name, byte[] data)
        {
            using (Stream stream = zip.CreateEntry(name).Open())
                stream.Write(data, 0, data.Length);
        }

        private static string BuildReadme(PackFileContents pack)
        {
            var text = new StringBuilder();
            string title = pack.Name + "  " + pack.Version;
            text.AppendLine(title).AppendLine(new string('=', title.Length)).AppendLine();
            if (!string.IsNullOrWhiteSpace(pack.Description))
                text.AppendLine(pack.Description.Trim()).AppendLine();
            text.AppendLine("Exported: " + pack.ExportedOn.ToLocalTime().ToString("d MMMM yyyy"));
            if (pack.GameVersion != null)
                text.AppendLine("Made with game version: " + pack.GameVersion);
            text.AppendLine().AppendLine("HOW TO USE THIS MODPACK").AppendLine();
            text.AppendLine("This file lists the mods. It does not contain the mods themselves.");
            text.AppendLine("1. In ModTether, choose Modpack > Import modpack and pick this zip file.");
            text.AppendLine("2. Download any mods you don't have from the links below into your mod folder, then press F5.");
            text.AppendLine("3. Select the modpack and choose Install all.");
            text.AppendLine().AppendLine("MODS, IN INSTALL ORDER");
            for (int i = 0; i < pack.Mods.Count; i++)
            {
                PackFileMod mod = pack.Mods[i];
                text.AppendLine().AppendLine((i + 1) + ". " + mod.Name + (string.IsNullOrEmpty(mod.Version) ? "" : "  " + mod.Version));
                AddLine(text, "Author", mod.Author);
                AddLine(text, "Category", mod.Category);
                AddLine(text, "File", mod.ArchiveFile);
                AddLine(text, "Needs", string.Join(", ", mod.Needs));
                AddLine(text, "Download", mod.NexusId > 0 ? NexusPage(mod.NexusId) : null);
            }
            if (pack.History.Count > 0)
            {
                text.AppendLine().AppendLine("HISTORY").AppendLine();
                pack.History.ForEach(h => text.AppendLine(h));
            }
            return text.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
        }

        private static void AddLine(StringBuilder text, string label, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                text.AppendLine("   " + label + ": " + value);
        }

        public static string NexusPage(int id)
        {
            return "https://www.nexusmods.com/fallout4/mods/" + id;
        }

        // ---------------------------------------------------------------- reading

        /// <summary>Throws a ModException saying what is wrong if this isn't a whole modpack made by this app.</summary>
        public static PackFileContents Read(string path)
        {
            const string notOurs = "This isn't a modpack made by ModTether, so it was not imported.";
            const string damaged = "This modpack has been damaged or changed since it was exported, so it was not imported. Ask for a new copy.";

            byte[] json;
            byte[] checksum;
            try
            {
                using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var zip = new ZipArchive(file, ZipArchiveMode.Read))
                {
                    json = ReadEntry(zip, JsonName);
                    checksum = ReadEntry(zip, ChecksumName);
                }
            }
            catch (InvalidDataException ex)
            {
                throw new ModException("This file isn't a zip file, or it is damaged, so it was not imported.", ex);
            }
            if (json == null || checksum == null)
                throw new ModException(notOurs);

            string text = Encoding.UTF8.GetString(json);
            if (!text.Contains(Marker))
                throw new ModException(notOurs);
            if (!Encoding.ASCII.GetString(checksum).Trim().Equals(Checksum(json), StringComparison.OrdinalIgnoreCase))
                throw new ModException(damaged);

            PackFileContents pack;
            try
            {
                pack = JsonStore.FromText<PackFileContents>(text);
            }
            catch (Exception ex)
            {
                throw new ModException(damaged, ex);
            }
            if (pack == null || pack.Format != Marker)
                throw new ModException(notOurs);
            if (pack.FormatVersion > CurrentFormat)
                throw new ModException("This modpack was made by a newer version of ModTether. Update the app to import it.");
            if (!Clean(pack))
                throw new ModException(damaged);
            return pack;
        }

        /// <summary>Null if there is no such file at the top of the zip. The size is limited as it is read, whatever the zip claims.</summary>
        private static byte[] ReadEntry(ZipArchive zip, string name)
        {
            ZipArchiveEntry entry = zip.Entries.FirstOrDefault(e => e.FullName == name);
            if (entry == null)
                return null;
            using (Stream stream = entry.Open())
            using (var data = new MemoryStream())
            {
                var buffer = new byte[81920];
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    data.Write(buffer, 0, read);
                    if (data.Length > LargestEntry)
                        throw new ModException("This file is far too big to be a modpack, so it was not imported.");
                }
                return data.ToArray();
            }
        }

        /// <summary>Tidies every value, and returns false if the pack makes no sense.</summary>
        private static bool Clean(PackFileContents pack)
        {
            pack.Name = OneLine(pack.Name, 80);
            pack.Version = OneLine(pack.Version, 40) ?? "1.0";
            pack.GameVersion = OneLine(pack.GameVersion, 40);
            pack.Description = Shorten(new string((pack.Description ?? "").Where(c => !char.IsControl(c) || c == '\r' || c == '\n' || c == '\t').ToArray()), 30000);
            pack.History = (pack.History ?? new List<string>()).Select(h => OneLine(h, 2000)).Where(h => h != null).Take(1000).ToList();
            if (pack.Name == null || pack.Mods == null || pack.Mods.Count > MostMods || pack.Mods.Contains(null))
                return false;
            foreach (PackFileMod mod in pack.Mods)
            {
                mod.Name = OneLine(mod.Name, 200);
                mod.Version = OneLine(mod.Version, 60);
                mod.Author = OneLine(mod.Author, 200);
                mod.Category = OneLine(mod.Category, 80);
                mod.ArchiveFile = OneLine(mod.ArchiveFile, 255);
                if (mod.Name == null || mod.NexusId < 0 || (mod.ArchiveFile != null && !IsPlainArchiveName(mod.ArchiveFile)))
                    return false;
            }
            return true;
        }

        /// <summary>A file name and nothing more, so that it can't point outside the mod folder.</summary>
        private static bool IsPlainArchiveName(string name)
        {
            return ModEngine.IsArchive(name) && name.IndexOfAny(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }) < 0;
        }

        private static string OneLine(string text, int longest)
        {
            string line = new string((text ?? "").Select(c => char.IsControl(c) ? ' ' : c).ToArray()).Trim();
            return line == "" ? null : Shorten(line, longest);
        }

        private static string Shorten(string text, int longest)
        {
            return text.Length <= longest ? text : text.Substring(0, longest);
        }

        private static string Checksum(byte[] data)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
        }
    }
}
