using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>Brings the parts of the Workshop together: ToolCatalog and ToolFinder for the tools, ProjectStore for the projects, Packer to pack them, and ProjectFiles and FileKinds for
    /// what is in them.</summary>
    internal class WorkshopEngine : IWorkshop
    {
        private readonly WorkshopPlaces _places;
        private readonly ToolFinder _finder;
        private readonly Action<ProcessStartInfo> _start;
        private readonly Action<string> _recycle;
        private readonly string _settingsPath;
        private WorkshopSettings _settings;
        private List<ProjectFile> _gameFiles; // Null until they're asked for.

        /// <param name="start">Opens a program. Tests hand over something that only takes notes.</param>
        /// <param name="recycle">Sends a folder to the Recycle Bin.</param>
        public WorkshopEngine(WorkshopPlaces places, Action<ProcessStartInfo> start, Action<string> recycle)
        {
            _places = places;
            _finder = new ToolFinder(places);
            _start = start;
            _recycle = recycle;
            _settingsPath = Path.Combine(places.OwnFolder, "workshop.json");
        }

        private WorkshopSettings Settings
        {
            get
            {
                if (_settings == null)
                {
                    _settings = WorkshopFiles.Load<WorkshopSettings>(_settingsPath) ?? new WorkshopSettings();
                    _settings.Tools = _settings.Tools ?? new Dictionary<string, string>();
                }
                return _settings;
            }
        }

        private void KeepSettings()
        {
            WorkshopFiles.Save(_settingsPath, Settings);
        }

        // ---------------------------------------------------------------- tools

        public List<WorkshopTool> FindTools()
        {
            return ToolCatalog.All.Select(Describe).ToList();
        }

        private WorkshopTool Describe(ToolInfo info)
        {
            string path = PathOf(info);
            return new WorkshopTool
            {
                Id = info.Id,
                Name = info.Name,
                Purpose = info.Purpose,
                Group = info.Group,
                Link = info.Link,
                Path = path,
                IsAddOn = info.IsAddOn,
                Warning = path != null && info.Id == ToolCatalog.CreationKit ? _finder.CheckKit(path) : null
            };
        }

        private string PathOf(ToolInfo info)
        {
            // The user's own choice counts first, unless it has been moved or deleted since.
            return Settings.Tools.TryGetValue(info.Id, out string chosen) && File.Exists(chosen) ? chosen : _finder.Find(info);
        }

        private static ToolInfo InfoOf(string id)
        {
            return ToolCatalog.All.FirstOrDefault(t => t.Id == id) ?? throw new WorkshopException("The Workshop doesn't know that tool.");
        }

        public void SetTool(string id, string path)
        {
            InfoOf(id);
            if (path == null)
                Settings.Tools.Remove(id);
            else if (File.Exists(path))
                Settings.Tools[id] = path;
            else
                throw new WorkshopException("That file isn't there:" + Environment.NewLine + path);
            KeepSettings();
        }

        public List<string> SearchFolder(string folder)
        {
            Dictionary<ToolInfo, string> found = _finder.Search(folder, ToolCatalog.All.Where(t => PathOf(t) == null));
            foreach (KeyValuePair<ToolInfo, string> tool in found)
                Settings.Tools[tool.Key.Id] = tool.Value;
            if (found.Count > 0)
                KeepSettings();
            return found.Keys.Select(t => t.Name).ToList();
        }

        public void OpenTool(string id)
        {
            ToolInfo info = InfoOf(id);
            string path = PathOf(info);
            if (path == null)
                throw new WorkshopException(info.Name + " wasn't found on this PC.");
            if (id == ToolCatalog.CreationKit)
                path = LoaderFor(path) ?? path;
            _start(new ProcessStartInfo(path) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(path) });
        }

        /// <summary>Newer versions of Creation Kit Platform Extended only work if the Creation Kit is opened through them.</summary>
        private static string LoaderFor(string kit)
        {
            string loader = Path.Combine(Path.GetDirectoryName(kit), "ckpe_loader.exe");
            return File.Exists(loader) ? loader : null;
        }

        // ---------------------------------------------------------------- projects

        public string ProjectFolder
        {
            get { return string.IsNullOrEmpty(Settings.ProjectFolder) ? _places.DefaultProjects : Settings.ProjectFolder; }
            set
            {
                string game = _places.GameFolder == null ? null : Path.GetFullPath(_places.GameFolder) + Path.DirectorySeparatorChar;
                if (game != null && (Path.GetFullPath(value) + Path.DirectorySeparatorChar).StartsWith(game, StringComparison.OrdinalIgnoreCase))
                    throw new WorkshopException("That's inside the game's own folder. Please choose one outside it, so that your work can't get mixed up with the game.");
                Settings.ProjectFolder = value;
                KeepSettings();
            }
        }

        public string LastAuthor
        {
            get { return Settings.LastAuthor ?? ""; }
        }

        public List<ModProject> LoadProjects()
        {
            return ProjectStore.Load(ProjectFolder);
        }

        public string CheckName(string name)
        {
            return ProjectStore.CheckName(ProjectFolder, name);
        }

        public ModProject Create(ProjectDetails details, IModSource source, IProgress<int> progress)
        {
            ModProject project = ProjectStore.Create(ProjectFolder, details, source, progress);
            RememberAuthor(details.Author);
            return project;
        }

        public void Save(ModProject project)
        {
            ProjectStore.Save(project);
            RememberAuthor(project.Details.Author);
        }

        public void Delete(ModProject project)
        {
            ProjectStore.Delete(project, _recycle);
        }

        public PackPlan PlanPack(ModProject project)
        {
            return Packer.Plan(project);
        }

        public string Pack(ModProject project, IModPacker packer, string folder, IProgress<int> progress)
        {
            return Packer.Pack(project, packer, folder, progress);
        }

        private void RememberAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author) || author == Settings.LastAuthor)
                return;
            Settings.LastAuthor = author;
            KeepSettings();
        }

        // ---------------------------------------------------------------- the files in a project

        public List<ProjectFile> LoadFiles(ModProject project)
        {
            return ProjectFiles.Load(project);
        }

        public string Explain(ProjectFile file)
        {
            return FileKinds.Explain(file.Name) ?? "";
        }

        public int TakeOut(ModProject project, List<ProjectFile> files, IProgress<int> progress)
        {
            return ProjectFiles.TakeOut(project, files, progress);
        }

        // ---------------------------------------------------------------- the game's own files

        public List<ProjectFile> LoadGameFiles(IProgress<int> progress)
        {
            return _gameFiles = _gameFiles ?? GameLibrary.Load(Game, progress);
        }

        public int CopyFromGame(ModProject project, List<ProjectFile> files, IProgress<int> progress)
        {
            return GameLibrary.Copy(project, files, progress);
        }

        // ---------------------------------------------------------------- testing

        private string Game
        {
            get { return _places.GameFolder ?? throw new WorkshopException("Fallout 4 hasn't been found yet. Choose its folder in the Settings menu."); }
        }

        public Dictionary<string, string> FilesToTest(ModProject project)
        {
            return TestBench.FilesOf(project);
        }

        public void StartTest(ModProject project)
        {
            TestBench.Start(project, Game);
        }

        public List<TestChange> FindChanges(ModProject project, ICollection<string> others)
        {
            return TestBench.FindChanges(project, Game, others);
        }

        public void BringBack(ModProject project, List<TestChange> changes)
        {
            TestBench.BringBack(project, Game, changes);
        }

        public void EndTest(ModProject project)
        {
            TestBench.End(project);
        }

        public OpeningPlan PlanOpening(ModProject project, ProjectFile file)
        {
            FileKind kind = FileKinds.Of(file.Name);
            if (kind == FileKinds.Plugin)
                return PlanPlugin(project);
            if (kind.IsText)
                return new OpeningPlan { CanOpen = true, Text = "Opens in Notepad.", Program = "notepad.exe" };
            foreach (ToolInfo tool in kind.Tools.Select(InfoOf))
            {
                string path = PathOf(tool);
                if (path != null)
                    return new OpeningPlan { CanOpen = true, Text = "Opens in " + tool.Name + ".", Program = path };
            }
            if (kind.IsForWindows)
                return new OpeningPlan { CanOpen = true, Text = "Opens in the program that Windows uses for these." };
            return new OpeningPlan
            {
                Text = kind.Note ?? "To open it you need " + string.Join(" or ", kind.Tools.Select(t => InfoOf(t).Name)) + ". See the Tools page of the Workshop."
            };
        }

        /// <summary>FO4Edit reads the game's Data folder, so that's where a plugin has to be to work on it.</summary>
        private OpeningPlan PlanPlugin(ModProject project)
        {
            string path = PathOf(InfoOf(ToolCatalog.PluginEditor));
            if (path == null)
                return new OpeningPlan { Text = "To change it you need FO4Edit. See the Tools page of the Workshop." };
            if (!TestBench.HasRecord(project))
                return new OpeningPlan { Text = "FO4Edit only works on plugins that are in the game's own folder. Press Put in the game first, on the Workshop's page." };
            return new OpeningPlan
            {
                CanOpen = true,
                Text = "Opens FO4Edit, for the copy that's in the game. Tick just this plugin when it asks. Your changes come back here when you update the test or take it out."
            };
        }

        public void OpenFile(ModProject project, ProjectFile file)
        {
            if (file.Place == FilePlace.InArchive)
                throw new WorkshopException("It has to be taken out of its archive first.");
            OpeningPlan plan = PlanOpening(project, file);
            if (!plan.CanOpen)
                throw new WorkshopException(plan.Text);
            if (FileKinds.Of(file.Name) == FileKinds.Plugin)
            {
                OpenTool(ToolCatalog.PluginEditor);
                return;
            }
            if (!File.Exists(file.Path))
                throw new WorkshopException("That file isn't there any more:" + Environment.NewLine + file.Path);
            _start(plan.Program == null
                ? new ProcessStartInfo(file.Path) { UseShellExecute = true }
                : new ProcessStartInfo(plan.Program, "\"" + file.Path + "\"") { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(file.Path) });
        }
    }
}
