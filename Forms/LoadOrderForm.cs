using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.LoadOrder;

namespace ModTether.Forms
{
    /// <summary>
    /// Shows the order in which the game loads its plugins, and lets the user change it. Nothing is written until Save. All the
    /// rules, and the reading and writing, are in the ILoadOrder it is given.
    /// </summary>
    public partial class LoadOrderForm : Form
    {
        private const int LongestList = 8;

        private readonly ILoadOrderHost _host;
        private ILoadOrder _order;
        private Theme _theme;
        private List<PluginEntry> _plugins = new List<PluginEntry>();
        private List<string> _saved = new List<string>(); // How it is in the file, to tell if anything was changed.
        private List<string> _new = new List<string>(); // The plugins that came since the user last checked.
        private bool _filling;
        private bool _dragging; // Something from another list or program can't be dropped here.
        private int _dropAt = -1; // While dragging: the row that the dragged ones go in front of.
        private bool _broken; // The list couldn't be read, so nothing may be written.

        internal LoadOrderForm(Theme theme, ILoadOrderHost host)
        {
            _theme = theme;
            _host = host;
            InitializeComponent();
            AppFonts.ApplyTo(this);
        }

        /// <summary>Reads the order afresh. Called each time the page is opened.</summary>
        internal void Open(ILoadOrder order)
        {
            _order = order;
            Reload();
        }

        /// <summary>Notices if another program changed the order in the meantime.</summary>
        internal void CatchUp()
        {
            try
            {
                if (_order != null && !IsChanged && _order.IsChangedOutside())
                    Reload();
            }
            catch (LoadOrderException ex)
            {
                // Most likely being written right now. There will be another chance.
            }
        }

