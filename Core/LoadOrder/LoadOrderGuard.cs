using System;
using System.Collections.Generic;
using System.Threading;

namespace ModTether.Core.LoadOrder
{
    /// <summary>Stands between the engine and the rest of the app, so that any error in there comes out as a LoadOrderException with a message for the user.</summary>
    internal class LoadOrderGuard : ILoadOrder
    {
        private readonly ILoadOrder _engine;

        public LoadOrderGuard(ILoadOrder engine)
        {
            _engine = engine;
        }

        public PluginOverlaps Overlaps
        {
            get { return Run(() => _engine.Overlaps); }
        }

        public SortChoices Choices
        {
            get { return Run(() => _engine.Choices); }
        }

        public bool CanUndo
        {
            get { return Run(() => _engine.CanUndo); }
        }

        public List<PluginEntry> Load()
        {
            return Run(_engine.Load);
        }

        public List<PluginEntry> Arrange(IEnumerable<PluginEntry> plugins)
        {
            return Run(() => _engine.Arrange(plugins));
        }

        public PluginCount Count(IEnumerable<PluginEntry> plugins)
        {
            return Run(() => _engine.Count(plugins));
        }

        public List<PluginProblem> FindProblems(PluginEntry plugin, IList<PluginEntry> order)
        {
            return Run(() => _engine.FindProblems(plugin, order));
        }

        public OrderPlan Plan(IList<PluginEntry> plugins, Func<string, string> categoryOf, IProgress<int> progress, CancellationToken stop)
        {
            return Run(() => _engine.Plan(plugins, categoryOf, progress, stop));
        }

        public void SaveChoices()
        {
            Run(_engine.SaveChoices);
        }

        public void Save(IList<PluginEntry> plugins)
        {
            Run(() => _engine.Save(plugins));
        }

        public bool IsChangedOutside()
        {
            return Run(_engine.IsChangedOutside);
        }

        public void Undo()
        {
            Run(_engine.Undo);
        }

        public List<string> FindNew()
        {
            return Run(_engine.FindNew);
        }

        public void MarkChecked()
        {
            Run(_engine.MarkChecked);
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
            catch (Exception ex) when (!(ex is LoadOrderException) && !(ex is OperationCanceledException))
            {
                throw new LoadOrderException(ex.Message, ex);
            }
        }
    }
}
