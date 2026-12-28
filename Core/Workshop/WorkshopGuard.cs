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

        public List<ProjectFile> LoadFiles(ModProject project)
        {
            return Run(() => _workshop.LoadFiles(project));
        }

        public OpeningPlan PlanOpening(ProjectFile file)
        {
            return Run(() => _workshop.PlanOpening(file));
        }

        public void OpenFile(ProjectFile file)
        {
            Run(() => _workshop.OpenFile(file));
        }

        public int TakeOut(ModProject project, List<ProjectFile> files, IProgress<int> progress)
        {
            return Run(() => _workshop.TakeOut(project, files, progress));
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