        /// <summary>Asks about unsaved changes, if there are any. False means the user wants to carry on with them.</summary>
        internal bool Settle()
        {
            if (!IsChanged)
                return true;
            DialogResult answer = ThemedMessage.Show(this, "Save the changes you made to the load order?", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                return Save();
            if (answer != DialogResult.No)
                return false;
            Reload();
            return true;
        }

        private bool Attempt(string problem, Action job)
        {
            try
            {
                job();
                return true;
            }
            catch (LoadOrderException ex)
            {
                ThemedMessage.Show(this, problem + Environment.NewLine + Environment.NewLine + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        // ---------------------------------------------------------------- showing

        private bool IsChanged
        {
            get { return !Describe(_plugins).SequenceEqual(_saved); }
        }

        private static List<string> Describe(IEnumerable<PluginEntry> plugins)
        {
            return plugins.Select(p => (p.IsOn ? "*" : "") + p.Name).ToList();
        }

        private void Reload()
        {
            List<PluginEntry> selected = SelectedPlugins();
            _broken = !Attempt("The load order could not be read.", () =>
            {
                _plugins = _order.Load();
                _new = _order.FindNew();
            });
            _saved = Describe(_plugins);
            ShowPlugins(_plugins.Where(p => selected.Any(s => s.Name.Equals(p.Name, StringComparison.OrdinalIgnoreCase))));
        }

        /// <summary>Fills the list. Rows are used again, so that it stays where it was scrolled to.</summary>
        private void ShowPlugins(IEnumerable<PluginEntry> select)
        {
            var wanted = new HashSet<PluginEntry>(select);
            _filling = true;
            listPlugins.BeginUpdate();
            while (listPlugins.Items.Count > _plugins.Count)
                listPlugins.Items.RemoveAt(listPlugins.Items.Count - 1);
            while (listPlugins.Items.Count < _plugins.Count)
                listPlugins.Items.Add(new ListViewItem(new string[listPlugins.Columns.Count].Select(t => "").ToArray()));
            int number = 0;
            for (int i = 0; i < _plugins.Count; i++)
                ShowRow(listPlugins.Items[i], _plugins[i], _plugins[i].IsOn ? ++number : 0, wanted.Contains(_plugins[i]));
            listPlugins.EndUpdate();
            _filling = false;
            FitColumns();
            ShowState();
        }

        private List<string> Problems(PluginEntry plugin)
        {
            return _order.FindProblems(plugin, _plugins).Select(p => p.Text).ToList();
        }

        private bool IsNew(PluginEntry plugin)
        {
            return _new.Contains(plugin.Name, StringComparer.OrdinalIgnoreCase);
        }

        private void ShowRow(ListViewItem row, PluginEntry plugin, int number, bool select)
        {
            List<string> problems = Problems(plugin);
            bool isNew = IsNew(plugin);
            string rule = FindBrokenRule(plugin);
            string[] texts =
            {
                "", number == 0 ? "" : number.ToString(), plugin.Name, _host.ModWith(plugin.Name),
                plugin.Header.IsLight ? (plugin.Header.IsMaster ? "Light master" : "Light") : plugin.Header.IsMaster ? "Master" : "",
                problems.Count > 0 ? string.Join("; ", problems) : !plugin.IsThere ? "Its file is gone" : rule != null ? "Your rule: after " + rule : isNew ? "New" : ""
            };
            row.Tag = plugin;
            for (int i = 0; i < texts.Length; i++)
            {
                if (row.SubItems[i].Text != texts[i])
                    row.SubItems[i].Text = texts[i];
            }
            row.ForeColor = problems.Count > 0 ? _theme.Missing : !plugin.IsOn ? _theme.Muted : isNew || rule != null ? _theme.Waiting : _theme.Text;
            row.ToolTipText = string.Join(Environment.NewLine, problems);
            if (row.Selected != select)
                row.Selected = select;
        }

        /// <summary>The plugin that this one should come after by the user's own rules, and doesn't. Otherwise null.</summary>
        private string FindBrokenRule(PluginEntry plugin)
        {
            if (!plugin.IsOn || !plugin.IsThere)
                return null;
            return _plugins.Skip(_plugins.IndexOf(plugin) + 1)
                .FirstOrDefault(p => p.IsOn && p.IsThere && _order.Choices.For(plugin.Name).Contains(p.Name, StringComparer.OrdinalIgnoreCase))?.Name;
        }

        private void ShowState()
        {
            bool changed = IsChanged;
            int unseen = _plugins.Count(p => IsNew(p));
            int wrong = _plugins.Count(p => Problems(p).Count > 0);
            PluginCount count = new PluginCount();
            try
            {
                count = _order.Count(_plugins);
            }
            catch (LoadOrderException ex)
            {
                // Only the numbers are left out.
            }

            btnSave.Text = !changed && unseen > 0 ? "Mark as checked" : "Save";
            btnSave.Enabled = !_broken && (changed || unseen > 0);
            btnDiscard.Enabled = changed;
            btnSort.Enabled = !_broken && _plugins.Count > 1;
            btnUndo.Enabled = !_broken && !changed && _order.CanUndo;

            var notices = new List<string>();
            if (_broken)
                notices.Add("The load order could not be read, so it can't be changed here.");
            else if (_plugins.Count == 0)
                notices.Add("None of your mods have plugins yet, so there is no order to choose.");
            if (count.IsTooMany)
                notices.Add("That is more than the game can load: " + count.Full + " of " + PluginCount.MostFull + " full plugins and " + count.Light + " of " + PluginCount.MostLight + " light ones.");
            if (wrong > 0)
                notices.Add(wrong + (wrong == 1 ? " plugin has" : " plugins have") + " a problem, shown in red. Sort fixes the ones that are in the wrong place.");
            int against = _plugins.Count(p => FindBrokenRule(p) != null);
            if (against > 0)
                notices.Add(against + (against == 1 ? " plugin goes" : " plugins go") + " against one of your rules. Sort puts that right.");
            if (unseen > 0)
                notices.Add(unseen + (unseen == 1 ? " plugin is" : " plugins are") + " new since you last checked. Move " + (unseen == 1 ? "it" : "them") + " if you like, then press " + btnSave.Text + ".");
            if (changed)
                notices.Add("Your changes aren't saved yet.");
            lblNotice.Text = string.Join(Environment.NewLine, notices);
            lblNotice.BackColor = wrong > 0 || count.IsTooMany ? _theme.ProblemBack : _theme.NoticeBack;
            lblNotice.ForeColor = wrong > 0 || count.IsTooMany ? _theme.ProblemText : _theme.NoticeText;
            lblNotice.Visible = notices.Count > 0;
            ShowSelection(count);
        }

        private void ShowSelection(PluginCount count)
        {
            List<PluginEntry> selected = SelectedPlugins();
            bool any = selected.Count > 0 && !_broken;
            btnFirst.Enabled = btnUp.Enabled = any && CanMove(selected, -1);
            btnLast.Enabled = btnDown.Enabled = any && CanMove(selected, 1);
            btnSwitch.Enabled = btnLock.Enabled = any;
            btnLock.Text = any && selected.All(p => _order.Choices.IsLocked(p.Name)) ? "Unlock" : "Lock";
            btnRules.Enabled = any && selected.Count == 1;
            btnSwitch.Text = any && selected.All(p => p.IsOn) ? "Switch off" : "Switch on";
            lblDetail.ForeColor = _theme.Muted;
            if (selected.Count == 1)
            {
                PluginEntry one = selected[0];
                string[] users = _plugins.Where(p => p.Header.Masters.Contains(one.Name, StringComparer.OrdinalIgnoreCase)).Select(p => p.Name).ToArray();
                List<string> problems = Problems(one);
                lblDetail.Text = (problems.Count == 0 ? "" : string.Join(". ", problems) + "." + Environment.NewLine)
                    + one.Name + " needs: " + (one.Header.Masters.Count == 0 ? "nothing" : string.Join(", ", one.Header.Masters))
                    + Environment.NewLine + "Needed by: " + (users.Length == 0 ? "nothing" : string.Join(", ", users)) + DescribeOverlaps(one);
            }
            else
                lblDetail.Text = count.Full + " of " + PluginCount.MostFull + " full plugins used, and " + count.Light + " of " + PluginCount.MostLight.ToString("N0") + " light ones, with the game's own."
                    + Environment.NewLine + "Drag plugins to move them, or select them and use the buttons.";
        }

        private string DescribeOverlaps(PluginEntry plugin)
        {
            PluginOverlaps overlaps = _order.Overlaps;
            if (overlaps == null)
                return "";
            string[] shared = overlaps.With(plugin.Name).OrderByDescending(o => o.Value).Take(LongestList).Select(o => o.Key + " (" + o.Value.ToString("N0") + ")").ToArray();
            return Environment.NewLine + "Changes the same things as: " + (shared.Length == 0 ? "nothing" : string.Join(", ", shared));
        }

        private List<PluginEntry> SelectedPlugins()
        {
            return listPlugins.SelectedItems.Cast<ListViewItem>().OrderBy(i => i.Index).Select(i => (PluginEntry)i.Tag).ToList();
        }

        // ---------------------------------------------------------------- moving and switching

        /// <param name="to">The row they go in front of, or the number of rows for the end.</param>
        private List<PluginEntry> Moved(List<PluginEntry> moving, int to)
        {
            PluginEntry next = _plugins.Skip(Math.Max(0, to)).FirstOrDefault(p => !moving.Contains(p));
            List<PluginEntry> rest = _plugins.Where(p => !moving.Contains(p)).ToList();
            rest.InsertRange(next == null ? rest.Count : rest.IndexOf(next), moving);
            return _order.Arrange(rest); // An ordinary plugin can't go above a master, as the game wouldn't listen.
        }

        private int NextPlace(List<PluginEntry> moving, int step)
        {
            return step < 0 ? _plugins.IndexOf(moving[0]) - 1 : _plugins.IndexOf(moving[moving.Count - 1]) + 2;
        }

        private bool CanMove(List<PluginEntry> moving, int step)
        {
            return !Moved(moving, NextPlace(moving, step)).SequenceEqual(_plugins);
        }

        private void MoveTo(List<PluginEntry> moving, int to)
        {
            if (_broken || moving.Count == 0)
                return;
            _plugins = Moved(moving, to);
            ShowPlugins(moving);
            listPlugins.Items[_plugins.IndexOf(moving[0])].EnsureVisible();
        }

        private void MoveSelected(int step)
        {
            List<PluginEntry> selected = SelectedPlugins();
            if (selected.Count > 0)
                MoveTo(selected, NextPlace(selected, step));
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            MoveTo(SelectedPlugins(), 0);
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            MoveSelected(-1);
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            MoveSelected(1);
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            MoveTo(SelectedPlugins(), _plugins.Count);
        }

        private void btnSwitch_Click(object sender, EventArgs e)
        {
            List<PluginEntry> selected = SelectedPlugins();
            SwitchPlugins(selected, !selected.All(p => p.IsOn));
        }

        /// <summary>A locked plugin keeps its number when Sort is used. It can still be moved by hand.</summary>
        private void btnLock_Click(object sender, EventArgs e)
        {
            List<PluginEntry> selected = SelectedPlugins();
            if (selected.Count == 0)
                return;
            bool on = !selected.All(p => _order.Choices.IsLocked(p.Name));
            foreach (PluginEntry plugin in selected)
                _order.Choices.SetLocked(plugin.Name, on);
            Attempt("The lock could not be saved.", _order.SaveChoices);
            listPlugins.Invalidate();
            ShowState();
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            List<PluginEntry> selected = SelectedPlugins();
            if (selected.Count != 1)
                return;
            using (var form = new PluginRulesForm(_order, selected[0], _plugins, _theme))
                form.ShowDialog(this);
            ShowPlugins(selected);
        }

        private void SwitchPlugins(List<PluginEntry> plugins, bool on)
        {
            if (_broken || plugins.Count == 0)
                return;
            List<PluginEntry> selected = SelectedPlugins();
            foreach (PluginEntry plugin in plugins)
                plugin.IsOn = on;
            ShowPlugins(selected);
        }

        private void listPlugins_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem row = listPlugins.GetItemAt(e.X, e.Y);
            if (e.Button == MouseButtons.Left && row != null && e.X < row.SubItems[1].Bounds.Left)
                SwitchPlugins(new List<PluginEntry> { (PluginEntry)row.Tag }, !((PluginEntry)row.Tag).IsOn);
        }

        private void listPlugins_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                btnSwitch.PerformClick();
            else if (e.Alt && e.KeyCode == Keys.Up)
                btnUp.PerformClick();
            else if (e.Alt && e.KeyCode == Keys.Down)
                btnDown.PerformClick();
            else if (e.Control && e.KeyCode == Keys.A)
            {
                foreach (ListViewItem row in listPlugins.Items)
                    row.Selected = true;
            }
            else
                return;
            e.Handled = e.SuppressKeyPress = true;
        }

        private void listPlugins_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling)
                ShowState();
        }

