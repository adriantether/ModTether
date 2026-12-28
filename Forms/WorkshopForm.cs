using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>
    /// Where mods are made: the user's projects, and the tools to work on them with. It sits inside the main window while
    /// Workbench > Workshop is ticked. All the work is done by the IWorkshop it is given.
    /// </summary>
    public partial class WorkshopForm : Form
    {
        private readonly IWorkshopHost _host;
        private IWorkshop _workshop;
        private Theme _theme;
        private bool _searching;
        private int _reading; // Counts the times the projects were read, so that only the latest is shown.

        internal WorkshopForm(Theme theme, IWorkshopHost host)
        {
            _theme = theme;
            _host = host;
            InitializeComponent();
            AppFonts.ApplyTo(this);
        }

        /// <summary>Looks at the tools and projects afresh. Called each time the page is opened.</summary>
        internal void Open(IWorkshop workshop)
        {
            _workshop = workshop;
            CatchUp();
        }

        /// <summary>Notices tools that were installed, and work that was done, in other programs.</summary>
        internal async void CatchUp()
        {
            if (_workshop == null || _searching)
                return;
            ShowTools();
            await ShowProjectsAsync();
        }

        // ---------------------------------------------------------------- projects

        private ModProject Project
        {
            get { return listProjects.SelectedItems.Count == 0 ? null : (ModProject)listProjects.SelectedItems[0].Tag; }
        }

        /// <param name="select">The folder of the project to select. Null keeps the one that is.</param>
        private async Task ShowProjectsAsync(string select = null)
        {
            int reading = ++_reading;
            select = select ?? Project?.GetFolder();
            List<ModProject> projects;
            try
            {
                projects = await Task.Run(_workshop.LoadProjects); // Going through all their files can take a moment.
            }
            catch (WorkshopException ex)
            {
                if (!IsDisposed && reading == _reading)
                    ShowNoProjects("Your projects could not be read." + Lines + ex.Message);
                return;
            }
            if (IsDisposed || reading != _reading)
                return;
            listProjects.BeginUpdate();
            listProjects.Items.Clear();
            foreach (ModProject project in projects)
            {
                var item = new ListViewItem(new[] { project.Details.Name, project.Details.Version, project.Origin?.Name ?? "Nothing, it's all new", Describe(project.GetChanged()) })
                {
                    Tag = project,
                    ForeColor = _theme.Text,
                    Selected = project.GetFolder() == select
                };
                listProjects.Items.Add(item);
            }
            if (listProjects.SelectedItems.Count == 0 && listProjects.Items.Count > 0)
                listProjects.Items[0].Selected = true;
            listProjects.EndUpdate();
            if (projects.Count == 0)
                ShowNoProjects("No projects yet." + Lines + "Press New project to start a mod of your own, or to make a copy of one you have and change that.");
            else
            {
                lblNoProjects.Visible = false;
                listProjects.Visible = true;
                FitColumns(listProjects);
            }
            ShowProject();
        }

        private void ShowNoProjects(string text)
        {
            listProjects.Items.Clear();
            listProjects.Visible = false;
            lblNoProjects.Text = text;
            lblNoProjects.Visible = true;
            ShowProject();
        }

        private static string Describe(DateTime time)
        {
            int days = (DateTime.Today - time.Date).Days;
            return days == 0 ? "Today, " + time.ToString("HH:mm") : days == 1 ? "Yesterday" : time.ToString("d MMMM yyyy");
        }

        private void ShowProject()
        {
            ModProject project = Project;
            btnLook.Enabled = btnOpenProject.Enabled = btnDetails.Enabled = project != null;
            if (project == null)
            {
                lblProject.Text = "";
                return;
            }
            ProjectOrigin origin = project.Origin;
            lblProject.Text = string.Join(Environment.NewLine, new[]
            {
                project.Details.Description,
                origin == null ? null : "A copy of " + origin.Name + " " + origin.Version + (string.IsNullOrEmpty(origin.Author) ? "" : ", by " + origin.Author) + ". Ask before you share it.",
                project.GetFolder()
            }.Where(t => !string.IsNullOrEmpty(t)));
        }

        private void listProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProject();
        }

        private void listProjects_ItemActivate(object sender, EventArgs e)
        {
            btnLook.PerformClick();
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            ProjectDetails details = null;
            ModToCopy mod = null;
            if (!Attempt("A project could not be made.", () =>
            {
                using (var form = new NewProjectForm(_host.ModsToCopy(), _workshop.LastAuthor, _workshop.CheckName, _theme))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                        return;
                    details = form.GetDetails();
                    mod = form.GetMod();
                }
            }) || details == null)
                return;

            ModProject project = null;
            if (mod != null)
                project = await _host.CopyAsync(mod.Id, (source, progress) => _workshop.Create(details, source, progress));
            else
                Attempt("The project could not be made.", () => project = _workshop.Create(details, null, null));
            if (IsDisposed)
                return;
            await ShowProjectsAsync(project?.GetFolder());
        }

        private async void btnLook_Click(object sender, EventArgs e)
        {
            using (var form = new ProjectFilesForm(_workshop, _host, Project, _theme))
                form.ShowDialog(this);
            await ShowProjectsAsync();
        }

        private void btnOpenProject_Click(object sender, EventArgs e)
        {
            _host.OpenTarget(Project.GetFolder());
        }

        private async void btnDetails_Click(object sender, EventArgs e)
        {
            ModProject project = Project;
            using (var form = new NewProjectForm(project, _theme))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                project.Details = form.GetDetails();
            }
            Attempt("The details could not be saved.", () => _workshop.Save(project));
            await ShowProjectsAsync();
        }

        private async void btnProjectFolder_Click(object sender, EventArgs e)
        {
            string folder = null;
            Attempt("The folder could not be read.", () => folder = PickFolder("Choose the folder to keep your projects in. Projects you have already stay where they are.", _workshop.ProjectFolder));
            if (folder != null && Attempt("That folder can't be used.", () => _workshop.ProjectFolder = folder))
                await ShowProjectsAsync();
        }

        // ---------------------------------------------------------------- tools

        private WorkshopTool Tool
        {
            get { return listTools.SelectedItems.Count == 0 ? null : (WorkshopTool)listTools.SelectedItems[0].Tag; }
        }

        private void ShowTools()
        {
            string select = Tool?.Id;
            List<WorkshopTool> tools = null;
            if (!Attempt("The tools could not be looked for.", () => tools = _workshop.FindTools()))
                return;
            listTools.BeginUpdate();
            listTools.Items.Clear();
            foreach (WorkshopTool tool in tools)
            {
                listTools.Items.Add(new ListViewItem(new[] { tool.Name, tool.Purpose, tool.Group, tool.IsFound ? "Yes" : "Not found" })
                {
                    Tag = tool,
                    ForeColor = tool.IsFound ? _theme.Text : _theme.Muted,
                    Selected = tool.Id == select
                });
            }
            if (listTools.SelectedItems.Count == 0)
                listTools.Items[0].Selected = true;
            listTools.EndUpdate();
            FitColumns(listTools);
            lblNotice.Text = string.Join(Environment.NewLine, tools.Where(t => t.Warning != null).Select(t => "Look out with the " + t.Name + ". " + t.Warning));
            lblNotice.Visible = lblNotice.Text != "";
            ShowTool();
        }

        private void ShowTool()
        {
            WorkshopTool tool = Tool;
            btnOpenTool.Enabled = tool != null && tool.CanOpen;
            btnShow.Enabled = tool != null && tool.IsFound;
            btnGet.Enabled = tool != null;
            btnGet.Text = tool != null && tool.IsFound ? "Its web page" : "Get it";
            btnChoose.Enabled = tool != null;
            btnSearch.Enabled = !_searching;
            if (tool != null)
            {
                lblTool.Text = tool.Purpose + "." + Environment.NewLine + (tool.IsFound ? tool.Path
                    : "It wasn't found on this PC. Get it opens the page it comes from. If you have it already, press I have it here, or Search a folder.");
            }
        }

        private void listTools_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowTool();
        }

        private void listTools_ItemActivate(object sender, EventArgs e)
        {
            if (Tool != null && Tool.CanOpen)
                btnOpenTool.PerformClick();
        }

        private void btnOpenTool_Click(object sender, EventArgs e)
        {
            Attempt(Tool.Name + " could not be opened.", () => _workshop.OpenTool(Tool.Id));
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            _host.OpenTarget(Tool.Link);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            _host.OpenTarget(Path.GetDirectoryName(Tool.Path));
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            WorkshopTool tool = Tool;
            using (var dialog = new OpenFileDialog { Title = "Where is " + tool.Name + "?", Filter = tool.IsAddOn ? "All files (*.*)|*.*" : "Programs (*.exe)|*.exe" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Attempt("That could not be saved.", () => _workshop.SetTool(tool.Id, dialog.FileName));
            }
            ShowTools();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string folder = PickFolder("Choose the folder where you keep your modding tools.", null);
            if (folder == null)
                return;
            await SearchAsync(folder);
        }

        private async Task SearchAsync(string folder)
        {
            string result;
            _searching = true;
            btnSearch.Enabled = false;
            btnSearch.Text = "Searching...";
            try
            {
                List<string> found = await Task.Run(() => _workshop.SearchFolder(folder));
                result = found.Count == 0 ? "Nothing on the list turned up in there that wasn't found already." : "Found: " + string.Join(", ", found) + ".";
            }
            catch (WorkshopException ex)
            {
                result = "That folder could not be searched." + Lines + ex.Message;
            }
            _searching = false;
            if (IsDisposed)
                return;
            btnSearch.Text = "Search a folder...";
            ShowTools();
            ThemedMessage.Show(this, result, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------------------------------------------------------------- looks and messages

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblNotice.BackColor = theme.NoticeBack;
            lblNotice.ForeColor = theme.NoticeText;
            lblNoProjects.BackColor = theme.Surface;
            lblNoProjects.Font = new Font(Font.FontFamily, 13);
            foreach (ListViewItem item in listProjects.Items)
                item.ForeColor = theme.Text;
            foreach (ListViewItem item in listTools.Items)
                item.ForeColor = ((WorkshopTool)item.Tag).IsFound ? theme.Text : theme.Muted;
        }

        private void list_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void list_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            if (e.Header != colFound || e.Item.Selected || !((WorkshopTool)e.Item.Tag).IsFound)
            {
                _theme.DrawCell(e);
                return;
            }
            using (var back = new SolidBrush(_theme.Surface))
                e.Graphics.FillRectangle(back, e.Bounds);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, listTools.Font, Rectangle.Inflate(e.Bounds, -4, 0), _theme.Installed,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        private void list_Resize(object sender, EventArgs e)
        {
            FitColumns((ListView)sender);
        }

        private void tabsWorkshop_SelectedIndexChanged(object sender, EventArgs e)
        {
            FitColumns(tabsWorkshop.SelectedTab == tabTools ? listTools : listProjects); // A page that wasn't open before has only just got its size.
        }

        /// <summary>One column in each list takes up whatever the others leave.</summary>
        private void FitColumns(ListView list)
        {
            ColumnHeader wide = list == listTools ? colPurpose : colProject;
            int others = list.Columns.Cast<ColumnHeader>().Where(c => c != wide).Sum(c => c.Width);
            int width = Math.Max(150, list.Width - SystemInformation.VerticalScrollBarWidth - 4 - others);
            if (wide.Width != width)
                wide.Width = width;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (lblNotice != null)
                lblNotice.MaximumSize = new Size(Math.Max(200, ClientSize.Width - 32), 0); // Wraps instead of running off the edge.
            base.OnLayout(levent);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Blueprint.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }

        private string PickFolder(string description, string start)
        {
            using (var dialog = new FolderBrowserDialog { Description = description })
            {
                if (start != null && Directory.Exists(start))
                    dialog.SelectedPath = start;
                return dialog.ShowDialog(this) == DialogResult.OK ? dialog.SelectedPath : null;
            }
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        private bool Attempt(string problem, Action job)
        {
            try
            {
                job();
                return true;
            }
            catch (WorkshopException ex)
            {
                ThemedMessage.Show(this, problem + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
