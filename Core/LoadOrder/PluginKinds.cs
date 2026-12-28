using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.LoadOrder
{
    internal enum PluginKind { Early, Normal, Late }

    /// <summary>
    /// Guesses from a mod's category where its plugins usually go. To change that, move a category from one list to the other.
    /// It's only a guess, so everything else that is known about a plugin counts for more.
    /// </summary>
    internal static class PluginKinds
    {
        /// <summary>What other mods build on or should be able to override.</summary>
        private static readonly string[] EarlyCategories = { "Bug Fixes", "Utilities", "Modders Resources and Tutorials", "Models and Textures" };

        /// <summary>What has to have the last word.</summary>
        private static readonly string[] LateCategories = { "Patches" };

        private static readonly Regex PatchName = new Regex(@"(^|[^a-z])patch(es)?([^a-z]|$)", RegexOptions.IgnoreCase);

        /// <param name="category">The category of the mod it came with, or "" if that isn't known.</param>
        public static PluginKind Find(string plugin, string category)
        {
            // Unofficial patches are big sets of fixes that others build on, not patches between mods.
            if (EarlyCategories.Contains(category, StringComparer.OrdinalIgnoreCase) || plugin.StartsWith("Unofficial ", StringComparison.OrdinalIgnoreCase))
                return PluginKind.Early;
            // "CoolGuns_AWKCR_Patch" or "CoolGunsPatch".
            string name = Regex.Replace(Path.GetFileNameWithoutExtension(plugin), "(?<=[a-z])(?=[A-Z])", " ");
            return LateCategories.Contains(category, StringComparer.OrdinalIgnoreCase) || PatchName.IsMatch(name) ? PluginKind.Late : PluginKind.Normal;
        }
    }
}
