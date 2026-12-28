using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.LoadOrder;

namespace ModTether.Forms
{
    /// <summary>Shows what sorting would move and why, before anything is moved. ILoadOrder does the thinking.</summary>
    public partial class SortForm : Form
    {
        private readonly ILoadOrder _order;
        private readonly Func<string, string> _categoryOf;
        private readonly Theme _theme;
        private readonly List<PluginEntry> _plugins;
        private readonly CancellationTokenSource _closing = new CancellationTokenSource();
        private OrderPlan _plan;
        private Task _working = Task.CompletedTask; // One at a time, as they share what has been read.
        private bool _isChoiceNew;
        private int _run; // Goes up each time the options change, so that an older answer is thrown away.

        internal SortForm(ILoadOrder order, List<PluginEntry> plugins, Func<string, string> categoryOf, Theme theme)
        {
            _order = order;
            _plugins = plugins;
            _categoryOf = categoryOf;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            chkChanges.Checked = order.Choices.ByChanges;
            chkKinds.Checked = order.Choices.ByKind;
            theme.Apply(this);
        }

        /// <summary>The order that the user agreed to.</summary>
        internal List<PluginEntry> GetOrder()
        {
            return _plan.Order;
        }

        internal List<PluginEntry> GetMoved()
        {
            return _plan.Moves.Select(m => m.Plugin).ToList();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _theme.Apply(this); // Again now the window exists, for the title bar.
            await PlanAsync();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _closing.Cancel();
            base.OnFormClosed(e);
        }

        private async void Option_CheckedChanged(object sender, EventArgs e)
        {
            if (!Visible)
                return;
            _order.Choices.ByChanges = chkChanges.Checked;
            _order.Choices.ByKind = chkKinds.Checked;
            _isChoiceNew = true;
            await PlanAsync();
        }

        private async Task PlanAsync()
        {
            int run = ++_run;
            btnMove.Enabled = false;
            lblStatus.ForeColor = _theme.Text;
            lblStatus.Text = "Working it out...";
            try
            {
                int all = _plugins.Count(p => p.IsThere);
                var progress = new Progress<int>(done =>
                {
                    if (run == _run && !btnMove.Enabled)
                        lblStatus.Text = "Reading what the plugins change...  " + done + " of " + all;
                });
                await Task.WhenAny(_working);
                if (run != _run || _closing.IsCancellationRequested)
                    return;
                // The categories are looked up here, as the list of mods belongs to this thread.
                Dictionary<string, string> categories = _plugins.ToDictionary(p => p.Name, p => _categoryOf(p.Name), StringComparer.OrdinalIgnoreCase);
                Task<OrderPlan> work = Task.Run(() => _order.Plan(_plugins, name => categories[name], progress, _closing.Token));
                _working = work;
                OrderPlan plan = await work;
                if (run != _run || IsDisposed || _closing.IsCancellationRequested)
                    return;
                _plan = plan;
                ShowPlan();
                KeepChoices();
            }
            catch (OperationCanceledException)
            {
                // The window was closed.
            }
            catch (Exception ex)
            {
                if (IsDisposed || run != _run)
                    return;
                lblStatus.ForeColor = _theme.Missing;
                lblStatus.Text = "That could not be worked out. " + ex.Message;
            }
        }

        private void KeepChoices()
        {
            if (!_isChoiceNew)
                return;
            _isChoiceNew = false;
            _order.SaveChoices();
        }

        private void ShowPlan()
        {
            listMoves.BeginUpdate();
            listMoves.Items.Clear();
            listMoves.Items.AddRange(_plan.Moves.Select(m => new ListViewItem(new[] { m.Plugin.Name, m.From.ToString(), m.To.ToString(), m.Why })
            {
                ForeColor = _theme.Text,
                ToolTipText = m.Why
            }).ToArray());
            listMoves.EndUpdate();
            FitColumns();
            int count = _plan.Moves.Count;
            btnMove.Enabled = count > 0;
            listMoves.Visible = count > 0;
            pnlNothing.Visible = count == 0;
            lblChecked.Text = DescribeCheck();
            btnCancel.Text = count == 0 ? "Close" : "Cancel";
            btnMove.Text = count == 1 ? "Move it" : "Move them";
            lblStatus.Text = count == 0 ? "Only plugins that should move are listed here."
                : count + (count == 1 ? " plugin moves" : " plugins move") + ", and the rest keep their order. Nothing is written until you press Save on the page.";
        }

        /// <summary>An empty list would look as if something had gone wrong.</summary>
        private string DescribeCheck()
        {
            int all = _plugins.Count(p => p.IsOn && p.IsThere);
            int wrong = _plugins.Count(p => _order.FindProblems(p, _plugins).Count > 0);
            var looked = new List<string> { "what they need", "your rules" };
            if (chkChanges.Checked)
                looked.Add("what they change");
            if (chkKinds.Checked)
                looked.Add("what kind of mod they are");
            string last = looked[looked.Count - 1];
            looked.RemoveAt(looked.Count - 1);
            return (wrong == 0 ? "Your load order is fine."
                    : wrong + (wrong == 1 ? " plugin still has a problem that moving it can't fix. It's" : " plugins still have a problem that moving them can't fix. They're") + " in red on the page.")
                + Environment.NewLine + Environment.NewLine
                + "Checked " + all + (all == 1 ? " plugin that is" : " plugins that are") + " switched on, for " + string.Join(", ", looked) + " and " + last + ".";
        }

        private void listMoves_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listMoves_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listMoves_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        /// <summary>The reason takes up whatever the other columns leave.</summary>
        private void FitColumns()
        {
            int width = Math.Max(200, listMoves.Width - SystemInformation.VerticalScrollBarWidth - 4 - colPlugin.Width - colFrom.Width - colTo.Width);
            if (colWhy.Width != width)
                colWhy.Width = width;
        }
    }
}
