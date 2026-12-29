using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    public partial class MainForm : Form
    {
        private const string WaitingGroup = "Not installed yet";
        private const string WaitingKey = "*waiting"; // Kept apart from the names of real categories.

        private readonly AppSettings _settings = AppSettings.Load();
        private Theme _theme;
        private ModEngine _engine;
        private List<ModEntry> _mods = new List<ModEntry>();
        private ModEntry _current;
        private bool _busy;
        private int _checkRun; // Goes up each time checking starts, so an older run knows to stop.
        private GameState _game = new GameState();
        private bool _filling; // True while code, not the user, is changing the controls.

        public MainForm() : this(null)
        {
        }

        /// <param name="link">The link from the Nexus site that the app was started with, or null.</param>
        public MainForm(string link)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Icon = AppIcon.Load(0) ?? Icon;
            treeMods.ItemHeight = Math.Max(22, Font.Height + 7);
            _filling = true;
            cboShow.SelectedIndex = 0;
            _filling = false;
            pnlLaunch.Paint += (sender, e) => Theme.DrawLaunchBar(e.Graphics, pnlLaunch.ClientRectangle);
            pnlLaunch.Resize += (sender, e) => pnlLaunch.Invalidate();
            lblEmpty.Paint += (sender, e) => Theme.DrawEmptyArea(e.Graphics, lblEmpty.ClientRectangle);
            lblEmpty.Resize += (sender, e) => lblEmpty.Invalidate();
            LoadCategories();
            _modPages = new[] { tabDetails, tabFiles, tabConflicts, tabLog };
            LoadThemes();
            UseTheme(Theme.Find(_settings.Theme));
            ShowPages(_modPages);
            StartLinks(link);
        }

        private async void MainForm_Shown(object sender, EventArgs e)
        {
            UseTheme(_theme); // Again now the window exists, for the title bar and scroll bars.
            DetectMissingSettings();
            await OpenGameAsync();
            await StartBackupsAsync();
            _isOpen = true;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_busy)
            {
                e.Cancel = true;
                if (menuStrongbox.Checked)
                    _strongbox.AskToStop();
                else
                    ShowInfo("Please wait for the current job to finish.");
                return;
            }
            if (!SettleDownloads(e.CloseReason) || !SettleTinkering())
            {
                e.Cancel = true;
                return;
            }
            SaveNotes();
            SaveWindow();
        }

        // ---------------------------------------------------------------- the window's size and place

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var saved = new Rectangle(_settings.WindowLeft, _settings.WindowTop, _settings.WindowWidth, _settings.WindowHeight);
            // A second screen may have been unplugged since, so the title bar has to be somewhere it can be reached.
            var title = new Rectangle(saved.X + 50, saved.Y, Math.Max(1, saved.Width - 100), 30);
            if (saved.Width > 0 && Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(title)))
            {
                StartPosition = FormStartPosition.Manual;
                Bounds = saved;
            }
            if (_settings.WindowMaximised)
                WindowState = FormWindowState.Maximized;
            int widest = splitMain.Width - splitMain.Panel2MinSize - splitMain.SplitterWidth;
            if (_settings.ListWidth >= splitMain.Panel1MinSize && _settings.ListWidth <= widest)
                splitMain.SplitterDistance = _settings.ListWidth;
        }

        private void SaveWindow()
        {
            Rectangle bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            _settings.WindowLeft = bounds.X;
            _settings.WindowTop = bounds.Y;
            _settings.WindowWidth = bounds.Width;
            _settings.WindowHeight = bounds.Height;
            _settings.WindowMaximised = WindowState == FormWindowState.Maximized;
            if (WindowState != FormWindowState.Minimized)
                _settings.ListWidth = splitMain.SplitterDistance;
            SaveSettings();
        }

        // ---------------------------------------------------------------- theme

        private void menuTheme_Click(object sender, EventArgs e)
        {
            ChooseTheme(sender == menuThemeScrapyard ? Theme.Scrapyard : sender == menuThemeBlue ? Theme.Blue : sender == menuThemeDark ? Theme.Dark : Theme.Light);
        }

        /// <summary>Changes the theme and remembers it for next time.</summary>
        private void ChooseTheme(Theme theme)
        {
            UseTheme(theme);
            _settings.Theme = _theme.Name;
            SaveSettings();
        }

        private void UseTheme(Theme theme)
        {
            SaveNotes();
            _theme = theme;
            Theme.Current = theme;
            theme.Apply(toolTip);
            SuspendLayout();
            theme.Apply(this);
            // Pages that are hidden at the moment, and right-click menus, aren't reached from the window itself.
            foreach (TabPage page in _modPages.Concat(new[] { tabPack }))
            {
                page.UseVisualStyleBackColor = false;
                theme.Apply(page);
            }
            theme.Apply(contextMods);
            theme.Apply(contextPack);
            theme.Apply(contextCategory);
            pnlHeader.BackColor = theme.Header;
            lblName.BackColor = theme.Header;
            lblName.ForeColor = theme.HeaderTitle;
            AppFonts.SetHeading(lblName, 16);
            lblSummary.BackColor = theme.Header;
            lblSummary.ForeColor = theme.HeaderText;
            lblEmpty.ForeColor = theme.Muted;
            _tinker?.UseTheme(theme);
            _rigs?.UseTheme(theme);
            _strongbox?.UseTheme(theme);
            _loadOrder?.UseTheme(theme);
            _workshop?.UseTheme(theme);
            _flashback?.UseTheme(theme);
            _tradingPost?.UseTheme(theme);
            _downloadsPage?.UseTheme(theme);
            StatusIcons.Fill(iconsMods, Math.Max(16, Font.Height), theme);
            FillTicks();
            menuThemeScrapyard.Checked = theme == Theme.Scrapyard;
            menuThemeBlue.Checked = theme == Theme.Blue;
            menuThemeLight.Checked = theme == Theme.Light;
            menuThemeDark.Checked = theme == Theme.Dark;
            MarkImportedTheme();
            ResumeLayout();
            FillTree();
            Invalidate(true);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate(); // The rivets on the right have to move with the edge.
        }

        private void treeMods_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Bounds.Width == 0 || e.Bounds.Height == 0)
                return;
            // Windows only keeps track of one selected item, so a group of them is highlighted from our own list.
            bool selected = _picked.Count > 1
                ? e.Node.Tag is ModEntry mod && _picked.Contains(mod)
                : (e.State & TreeNodeStates.Selected) != 0;
            bool target = e.Node == _dropTarget;
            Color color = target ? _theme.Text : selected ? _theme.SelectionText : e.Node.ForeColor.IsEmpty ? _theme.Text : e.Node.ForeColor;
            using (var back = new SolidBrush(_theme.Surface))
                e.Graphics.FillRectangle(back, e.Bounds.X - 3, e.Bounds.Y - 1, e.Bounds.Width + 4, e.Bounds.Height + 1);
            if (selected || target)
            {
                // Only behind the text, so there is a gap between the highlight and the icon.
                using (var back = new SolidBrush(target ? _theme.Border : _theme.Selection))
                    e.Graphics.FillRectangle(back, e.Bounds);
            }
            TextRenderer.DrawText(e.Graphics, e.Node.Text, e.Node.NodeFont ?? treeMods.Font, e.Bounds, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoClipping);
        }

        private void list_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void list_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            // Nothing to do here: list_DrawSubItem draws the whole row, a column at a time.
        }

        private void list_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        /// <summary>The column with the names takes up whatever width the others leave.</summary>
        private void list_Resize(object sender, EventArgs e)
        {
            FitColumns((ListView)sender);
        }

        private void FitColumns(ListView list)
        {
            ColumnHeader names = list == listPack ? colPackMod : list.Columns.Cast<ColumnHeader>().FirstOrDefault();
            if (names != null)
            {
                // Room is always left for a vertical scroll bar, so that one appearing can't push the columns too wide.
                int width = list.Width - SystemInformation.VerticalScrollBarWidth - 4;
                names.Width = Math.Max(150, width - list.Columns.Cast<ColumnHeader>().Where(c => c != names).Sum(c => c.Width));
            }
        }

        // ---------------------------------------------------------------- settings

        private void DetectMissingSettings()
        {
            if (GameLocator.ResolveGameFolder(_settings.SteamFolder) == null)
                _settings.SteamFolder = GameLocator.FindSteam() ?? _settings.SteamFolder;
            if (string.IsNullOrEmpty(_settings.SevenZipPath) || !File.Exists(_settings.SevenZipPath))
                _settings.SevenZipPath = GameLocator.FindSevenZip();
            SaveSettings();
        }

        private void SaveSettings()
        {
            try
            {
                _settings.Save();
            }
            catch (Exception ex)
            {
                ShowError("Your settings could not be saved.", ex);
            }
        }

        private async void menuModFolder_Click(object sender, EventArgs e)
        {
            string folder = PickFolder("Choose the folder where you keep your downloaded mods (.7z, .zip or .rar).", _settings.ModFolder);
            if (folder == null)
                return;
            _settings.ModFolder = folder;
            SaveSettings();
            await OpenGameAsync();
        }

        private void menuModpackFolder_Click(object sender, EventArgs e)
        {
            string folder = PickFolder("Choose the folder to export modpacks to and import them from.", GetModpackFolder());
            if (folder == null)
                return;
            _settings.ModpackFolder = folder;
            SaveSettings();
        }

        private async void menuSteamFolder_Click(object sender, EventArgs e)
        {
            string folder = PickFolder("Choose your Steam folder, or the Fallout 4 folder itself.", _settings.SteamFolder);
            if (folder == null)
                return;
            if (GameLocator.ResolveGameFolder(folder) == null)
            {
                ShowInfo("Fallout 4 wasn't found there. Choose the folder that holds steam.exe, the Steam library on "
                    + "another drive, or the Fallout 4 folder itself (the one with Fallout4.exe in it).");
                return;
            }
            _settings.SteamFolder = folder;
            SaveSettings();
            await OpenGameAsync();
        }

        private void menuSevenZip_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Find 7z.exe";
                dialog.Filter = "7-Zip command line (7z.exe)|7z.exe";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                _settings.SevenZipPath = dialog.FileName;
            }
            SaveSettings();
            CreateEngine();
            FillList();
        }

        private async void menuDetect_Click(object sender, EventArgs e)
        {
            string steam = GameLocator.FindSteam();
            string sevenZip = GameLocator.FindSevenZip();
            _settings.SteamFolder = GameLocator.ResolveGameFolder(steam) != null ? steam : _settings.SteamFolder;
            _settings.SevenZipPath = sevenZip ?? _settings.SevenZipPath;
            SaveSettings();
            await OpenGameAsync();
            ShowInfo("Fallout 4:  " + (_engine == null ? "not found" : _engine.GameFolder) + Environment.NewLine
                + "7-Zip:  " + (_settings.SevenZipPath ?? "not found (get it free from 7-zip.org)"));
        }

        private void menuSettings_DropDownOpening(object sender, EventArgs e)
        {
            try
            {
                menuLooseFiles.Checked = LooseFiles.IsEnabled(LooseFiles.DefaultPath()); // Looked up each time, as other programs change it too.
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                menuLooseFiles.Checked = false;
            }
        }

        private void menuLooseFiles_Click(object sender, EventArgs e)
        {
            string ini = LooseFiles.DefaultPath();
            try
            {
                string lines = Environment.NewLine + Environment.NewLine;
                if (LooseFiles.IsEnabled(ini))
                {
                    ShowInfo("This is already on, so the game uses the textures, models and scripts from your mods." + lines
                        + "If a mod still doesn't show, look at its Conflicts tab. Another mod may be replacing the same files.");
                    return;
                }
                if (!ThemedMessage.Confirm(this, "Fallout 4 ignores most of the textures, models and scripts that mods add, until a setting is changed. "
                        + "Without it, a mod can be installed perfectly and still not show in the game." + lines
                        + "This changes that setting for you. You only need to do it once, and it's safe to leave on. Other mod guides call it turning on loose files, or archive invalidation." + lines
                        + "It adds two lines to this file, and keeps a copy of it first if there is one:" + Environment.NewLine + ini, "Show mods in the game", "Turn it on", "Not now"))
                    return;
                LooseFiles.Enable(ini);
                ShowInfo("Done. The game will now use the textures, models and scripts from your mods." + lines + "If the game is running, close it and start it again.");
                _tinker?.CatchUp();
                _rigs?.CatchUp();
                ShowSelection();
            }
            catch (Exception ex)
            {
                ShowError("Fallout4Custom.ini could not be changed.", ex);
            }
        }

        private string PickFolder(string description, string start)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = description;
                if (!string.IsNullOrEmpty(start) && Directory.Exists(start))
                    dialog.SelectedPath = start;
                return dialog.ShowDialog(this) == DialogResult.OK ? dialog.SelectedPath : null;
            }
        }

        // ---------------------------------------------------------------- opening the game

        private List<string> CreateEngine()
        {
            string game = GameLocator.ResolveGameFolder(_settings.SteamFolder);
            var plugins = new PluginList(PluginList.DefaultPath());
            _engine = game == null
                ? null
                : new ModEngine(game, new SevenZip(_settings.SevenZipPath), plugins, CreatePlacer(game, plugins));
            _current = null;
            _pack = null;
            _picked.Clear();
            LoadLaunchIcons();
            return _engine == null ? new List<string>() : _engine.Load();
        }

        private async Task OpenGameAsync()
        {
            SaveNotes();
            try
            {
                List<string> messages = CreateEngine();
                bool firstTime = _engine != null && !_engine.HasRecords();
                FillList();
                if (messages.Count > 0)
                    ShowInfo(string.Join(Environment.NewLine + Environment.NewLine, messages));
                if (firstTime && IsReady())
                    await FindInstalledAsync();
                await CheckNeedsAsync();
            }
            catch (Exception ex)
            {
                ShowError("The mod list could not be opened.", ex);
            }
        }

        /// <summary>
        /// Reads each new mod's details and what it needs, a mod at a time in the background, and marks it in the list.
        /// The answer is saved with the mod, so each one is only read once.
        /// </summary>
        private async Task CheckNeedsAsync()
        {
            int run = ++_checkRun;
            if (!IsReady())
                return;
            ModEngine engine = _engine;
            string folder = _settings.ModFolder;
            List<ModEntry> waiting = _mods.Where(m => m.Checked < ModEntry.CurrentCheck).ToList();
            foreach (ModEntry mod in waiting)
            {
                while (_busy)
                    await Task.Delay(200);
                if (run != _checkRun || engine != _engine || IsDisposed)
                    return;
                if (mod.Checked == ModEntry.CurrentCheck)
                    continue; // Installed while it was waiting its turn.

                lblStatus.Text = "Reading " + mod.Name + "...";
                ModEntry read = await Task.Run(() => engine.Inspect(mod, folder));
                while (_busy)
                    await Task.Delay(200);
                if (engine != _engine || IsDisposed)
                    return;
                if (read.Needs == null || mod.Checked == ModEntry.CurrentCheck)
                    continue;
                ModEngine.CopyInfo(read, mod);
                mod.Needs = read.Needs;
                mod.Checked = ModEntry.CurrentCheck;
                SaveMod(mod);
                MarkNodes();
                if (mod == _current && !txtNotes.Focused && !cboCategory.Focused)
                    ShowMod(mod);
            }
            if (waiting.Count > 0)
                ShowTotals();
            if (_current != null && !txtNotes.Focused && !cboCategory.Focused)
                ShowMod(_current); // Something read later may be what this mod was missing.
            else if (_pack != null && !txtPackDescription.Focused && !txtPackVersion.Focused)
                ShowPack(_pack);
        }

        private bool IsReady()
        {
            return _engine != null
                && !string.IsNullOrEmpty(_settings.ModFolder) && Directory.Exists(_settings.ModFolder)
                && !string.IsNullOrEmpty(_settings.SevenZipPath) && File.Exists(_settings.SevenZipPath);
        }

        private string SetupMessage()
        {
            if (_engine == null)
                return "Fallout 4 hasn't been found yet." + Environment.NewLine + "Choose Settings > Steam folder.";
            if (string.IsNullOrEmpty(_settings.ModFolder) || !Directory.Exists(_settings.ModFolder))
                return "Tell the app where your downloaded mods are." + Environment.NewLine + "Choose Settings > Mod folder.";
            if (string.IsNullOrEmpty(_settings.SevenZipPath) || !File.Exists(_settings.SevenZipPath))
                return "7-Zip is needed to unpack mods. It's free from 7-zip.org." + Environment.NewLine
                    + "Once it's installed, choose Settings > Detect Steam and 7-Zip.";
            if (_mods.Count == 0)
                return "There are no .7z, .zip or .rar files in your mod folder yet." + Environment.NewLine
                    + "Add some, then press F5.";
            return "Choose a mod on the left to see its details.";
        }

        // ---------------------------------------------------------------- the list on the left

        private void FillList()
        {
            _mods = _engine == null ? new List<ModEntry>() : _engine.Refresh(_settings.ModFolder);
            _game = _engine == null ? new GameState() : _engine.ReadGameState(null);
            FixCategories();
            FillCategories();
            FillTree();
        }

        private void FillCategories()
        {
            _filling = true;
            cboCategory.Items.Clear();
            cboCategory.Items.AddRange(_categories.Names().Cast<object>().ToArray());
            _filling = false;
        }

        private void FillTree()
        {
            string search = txtSearch.Text.Trim();
            List<ModEntry> shown = _mods
                .Where(IsShown)
                .Where(m => m.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
            bool filtered = search != "" || cboShow.SelectedIndex != 0;
            var closed = new HashSet<string>(AllNodes()
                .Where(n => n.Nodes.Count > 0 && !n.IsExpanded).Select(n => n.Name));

            bool onGhost = IsGhost(treeMods.SelectedNode);

            _filling = true;
            treeMods.BeginUpdate();
            treeMods.Nodes.Clear();
            TreeNode selected = null;
            _picked.RemoveWhere(m => !shown.Contains(m));
            // Mods wait in the group at the top, and move to their own category once installed.
            List<ModEntry> waiting = shown.Where(m => !m.IsInstalled()).ToList();
            if (waiting.Count > 0 || cboShow.SelectedIndex == 0)
            {
                TreeNode group = CreateGroup(WaitingKey, WaitingGroup, StatusIcons.NotInstalled);
                selected = AddMods(group, waiting) ?? selected;
                FinishGroup(group, closed);
                treeMods.Nodes.Add(group);
            }
            if (cboShow.SelectedIndex == 0)
                selected = AddPackNodes(search, closed) ?? selected;

            // Mods the user has put in a category but not installed yet get a faded copy there.
            ILookup<string, ModEntry> ghosts = waiting.Where(m => m.Placed).ToLookup(m => m.Category, StringComparer.OrdinalIgnoreCase);
            ILookup<string, ModEntry> installed = shown.Where(m => m.IsInstalled()).ToLookup(m => m.Category, StringComparer.OrdinalIgnoreCase);
            bool hideEmpty = filtered || _settings.HideEmptyCategories;
            selected = AddCategoryNodes(treeMods.Nodes, null, installed, ghosts, hideEmpty, closed) ?? selected;
            if (onGhost)
                selected = FindGhost(_current) ?? selected;
            if (selected != null)
            {
                treeMods.SelectedNode = selected;
                selected.EnsureVisible();
            }
            else if (treeMods.Nodes.Count > 0)
                treeMods.Nodes[0].EnsureVisible();
            treeMods.EndUpdate();
            _filling = false;

            if (selected == null)
                ShowMod(null);
            else
                ShowSelection();
            ShowTotals();
            NoticePlugins();
            NotifyRigs();
        }

        private void ShowTotals()
        {
            int incomplete = _mods.Count(m => m.IsInstalled() && FindMissing(m).Count > 0);
            lblStatus.Text = _mods.Count(m => m.IsInstalled()) + " installed"
                + (incomplete == 0 ? "" : " (" + incomplete + " missing something)") + ", "
                + _mods.Count(m => !m.IsInstalled()) + " not installed"
                + (_engine == null ? "" : "   |   " + _engine.GameFolder);
        }

        private List<string> FindMissing(ModEntry mod)
        {
            return Requirements.FindMissing(mod.Needs, _game);
        }

        private bool IsShown(ModEntry mod)
        {
            switch (cboShow.SelectedIndex)
            {
                case 1: return mod.IsInstalled();
                case 2: return !mod.IsInstalled();
                case 3: return FindMissing(mod).Count > 0;
                case 4: return HasNexusUpdate(mod);
                default: return true;
            }
        }

        /// <summary>
        /// Installed: green tick. Not installed yet: blue arrow. Missing something: red, with a warning sign
        /// if it is installed or a red arrow if it isn't.
        /// </summary>
        private void MarkNode(TreeNode node)
        {
            var mod = (ModEntry)node.Tag;
            List<string> missing = FindMissing(mod);
            string text = mod.Name + VersionIfNeeded(mod) + (HasNexusUpdate(mod) ? "  (update: " + mod.LastCheck.Version + ")" : "");
            if (node.Text != text)
                node.Text = text;
            string icon = mod.IsInstalled()
                ? (missing.Count > 0 ? StatusIcons.InstalledMissing : StatusIcons.Installed)
                : (missing.Count > 0 ? StatusIcons.NotInstalledMissing : StatusIcons.NotInstalled);
            if (IsGhost(node))
            {
                node.ImageKey = StatusIcons.Ghost;
                node.SelectedImageKey = StatusIcons.Ghost;
                node.ForeColor = _theme.Muted;
                node.ToolTipText = "Not installed yet. It will be listed here once it is.";
                return;
            }
            node.ImageKey = icon;
            node.SelectedImageKey = icon;
            ShowTick(node);
            node.ForeColor = missing.Count > 0 ? _theme.Missing
                : mod.IsInstalled() ? _theme.Installed
                : _theme.Text;
            node.ToolTipText = missing.Count > 0 ? string.Join(Environment.NewLine, missing)
                : mod.IsInstalled() ? "Installed" + NexusSummary(mod)
                : "Not installed yet. It will go under " + mod.Category + ".";
        }

        private void MarkNodes()
        {
            _game = _engine.ReadGameState(null);
            foreach (TreeNode node in AllNodes().Where(n => n.Tag is ModEntry))
                MarkNode(node);
        }

        /// <summary>Two archives of one mod usually share a name; the version tells them apart.</summary>
        private string VersionIfNeeded(ModEntry mod)
        {
            bool shared = _mods.Any(m => m != mod && m.Name.Equals(mod.Name, StringComparison.OrdinalIgnoreCase));
            return shared && !string.IsNullOrEmpty(mod.Version) ? "  " + mod.Version : "";
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!_filling)
                FillTree();
        }

        private void treeMods_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            // Holding Ctrl or Shift picks out mods, so clicking a heading then shouldn't lose the ones picked so far.
            bool pickingOnHeading = IsPicking() && e.Action == TreeViewAction.ByMouse && !(e.Node.Tag is ModEntry);
            e.Cancel = !_filling && (_busy || pickingOnHeading);
        }

        private void treeMods_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (_filling)
                return;
            // Pressing on one of a picked group might be the start of dragging them all, so leave the group alone
            // for now. If it was just a click, NodeMouseClick narrows it down.
            bool onGroup = _picked.Count > 1 && e.Node.Tag is ModEntry pressed && _picked.Contains(pressed);
            if (e.Action != TreeViewAction.ByMouse || (!IsPicking() && !onGroup))
                PickOnly(e.Node);
            if (e.Action == TreeViewAction.ByKeyboard)
                LeaveToolsFor(e.Node); // For a click, NodeMouseClick does this.
            if (e.Node.Tag is Modpack pack)
                ShowPack(pack);
            else
                ShowMod(e.Node.Tag as ModEntry);
        }

        // ---------------------------------------------------------------- the details on the right

        private void ShowMod(ModEntry mod)
        {
            SaveNotes();
            _current = mod;
            _pack = null;
            pnlMod.Visible = mod != null && !IsAtWorkbench;
            lblEmpty.Visible = mod == null && !IsAtWorkbench;
            lblEmpty.Text = SetupMessage();
            UpdateButtons();
            if (mod == null)
                return;

            _filling = true;
            ShowPages(_modPages);
            lblName.Text = mod.Name;
            lblSummary.Text = mod.IsInstalled()
                ? "Installed  -  " + Count(mod.Files.Count, "file") + ", " + FormatSize(mod.Files.Sum(f => f.Size)) + NexusSummary(mod)
                : "Not installed yet";

            cboCategory.Text = mod.Category;
            ShowText(lblVersionValue, mod.Version, NoInformation(mod));
            ShowText(lblAuthorValue, mod.Author, NoInformation(mod));
            ShowText(txtDescription, mod.Description, NoDescription(mod));
            ShowText(txtHelp, mod.Help, IsUnread(mod) ? "This mod's help file hasn't been looked for yet."
                : "No information available. No help file that the app can read was found for this mod.");
            lblInstalledValue.Text = mod.IsInstalled() && mod.InstalledOn.HasValue ? mod.InstalledOn.Value.ToString("d MMMM yyyy, HH:mm") : "-";
            lblArchiveValue.Text = mod.ArchiveFile == null ? "None. This mod was found in the game folder."
                : mod.ArchiveFile + (HasArchive(mod) ? "" : "  (no longer in your mod folder)");
            lblPluginsValue.Text = mod.Plugins.Count > 0 ? string.Join(", ", mod.Plugins) : mod.IsInstalled() ? "None" : "-";
            txtNotes.Text = mod.Notes ?? "";
            txtLog.Text = string.Join(Environment.NewLine, mod.Log);

            List<string> missing = FindMissing(mod);
            List<string> warnings = missing.Concat(_engine.FindWarnings(mod)).ToList();
            if (mod.IsInstalled() && ModEngine.HasLooseFiles(mod) && !LooseFiles.IsEnabled(LooseFiles.DefaultPath()))
                warnings.Add("It's installed, but the game will ignore its textures, models or scripts until you turn on Settings > Show mods' textures and models in the game.");
            if (NexusNotice(mod) != null)
                warnings.Add(NexusNotice(mod));
            lblWarnings.MaximumSize = new Size(pnlMod.ClientSize.Width, 0);
            lblWarnings.Text = string.Join(Environment.NewLine, warnings);
            lblWarnings.BackColor = missing.Count > 0 ? _theme.ProblemBack : _theme.NoticeBack;
            lblWarnings.ForeColor = missing.Count > 0 ? _theme.ProblemText : _theme.NoticeText;
            lblWarnings.Visible = warnings.Count > 0;

            listFiles.BeginUpdate();
            listFiles.Items.Clear();
            listFiles.Items.AddRange(mod.Files
                .OrderBy(f => f.Path, StringComparer.OrdinalIgnoreCase)
                .Select(f => new ListViewItem(new[] { f.Path.Replace('/', '\\'), FormatSize(f.Size) }))
                .ToArray());
            listFiles.EndUpdate();
            FitColumns(listFiles);
            tabFiles.Text = "Files" + CountSuffix(mod.Files.Count);

            List<Conflict> conflicts = _engine.FindConflicts(mod);
            listConflicts.BeginUpdate();
            listConflicts.Items.Clear();
            listConflicts.Items.AddRange(conflicts
                .Select(c => new ListViewItem(new[] { c.Path.Replace('/', '\\'), c.Winner, c.Loser }))
                .ToArray());
            listConflicts.EndUpdate();
            FitColumns(listConflicts);
            tabConflicts.Text = "Conflicts" + CountSuffix(conflicts.Count);
            _filling = false;
        }

        private void UpdateButtons()
        {
            bool canWork = !_busy && _engine != null;
            menuMain.Enabled = !_busy;
            if (_rigs != null)
                _rigs.Enabled = !_busy;
            if (_loadOrder != null)
                _loadOrder.Enabled = !_busy;
            if (_workshop != null)
                _workshop.Enabled = !_busy;
            if (_flashback != null)
                _flashback.Enabled = !_busy;
            if (_tradingPost != null)
                _tradingPost.Enabled = !_busy;
            btnOrder.Enabled = !_busy;
            UpdateLaunchButtons();
            ShowNexusBar();
            txtSearch.Enabled = !_busy;
            cboShow.Enabled = !_busy;
            btnFindInstalled.Enabled = !_busy && IsReady();
            menuFindInstalled.Enabled = btnFindInstalled.Enabled;
            menuOpenModFolder.Enabled = !string.IsNullOrEmpty(_settings.ModFolder);
            menuOpenGameFolder.Enabled = _engine != null;
            menuShowConfig.Enabled = _current != null;
            cboCategory.Enabled = !_busy;

            if (_pack != null)
            {
                UpdatePackButtons(canWork);
                return;
            }

            btnUninstall.Text = "Uninstall";
            ModEntry mod = _current;
            bool hasArchive = mod != null && HasArchive(mod);
            btnInstall.Enabled = canWork && hasArchive;
            btnUninstall.Enabled = canWork && mod != null && mod.IsInstalled();
            ModEntry update = canWork && mod != null ? _engine.FindUpdate(mod, _mods) : null;
            btnUpdate.Enabled = canWork && mod != null && mod.IsInstalled();
            btnUpdate.Text = update == null ? "Update" : "Update to " + update.Version;
            btnUpdate.Width = Math.Max(btnUninstall.Width, TextRenderer.MeasureText(btnUpdate.Text, btnUpdate.Font).Width + 24);
            lnkNexus.Visible = mod != null && mod.NexusId > 0;
            ShowNexusUse();
            btnInstall.Text = mod == null || _engine == null ? "Install"
                : mod.IsInstalled() ? "Reinstall"
                : _engine.FindOtherVersion(mod) != null ? "Install / upgrade" : "Install";
        }

        private void cboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ChangeCategory(cboCategory.SelectedItem as string);
        }

        private void cboCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            ChangeCategory(cboCategory.Text);
        }

        private void cboCategory_Leave(object sender, EventArgs e)
        {
            ChangeCategory(cboCategory.Text);
        }

        private void ChangeCategory(string category)
        {
            category = (category ?? "").Trim();
            if (_filling || _busy || _current == null || category == "" || category == _current.Category)
                return;

            string known = _categories.Names().FirstOrDefault(c => c.Equals(category, StringComparison.OrdinalIgnoreCase));
            if (known == null)
            {
                string problem = _categories.CheckName(category, null);
                if (problem != null)
                {
                    cboCategory.Text = _current.Category;
                    ShowInfo(problem);
                    return;
                }
                _categories.Add(category, null);
                SaveSettings();
            }
            _current.Category = known ?? category;
            _current.Placed = true;
            SaveMod(_current);

            // Rebuilding the tree inside the combo box's own event upsets it, so wait until that has finished.
            BeginInvoke(new Action(() =>
            {
                FillCategories();
                FillTree();
            }));
        }

        private void txtNotes_Leave(object sender, EventArgs e)
        {
            SaveNotes();
        }

        private void SaveNotes()
        {
            SavePackDetails();
            if (_filling || _busy || _engine == null || _current == null || (_current.Notes ?? "") == txtNotes.Text)
                return;
            _current.Notes = txtNotes.Text;
            SaveMod(_current);
        }

        private void SaveMod(ModEntry mod)
        {
            try
            {
                _engine.Save(mod);
            }
            catch (Exception ex)
            {
                ShowError("That change could not be saved.", ex);
            }
        }

        // ---------------------------------------------------------------- installing and removing

        private async void btnInstall_Click(object sender, EventArgs e)
        {
            if (_pack != null)
            {
                await InstallPackAsync(_pack);
                return;
            }
            ModEntry mod = _current;
            if (!IsReady())
            {
                ShowInfo(SetupMessage());
                return;
            }
            ModEntry replaces = null;
            ModEntry other = mod.IsInstalled() ? null : _engine.FindOtherVersion(mod);
            if (other != null)
            {
                DialogResult answer = ThemedMessage.Show(this,
                    "You already have this installed from the same Nexus page:" + Environment.NewLine + Environment.NewLine
                    + "    " + other.Name + "  " + other.Version + Environment.NewLine + Environment.NewLine
                    + "Yes: replace it with " + mod.Name + "  " + mod.Version + Environment.NewLine
                    + "No: keep both, if this is an add-on for it",
                    "Upgrade?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (answer == DialogResult.Cancel)
                    return;
                if (answer == DialogResult.Yes)
                    replaces = other;
            }
            await InstallAsync(mod, replaces);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_pack != null)
            {
                await UpdatePackAsync(_pack);
                return;
            }
            ModEntry mod = _current;
            if (!IsReady())
            {
                ShowInfo(SetupMessage());
                return;
            }

            FillList(); // A new version may have been downloaded since the list was last read.
            ModEntry update = _engine.FindUpdate(mod, _mods);
            if (update == null)
            {
                string message = HasNexusUpdate(mod)
                    ? "Version " + mod.LastCheck.Version + " of " + mod.Name + " is on Nexus, but isn't in your mod folder yet."
                    : "There is no newer version of " + mod.Name + " in your mod folder.";
                if (mod.NexusId == 0)
                    ShowInfo(message + Environment.NewLine + Environment.NewLine + "If you have one, install it from the list instead.");
                else if (ThemedMessage.Show(this,
                    message + Environment.NewLine + Environment.NewLine
                    + (HasNexusUpdate(mod) ? "Open its Nexus page to download it?" : "Open its Nexus page to look for one?") + " Save the download to your mod folder, then press Update again.",
                    "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    Open(PackFile.NexusPage(mod.NexusId) + "?tab=files");
                return;
            }

            if (ThemedMessage.Show(this,
                "Update " + mod.Name + "?" + Environment.NewLine + Environment.NewLine
                + "Installed:  " + mod.Version + Environment.NewLine + "New:  " + update.Version + Environment.NewLine + Environment.NewLine
                + "The old version is taken out first. Any .ini settings you have edited are kept.",
                "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            CarryOver(mod, update);
            await InstallAsync(update, mod);
        }

        /// <summary>The user's own choices move from the old version to the new one.</summary>
        private static void CarryOver(ModEntry old, ModEntry update)
        {
            update.Category = old.Category;
            update.Placed = old.Placed;
            if (string.IsNullOrEmpty(update.Notes))
                update.Notes = old.Notes;
            if (string.IsNullOrWhiteSpace(update.Author))
                update.Author = old.Author;
            if (string.IsNullOrWhiteSpace(update.Description))
                update.Description = old.Description;
            update.LastCheck = ModUpdates.AfterUpdate(old, update) ?? update.LastCheck;
        }

        private async Task InstallAsync(ModEntry mod, ModEntry replaces)
        {
            if (GameIsRunning() || !await OfferBackupBeforeInstallAsync())
                return;

            ModEntry shown = null;
            await RunAsync("Unpacking " + mod.Name + "...", async () =>
            {
                if (!await InstallOneAsync(mod, replaces, null))
                    return "Nothing was installed.";
                shown = mod;
                return mod.Name + " is installed.";
            }, () => shown);
        }

        /// <summary>Installs one mod, asking whatever it needs to. Returns false if the user cancels.</summary>
        /// <param name="group">
        /// What the game will have once a whole modpack is in, if this is part of one. Those mods have been
        /// checked already, apart from the ones with options.
        /// </param>
        private async Task<bool> InstallOneAsync(ModEntry mod, ModEntry replaces, GameState group)
        {
            string archive = Path.Combine(_settings.ModFolder, mod.ArchiveFile);
            progressMain.Style = ProgressBarStyle.Blocks;
            progressMain.Value = 0;
            var percent = new Progress<int>(p => progressMain.Value = p);
            StagedMod staged = await Task.Run(() => _engine.Unpack(mod, archive, p => ((IProgress<int>)percent).Report(p)));
            try
            {
                Dictionary<string, string> map = staged.Map;
                List<string> picked = null;
                if (staged.Menu != null)
                {
                    FomodSession session = AskOptions(mod, staged);
                    if (session == null)
                        return false;
                    map = session.BuildMap(staged.Files);
                    picked = session.PickedNames();
                }
                bool check = group == null || staged.Menu != null;
                if (check && !ConfirmMissing(mod, staged, map, group ?? _engine.ReadGameState(replaces)))
                    return false;
                if (group == null)
                    lblStatus.Text = "Installing " + mod.Name + "...";
                progressMain.Style = ProgressBarStyle.Marquee;
                await Task.Run(() => _engine.Install(mod, staged, map, replaces, picked));
                return true;
            }
            finally
            {
                await Task.Run(() => _engine.Discard(staged));
            }
        }

        /// <summary>Tells the user what this mod is missing before anything is installed. False means stop.</summary>
        private bool ConfirmMissing(ModEntry mod, StagedMod staged, Dictionary<string, string> map, GameState game)
        {
            List<string> missing = Requirements.FindMissing(_engine.ReadNeeds(staged, map), game);
            if (missing.Count == 0)
                return true;
            return ThemedMessage.Show(this,
                mod.Name + " is missing things it needs:" + Environment.NewLine + Environment.NewLine
                + string.Join(Environment.NewLine, missing.Select(m => "  -  " + m)) + Environment.NewLine + Environment.NewLine
                + "The mod won't work without them, and the game may crash when it starts. It's best to install them first."
                + Environment.NewLine + Environment.NewLine + "Install it anyway?",
                "Missing requirements", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>Shows the mod's installer menu. Returns null if the user cancels.</summary>
        private FomodSession AskOptions(ModEntry mod, StagedMod staged)
        {
            var session = new FomodSession(staged.Menu, _engine.FileState);
            if (!staged.Menu.Requirements.IsMet(session.StateBefore(0)))
            {
                DialogResult answer = ThemedMessage.Show(this,
                    "This mod says it needs other mods that aren't installed, or aren't switched on. Check its Nexus page for what it requires."
                    + Environment.NewLine + Environment.NewLine + "Install it anyway?",
                    mod.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes)
                    return null;
            }
            if (session.NextStep(-1) < 0)
                return session; // An installer with nothing to ask.

            using (var form = new InstallOptionsForm(mod.Name, session, staged, _theme))
                return form.ShowDialog(this) == DialogResult.OK ? session : null;
        }

        private async void btnUninstall_Click(object sender, EventArgs e)
        {
            if (_pack != null)
            {
                await UninstallPackAsync(_pack);
                return;
            }
            ModEntry mod = _current;
            if (IsForWorkshop(mod) || GameIsRunning())
                return;

            string question = "Uninstall " + mod.Name + "?" + Environment.NewLine + Environment.NewLine
                + (!HasArchive(mod)
                    ? "There is no archive to reinstall it from, so its files will be moved to " + ModEngine.WorkFolderName + "\\Removed in the game folder instead of being deleted."
                    : "Its files will be taken out, and anything they replaced will be put back.");
            List<ModEntry> dependents = _engine.FindDependents(mod);
            if (dependents.Count > 0)
            {
                question += Environment.NewLine + Environment.NewLine + "These installed mods need it and will stop working:" + Environment.NewLine
                    + string.Join(Environment.NewLine, dependents.Select(m => "  -  " + m.Name));
            }
            if (mod.Plugins.Count > 0)
                question += Environment.NewLine + Environment.NewLine + "Saved games made with this mod may have problems without it.";
            if (ThemedMessage.Show(this, question, "Uninstall", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            await RunAsync("Uninstalling " + mod.Name + "...", async () =>
            {
                progressMain.Style = ProgressBarStyle.Marquee;
                bool keepCopies = !HasArchive(mod);
                await Task.Run(() => _engine.Uninstall(mod, keepCopies));
                return mod.Name + " has been uninstalled.";
            });
        }

        private async void btnFindInstalled_Click(object sender, EventArgs e)
        {
            await FindInstalledAsync();
        }

        private async Task FindInstalledAsync()
        {
            var problems = new List<string>();
            var found = new List<ModEntry>();
            await RunAsync("Looking for installed mods...", async () =>
            {
                progressMain.Style = ProgressBarStyle.Marquee;
                var status = new Progress<string>(text => lblStatus.Text = text);
                found = await Task.Run(() => _engine.FindInstalled(_settings.ModFolder, text => ((IProgress<string>)status).Report(text), problems));
                return found.Count == 0 ? "No more installed mods were found." : "Found " + Count(found.Count, "installed mod") + ".";
            });
            if (problems.Count > 0)
                ShowInfo("Some archives could not be checked:" + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, problems));
        }

        private async Task RunAsync(string status, Func<Task<string>> job, Func<ModEntry> showAfter = null)
        {
            SaveNotes();
            List<string> newBefore = _newPlugins;
            _busy = true;
            UpdateButtons();
            lblStatus.Text = status;
            progressMain.Style = ProgressBarStyle.Blocks;
            progressMain.Value = 0;
            progressMain.Visible = true;
            string result = null;
            Exception failure = null;
            try
            {
                result = await job();
            }
            catch (Exception ex)
            {
                failure = ex;
            }

            _busy = false;
            progressMain.Visible = false;
            if (_pack != null)
                txtPackVersion.Text = _pack.Version; // An update moves it on; don't save the old number back.
            ModEntry next = showAfter == null ? null : showAfter();
            if (next != null && next != _current)
            {
                // After an update, move on to the new version; the old one is back among the waiting mods.
                SaveNotes();
                _current = null;
                FillList();
                _current = next;
            }
            FillList();
            if (failure != null)
                ShowError("That didn't work.", failure);
            else if (result != null)
                lblStatus.Text = result + (_newPlugins.Any(p => !newBefore.Contains(p)) ? "  New plugins came with that, so check the load order." : "");
        }

        private bool GameIsRunning()
        {
            if (!GameLocator.IsGameRunning())
                return false;
            ShowInfo("Please close Fallout 4 first. Its files can't be changed while it is running.");
            return true;
        }

        // ---------------------------------------------------------------- other menu items

        private async void menuRefresh_Click(object sender, EventArgs e)
        {
            SaveNotes();
            FillList();
            await CheckNeedsAsync();
        }

        private void menuOpenModFolder_Click(object sender, EventArgs e)
        {
            Open(_settings.ModFolder);
        }

        private void menuOpenGameFolder_Click(object sender, EventArgs e)
        {
            Open(_engine.GameFolder);
        }

        private void menuShowConfig_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("explorer.exe", "/select,\"" + _engine.ConfigPath(_current) + "\"");
            }
            catch (Exception ex)
            {
                ShowError("The config file could not be shown.", ex);
            }
        }

        private void lnkNexus_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Open(PackFile.NexusPage(_current.NexusId));
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            using (var form = new AboutForm(_theme, Open))
                form.ShowDialog(this);
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Open(string target)
        {
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ShowError("Windows could not open " + target, ex);
            }
        }

        // ---------------------------------------------------------------- helpers

        private void ShowInfo(string message)
        {
            ThemedMessage.Show(this, message, "ModTether", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string summary, Exception ex)
        {
            string hint = ex is UnauthorizedAccessException
                ? Environment.NewLine + Environment.NewLine + "Windows refused access. Close anything using the file, or run the app as administrator."
                : "";
            ThemedMessage.Show(this, summary + Environment.NewLine + Environment.NewLine + ex.Message + hint,
                "ModTether", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Shows the text, or a greyed-out message when there is none.</summary>
        private void ShowText(Control control, string text, string ifEmpty)
        {
            bool empty = string.IsNullOrWhiteSpace(text);
            control.Text = (empty ? ifEmpty : text).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            control.ForeColor = empty ? _theme.Muted : _theme.Text;
        }

        private static bool IsUnread(ModEntry mod)
        {
            return mod.Checked < ModEntry.CurrentCheck;
        }

        private static string NoInformation(ModEntry mod)
        {
            return IsUnread(mod) ? "Not read yet" : "No information available";
        }

        private static string NoDescription(ModEntry mod)
        {
            if (IsUnread(mod))
                return "This mod's details haven't been read yet.";
            string reason = mod.ArchiveFile == null
                ? "There is no archive for this mod in your mod folder to read it from."
                : "No readme or description file that the app can read was found in this mod.";
            return "No information available.\n\n" + reason
                + (mod.NexusId > 0 ? "\n\nIts Nexus page may tell you more. Use the link above." : "");
        }

        private static string Count(int number, string noun)
        {
            return number + " " + noun + (number == 1 ? "" : "s");
        }

        private static string CountSuffix(int number)
        {
            return number == 0 ? "" : " (" + number + ")";
        }

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1024L * 1024 * 1024)
                return (bytes / (1024.0 * 1024 * 1024)).ToString("0.0") + " GB";
            if (bytes >= 1024 * 1024)
                return (bytes / (1024.0 * 1024)).ToString("0.0") + " MB";
            return Math.Max(1, bytes / 1024) + " KB";
        }
    }
}
