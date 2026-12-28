using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    // The only part of the main window that touches the Workshop: opening its page, and lending it the files of a mod to copy.
    public partial class MainForm : IWorkshopHost
    {
        private WorkshopForm _workshop;

        private void menuWorkshop_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuWorkshop.Checked;
            if (!CloseTools() || wasOpen)
                return;
            if (_workshop == null)
            {
                _workshop = new WorkshopForm(_theme, this);
                Embed(_workshop);
                _workshop.UseTheme(_theme);
            }
            OpenTool(menuWorkshop, _workshop);
            _workshop.Open(WorkshopFactory.Create(_engine?.GameFolder));
        }

        // ---------------------------------------------------------------- what the page asks for

        List<ModToCopy> IWorkshopHost.ModsToCopy()
        {
            return _mods.Where(m => m.IsInstalled() || HasArchive(m)).OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase)
                .Select(m => new ModToCopy { Id = m.Id, Name = m.Name, Version = m.Version, Author = m.Author }).ToList();
        }

        async Task<ModProject> IWorkshopHost.CopyAsync(string modId, Func<IModSource, IProgress<int>, ModProject> copy)
        {
            ModEntry mod = _mods.First(m => m.Id == modId);
            ModProject project = null;
            List<string> missing = new List<string>();
            await RunAsync("Copying " + mod.Name + "...", async () =>
            {
                var percent = new Progress<int>(p => progressMain.Value = p);
                if (!HasArchive(mod))
                {
                    // All that is left of it is what's in the game, where another mod may have replaced some of it.
                    missing = _engine.FindConflicts(mod).Where(c => c.Loser == mod.Name).Select(c => c.Path).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                    var left = new HashSet<string>(missing, StringComparer.OrdinalIgnoreCase);
                    Dictionary<string, string> installed = mod.Files.Where(f => !left.Contains(f.Path))
                        .ToDictionary(f => f.Path, f => Path.Combine(_engine.GameFolder, f.Path.Replace('/', Path.DirectorySeparatorChar)));
                    project = await Task.Run(() => copy(new CopySource(mod, installed), percent));
                }
                else
                {
                    StagedMod staged = await Task.Run(() => _engine.Unpack(mod, Path.Combine(_settings.ModFolder, mod.ArchiveFile), p => ((IProgress<int>)percent).Report(p)));
                    try
                    {
                        Dictionary<string, string> map = staged.Map;
                        if (staged.Menu != null)
                        {
                            FomodSession session = AskOptions(mod, staged);
                            if (session == null)
                                return "Nothing was copied.";
                            map = session.BuildMap(staged.Files);
                        }
                        project = await Task.Run(() => copy(new CopySource(mod, map.ToDictionary(f => f.Key, f => Path.Combine(staged.Folder, f.Value.Replace('/', Path.DirectorySeparatorChar)))), percent));
                    }
                    finally
                    {
                        await Task.Run(() => _engine.Discard(staged));
                    }
                }
                return "Your project " + project.Details.Name + " is ready.";
            });
            if (project != null && missing.Count > 0)
            {
                ShowInfo("The download of " + mod.Name + " is gone, so its files were copied from the game. " + Count(missing.Count, "file") + " could not be, as another mod has replaced them:"
                    + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, missing.Take(10)) + (missing.Count > 10 ? Environment.NewLine + "and more" : ""));
            }
            return project;
        }

        void IWorkshopHost.OpenTarget(string target)
        {
            Open(target);
        }

        private class CopySource : IModSource
        {
            private readonly ModEntry _mod;

            public CopySource(ModEntry mod, IReadOnlyDictionary<string, string> files)
            {
                _mod = mod;
                Files = files;
            }

            public string Name { get { return _mod.Name; } }
            public string Version { get { return _mod.Version; } }
            public string Author { get { return _mod.Author; } }
            public string Page { get { return _mod.NexusId > 0 ? PackFile.NexusPage(_mod.NexusId) : null; } }
            public IReadOnlyDictionary<string, string> Files { get; }
        }
    }
}
