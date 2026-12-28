using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core
{
    /// <summary>The PC a setup was made on, for its picture and to know whether it was this one.</summary>
    public class SetupPc
    {
        public string Graphics { get; set; } = "";
        public double GraphicsMemory { get; set; }
        public double Memory { get; set; }
        public int MemorySticks { get; set; }
        public string Processor { get; set; } = "";
    }

    /// <summary>A named set of game settings, in a small file that can be passed to someone else.</summary>
    public class SettingsSetup
    {
        public const string Extension = ".f4setup.json";
        public const string OriginalName = "My original settings", StandardName = "Fallout 4 defaults";
        private const string FormatName = "fallout4-settings";
        private const int LargestFile = 1024 * 1024;

        public string Format { get; set; } = FormatName;
        public int FormatVersion { get; set; } = 1;
        public string Name { get; set; }
        public string Saved { get; set; }
        /// <summary>The PC it was made on, to help tell setups apart.</summary>
        public string Graphics { get; set; }
        /// <summary>Null in setups from before Rigs.</summary>
        public SetupPc Pc { get; set; }
        /// <summary>
        /// The modpack that goes with these settings, or null. The Id only means something on the PC it was made on, so the
        /// name is kept too, to find the pack on another PC that has it.
        /// </summary>
        public string ModpackId { get; set; }
        public string ModpackName { get; set; }
        public Dictionary<string, string> Values { get; set; } = new Dictionary<string, string>();

        /// <summary>Kept in Documents, so a new version of the app still finds them.</summary>
        public static string DefaultFolder()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Fallout 4 Setups");
        }

        public static SettingsSetup Create(string name, PcInfo pc, Func<IniKey, string> read)
        {
            return new SettingsSetup
            {
                Name = name,
                Saved = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                Graphics = pc.GraphicsText(),
                Pc = new SetupPc
                {
                    Graphics = pc.Graphics, GraphicsMemory = pc.GraphicsMemory, Memory = pc.Memory, MemorySticks = pc.MemorySticks, Processor = pc.Processor
                },
                Values = GameSettings.AllKeys.ToDictionary(k => k.Id, read)
            };
        }

        /// <summary>The game's own values, apart from the resolution and window, which depend on the screen.</summary>
        public static SettingsSetup CreateStandard()
        {
            return new SettingsSetup
            {
                Name = StandardName,
                Values = GameSettings.All.Where(s => s.Group != "Window").SelectMany(s => s.Keys).ToDictionary(k => k.Id, k => k.Standard)
            };
        }

        /// <summary>The value for a key, or null if the setup doesn't have one that makes sense.</summary>
        public string ValueFor(GameSetting setting, IniKey key)
        {
            return Values.TryGetValue(key.Id, out string value) && setting.Accepts(key, value) ? value : null;
        }

        /// <summary>All of a setting's values, or null if the setup doesn't have every one.</summary>
        public string[] ValuesFor(GameSetting setting)
        {
            string[] values = setting.Keys.Select(k => ValueFor(setting, k)).ToArray();
            return values.Contains(null) ? null : values;
        }

        /// <summary>Puts the setup's values into the config. Nothing is written until the config is saved.</summary>
        public void ApplyTo(GameConfig config, bool withResolution)
        {
            foreach (GameSetting setting in GameSettings.All.Where(s => withResolution || !s.IsResolution))
            {
                string[] values = ValuesFor(setting);
                for (int i = 0; values != null && i < values.Length; i++)
                    config.Set(setting.Keys[i], values[i]);
            }
        }

        /// <summary>True if the game is set to exactly this, or to all but its resolution.</summary>
        public bool IsInUse(GameConfig config, bool withResolution)
        {
            return GameSettings.All.Where(s => withResolution || !s.IsResolution).All(s => ValuesFor(s) == null || s.Matches(ValuesFor(s), config.Get));
        }

        public bool HasLink
        {
            get { return !string.IsNullOrEmpty(ModpackId) || !string.IsNullOrEmpty(ModpackName); }
        }

        /// <summary>Links a modpack, or takes the link off if given null.</summary>
        public void LinkTo(Modpack pack)
        {
            ModpackId = pack?.Id;
            ModpackName = pack?.Name;
        }

        public void CopyLink(SettingsSetup other)
        {
            ModpackId = other?.ModpackId;
            ModpackName = other?.ModpackName;
        }

        /// <summary>The linked modpack, or null if there is no link or this PC doesn't have the pack.</summary>
        public Modpack FindPack(IEnumerable<Modpack> packs)
        {
            if (!HasLink || packs == null)
                return null;
            List<Modpack> all = packs.ToList();
            return all.FirstOrDefault(p => p.Id == ModpackId)
                ?? all.FirstOrDefault(p => string.Equals(p.Name, ModpackName, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>What the setup knows about its PC, in the form that can be drawn.</summary>
        public PcInfo ToPcInfo()
        {
            if (Pc != null)
            {
                return new PcInfo
                {
                    Graphics = Pc.Graphics, GraphicsMemory = Pc.GraphicsMemory, Memory = Pc.Memory, MemorySticks = Pc.MemorySticks, Processor = Pc.Processor
                };
            }
            // Older setups only have "NVIDIA GeForce RTX 4060 Ti, 8 GB".
            Match parts = Regex.Match(Graphics ?? "", @"^(.*), (\d{1,3}) GB$");
            return parts.Success
                ? new PcInfo { Graphics = parts.Groups[1].Value, GraphicsMemory = int.Parse(parts.Groups[2].Value, CultureInfo.InvariantCulture) }
                : new PcInfo { Graphics = Graphics ?? "" };
        }

        /// <summary>True if it was made on a PC with the same graphics card and processor.</summary>
        public bool IsFrom(PcInfo pc)
        {
            PcInfo own = ToPcInfo();
            return own.Graphics != "" && own.Graphics == pc.Graphics && (own.Processor == "" || own.Processor == pc.Processor);
        }

        /// <summary>What is wrong with a name for a new setup, or null.</summary>
        public static string CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Please type a name.";
            string clean = CleanName(name);
            return clean.Equals(OriginalName, StringComparison.OrdinalIgnoreCase) || clean.Equals(StandardName, StringComparison.OrdinalIgnoreCase)
                ? "That name is taken. Please choose another." : null;
        }

        /// <summary>
        /// Reads a setup and throws away anything in it that isn't a setting this tool knows with a sensible value, so a file
        /// from someone else can't put anything unexpected in the game's files.
        /// </summary>
        public static SettingsSetup Load(string path)
        {
            if (new FileInfo(path).Length > LargestFile)
                throw new InvalidDataException("This file is too big to be a settings setup.");
            SettingsSetup setup;
            try
            {
                setup = JsonStore.Load<SettingsSetup>(path);
            }
            catch (Exception ex) when (!(ex is IOException) && !(ex is UnauthorizedAccessException))
            {
                throw new InvalidDataException("This isn't a settings setup, or it is damaged.", ex);
            }
            if (setup == null || setup.Format != FormatName || setup.Values == null)
                throw new InvalidDataException("This isn't a settings setup.");
            if (setup.FormatVersion > 1)
                throw new InvalidDataException("This setup was made with a newer version of the app.");

            var known = new Dictionary<string, string>();
            foreach (GameSetting setting in GameSettings.All)
            {
                // Values that belong together only count if they are all there.
                if (setting.Keys.All(k => setup.ValueFor(setting, k) != null))
                {
                    foreach (IniKey key in setting.Keys)
                        known[key.Id] = setup.Values[key.Id];
                }
            }
            if (known.Count == 0)
                throw new InvalidDataException("There are no settings in this file that the app knows.");
            setup.Values = known;
            setup.Name = CleanName(setup.Name);
            setup.Saved = Shorten(setup.Saved, 20);
            setup.Graphics = Shorten(setup.Graphics, 80);
            setup.ModpackId = setup.ModpackId == null ? null : Shorten(setup.ModpackId, 100);
            setup.ModpackName = setup.ModpackName == null ? null : Shorten(setup.ModpackName, 100);
            if (setup.Pc != null)
            {
                setup.Pc.Graphics = Shorten(setup.Pc.Graphics, 80);
                setup.Pc.Processor = Shorten(setup.Pc.Processor, 80);
                setup.Pc.GraphicsMemory = Sensible(setup.Pc.GraphicsMemory);
                setup.Pc.Memory = Sensible(setup.Pc.Memory);
            }
            return setup;
        }

        public void Save(string path)
        {
            JsonStore.Save(path, this);
        }

        /// <summary>A name that is also safe to use for a file.</summary>
        public static string CleanName(string name)
        {
            char[] bad = Path.GetInvalidFileNameChars().Concat("\\/:*?\"<>|").ToArray();
            string clean = new string((name ?? "").Select(c => bad.Contains(c) || char.IsControl(c) ? ' ' : c).ToArray());
            clean = string.Join(" ", clean.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)).Trim('.', ' ');
            clean = Shorten(clean, 60).Trim(' ', '.');
            return clean == "" ? "Setup" : clean;
        }

        private static double Sensible(double gigabytes)
        {
            return gigabytes >= 0 && gigabytes < 100000 ? gigabytes : 0; // Also turns "not a number" into 0.
        }

        private static string Shorten(string text, int most)
        {
            text = new string((text ?? "").Where(c => !char.IsControl(c)).ToArray());
            return text.Length <= most ? text : text.Substring(0, most);
        }
    }

    /// <summary>The saved setups on this PC, one file each.</summary>
    public class SetupLibrary
    {
        private readonly string _folder;

        public SetupLibrary(string folder)
        {
            _folder = folder;
        }

        public string PathFor(string name)
        {
            return Path.Combine(_folder, SettingsSetup.CleanName(name) + SettingsSetup.Extension);
        }

        public bool Has(string name)
        {
            return File.Exists(PathFor(name));
        }

        /// <summary>The one with this name, or null.</summary>
        public SettingsSetup Find(string name)
        {
            return string.IsNullOrEmpty(name) ? null : Load().FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>All of them by name. A file that can't be read is left out.</summary>
        public List<SettingsSetup> Load()
        {
            var setups = new List<SettingsSetup>();
            if (!Directory.Exists(_folder))
                return setups;
            foreach (string path in Directory.GetFiles(_folder, "*" + SettingsSetup.Extension))
            {
                try
                {
                    SettingsSetup setup = SettingsSetup.Load(path);
                    // The file's name decides, as that is what it's found by, and it may have been renamed by hand.
                    setup.Name = Path.GetFileName(path).Substring(0, Path.GetFileName(path).Length - SettingsSetup.Extension.Length);
                    setups.Add(setup);
                }
                catch (Exception)
                {
                }
            }
            return setups.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        public void Save(SettingsSetup setup)
        {
            setup.Name = SettingsSetup.CleanName(setup.Name);
            setup.Save(PathFor(setup.Name));
        }

        public void Rename(SettingsSetup setup, string name)
        {
            string old = PathFor(setup.Name);
            setup.Name = SettingsSetup.CleanName(name);
            string renamed = PathFor(setup.Name);
            if (old == renamed)
                return;
            // Windows sees a change from small to capital letters as the same file, so go by way of another name.
            string between = old + ".renaming";
            File.Move(old, between);
            try
            {
                File.Move(between, renamed);
            }
            catch (Exception)
            {
                File.Move(between, old);
                throw;
            }
        }

        public void Delete(SettingsSetup setup)
        {
            File.Delete(PathFor(setup.Name));
        }

        /// <summary>Copies a setup in from a file. If the name is taken it gets a number, so nothing is ever replaced.</summary>
        public SettingsSetup Import(string path)
        {
            SettingsSetup setup = SettingsSetup.Load(path);
            string name = setup.Name;
            for (int i = 2; Has(setup.Name); i++)
                setup.Name = name + " (" + i + ")";
            Save(setup);
            return setup;
        }
    }
}