        // ---------------------------------------------------------------- dragging

        private void listPlugins_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (_broken || e.Button != MouseButtons.Left)
                return;
            _dragging = true;
            listPlugins.DoDragDrop("Fallout 4 plugins", DragDropEffects.Move);
            _dragging = false;
            ShowDropPlace(-1);
        }

        private void listPlugins_DragOver(object sender, DragEventArgs e)
        {
            if (!_dragging)
            {
                e.Effect = DragDropEffects.None;
                return;
            }
            e.Effect = DragDropEffects.Move;
            Point point = listPlugins.PointToClient(new Point(e.X, e.Y));
            ShowDropPlace(FindDropPlace(point));
            ScrollNear(point);
        }

        private int FindDropPlace(Point point)
        {
            ListViewItem row = listPlugins.GetItemAt(8, point.Y);
            if (row == null)
                return listPlugins.Items.Count > 0 && point.Y < listPlugins.Items[0].Bounds.Top ? 0 : listPlugins.Items.Count;
            return point.Y < row.Bounds.Top + row.Bounds.Height / 2 ? row.Index : row.Index + 1;
        }

        /// <summary>Dragging near the top or bottom edge brings more of the list into view.</summary>
        private void ScrollNear(Point point)
        {
            ListViewItem row = listPlugins.GetItemAt(8, point.Y);
            if (row == null)
                return;
            int edge = row.Bounds.Height * 3 / 2;
            if (point.Y > listPlugins.ClientSize.Height - edge && row.Index < listPlugins.Items.Count - 1)
                listPlugins.Items[row.Index + 1].EnsureVisible();
            else if (point.Y < edge * 2 && row.Index > 0)
                listPlugins.Items[row.Index - 1].EnsureVisible();
        }

