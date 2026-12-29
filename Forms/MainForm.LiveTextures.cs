using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ModTether.Core.LiveTextures;
using ModTether.Core.LoadOrder;
using ModTether.Core.Looks;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    // The only part of the main window that touches the live view of a texture: getting the game's files for it, with those of the project in place of them.
    public partial class MainForm
    {
        LiveTools IWorkshopHost.LiveTools(ModProject project)
        {
            if (_engine == null)
            {
                ShowInfo("Fallout 4 hasn't been found yet. Choose its folder in the Settings menu.");
                return null;
            }
            try
            {
                var source = new LiveSource(new GameFileReader(Path.Combine(_engine.GameFolder, "Data"), PluginsForEditing()), Path.Combine(project.GetModFolder(), "Data"));
                source.Textures = LiveTexturesFactory.Create(source);
                return new LiveTools { Textures = source.Textures, Looks = LooksFactory.Create(source, Path.Combine(project.GetModFolder(), "Data")), Put = source.Put };
            }
            catch (LoadOrderException ex)
            {
                ShowError("The game's list of plugins could not be read.", ex);
                return null;
            }
        }

        /// <summary>The project's own files go first, as they would in the game. Its textures can be in any format, so they're made simple first.</summary>
        private class LiveSource : ILookSource, ILiveSource
        {
            private const int PictureSize = 1024;

            private readonly GameFileReader _game;
            private readonly string _project;
            private readonly ConcurrentDictionary<string, byte[]> _put = new ConcurrentDictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

            public ILiveTextures Textures;

            public LiveSource(GameFileReader game, string project)
            {
                _game = game;
                _project = project;
            }

            public void Put(string name, byte[] file)
            {
                _put[name] = file;
            }

            public byte[] Read(string name)
            {
                if (_put.TryGetValue(name, out byte[] put))
                    return put;
                string own = SafePath.Inside(_project, name);
                if (!File.Exists(own))
                    return _game.Read(name);
                byte[] file = File.ReadAllBytes(own);
                return name.EndsWith(".dds", StringComparison.OrdinalIgnoreCase) ? Textures.Simplify(Textures.Read(file, PictureSize)) : file;
            }

            public IEnumerable<string> List(string folder, string ending)
            {
                string own = SafePath.Inside(_project, folder);
                IEnumerable<string> names = !Directory.Exists(own) ? new string[0]
                    : Directory.EnumerateFiles(own, "*" + ending, SearchOption.AllDirectories).Select(f => f.Substring(_project.Length).TrimStart(Path.DirectorySeparatorChar).Replace(Path.DirectorySeparatorChar, '/'));
                return names.Concat(_game.List(folder, ending)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            }
        }
    }
}
