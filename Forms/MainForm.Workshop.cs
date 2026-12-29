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

        // ---------------------------------------------------------------- testing a project

        private ModEntry EntryOf(ModProject project)
        {
            return _engine?.Mods.FirstOrDefault(m => m.IsInstalled() && project.GetFolder().Equals(m.Project, StringComparison.OrdinalIgnoreCase));
        }

        List<string> IWorkshopHost.AddOnsOf(ModProject project)
        {
            return AddOns.NeededBy(Path.Combine(project.GetModFolder(), "Data"));
        }

        bool IWorkshopHost.IsInGame(ModProject project)
        {
            return EntryOf(project) != null;
        }

        bool IWorkshopHost.CanChangeGame()
        {
            if (_engine != null)
                return !GameIsRunning();
            ShowInfo("Fallout 4 hasn't been found yet. Choose its folder in the Settings menu.");
            return false;
        }

        ICollection<string> IWorkshopHost.FilesOnTopOf(ModProject project)
        {
            ModEntry mod = EntryOf(project);
            return mod == null ? new HashSet<string>() : _engine.FilesOnTopOf(mod);
        }

        async Task<bool> IWorkshopHost.PutInGameAsync(ModProject project, Dictionary<string, string> files, Action installed)
        {
            if (!await OfferBackupBeforeInstallAsync())
                return false;
            bool isIn = false;
            string name = project.Details.Name;
            await RunAsync("Putting " + name + " in the game...", async () =>
            {
                var percent = new Progress<int>(p => progressMain.Value = p);
                StagedMod staged = await Task.Run(() => _engine.Stage(files, p => ((IProgress<int>)percent).Report(p)));
                try
                {
                    ModEntry mod = _engine.EntryForProject(project.GetFolder(), name + " (testing)");
                    if (!ConfirmMissing(mod, staged, staged.Map, _engine.ReadGameState(mod)))
                        return "Nothing was changed.";
                    mod.Version = project.Details.Version;
                    mod.Author = project.Details.Author;
                    mod.Description = project.Details.Description;
                    progressMain.Style = ProgressBarStyle.Marquee;
                    await Task.Run(() =>
                    {
                        if (!mod.IsInstalled())
                            mod.WereOff = _engine.PluginsOff(files.Keys);
                        _engine.Install(mod, staged, staged.Map, null, null);
                        try
                        {
                            installed();
                        }
                        catch (Exception)
                        {
                            _engine.UninstallProject(mod); // Without a record of the test, changes made in the game would be lost later on.
                            throw;
                        }
                    });
                }
                finally
                {
                    await Task.Run(() => _engine.Discard(staged));
                }
                isIn = true;
                return name + " is in the game.";
            });
            return isIn;
        }

        async Task<bool> IWorkshopHost.TakeOutOfGameAsync(ModProject project)
        {
            ModEntry mod = EntryOf(project);
            bool isOut = false;
            await RunAsync("Taking " + project.Details.Name + " out of the game...", async () =>
            {
                progressMain.Style = ProgressBarStyle.Marquee;
                if (mod != null)
                    await Task.Run(() => _engine.UninstallProject(mod));
                isOut = true;
                return project.Details.Name + " is out of the game.";
            });
            return isOut;
        }

        /// <summary>A project is taken out from the Workshop, so that changes made in the game aren't lost. True if this is one, and the user has been told.</summary>
        private bool IsForWorkshop(ModEntry mod)
        {
            if (mod.Project == null || !Directory.Exists(mod.Project))
                return false;
            ShowInfo("This is a project of your own that you're testing. Take it out in Workbench > Workshop, so that anything you changed in the game comes back to the project.");
            return true;
        }

        // ---------------------------------------------------------------- packing a project

        string IWorkshopHost.PackFolder()
        {
            if (string.IsNullOrEmpty(_settings.ModFolder) || !Directory.Exists(_settings.ModFolder))
                ShowInfo("Packed mods go in your mod folder, and that isn't set up yet. Choose Settings > Mod folder.");
            else if (string.IsNullOrEmpty(_settings.SevenZipPath) || !File.Exists(_settings.SevenZipPath))
                ShowInfo("7-Zip is needed to pack mods. It's free from 7-zip.org. Once it's installed, choose Settings > Detect Steam and 7-Zip.");
            else
                return _settings.ModFolder;
            return null;
        }

        async Task<string> IWorkshopHost.PackAsync(ModProject project, Func<IModPacker, IProgress<int>, string> pack)
        {
            string file = null;
            string name = project.Details.Name;
            await RunAsync("Packing " + name + "...", async () =>
            {
                var percent = new Progress<int>(p => progressMain.Value = p);
                file = await Task.Run(() => pack(new SevenZipPacker(_settings.SevenZipPath), percent));
                return name + " is packed.";
            });
            ModEntry mod = file == null ? null : _mods.FirstOrDefault(m => Path.GetFileName(file).Equals(m.ArchiveFile, StringComparison.OrdinalIgnoreCase));
            if (mod == null)
                return file;
            // Its file name can't say all this, and what was read from an earlier one with that name is out of date.
            mod.Name = name;
            mod.Version = project.Details.Version;
            mod.Author = project.Details.Author;
            mod.Description = null;
            mod.Checked = 0;
            SaveMod(mod);
            FillList();
            CheckNewMods();
            return file;
        }

        /// <summary>Reads new mods in the background, without waiting for it.</summary>
        private async void CheckNewMods()
        {
            try
            {
                await CheckNeedsAsync();
            }
            catch (Exception ex)
            {
                ShowError("The new mod's details could not be read.", ex);
            }
        }

        private class SevenZipPacker : IModPacker
        {
            private readonly SevenZip _sevenZip;

            public SevenZipPacker(string exe)
            {
                _sevenZip = new SevenZip(exe);
            }

            public void Add(string archive, string folder, IReadOnlyCollection<string> files, Action<int> percent)
            {
                _sevenZip.Add(archive, folder, files, percent);
            }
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
