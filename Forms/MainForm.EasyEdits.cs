using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ModTether.Core;
using ModTether.Core.EasyEdits;
using ModTether.Core.LoadOrder;
using ModTether.Core.Looks;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    // The only part of the main window that touches Easy edits and Looks: telling them which plugins the game loads, and in what order, and
    // getting the game's files for them.
    public partial class MainForm
    {
        IEasyEdits IWorkshopHost.EasyEdits(ModProject project)
        {
            if (_engine == null)
            {
                ShowInfo("Fallout 4 hasn't been found yet. Choose its folder in the Settings menu.");
                return null;
            }
            try
            {
                return EasyEditsFactory.Create(new GameSource(_engine.GameFolder, PluginsForEditing()), Path.Combine(project.GetModFolder(), "Data"), project.Details.Name, project.Details.Author);
            }
            catch (LoadOrderException ex)
            {
                ShowError("The game's list of plugins could not be read.", ex);
                return null;
            }
        }

        ILooks IWorkshopHost.Looks(ModProject project)
        {
            return LooksFactory.Create(new LookSource(Path.Combine(_engine.GameFolder, "Data"), PluginsForEditing()), Path.Combine(project.GetModFolder(), "Data"));
        }

        /// <summary>In the order that the game loads them. Projects that are being tested don't count, as they may not be there tomorrow.</summary>
        private List<string> PluginsForEditing()
        {
            var tests = new HashSet<string>(_engine.Mods.Where(m => m.Project != null && m.IsInstalled()).SelectMany(m => m.Files).Select(f => Path.GetFileName(f.Path)), StringComparer.OrdinalIgnoreCase);
            return PluginReader.OfficialIn(_engine.GameFolder).Concat(CreateLoadOrder().Load().Where(p => p.IsOn && p.IsThere).Select(p => p.Name)).Where(p => !tests.Contains(p)).ToList();
        }

        private class LookSource : ILookSource
        {
            private readonly GameFileReader _files;

            public LookSource(string folder, List<string> plugins)
            {
                _files = new GameFileReader(folder, plugins);
            }

            public byte[] Read(string name)
            {
                return _files.Read(name);
            }
        }

        private class GameSource : IGameSource
        {
            public GameSource(string gameFolder, List<string> plugins)
            {
                DataFolder = Path.Combine(gameFolder, "Data");
                Plugins = plugins;
                Language = ReadLanguage();
            }

            public string DataFolder { get; }
            public IReadOnlyList<string> Plugins { get; }
            public string Language { get; }

            private static string ReadLanguage()
            {
                try
                {
                    string language = new GameConfig(GameConfig.DefaultFolder()).Main.Get("General", "sLanguage");
                    return string.IsNullOrWhiteSpace(language) ? "en" : language.Trim().ToLowerInvariant();
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    return "en";
                }
            }

            public byte[] ReadArchived(string archive, string name)
            {
                try
                {
                    return ArchiveReader.Read(archive, name);
                }
                catch (WorkshopException ex)
                {
                    throw new EasyEditsException(Path.GetFileName(archive) + " could not be read. " + ex.Message, ex);
                }
            }
        }
    }
}
