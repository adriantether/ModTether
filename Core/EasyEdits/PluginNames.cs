using System;
using System.Collections.Generic;

namespace ModTether.Core.EasyEdits
{
    /// <summary>What people call the game's own plugins.</summary>
    internal static class PluginNames
    {
        public const string Game = "The main game";

        private static readonly Dictionary<string, string> Known = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Fallout4.esm", Game },
            { "DLCRobot.esm", "Automatron" },
            { "DLCworkshop01.esm", "Wasteland Workshop" },
            { "DLCworkshop02.esm", "Contraptions Workshop" },
            { "DLCworkshop03.esm", "Vault-Tec Workshop" },
            { "DLCCoast.esm", "Far Harbor" },
            { "DLCNukaWorld.esm", "Nuka-World" }
        };

        /// <summary>Such as Far Harbor. For a mod or a Creation Club item it's the name of the file.</summary>
        public static string Describe(string plugin)
        {
            return Known.TryGetValue(plugin, out string name) ? name : plugin;
        }
    }
}
