using System;
using System.Collections.Generic;

namespace ModTether.Core.Workshop
{
    /// <summary>Stands between the Workshop and the rest of the app, so that any error in there comes out as a WorkshopException with a message for the user.</summary>
    internal class WorkshopGuard : IWorkshop
    {
        private readonly IWorkshop _workshop;

        public WorkshopGuard(IWorkshop workshop)
        {
            _workshop = workshop;
        }

        public string ProjectFolder
        {
            get { return Run(() => _workshop.ProjectFolder); }
            set { Run(() => _workshop.ProjectFolder = value); }
        }

        public string LastAuthor
        {
            get { return Run(() => _workshop.LastAuthor); }
        }

        public List<WorkshopTool> FindTools()
        {
            return Run(_workshop.FindTools);
        }

        public void SetTool(string id, string path)
        {
            Run(() => _workshop.SetTool(id, path));
        }

        public List<string> SearchFolder(string folder)
        {
            return Run(() => _workshop.SearchFolder(folder));
        }

        public void OpenTool(string id)
        {
            Run(() => _workshop.OpenTool(id));
        }

        public List<ModProject> LoadProjects()
        {
            return Run(_workshop.LoadProjects);
        }

        public string CheckName(string name)
        {
            return Run(() => _workshop.CheckName(name));
        }

        public ModProject Create(ProjectDetails details, IModSource source, IProgress<int> progress)
        {
            return Run(() => _workshop.Create(details, source, progress));
        }

        public void Save(ModProject project)
        {
            Run(() => _workshop.Save(project));
        }

        public void Delete(ModProject project)
        {
            Run(() => _workshop.Delete(project));
        }

        public PackPlan PlanPack(ModProject project)
        {
            return Run(() => _workshop.PlanPack(project));
        }

        public string Pack(ModProject project, IModPacker packer, string folder, IProgress<int> progress)
        {
            return Run(() => _workshop.Pack(project, packer, folder, progress));
        }

        public List<ProjectFile> LoadFiles(ModProject project)
        {
            return Run(() => _workshop.LoadFiles(project));
        }

        public string Explain(ProjectFile file)
        {
            return Run(() => _workshop.Explain(file));
        }

        public OpeningPlan PlanOpening(ModProject project, ProjectFile file)
        {
            return Run(() => _workshop.PlanOpening(project, file));
        }

        public void OpenFile(ModProject project, ProjectFile file)
        {
            Run(() => _workshop.OpenFile(project, file));
        }

        public int TakeOut(ModProject project, List<ProjectFile> files, IProgress<int> progress)
        {
            return Run(() => _workshop.TakeOut(project, files, progress));
        }

        public List<ProjectFile> LoadGameFiles(IProgress<int> progress)
        {
            return Run(() => _workshop.LoadGameFiles(progress));
        }

        public int CopyFromGame(ModProject project, List<ProjectFile> files, IProgress<int> progress)
        {
            return Run(() => _workshop.CopyFromGame(project, files, progress));
        }

        public Dictionary<string, string> FilesToTest(ModProject project)
        {
            return Run(() => _workshop.FilesToTest(project));
        }

        public void StartTest(ModProject project)
        {
            Run(() => _workshop.StartTest(project));
        }

        public List<TestChange> FindChanges(ModProject project, ICollection<string> others)
        {
            return Run(() => _workshop.FindChanges(project, others));
        }

        public void BringBack(ModProject project, List<TestChange> changes)
        {
            Run(() => _workshop.BringBack(project, changes));
        }

        public void EndTest(ModProject project)
        {
            Run(() => _workshop.EndTest(project));
        }

        private static void Run(Action job)
        {
            Run(() =>
            {
                job();
                return true;
            });
        }

        private static T Run<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (!(ex is WorkshopException))
            {
                throw new WorkshopException(ex.Message, ex);
            }
        }
    }
}
