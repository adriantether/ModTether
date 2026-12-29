using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core
{
    /// <summary>The game's add-ons, and which of them the files of a mod are for.</summary>
    public static class AddOns
    {
        private const string Game = "Fallout4.esm";

        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "DLCRobot.esm", "Automatron" }, { "DLCworkshop01.esm", "Wasteland Workshop" }, { "DLCCoast.esm", "Far Harbor" },
            { "DLCworkshop02.esm", "Contraptions Workshop" }, { "DLCworkshop03.esm", "Vault-Tec Workshop" },
            { "DLCNukaWorld.esm", "Nuka-World" }, { "DLCUltraHighResolution.esm", "High Resolution Texture Pack" }
        };

        /// <summary>Each add-on keeps its models and textures in a folder of its own, by the order that they came out in.</summary>
        private static readonly Dictionary<string, string> Folders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "DLC01", "DLCRobot.esm" }, { "DLC02", "DLCworkshop01.esm" }, { "DLC03", "DLCCoast.esm" },
            { "DLC04", "DLCNukaWorld.esm" }, { "DLC05", "DLCworkshop02.esm" }, { "DLC06", "DLCworkshop03.esm" }
        };

        /// <summary>What people call one of the game's own plugins, or false if it isn't one.</summary>
        public static bool TryDescribe(string plugin, out string name)
        {
            return Names.TryGetValue(plugin, out name);
        }

        /// <summary>
        /// The add-ons and mods that a mod's files are for, besides the main game, in words. It goes by the plugins that its own ones build on, and by the
        /// folders of the add-ons. Empty if it's all for the main game.
        /// </summary>
        /// <param name="data">The mod's Data folder. It's fine if there isn't one.</param>
        public static List<string> NeededBy(string data)
        {
            if (!Directory.Exists(data))
                return new List<string>();
            Dictionary<string, string> plugins = Directory.GetFiles(data).Where(ArchiveLayout.IsPlugin).ToDictionary(f => "Data/" + Path.GetFileName(f), f => f);
            IEnumerable<string> folders = new[] { "Materials", "Meshes", "Textures" }.SelectMany(kind => Folders.Where(f => Directory.Exists(Path.Combine(data, kind, f.Key)))).Select(f => f.Value);
            return Requirements.Read(plugins).Masters.Concat(folders).Distinct(StringComparer.OrdinalIgnoreCase).Where(p => !p.Equals(Game, StringComparison.OrdinalIgnoreCase))
                .Select(p => TryDescribe(p, out string name) ? name : p).ToList();
        }
    }
}
