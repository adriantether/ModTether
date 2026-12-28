using System;
using System.IO;

namespace ModTether.Core.LoadOrder
{
    /// <summary>
    /// The one place that decides what sorts and places plugins. To use something else, return your own ILoadOrder or
    /// IPluginPlacer here, and nothing outside this folder has to change.
    /// </summary>
    public static class LoadOrderFactory
    {
        public static ILoadOrder Create(string gameFolder, IPluginFile file)
        {
            return Create(gameFolder, file, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ModTether", "Load orders"));
        }

        /// <summary>For finding a place for plugins as a mod is installed.</summary>
        public static IPluginPlacer CreatePlacer(string gameFolder, IPluginFile file)
        {
            return new PluginPlacer(Path.Combine(gameFolder, "Data"), file);
        }

        internal static ILoadOrder Create(string gameFolder, IPluginFile file, string ownFolder)
        {
            return new LoadOrderGuard(new LoadOrderEngine(Path.Combine(gameFolder, "Data"), file, ownFolder));
        }
    }
}