        private void ShowDropPlace(int place)
        {
            if (place == _dropAt)
                return;
            _dropAt = place;
            listPlugins.Invalidate();
        }

        private void listPlugins_DragLeave(object sender, EventArgs e)
        {
            ShowDropPlace(-1);
        }

        private void listPlugins_DragDrop(object sender, DragEventArgs e)
        {
            if (!_dragging)
                return;
            int place = FindDropPlace(listPlugins.PointToClient(new Point(e.X, e.Y)));
            ShowDropPlace(-1);
            MoveTo(SelectedPlugins(), place);
        }

        // ---------------------------------------------------------------- the buttons at the top

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private bool Save()
        {
            if (!IsChanged)
            {
                return MarkChecked();
            }
            if (Core.GameLocator.IsGameRunning())
            {
                ThemedMessage.Show(this, "Please close Fallout 4 first. It reads the load order when it starts, and may write its own when it closes.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            int wrong = _plugins.Count(p => Problems(p).Count > 0);
            if (wrong > 0 && !ThemedMessage.Confirm(this, wrong + (wrong == 1 ? " plugin still has" : " plugins still have") + " a problem, and the game may crash when it starts. Save anyway?", Text, "Save anyway", "Go back", MessageBoxIcon.Warning))
                return false;
            if (!Attempt("The load order could not be saved.", () => _order.Save(_plugins)))
                return false;
            return MarkChecked();
        }

        private bool MarkChecked()
        {
            bool worked = Attempt("That could not be remembered.", _order.MarkChecked);
            _host.OrderChanged();
            Reload();
            return worked;
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            Reload();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            using (var form = new SortForm(_order, _plugins.ToList(), _host.CategoryOf, _theme))
            {
                DialogResult answer = form.ShowDialog(this);
                if (answer != DialogResult.OK)
                {
                    ShowState();
                    return;
                }
                _plugins = form.GetOrder();
                ShowPlugins(form.GetMoved());
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (Core.GameLocator.IsGameRunning())
            {
                ThemedMessage.Show(this, "Please close Fallout 4 first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ThemedMessage.Confirm(this, "Put back the load order from before the last save?", Text, "Put it back", "Cancel"))
                return;
            if (Attempt("The earlier order could not be put back.", _order.Undo))
                _host.OrderChanged();
            Reload();
        }

        // ---------------------------------------------------------------- looks

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            StatusIcons.FillTicks(iconsOn, Math.Max(16, Font.Height), theme);
            pnlHeader.BackColor = lblTitle.BackColor = lblAbout.BackColor = theme.Header;
            lblTitle.ForeColor = theme.HeaderTitle;
            lblAbout.ForeColor = theme.HeaderText;
            AppFonts.SetHeading(lblTitle, 16);
            if (_order != null)
                ShowPlugins(SelectedPlugins());
        }

        private void listPlugins_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listPlugins_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
            if (e.ColumnIndex == 0 && iconsOn.Images.Count == 2 && e.Item.Tag is PluginEntry plugin)
                e.Graphics.DrawImage(iconsOn.Images[plugin.IsOn ? 1 : 0], e.Bounds.Left + 6, e.Bounds.Top + (e.Bounds.Height - iconsOn.ImageSize.Height) / 2);
            if (e.ColumnIndex == 1 && e.Item.Tag is PluginEntry entry && _order.Choices.IsLocked(entry.Name))
                StatusIcons.DrawLock(e.Graphics, new Rectangle(e.Bounds.Right - 20, e.Bounds.Top + (e.Bounds.Height - 14) / 2, 14, 14), e.Item.Selected ? _theme.SelectionText : e.Item.ForeColor);
            bool above = e.ItemIndex == _dropAt;
            bool below = _dropAt == listPlugins.Items.Count && e.ItemIndex == _dropAt - 1;
            if (_dropAt < 0 || (!above && !below))
                return;
            using (var line = new Pen(_theme.Link, 3))
            {
                int y = above ? e.Bounds.Top + 1 : e.Bounds.Bottom - 2;
                e.Graphics.DrawLine(line, e.Bounds.Left, y, e.Bounds.Right, y);
            }
        }

        private void listPlugins_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        /// <summary>The plugin's name takes up whatever the other columns leave.</summary>
        private void FitColumns()
        {
            int others = listPlugins.Columns.Cast<ColumnHeader>().Where(c => c != colPlugin).Sum(c => c.Width);
            int width = Math.Max(150, listPlugins.Width - SystemInformation.VerticalScrollBarWidth - 4 - others);
            if (colPlugin.Width != width)
                colPlugin.Width = width;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
