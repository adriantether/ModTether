using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ModTether.Core
{
    /// <summary>What a mod needs in order to work, read from the mod's own files.</summary>
    public class ModNeeds
    {
        /// <summary>Plugins from elsewhere that this mod's plugins are built on.</summary>
        public List<string> Masters { get; set; } = new List<string>();
        public bool ScriptExtender { get; set; }
        public bool AddressLibrary { get; set; }
        public bool ConfigMenu { get; set; }
        /// <summary>The mod's own plugins, to suggest it when another mod needs one of them.</summary>
        public List<string> Provides { get; set; } = new List<string>();
        public bool ProvidesScriptExtender { get; set; }
        public bool ProvidesAddressLibrary { get; set; }
    }

    /// <summary>What the game has at the moment, gathered once and then used to check many mods.</summary>
    public class GameState
    {
        public string GameVersion;
        public HashSet<string> Plugins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> SwitchedOff = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public bool ScriptExtender;
        public bool AddressLibrary;
        public bool ConfigMenu;
        /// <summary>Plugin name to the name of a mod, not installed yet, that contains it.</summary>
        public Dictionary<string, string> ReadyToInstall = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Counts these mods as installed, to check a group that is about to go in together.</summary>
        public void Include(IEnumerable<ModEntry> mods)
        {
            foreach (ModNeeds needs in mods.Select(m => m.Needs).Where(n => n != null))
            {
                Plugins.UnionWith(needs.Provides);
                SwitchedOff.ExceptWith(needs.Provides);
                ScriptExtender |= needs.ProvidesScriptExtender;
                AddressLibrary |= needs.ProvidesAddressLibrary;
            }
        }
    }

    public static class Requirements
    {
        private const string F4sePlugins = "Data/F4SE/Plugins/";
        private const long LargestDll = 64L * 1024 * 1024;

        private static readonly Dictionary<string, string> Dlcs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "DLCRobot.esm", "Automatron" }, { "DLCworkshop01.esm", "Wasteland Workshop" }, { "DLCCoast.esm", "Far Harbor" },
            { "DLCworkshop02.esm", "Contraptions Workshop" }, { "DLCworkshop03.esm", "Vault-Tec Workshop" },
            { "DLCNukaWorld.esm", "Nuka-World" }, { "DLCUltraHighResolution.esm", "High Resolution Texture Pack" }
        };

        /// <summary>True for the only files whose contents have to be read to know what a mod needs.</summary>
        public static bool MustRead(string gamePath)
        {
            return IsDataPlugin(gamePath) || IsF4seDll(gamePath);
        }

        private static bool IsDataPlugin(string gamePath)
        {
            return ArchiveLayout.IsPlugin(gamePath)
                && gamePath.StartsWith("Data/", StringComparison.OrdinalIgnoreCase) && gamePath.LastIndexOf('/') == 4;
        }

        private static bool IsF4seDll(string gamePath)
        {
            return gamePath.StartsWith(F4sePlugins, StringComparison.OrdinalIgnoreCase)
                && gamePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase);
        }

        /// <param name="files">Path in the game folder to where the file can be read from now.</param>
        public static ModNeeds Read(IDictionary<string, string> files)
        {
            var needs = new ModNeeds { Provides = files.Keys.Where(IsDataPlugin).Select(p => p.Substring(5)).ToList() };
            foreach (KeyValuePair<string, string> plugin in files.Where(f => IsDataPlugin(f.Key) && File.Exists(f.Value)))
            {
                foreach (string master in ReadMasters(plugin.Value))
                {
                    if (!needs.Provides.Contains(master, StringComparer.OrdinalIgnoreCase)
                        && !needs.Masters.Contains(master, StringComparer.OrdinalIgnoreCase))
                        needs.Masters.Add(master);
                }
            }

            List<KeyValuePair<string, string>> dlls = files.Where(f => IsF4seDll(f.Key)).ToList();
            needs.ProvidesScriptExtender = Has(files, "f4se_loader.exe");
            needs.ProvidesAddressLibrary = files.Keys.Any(IsAddressFile);
            needs.ScriptExtender = dlls.Count > 0 && !needs.ProvidesScriptExtender;
            needs.AddressLibrary = dlls.Any(d => File.Exists(d.Value) && UsesAddressLibrary(d.Value))
                && !needs.ProvidesAddressLibrary;
            needs.ConfigMenu = files.Keys.Any(f => f.StartsWith("Data/MCM/Config/", StringComparison.OrdinalIgnoreCase))
                && !Has(files, F4sePlugins + "mcm.dll");
            return needs;
        }

        private static bool Has(IDictionary<string, string> files, string path)
        {
            return files.Keys.Contains(path, StringComparer.OrdinalIgnoreCase);
        }

        private static bool IsAddressFile(string gamePath)
        {
            return gamePath.StartsWith(F4sePlugins + "version-", StringComparison.OrdinalIgnoreCase)
                && gamePath.EndsWith(".bin", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// A plugin starts with a TES4 record. Inside it, each MAST field names a plugin it depends on.
        /// </summary>
        public static List<string> ReadMasters(string pluginPath)
        {
            var masters = new List<string>();
            using (var reader = new BinaryReader(File.OpenRead(pluginPath)))
            {
                long length = reader.BaseStream.Length;
                if (length < 24 || Tag(reader) != "TES4")
                    return masters;
                long end = Math.Min(length, 24 + (long)reader.ReadUInt32());
                reader.BaseStream.Position = 24;
                while (reader.BaseStream.Position + 6 <= end)
                {
                    string tag = Tag(reader);
                    int size = reader.ReadUInt16();
                    if (reader.BaseStream.Position + size > end)
                        break;
                    byte[] data = reader.ReadBytes(size);
                    if (tag == "MAST")
                        masters.Add(Encoding.GetEncoding(28591).GetString(data).TrimEnd('\0'));
                }
            }
            return masters;
        }

        private static string Tag(BinaryReader reader)
        {
            return Encoding.ASCII.GetString(reader.ReadBytes(4));
        }

        /// <summary>DLLs that use Address Library carry the start of its file name inside them.</summary>
        private static bool UsesAddressLibrary(string dllPath)
        {
            if (new FileInfo(dllPath).Length > LargestDll)
                return false;
            // One character per byte; dropping the zeros makes Windows' two-byte text readable as well.
            string text = Encoding.GetEncoding(28591).GetString(File.ReadAllBytes(dllPath)).Replace("\0", "").Replace('\\', '/');
            return text.IndexOf("F4SE/Plugins/version-", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>Everything this mod needs that the game doesn't have, one plain sentence each.</summary>
        public static List<string> FindMissing(ModNeeds needs, GameState game)
        {
            var missing = new List<string>();
            if (needs == null)
                return missing;

            if (needs.ScriptExtender && !game.ScriptExtender)
                missing.Add("Needs the Fallout 4 Script Extender (F4SE), which isn't in your game folder.");
            if (needs.AddressLibrary && !game.AddressLibrary)
            {
                missing.Add("Needs Address Library for F4SE Plugins"
                    + (game.GameVersion == null ? "." : ", in the version for game " + game.GameVersion + "."));
            }
            foreach (string master in needs.Masters)
            {
                string dlc;
                string mod;
                if (game.Plugins.Contains(master))
                {
                    if (game.SwitchedOff.Contains(master))
                        missing.Add("Needs " + master + ", which is installed but switched off.");
                }
                else if (Dlcs.TryGetValue(master, out dlc))
                    missing.Add("Needs the " + dlc + " DLC (" + master + ").");
                else if (game.ReadyToInstall.TryGetValue(master, out mod))
                    missing.Add("Needs " + master + ". You have it ready to install: " + mod + ".");
                else
                    missing.Add("Needs " + master + ", which isn't installed.");
            }
            return missing;
        }
    }
}
