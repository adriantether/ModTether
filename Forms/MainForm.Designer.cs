namespace ModTether.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.iconsMods = new System.Windows.Forms.ImageList(this.components);
            this.iconsTicks = new System.Windows.Forms.ImageList(this.components);
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFindInstalled = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenModFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenGameFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuShowConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuModFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSteamFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSevenZip = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDetect = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNexus = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLooseFiles = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTinker = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWorkbench = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRigs = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrongbox = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWorkshop = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTradingPost = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFlashback = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTheme = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeScrapyard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeBlue = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeLight = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeDark = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuThemeImportSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuThemeImport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuSettingsSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDownloads = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressMain = new System.Windows.Forms.ToolStripProgressBar();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.treeMods = new System.Windows.Forms.TreeView();
            this.pnlFilter = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboShow = new ModTether.Forms.ThemedComboBox();
            this.btnFindInstalled = new System.Windows.Forms.Button();
            this.pnlNexus = new System.Windows.Forms.TableLayoutPanel();
            this.lblNexus = new System.Windows.Forms.Label();
            this.btnNexus = new System.Windows.Forms.Button();
            this.btnTickAll = new System.Windows.Forms.Button();
            this.pnlMod = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblWarnings = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInstall = new System.Windows.Forms.Button();
            this.btnUninstall = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lnkNexus = new System.Windows.Forms.LinkLabel();
            this.lblNexusUse = new System.Windows.Forms.Label();
            this.tabsMod = new ModTether.Forms.ThemedTabControl();
            this.tabDetails = new System.Windows.Forms.TabPage();
            this.tabFiles = new System.Windows.Forms.TabPage();
            this.tabConflicts = new System.Windows.Forms.TabPage();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.tableDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblVersionValue = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblAuthorValue = new System.Windows.Forms.Label();
            this.lblInstalled = new System.Windows.Forms.Label();
            this.lblInstalledValue = new System.Windows.Forms.Label();
            this.lblArchive = new System.Windows.Forms.Label();
            this.lblArchiveValue = new System.Windows.Forms.Label();
            this.lblPlugins = new System.Windows.Forms.Label();
            this.lblPluginsValue = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.cboCategory = new ModTether.Forms.ThemedComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtHelp = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.listFiles = new System.Windows.Forms.ListView();
            this.listConflicts = new System.Windows.Forms.ListView();
            this.colFile = new System.Windows.Forms.ColumnHeader();
            this.colSize = new System.Windows.Forms.ColumnHeader();
            this.colConflictFile = new System.Windows.Forms.ColumnHeader();
            this.colWinner = new System.Windows.Forms.ColumnHeader();
            this.colLoser = new System.Windows.Forms.ColumnHeader();
            this.contextMods = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuNewPack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAddToPack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRemoveFromPack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuModsSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuDeleteMods = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTickMods = new System.Windows.Forms.ToolStripMenuItem();
            this.contextPack = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuPackInstall = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPackUpdate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPackUninstall = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPackSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuPackRename = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPackDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPack = new System.Windows.Forms.TabPage();
            this.tablePack = new System.Windows.Forms.TableLayoutPanel();
            this.lblPackVersion = new System.Windows.Forms.Label();
            this.txtPackVersion = new System.Windows.Forms.TextBox();
            this.lblPackDescription = new System.Windows.Forms.Label();
            this.txtPackDescription = new System.Windows.Forms.TextBox();
            this.lblPackMods = new System.Windows.Forms.Label();
            this.listPack = new System.Windows.Forms.ListView();
            this.colPackNumber = new System.Windows.Forms.ColumnHeader();
            this.colPackMod = new System.Windows.Forms.ColumnHeader();
            this.colPackVersion = new System.Windows.Forms.ColumnHeader();
            this.colPackStatus = new System.Windows.Forms.ColumnHeader();
            this.pnlPackButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPackUp = new System.Windows.Forms.Button();
            this.btnPackDown = new System.Windows.Forms.Button();
            this.btnPackRemove = new System.Windows.Forms.Button();
            this.btnPackRename = new System.Windows.Forms.Button();
            this.btnPackDelete = new System.Windows.Forms.Button();
            this.lblPackHistory = new System.Windows.Forms.Label();
            this.txtPackHistory = new System.Windows.Forms.TextBox();
            this.menuCategoriesSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuCategories = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHideEmpty = new System.Windows.Forms.ToolStripMenuItem();
            this.menuResetCategories = new System.Windows.Forms.ToolStripMenuItem();
            this.contextCategory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuCategoryRename = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCategoryAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCategoryDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCategorySeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuCategoryManage = new System.Windows.Forms.ToolStripMenuItem();
            this.menuModpackFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuModpack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuImportPack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExportPack = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPackExport = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlLaunch = new System.Windows.Forms.FlowLayoutPanel();
            this.lnkAccount = new System.Windows.Forms.LinkLabel();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnPlayF4se = new System.Windows.Forms.Button();
            this.lblEmpty = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.menuMain.SuspendLayout();
            this.statusMain.SuspendLayout();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlMod.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.tabsMod.SuspendLayout();
            this.tabDetails.SuspendLayout();
            this.tabFiles.SuspendLayout();
            this.tabConflicts.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.tableDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuMain
            // 
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Size = new System.Drawing.Size(1084, 24);
            this.menuMain.TabIndex = 0;
            this.menuMain.Name = "menuMain";
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuSettings,
            this.menuModpack,
            this.menuWorkbench,
            this.menuTheme,
            this.menuHelp});
            // 
            // menuFile
            // 
            this.menuFile.Text = "&File";
            this.menuFile.Name = "menuFile";
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuRefresh,
            this.menuFindInstalled,
            this.menuFileSeparator1,
            this.menuOpenModFolder,
            this.menuOpenGameFolder,
            this.menuShowConfig,
            this.menuFileSeparator2,
            this.menuExit});
            // 
            // menuRefresh
            // 
            this.menuRefresh.Text = "&Refresh list";
            this.menuRefresh.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.menuRefresh.Name = "menuRefresh";
            this.menuRefresh.Click += new System.EventHandler(this.menuRefresh_Click);
            // 
            // menuFindInstalled
            // 
            this.menuFindInstalled.Text = "&Find installed mods";
            this.menuFindInstalled.Name = "menuFindInstalled";
            this.menuFindInstalled.Click += new System.EventHandler(this.btnFindInstalled_Click);
            // 
            // menuOpenModFolder
            // 
            this.menuOpenModFolder.Text = "Open &mod folder";
            this.menuOpenModFolder.Name = "menuOpenModFolder";
            this.menuOpenModFolder.Click += new System.EventHandler(this.menuOpenModFolder_Click);
            // 
            // menuOpenGameFolder
            // 
            this.menuOpenGameFolder.Text = "Open &game folder";
            this.menuOpenGameFolder.Name = "menuOpenGameFolder";
            this.menuOpenGameFolder.Click += new System.EventHandler(this.menuOpenGameFolder_Click);
            // 
            // menuShowConfig
            // 
            this.menuShowConfig.Text = "Show this mod's &config file";
            this.menuShowConfig.Name = "menuShowConfig";
            this.menuShowConfig.Click += new System.EventHandler(this.menuShowConfig_Click);
            // 
            // menuExit
            // 
            this.menuExit.Text = "E&xit";
            this.menuExit.Name = "menuExit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // menuSettings
            // 
            this.menuSettings.Text = "&Settings";
            this.menuSettings.Name = "menuSettings";
            this.menuSettings.DropDownOpening += new System.EventHandler(this.menuSettings_DropDownOpening);
            this.menuSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuModFolder,
            this.menuModpackFolder,
            this.menuSteamFolder,
            this.menuSevenZip,
            this.menuDetect,
            this.menuNexus,
            this.menuSettingsSeparator,
            this.menuLooseFiles,
            this.menuCategoriesSeparator,
            this.menuCategories,
            this.menuHideEmpty,
            this.menuResetCategories});
            // 
            // menuWorkbench
            // 
            this.menuWorkbench.Text = "&Workbench";
            this.menuWorkbench.Name = "menuWorkbench";
            this.menuWorkbench.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuTinker,
            this.menuRigs,
            this.menuLoadOrder,
            this.menuStrongbox,
            this.menuFlashback,
            this.menuWorkshop,
            this.menuTradingPost});
            // 
            // menuTinker
            // 
            this.menuTinker.Text = "&Tinker (game settings)";
            this.menuTinker.Name = "menuTinker";
            this.menuTinker.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.menuTinker.Click += new System.EventHandler(this.menuTinker_Click);
            // 
            // menuRigs
            // 
            this.menuRigs.Text = "&Rigs (switch settings)";
            this.menuRigs.Name = "menuRigs";
            this.menuRigs.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.menuRigs.Click += new System.EventHandler(this.menuRigs_Click);
            // 
            // menuLoadOrder
            // 
            this.menuLoadOrder.Text = "&Load order (plugins)";
            this.menuLoadOrder.Name = "menuLoadOrder";
            this.menuLoadOrder.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.menuLoadOrder.Click += new System.EventHandler(this.menuLoadOrder_Click);
            // 
            // menuStrongbox
            // 
            this.menuStrongbox.Text = "&Strongbox (back up and restore)";
            this.menuStrongbox.Name = "menuStrongbox";
            this.menuStrongbox.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.menuStrongbox.Click += new System.EventHandler(this.menuStrongbox_Click);
            // 
            // menuFlashback
            // 
            this.menuFlashback.Text = "&Flashback (saved games and pictures)";
            this.menuFlashback.Name = "menuFlashback";
            this.menuFlashback.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.menuFlashback.Click += new System.EventHandler(this.menuFlashback_Click);
            // 
            // menuWorkshop
            // 
            this.menuWorkshop.Text = "&Workshop (make mods)";
            this.menuWorkshop.Name = "menuWorkshop";
            this.menuWorkshop.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.K)));
            this.menuWorkshop.Click += new System.EventHandler(this.menuWorkshop_Click);
            // 
            // menuTradingPost
            // 
            this.menuTradingPost.Text = "Trading &Post (find mods on Nexus)";
            this.menuTradingPost.Name = "menuTradingPost";
            this.menuTradingPost.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.menuTradingPost.Click += new System.EventHandler(this.menuTradingPost_Click);
            // 
            // menuModFolder
            // 
            this.menuModFolder.Text = "&Mod folder...";
            this.menuModFolder.Name = "menuModFolder";
            this.menuModFolder.Click += new System.EventHandler(this.menuModFolder_Click);
            // 
            // menuSteamFolder
            // 
            this.menuSteamFolder.Text = "&Steam folder...";
            this.menuSteamFolder.Name = "menuSteamFolder";
            this.menuSteamFolder.Click += new System.EventHandler(this.menuSteamFolder_Click);
            // 
            // menuSevenZip
            // 
            this.menuSevenZip.Text = "&7-Zip program...";
            this.menuSevenZip.Name = "menuSevenZip";
            this.menuSevenZip.Click += new System.EventHandler(this.menuSevenZip_Click);
            // 
            // menuDetect
            // 
            this.menuDetect.Text = "&Detect Steam and 7-Zip";
            this.menuDetect.Name = "menuDetect";
            this.menuDetect.Click += new System.EventHandler(this.menuDetect_Click);
            // 
            // menuNexus
            // 
            this.menuNexus.Text = "&Nexus Mods account...";
            this.menuNexus.Name = "menuNexus";
            this.menuNexus.Click += new System.EventHandler(this.menuNexus_Click);
            // 
            // menuLooseFiles
            // 
            this.menuLooseFiles.Text = "Sho&w mods' textures and models in the game";
            this.menuLooseFiles.ToolTipText = "The game ignores most new textures and models until this is ticked.\r\nA mod can be installed perfectly and still not show.";
            this.menuLooseFiles.Name = "menuLooseFiles";
            this.menuLooseFiles.Click += new System.EventHandler(this.menuLooseFiles_Click);
            // 
            // menuTheme
            // 
            this.menuTheme.Name = "menuTheme";
            this.menuTheme.Text = "&Theme";
            this.menuTheme.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuThemeScrapyard,
            this.menuThemeBlue,
            this.menuThemeLight,
            this.menuThemeDark,
            this.menuThemeSeparator,
            this.menuThemeImportSeparator,
            this.menuThemeImport,
            this.menuThemeRemove});
            // 
            // menuThemeScrapyard
            // 
            this.menuThemeScrapyard.Name = "menuThemeScrapyard";
            this.menuThemeScrapyard.Text = "&Scrapyard";
            this.menuThemeScrapyard.Click += new System.EventHandler(this.menuTheme_Click);
            // 
            // menuThemeBlue
            // 
            this.menuThemeBlue.Name = "menuThemeBlue";
            this.menuThemeBlue.Text = "&Blue";
            this.menuThemeBlue.Click += new System.EventHandler(this.menuTheme_Click);
            // 
            // menuThemeLight
            // 
            this.menuThemeLight.Name = "menuThemeLight";
            this.menuThemeLight.Text = "&Light";
            this.menuThemeLight.Click += new System.EventHandler(this.menuTheme_Click);
            // 
            // menuThemeDark
            // 
            this.menuThemeDark.Name = "menuThemeDark";
            this.menuThemeDark.Text = "&Dark";
            this.menuThemeDark.Click += new System.EventHandler(this.menuTheme_Click);
            // 
            // menuThemeSeparator
            // 
            this.menuThemeSeparator.Name = "menuThemeSeparator";
            // 
            // menuThemeImportSeparator
            // 
            this.menuThemeImportSeparator.Name = "menuThemeImportSeparator";
            // 
            // menuThemeImport
            // 
            this.menuThemeImport.Name = "menuThemeImport";
            this.menuThemeImport.Text = "&Import theme...";
            this.menuThemeImport.Click += new System.EventHandler(this.menuThemeImport_Click);
            // 
            // menuThemeRemove
            // 
            this.menuThemeRemove.Name = "menuThemeRemove";
            this.menuThemeRemove.Text = "&Remove imported theme...";
            this.menuThemeRemove.Click += new System.EventHandler(this.menuThemeRemove_Click);
            // 
            // menuFileSeparator1
            // 
            this.menuFileSeparator1.Name = "menuFileSeparator1";
            // 
            // menuFileSeparator2
            // 
            this.menuFileSeparator2.Name = "menuFileSeparator2";
            // 
            // menuSettingsSeparator
            // 
            this.menuSettingsSeparator.Name = "menuSettingsSeparator";
            // 
            // statusMain
            // 
            this.statusMain.Location = new System.Drawing.Point(0, 659);
            this.statusMain.Size = new System.Drawing.Size(1084, 22);
            this.statusMain.TabIndex = 2;
            this.statusMain.Name = "statusMain";
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblDownloads,
            this.progressMain});
            // 
            // lblStatus
            // 
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Name = "lblStatus";
            // 
            // lblDownloads
            // 
            this.lblDownloads.IsLink = true;
            this.lblDownloads.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblDownloads.ToolTipText = "Opens the Downloads page";
            this.lblDownloads.Visible = false;
            this.lblDownloads.Click += new System.EventHandler(this.lblDownloads_Click);
            this.lblDownloads.Name = "lblDownloads";
            // 
            // progressMain
            // 
            this.progressMain.Size = new System.Drawing.Size(200, 16);
            this.progressMain.Visible = false;
            this.progressMain.Name = "progressMain";
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(0, 24);
            this.splitMain.Size = new System.Drawing.Size(1084, 635);
            this.splitMain.SplitterDistance = 330;
            this.splitMain.TabIndex = 1;
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.treeMods);
            this.splitMain.Panel1.Controls.Add(this.pnlFilter);
            this.splitMain.Panel1.Controls.Add(this.pnlNexus);
            this.splitMain.Panel1.Controls.Add(this.btnFindInstalled);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(8, 8, 0, 8);
            this.splitMain.Panel1MinSize = 220;
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.pnlMod);
            this.splitMain.Panel2.Controls.Add(this.lblEmpty);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.splitMain.Panel2MinSize = 420;
            // 
            // treeMods
            // 
            this.treeMods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeMods.AllowDrop = true;
            this.treeMods.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.treeMods.HideSelection = false;
            this.treeMods.ImageList = this.iconsMods;
            this.treeMods.ItemHeight = 22;
            this.treeMods.Location = new System.Drawing.Point(8, 38);
            this.treeMods.ShowLines = false;
            this.treeMods.ShowNodeToolTips = true;
            this.treeMods.Size = new System.Drawing.Size(322, 555);
            this.treeMods.TabIndex = 1;
            this.treeMods.Name = "treeMods";
            this.treeMods.BeforeSelect += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeMods_BeforeSelect);
            this.treeMods.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.treeMods_DrawNode);
            this.treeMods.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.treeMods_ItemDrag);
            this.treeMods.DragOver += new System.Windows.Forms.DragEventHandler(this.treeMods_DragOver);
            this.treeMods.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeMods_KeyDown);
            this.treeMods.DragLeave += new System.EventHandler(this.treeMods_DragLeave);
            this.treeMods.DragDrop += new System.Windows.Forms.DragEventHandler(this.treeMods_DragDrop);
            this.treeMods.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeMods_NodeMouseClick);
            this.treeMods.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeMods_AfterSelect);
            // 
            // pnlNexus
            // 
            this.pnlNexus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNexus.ColumnCount = 2;
            this.pnlNexus.RowCount = 2;
            this.pnlNexus.Location = new System.Drawing.Point(8, 523);
            this.pnlNexus.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.pnlNexus.Size = new System.Drawing.Size(322, 70);
            this.pnlNexus.TabIndex = 3;
            this.pnlNexus.Visible = false;
            this.pnlNexus.Name = "pnlNexus";
            this.pnlNexus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.pnlNexus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.pnlNexus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.pnlNexus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlNexus.Controls.Add(this.lblNexus, 0, 0);
            this.pnlNexus.Controls.Add(this.btnTickAll, 0, 1);
            this.pnlNexus.Controls.Add(this.btnNexus, 1, 1);
            this.pnlNexus.SetColumnSpan(this.lblNexus, 2);
            // 
            // lblNexus
            // 
            this.lblNexus.AutoEllipsis = true;
            this.lblNexus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNexus.Margin = new System.Windows.Forms.Padding(0);
            this.lblNexus.TabIndex = 0;
            this.lblNexus.Text = "Nexus Mods";
            this.lblNexus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNexus.UseMnemonic = false;
            this.lblNexus.Name = "lblNexus";
            // 
            // btnTickAll
            // 
            this.btnTickAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTickAll.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnTickAll.TabIndex = 1;
            this.btnTickAll.Text = "Tick all";
            this.btnTickAll.UseVisualStyleBackColor = true;
            this.btnTickAll.Name = "btnTickAll";
            this.toolTip.SetToolTip(this.btnTickAll, "Ticks or unticks every installed mod in the list that has a Nexus page");
            this.btnTickAll.Click += new System.EventHandler(this.btnTickAll_Click);
            // 
            // btnNexus
            // 
            this.btnNexus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNexus.Margin = new System.Windows.Forms.Padding(0);
            this.btnNexus.TabIndex = 2;
            this.btnNexus.Text = "Connect";
            this.btnNexus.UseVisualStyleBackColor = true;
            this.btnNexus.Name = "btnNexus";
            this.btnNexus.Click += new System.EventHandler(this.btnNexus_Click);
            // 
            // pnlFilter
            // 
            this.pnlFilter.ColumnCount = 2;
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(8, 8);
            this.pnlFilter.RowCount = 1;
            this.pnlFilter.Size = new System.Drawing.Size(322, 30);
            this.pnlFilter.TabIndex = 0;
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.pnlFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlFilter.Controls.Add(this.txtSearch, 0, 0);
            this.pnlFilter.Controls.Add(this.cboShow, 1, 0);
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Name = "txtSearch";
            this.toolTip.SetToolTip(this.txtSearch, "Type part of a mod's name to find it");
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cboShow
            // 
            this.cboShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShow.Margin = new System.Windows.Forms.Padding(0);
            this.cboShow.TabIndex = 1;
            this.cboShow.Name = "cboShow";
            this.cboShow.Items.AddRange(new object[] {
                        "All mods",
                        "Installed",
                        "Not installed",
            "Missing something",
                        "Update on Nexus"});
            this.cboShow.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // btnFindInstalled
            // 
            this.btnFindInstalled.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnFindInstalled.Location = new System.Drawing.Point(8, 593);
            this.btnFindInstalled.Size = new System.Drawing.Size(322, 34);
            this.btnFindInstalled.TabIndex = 2;
            this.btnFindInstalled.Text = "Find installed mods";
            this.btnFindInstalled.UseVisualStyleBackColor = true;
            this.btnFindInstalled.Name = "btnFindInstalled";
            this.toolTip.SetToolTip(this.btnFindInstalled, "Compares your mod archives with the game folder to see what is already installed");
            this.btnFindInstalled.Click += new System.EventHandler(this.btnFindInstalled_Click);
            // 
            // pnlMod
            // 
            this.pnlMod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMod.Location = new System.Drawing.Point(0, 8);
            this.pnlMod.Size = new System.Drawing.Size(742, 619);
            this.pnlMod.TabIndex = 0;
            this.pnlMod.Visible = false;
            this.pnlMod.Name = "pnlMod";
            this.pnlMod.Controls.Add(this.tabsMod);
            this.pnlMod.Controls.Add(this.lblWarnings);
            this.pnlMod.Controls.Add(this.pnlButtons);
            this.pnlMod.Controls.Add(this.pnlHeader);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(38)))), ((int)(((byte)(32)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(742, 66);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Resize += new System.EventHandler(this.pnlHeader_Resize);
            this.pnlHeader.Controls.Add(this.lblName);
            this.pnlHeader.Controls.Add(this.lblSummary);
            // 
            // lblName
            // 
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.AutoEllipsis = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(240)))), ((int)(((byte)(170)))));
            this.lblName.Location = new System.Drawing.Point(12, 8);
            this.lblName.Size = new System.Drawing.Size(718, 28);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Mod name";
            this.lblName.UseMnemonic = false;
            this.lblName.Name = "lblName";
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSummary.AutoEllipsis = true;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(215)))), ((int)(((byte)(205)))));
            this.lblSummary.Location = new System.Drawing.Point(14, 38);
            this.lblSummary.Size = new System.Drawing.Size(716, 20);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "Not installed";
            this.lblSummary.Name = "lblSummary";
            // 
            // lblWarnings
            // 
            this.lblWarnings.AutoSize = true;
            this.lblWarnings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(205)))));
            this.lblWarnings.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWarnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(68)))), ((int)(((byte)(0)))));
            this.lblWarnings.Location = new System.Drawing.Point(0, 110);
            this.lblWarnings.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblWarnings.TabIndex = 2;
            this.lblWarnings.UseMnemonic = false;
            this.lblWarnings.Visible = false;
            this.lblWarnings.Name = "lblWarnings";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 66);
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(0, 6, 0, 8);
            this.pnlButtons.Size = new System.Drawing.Size(742, 48);
            this.pnlButtons.TabIndex = 1;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Controls.Add(this.btnInstall);
            this.pnlButtons.Controls.Add(this.btnUninstall);
            this.pnlButtons.Controls.Add(this.btnUpdate);
            this.pnlButtons.Controls.Add(this.lnkNexus);
            this.pnlButtons.Controls.Add(this.lblNexusUse);
            // 
            // btnInstall
            // 
            this.btnInstall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInstall.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnInstall.Size = new System.Drawing.Size(130, 34);
            this.btnInstall.TabIndex = 0;
            this.btnInstall.Text = "Install";
            this.btnInstall.UseVisualStyleBackColor = true;
            this.btnInstall.Name = "btnInstall";
            this.btnInstall.Click += new System.EventHandler(this.btnInstall_Click);
            // 
            // btnUninstall
            // 
            this.btnUninstall.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnUninstall.Size = new System.Drawing.Size(110, 34);
            this.btnUninstall.TabIndex = 1;
            this.btnUninstall.Text = "Uninstall";
            this.btnUninstall.UseVisualStyleBackColor = true;
            this.btnUninstall.Name = "btnUninstall";
            this.btnUninstall.Click += new System.EventHandler(this.btnUninstall_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 34);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnUpdate, "Replaces this mod with a newer version from your mod folder");
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lnkNexus
            // 
            this.lnkNexus.AutoSize = true;
            this.lnkNexus.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.lnkNexus.TabIndex = 3;
            this.lnkNexus.TabStop = true;
            this.lnkNexus.Text = "Open its Nexus page";
            this.lnkNexus.Name = "lnkNexus";
            this.lnkNexus.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkNexus_LinkClicked);
            // 
            // lblNexusUse
            // 
            this.lblNexusUse.AutoSize = true;
            this.lblNexusUse.Margin = new System.Windows.Forms.Padding(14, 9, 0, 0);
            this.lblNexusUse.TabIndex = 4;
            this.lblNexusUse.Text = "0 Nexus requests in 24 hours";
            this.lblNexusUse.Visible = false;
            this.lblNexusUse.Name = "lblNexusUse";
            this.toolTip.SetToolTip(this.lblNexusUse, "How many requests ModTether has sent to Nexus Mods in the last 24 hours. Other programs aren't counted here.");
            // 
            // tabsMod
            // 
            this.tabsMod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsMod.Location = new System.Drawing.Point(0, 146);
            this.tabsMod.SelectedIndex = 0;
            this.tabsMod.Size = new System.Drawing.Size(742, 473);
            this.tabsMod.TabIndex = 3;
            this.tabsMod.Name = "tabsMod";
            this.tabsMod.Controls.Add(this.tabDetails);
            this.tabsMod.Controls.Add(this.tabFiles);
            this.tabsMod.Controls.Add(this.tabConflicts);
            this.tabsMod.Controls.Add(this.tabLog);
            this.tabsMod.Controls.Add(this.tabPack);
            // 
            // tabDetails
            // 
            this.tabDetails.Location = new System.Drawing.Point(4, 24);
            this.tabDetails.Padding = new System.Windows.Forms.Padding(8);
            this.tabDetails.Size = new System.Drawing.Size(734, 445);
            this.tabDetails.TabIndex = 0;
            this.tabDetails.Text = "Details";
            this.tabDetails.UseVisualStyleBackColor = true;
            this.tabDetails.Name = "tabDetails";
            this.tabDetails.Controls.Add(this.tableDetails);
            // 
            // tabFiles
            // 
            this.tabFiles.Location = new System.Drawing.Point(4, 24);
            this.tabFiles.Padding = new System.Windows.Forms.Padding(8);
            this.tabFiles.Size = new System.Drawing.Size(734, 445);
            this.tabFiles.TabIndex = 1;
            this.tabFiles.Text = "Files";
            this.tabFiles.UseVisualStyleBackColor = true;
            this.tabFiles.Name = "tabFiles";
            this.tabFiles.Controls.Add(this.listFiles);
            // 
            // tabConflicts
            // 
            this.tabConflicts.Location = new System.Drawing.Point(4, 24);
            this.tabConflicts.Padding = new System.Windows.Forms.Padding(8);
            this.tabConflicts.Size = new System.Drawing.Size(734, 445);
            this.tabConflicts.TabIndex = 2;
            this.tabConflicts.Text = "Conflicts";
            this.tabConflicts.UseVisualStyleBackColor = true;
            this.tabConflicts.Name = "tabConflicts";
            this.tabConflicts.Controls.Add(this.listConflicts);
            // 
            // tabLog
            // 
            this.tabLog.Location = new System.Drawing.Point(4, 24);
            this.tabLog.Padding = new System.Windows.Forms.Padding(8);
            this.tabLog.Size = new System.Drawing.Size(734, 445);
            this.tabLog.TabIndex = 3;
            this.tabLog.Text = "Log";
            this.tabLog.UseVisualStyleBackColor = true;
            this.tabLog.Name = "tabLog";
            this.tabLog.Controls.Add(this.txtLog);
            // 
            // tableDetails
            // 
            this.tableDetails.ColumnCount = 2;
            this.tableDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDetails.Location = new System.Drawing.Point(8, 8);
            this.tableDetails.RowCount = 9;
            this.tableDetails.Size = new System.Drawing.Size(718, 429);
            this.tableDetails.TabIndex = 0;
            this.tableDetails.Name = "tableDetails";
            this.tableDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableDetails.Controls.Add(this.lblCategory, 0, 0);
            this.tableDetails.Controls.Add(this.cboCategory, 1, 0);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableDetails.Controls.Add(this.lblVersion, 0, 1);
            this.tableDetails.Controls.Add(this.lblVersionValue, 1, 1);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableDetails.Controls.Add(this.lblAuthor, 0, 2);
            this.tableDetails.Controls.Add(this.lblAuthorValue, 1, 2);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableDetails.Controls.Add(this.lblInstalled, 0, 3);
            this.tableDetails.Controls.Add(this.lblInstalledValue, 1, 3);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableDetails.Controls.Add(this.lblArchive, 0, 4);
            this.tableDetails.Controls.Add(this.lblArchiveValue, 1, 4);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableDetails.Controls.Add(this.lblPlugins, 0, 5);
            this.tableDetails.Controls.Add(this.lblPluginsValue, 1, 5);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableDetails.Controls.Add(this.lblDescription, 0, 6);
            this.tableDetails.Controls.Add(this.txtDescription, 1, 6);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableDetails.Controls.Add(this.lblHelp, 0, 7);
            this.tableDetails.Controls.Add(this.txtHelp, 1, 7);
            this.tableDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableDetails.Controls.Add(this.lblNotes, 0, 8);
            this.tableDetails.Controls.Add(this.txtNotes, 1, 8);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblCategory.TabIndex = 0;
            this.lblCategory.Text = "Category";
            this.lblCategory.Name = "lblCategory";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "Version";
            this.lblVersion.Name = "lblVersion";
            // 
            // lblVersionValue
            // 
            this.lblVersionValue.AutoSize = true;
            this.lblVersionValue.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblVersionValue.TabIndex = 3;
            this.lblVersionValue.Text = "-";
            this.lblVersionValue.UseMnemonic = false;
            this.lblVersionValue.Name = "lblVersionValue";
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblAuthor.TabIndex = 4;
            this.lblAuthor.Text = "Author";
            this.lblAuthor.Name = "lblAuthor";
            // 
            // lblAuthorValue
            // 
            this.lblAuthorValue.AutoSize = true;
            this.lblAuthorValue.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblAuthorValue.TabIndex = 5;
            this.lblAuthorValue.Text = "-";
            this.lblAuthorValue.UseMnemonic = false;
            this.lblAuthorValue.Name = "lblAuthorValue";
            // 
            // lblInstalled
            // 
            this.lblInstalled.AutoSize = true;
            this.lblInstalled.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblInstalled.TabIndex = 6;
            this.lblInstalled.Text = "Installed";
            this.lblInstalled.Name = "lblInstalled";
            // 
            // lblInstalledValue
            // 
            this.lblInstalledValue.AutoSize = true;
            this.lblInstalledValue.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblInstalledValue.TabIndex = 7;
            this.lblInstalledValue.Text = "-";
            this.lblInstalledValue.UseMnemonic = false;
            this.lblInstalledValue.Name = "lblInstalledValue";
            // 
            // lblArchive
            // 
            this.lblArchive.AutoSize = true;
            this.lblArchive.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblArchive.TabIndex = 8;
            this.lblArchive.Text = "Archive";
            this.lblArchive.Name = "lblArchive";
            // 
            // lblArchiveValue
            // 
            this.lblArchiveValue.AutoSize = true;
            this.lblArchiveValue.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblArchiveValue.TabIndex = 9;
            this.lblArchiveValue.Text = "-";
            this.lblArchiveValue.UseMnemonic = false;
            this.lblArchiveValue.Name = "lblArchiveValue";
            // 
            // lblPlugins
            // 
            this.lblPlugins.AutoSize = true;
            this.lblPlugins.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblPlugins.TabIndex = 10;
            this.lblPlugins.Text = "Plugins";
            this.lblPlugins.Name = "lblPlugins";
            // 
            // lblPluginsValue
            // 
            this.lblPluginsValue.AutoSize = true;
            this.lblPluginsValue.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblPluginsValue.TabIndex = 11;
            this.lblPluginsValue.Text = "-";
            this.lblPluginsValue.UseMnemonic = false;
            this.lblPluginsValue.Name = "lblPluginsValue";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblDescription.TabIndex = 12;
            this.lblDescription.Text = "Description";
            this.lblDescription.Name = "lblDescription";
            // 
            // lblHelp
            // 
            this.lblHelp.AutoSize = true;
            this.lblHelp.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.TabIndex = 14;
            this.lblHelp.Text = "Notes";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblNotes.TabIndex = 16;
            this.lblNotes.Text = "My notes";
            this.lblNotes.Name = "lblNotes";
            // 
            // cboCategory
            // 
            this.cboCategory.Size = new System.Drawing.Size(230, 23);
            this.cboCategory.TabIndex = 1;
            this.cboCategory.MaxDropDownItems = 24;
            this.cboCategory.Name = "cboCategory";
            this.toolTip.SetToolTip(this.cboCategory, "Pick a category, or type a new one and press Enter");
            this.cboCategory.SelectionChangeCommitted += new System.EventHandler(this.cboCategory_SelectionChangeCommitted);
            this.cboCategory.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboCategory_KeyDown);
            this.cboCategory.Leave += new System.EventHandler(this.cboCategory_Leave);
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.Multiline = true;
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.TabIndex = 13;
            this.txtDescription.Name = "txtDescription";
            // 
            // txtHelp
            // 
            this.txtHelp.BackColor = System.Drawing.SystemColors.Window;
            this.txtHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHelp.Multiline = true;
            this.txtHelp.Name = "txtHelp";
            this.txtHelp.ReadOnly = true;
            this.txtHelp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHelp.TabIndex = 15;
            // 
            // txtNotes
            // 
            this.txtNotes.AcceptsReturn = true;
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.TabIndex = 17;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Leave += new System.EventHandler(this.txtNotes_Leave);
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.SystemColors.Window;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLog.TabIndex = 0;
            this.txtLog.WordWrap = false;
            this.txtLog.Name = "txtLog";
            // 
            // listFiles
            // 
            this.listFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listFiles.FullRowSelect = true;
            this.listFiles.OwnerDraw = true;
            this.listFiles.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listFiles.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.list_DrawItem);
            this.listFiles.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listFiles.Resize += new System.EventHandler(this.list_Resize);
            this.listFiles.Location = new System.Drawing.Point(8, 8);
            this.listFiles.Size = new System.Drawing.Size(718, 429);
            this.listFiles.TabIndex = 0;
            this.listFiles.UseCompatibleStateImageBehavior = false;
            this.listFiles.View = System.Windows.Forms.View.Details;
            this.listFiles.Name = "listFiles";
            this.listFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFile,
            this.colSize});
            // 
            // listConflicts
            // 
            this.listConflicts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listConflicts.FullRowSelect = true;
            this.listConflicts.OwnerDraw = true;
            this.listConflicts.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listConflicts.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.list_DrawItem);
            this.listConflicts.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listConflicts.Resize += new System.EventHandler(this.list_Resize);
            this.listConflicts.Location = new System.Drawing.Point(8, 8);
            this.listConflicts.Size = new System.Drawing.Size(718, 429);
            this.listConflicts.TabIndex = 0;
            this.listConflicts.UseCompatibleStateImageBehavior = false;
            this.listConflicts.View = System.Windows.Forms.View.Details;
            this.listConflicts.Name = "listConflicts";
            this.listConflicts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colConflictFile,
            this.colWinner,
            this.colLoser});
            // 
            // colFile
            // 
            this.colFile.Text = "File in the game folder";
            this.colFile.Width = 560;
            // 
            // colSize
            // 
            this.colSize.Text = "Size";
            this.colSize.Width = 110;
            this.colSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colConflictFile
            // 
            this.colConflictFile.Text = "File";
            this.colConflictFile.Width = 330;
            // 
            // colWinner
            // 
            this.colWinner.Text = "The game uses";
            this.colWinner.Width = 180;
            // 
            // colLoser
            // 
            this.colLoser.Text = "Covers up";
            this.colLoser.Width = 180;
            // 
            // contextMods
            // 
            this.contextMods.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNewPack,
            this.menuAddToPack,
            this.menuRemoveFromPack,
            this.menuTickMods,
            this.menuModsSeparator,
            this.menuDeleteMods});
            this.contextMods.Name = "contextMods";
            this.contextMods.ShowImageMargin = false;
            // 
            // menuNewPack
            // 
            this.menuNewPack.Name = "menuNewPack";
            this.menuNewPack.Text = "&New modpack...";
            this.menuNewPack.Click += new System.EventHandler(this.menuNewPack_Click);
            // 
            // menuAddToPack
            // 
            this.menuAddToPack.Name = "menuAddToPack";
            this.menuAddToPack.Text = "&Add to modpack";
            // 
            // menuRemoveFromPack
            // 
            this.menuRemoveFromPack.Name = "menuRemoveFromPack";
            this.menuRemoveFromPack.Text = "&Remove from modpack";
            // 
            // menuTickMods
            // 
            this.menuTickMods.Name = "menuTickMods";
            this.menuTickMods.Text = "&Tick for an update check";
            this.menuTickMods.Click += new System.EventHandler(this.menuTickMods_Click);
            // 
            // menuModsSeparator
            // 
            this.menuModsSeparator.Name = "menuModsSeparator";
            // 
            // menuDeleteMods
            // 
            this.menuDeleteMods.Name = "menuDeleteMods";
            this.menuDeleteMods.Text = "&Delete from mod folder...";
            this.menuDeleteMods.Click += new System.EventHandler(this.menuDeleteMods_Click);
            // 
            // contextPack
            // 
            this.contextPack.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPackInstall,
            this.menuPackUpdate,
            this.menuPackUninstall,
            this.menuPackSeparator,
            this.menuPackExport,
            this.menuPackRename,
            this.menuPackDelete});
            this.contextPack.Name = "contextPack";
            this.contextPack.ShowImageMargin = false;
            // 
            // menuPackInstall
            // 
            this.menuPackInstall.Name = "menuPackInstall";
            this.menuPackInstall.Text = "&Install all";
            this.menuPackInstall.Click += new System.EventHandler(this.btnInstall_Click);
            // 
            // menuPackUpdate
            // 
            this.menuPackUpdate.Name = "menuPackUpdate";
            this.menuPackUpdate.Text = "&Update all";
            this.menuPackUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // menuPackUninstall
            // 
            this.menuPackUninstall.Name = "menuPackUninstall";
            this.menuPackUninstall.Text = "U&ninstall all";
            this.menuPackUninstall.Click += new System.EventHandler(this.btnUninstall_Click);
            // 
            // menuPackSeparator
            // 
            this.menuPackSeparator.Name = "menuPackSeparator";
            // 
            // menuPackRename
            // 
            this.menuPackRename.Name = "menuPackRename";
            this.menuPackRename.Text = "&Rename...";
            this.menuPackRename.Click += new System.EventHandler(this.btnPackRename_Click);
            // 
            // menuPackDelete
            // 
            this.menuPackDelete.Name = "menuPackDelete";
            this.menuPackDelete.Text = "&Delete modpack...";
            this.menuPackDelete.Click += new System.EventHandler(this.btnPackDelete_Click);
            // 
            // tabPack
            // 
            this.tabPack.Controls.Add(this.tablePack);
            this.tabPack.Location = new System.Drawing.Point(4, 24);
            this.tabPack.Name = "tabPack";
            this.tabPack.Padding = new System.Windows.Forms.Padding(8);
            this.tabPack.Size = new System.Drawing.Size(734, 445);
            this.tabPack.TabIndex = 4;
            this.tabPack.Text = "Modpack";
            this.tabPack.UseVisualStyleBackColor = true;
            // 
            // tablePack
            // 
            this.tablePack.ColumnCount = 2;
            this.tablePack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tablePack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePack.Controls.Add(this.lblPackVersion, 0, 0);
            this.tablePack.Controls.Add(this.txtPackVersion, 1, 0);
            this.tablePack.Controls.Add(this.lblPackDescription, 0, 1);
            this.tablePack.Controls.Add(this.txtPackDescription, 1, 1);
            this.tablePack.Controls.Add(this.lblPackMods, 0, 2);
            this.tablePack.Controls.Add(this.listPack, 1, 2);
            this.tablePack.Controls.Add(this.pnlPackButtons, 1, 3);
            this.tablePack.Controls.Add(this.lblPackHistory, 0, 4);
            this.tablePack.Controls.Add(this.txtPackHistory, 1, 4);
            this.tablePack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePack.Location = new System.Drawing.Point(8, 8);
            this.tablePack.Name = "tablePack";
            this.tablePack.RowCount = 5;
            this.tablePack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tablePack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tablePack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablePack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tablePack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tablePack.Size = new System.Drawing.Size(718, 429);
            this.tablePack.TabIndex = 0;
            // 
            // lblPackVersion
            // 
            this.lblPackVersion.AutoSize = true;
            this.lblPackVersion.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblPackVersion.Name = "lblPackVersion";
            this.lblPackVersion.TabIndex = 0;
            this.lblPackVersion.Text = "Version";
            // 
            // txtPackVersion
            // 
            this.txtPackVersion.Name = "txtPackVersion";
            this.txtPackVersion.Size = new System.Drawing.Size(120, 23);
            this.txtPackVersion.TabIndex = 1;
            this.txtPackVersion.Leave += new System.EventHandler(this.PackDetails_Leave);
            // 
            // lblPackDescription
            // 
            this.lblPackDescription.AutoSize = true;
            this.lblPackDescription.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblPackDescription.Name = "lblPackDescription";
            this.lblPackDescription.TabIndex = 2;
            this.lblPackDescription.Text = "Description";
            // 
            // txtPackDescription
            // 
            this.txtPackDescription.AcceptsReturn = true;
            this.txtPackDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPackDescription.Multiline = true;
            this.txtPackDescription.Name = "txtPackDescription";
            this.txtPackDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPackDescription.TabIndex = 3;
            this.txtPackDescription.Leave += new System.EventHandler(this.PackDetails_Leave);
            // 
            // lblPackMods
            // 
            this.lblPackMods.AutoSize = true;
            this.lblPackMods.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblPackMods.Name = "lblPackMods";
            this.lblPackMods.TabIndex = 4;
            this.lblPackMods.Text = "Mods";
            // 
            // listPack
            // 
            this.listPack.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPackNumber,
            this.colPackMod,
            this.colPackVersion,
            this.colPackStatus});
            this.listPack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listPack.FullRowSelect = true;
            this.listPack.HideSelection = false;
            this.listPack.Name = "listPack";
            this.listPack.OwnerDraw = true;
            this.listPack.TabIndex = 5;
            this.listPack.UseCompatibleStateImageBehavior = false;
            this.listPack.View = System.Windows.Forms.View.Details;
            this.toolTip.SetToolTip(this.listPack, "Mods are installed from the top down. Double-click a mod to go to its details.");
            this.listPack.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listPack.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.list_DrawItem);
            this.listPack.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listPack.ItemActivate += new System.EventHandler(this.listPack_ItemActivate);
            this.listPack.SelectedIndexChanged += new System.EventHandler(this.listPack_SelectedIndexChanged);
            this.listPack.Resize += new System.EventHandler(this.list_Resize);
            // 
            // colPackNumber
            // 
            this.colPackNumber.Text = "ID";
            this.colPackNumber.Width = 40;
            // 
            // colPackMod
            // 
            this.colPackMod.Text = "Mod, in install order";
            this.colPackMod.Width = 270;
            // 
            // colPackVersion
            // 
            this.colPackVersion.Text = "Version";
            this.colPackVersion.Width = 90;
            // 
            // colPackStatus
            // 
            this.colPackStatus.Text = "Status";
            this.colPackStatus.Width = 220;
            // 
            // pnlPackButtons
            // 
            this.pnlPackButtons.AutoSize = true;
            this.pnlPackButtons.Controls.Add(this.btnPackUp);
            this.pnlPackButtons.Controls.Add(this.btnPackDown);
            this.pnlPackButtons.Controls.Add(this.btnPackRemove);
            this.pnlPackButtons.Controls.Add(this.btnPackRename);
            this.pnlPackButtons.Controls.Add(this.btnPackDelete);
            this.pnlPackButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPackButtons.Name = "pnlPackButtons";
            this.pnlPackButtons.TabIndex = 6;
            // 
            // btnPackUp
            // 
            this.btnPackUp.Location = new System.Drawing.Point(0, 0);
            this.btnPackUp.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnPackUp.Name = "btnPackUp";
            this.btnPackUp.Size = new System.Drawing.Size(84, 28);
            this.btnPackUp.TabIndex = 0;
            this.btnPackUp.Text = "Move up";
            this.btnPackUp.UseVisualStyleBackColor = true;
            this.btnPackUp.Click += new System.EventHandler(this.btnPackUp_Click);
            // 
            // btnPackDown
            // 
            this.btnPackDown.Location = new System.Drawing.Point(0, 0);
            this.btnPackDown.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnPackDown.Name = "btnPackDown";
            this.btnPackDown.Size = new System.Drawing.Size(90, 28);
            this.btnPackDown.TabIndex = 1;
            this.btnPackDown.Text = "Move down";
            this.btnPackDown.UseVisualStyleBackColor = true;
            this.btnPackDown.Click += new System.EventHandler(this.btnPackDown_Click);
            // 
            // btnPackRemove
            // 
            this.btnPackRemove.Location = new System.Drawing.Point(0, 0);
            this.btnPackRemove.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnPackRemove.Name = "btnPackRemove";
            this.btnPackRemove.Size = new System.Drawing.Size(128, 28);
            this.btnPackRemove.TabIndex = 2;
            this.btnPackRemove.Text = "Remove from pack";
            this.btnPackRemove.UseVisualStyleBackColor = true;
            this.btnPackRemove.Click += new System.EventHandler(this.btnPackRemove_Click);
            // 
            // btnPackRename
            // 
            this.btnPackRename.Location = new System.Drawing.Point(0, 0);
            this.btnPackRename.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnPackRename.Name = "btnPackRename";
            this.btnPackRename.Size = new System.Drawing.Size(84, 28);
            this.btnPackRename.TabIndex = 3;
            this.btnPackRename.Text = "Rename...";
            this.btnPackRename.UseVisualStyleBackColor = true;
            this.btnPackRename.Click += new System.EventHandler(this.btnPackRename_Click);
            // 
            // btnPackDelete
            // 
            this.btnPackDelete.Location = new System.Drawing.Point(0, 0);
            this.btnPackDelete.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnPackDelete.Name = "btnPackDelete";
            this.btnPackDelete.Size = new System.Drawing.Size(124, 28);
            this.btnPackDelete.TabIndex = 4;
            this.btnPackDelete.Text = "Delete modpack...";
            this.btnPackDelete.UseVisualStyleBackColor = true;
            this.btnPackDelete.Click += new System.EventHandler(this.btnPackDelete_Click);
            // 
            // lblPackHistory
            // 
            this.lblPackHistory.AutoSize = true;
            this.lblPackHistory.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblPackHistory.Name = "lblPackHistory";
            this.lblPackHistory.TabIndex = 7;
            this.lblPackHistory.Text = "History";
            // 
            // txtPackHistory
            // 
            this.txtPackHistory.BackColor = System.Drawing.SystemColors.Window;
            this.txtPackHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPackHistory.Multiline = true;
            this.txtPackHistory.Name = "txtPackHistory";
            this.txtPackHistory.ReadOnly = true;
            this.txtPackHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPackHistory.TabIndex = 8;
            // 
            // menuCategoriesSeparator
            // 
            this.menuCategoriesSeparator.Name = "menuCategoriesSeparator";
            // 
            // menuCategories
            // 
            this.menuCategories.Name = "menuCategories";
            this.menuCategories.Text = "&Categories...";
            this.menuCategories.Click += new System.EventHandler(this.menuCategories_Click);
            // 
            // menuHideEmpty
            // 
            this.menuHideEmpty.Name = "menuHideEmpty";
            this.menuHideEmpty.Text = "&Hide empty categories";
            this.menuHideEmpty.Click += new System.EventHandler(this.menuHideEmpty_Click);
            // 
            // menuResetCategories
            // 
            this.menuResetCategories.Name = "menuResetCategories";
            this.menuResetCategories.Text = "&Reset categories to default...";
            this.menuResetCategories.Click += new System.EventHandler(this.menuResetCategories_Click);
            // 
            // contextCategory
            // 
            this.contextCategory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCategoryRename,
            this.menuCategoryAdd,
            this.menuCategoryDelete,
            this.menuCategorySeparator,
            this.menuCategoryManage});
            this.contextCategory.Name = "contextCategory";
            this.contextCategory.ShowImageMargin = false;
            // 
            // menuCategoryRename
            // 
            this.menuCategoryRename.Name = "menuCategoryRename";
            this.menuCategoryRename.Text = "&Rename...";
            this.menuCategoryRename.Click += new System.EventHandler(this.menuCategoryRename_Click);
            // 
            // menuCategoryAdd
            // 
            this.menuCategoryAdd.Name = "menuCategoryAdd";
            this.menuCategoryAdd.Text = "&Add sub-category...";
            this.menuCategoryAdd.Click += new System.EventHandler(this.menuCategoryAdd_Click);
            // 
            // menuCategoryDelete
            // 
            this.menuCategoryDelete.Name = "menuCategoryDelete";
            this.menuCategoryDelete.Text = "&Delete...";
            this.menuCategoryDelete.Click += new System.EventHandler(this.menuCategoryDelete_Click);
            // 
            // menuCategorySeparator
            // 
            this.menuCategorySeparator.Name = "menuCategorySeparator";
            // 
            // menuCategoryManage
            // 
            this.menuCategoryManage.Name = "menuCategoryManage";
            this.menuCategoryManage.Text = "&All categories...";
            this.menuCategoryManage.Click += new System.EventHandler(this.menuCategories_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAbout});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Text = "&Help";
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Text = "&About...";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // menuModpackFolder
            // 
            this.menuModpackFolder.Name = "menuModpackFolder";
            this.menuModpackFolder.Text = "Mod&pack folder...";
            this.menuModpackFolder.Click += new System.EventHandler(this.menuModpackFolder_Click);
            // 
            // menuModpack
            // 
            this.menuModpack.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuImportPack,
            this.menuExportPack});
            this.menuModpack.Name = "menuModpack";
            this.menuModpack.Text = "Mod&pack";
            this.menuModpack.DropDownOpening += new System.EventHandler(this.menuModpack_DropDownOpening);
            // 
            // menuImportPack
            // 
            this.menuImportPack.Name = "menuImportPack";
            this.menuImportPack.Text = "&Import modpack...";
            this.menuImportPack.Click += new System.EventHandler(this.menuImportPack_Click);
            // 
            // menuExportPack
            // 
            this.menuExportPack.Name = "menuExportPack";
            this.menuExportPack.Text = "&Export modpack...";
            this.menuExportPack.Click += new System.EventHandler(this.menuExportPack_Click);
            // 
            // menuPackExport
            // 
            this.menuPackExport.Name = "menuPackExport";
            this.menuPackExport.Text = "&Export...";
            this.menuPackExport.Click += new System.EventHandler(this.menuExportPack_Click);
            // 
            // pnlLaunch
            // 
            this.pnlLaunch.Controls.Add(this.btnPlayF4se);
            this.pnlLaunch.Controls.Add(this.btnPlay);
            this.pnlLaunch.Controls.Add(this.btnOrder);
            this.pnlLaunch.Controls.Add(this.lnkAccount);
            this.pnlLaunch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLaunch.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlLaunch.Location = new System.Drawing.Point(0, 24);
            this.pnlLaunch.Name = "pnlLaunch";
            this.pnlLaunch.Padding = new System.Windows.Forms.Padding(0, 6, 8, 5);
            this.pnlLaunch.Size = new System.Drawing.Size(1084, 54);
            this.pnlLaunch.TabIndex = 3;
            this.pnlLaunch.WrapContents = false;
            // 
            // lnkAccount
            // 
            this.lnkAccount.AutoSize = true;
            this.lnkAccount.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkAccount.Margin = new System.Windows.Forms.Padding(8, 13, 20, 0);
            this.lnkAccount.Name = "lnkAccount";
            this.lnkAccount.TabIndex = 3;
            this.lnkAccount.TabStop = true;
            this.lnkAccount.Text = "Nexus: not connected";
            this.lnkAccount.UseMnemonic = false;
            this.lnkAccount.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkAccount_LinkClicked);
            // 
            // btnOrder
            // 
            this.btnOrder.Size = new System.Drawing.Size(210, 42);
            this.btnOrder.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.TabIndex = 2;
            this.btnOrder.Text = "Check load order";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Visible = false;
            this.toolTip.SetToolTip(this.btnOrder, "Opens Workbench > Load order, where you can check it and change it");
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.Size = new System.Drawing.Size(150, 42);
            this.btnPlay.Enabled = false;
            this.btnPlay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPlay.Margin = new System.Windows.Forms.Padding(0);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "Fallout 4";
            this.btnPlay.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPlay.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnPlay, "Start Fallout4.exe");
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnPlayF4se
            // 
            this.btnPlayF4se.Size = new System.Drawing.Size(150, 42);
            this.btnPlayF4se.Enabled = false;
            this.btnPlayF4se.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPlayF4se.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnPlayF4se.Name = "btnPlayF4se";
            this.btnPlayF4se.TabIndex = 1;
            this.btnPlayF4se.Text = "F4SE";
            this.btnPlayF4se.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPlayF4se.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnPlayF4se, "Start the game with the Fallout 4 Script Extender");
            this.btnPlayF4se.Click += new System.EventHandler(this.btnPlayF4se_Click);
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblEmpty.Location = new System.Drawing.Point(0, 8);
            this.lblEmpty.Size = new System.Drawing.Size(742, 619);
            this.lblEmpty.TabIndex = 1;
            this.lblEmpty.Text = "Choose a mod on the left to see its details.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Name = "lblEmpty";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 731);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlLaunch);
            this.Controls.Add(this.statusMain);
            this.Controls.Add(this.menuMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuMain;
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ModTether";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.statusMain.ResumeLayout(false);
            this.statusMain.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel1.PerformLayout();
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlMod.ResumeLayout(false);
            this.pnlMod.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.tabsMod.ResumeLayout(false);
            this.tabsMod.PerformLayout();
            this.tabDetails.ResumeLayout(false);
            this.tabDetails.PerformLayout();
            this.tabFiles.ResumeLayout(false);
            this.tabFiles.PerformLayout();
            this.tabConflicts.ResumeLayout(false);
            this.tabConflicts.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.tabLog.PerformLayout();
            this.tableDetails.ResumeLayout(false);
            this.tableDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ImageList iconsMods;
        private System.Windows.Forms.ImageList iconsTicks;
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuRefresh;
        private System.Windows.Forms.ToolStripMenuItem menuFindInstalled;
        private System.Windows.Forms.ToolStripMenuItem menuOpenModFolder;
        private System.Windows.Forms.ToolStripMenuItem menuOpenGameFolder;
        private System.Windows.Forms.ToolStripMenuItem menuShowConfig;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuSettings;
        private System.Windows.Forms.ToolStripMenuItem menuModFolder;
        private System.Windows.Forms.ToolStripMenuItem menuSteamFolder;
        private System.Windows.Forms.ToolStripMenuItem menuSevenZip;
        private System.Windows.Forms.ToolStripMenuItem menuDetect;
        private System.Windows.Forms.ToolStripMenuItem menuNexus;
        private System.Windows.Forms.ToolStripMenuItem menuLooseFiles;
        private System.Windows.Forms.ToolStripMenuItem menuTinker;
        private System.Windows.Forms.ToolStripMenuItem menuWorkbench;
        private System.Windows.Forms.ToolStripMenuItem menuRigs;
        private System.Windows.Forms.ToolStripMenuItem menuStrongbox;
        private System.Windows.Forms.ToolStripMenuItem menuLoadOrder;
        private System.Windows.Forms.ToolStripMenuItem menuWorkshop;
        private System.Windows.Forms.ToolStripMenuItem menuTradingPost;
        private System.Windows.Forms.ToolStripMenuItem menuFlashback;
        private System.Windows.Forms.ToolStripMenuItem menuTheme;
        private System.Windows.Forms.ToolStripMenuItem menuThemeScrapyard;
        private System.Windows.Forms.ToolStripMenuItem menuThemeBlue;
        private System.Windows.Forms.ToolStripMenuItem menuThemeLight;
        private System.Windows.Forms.ToolStripMenuItem menuThemeDark;
        private System.Windows.Forms.ToolStripSeparator menuThemeSeparator;
        private System.Windows.Forms.ToolStripSeparator menuThemeImportSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuThemeImport;
        private System.Windows.Forms.ToolStripMenuItem menuThemeRemove;
        private System.Windows.Forms.ToolStripSeparator menuFileSeparator1;
        private System.Windows.Forms.ToolStripSeparator menuFileSeparator2;
        private System.Windows.Forms.ToolStripSeparator menuSettingsSeparator;
        private System.Windows.Forms.StatusStrip statusMain;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblDownloads;
        private System.Windows.Forms.ToolStripProgressBar progressMain;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.TreeView treeMods;
        private System.Windows.Forms.TableLayoutPanel pnlFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private ModTether.Forms.ThemedComboBox cboShow;
        private System.Windows.Forms.Button btnFindInstalled;
        private System.Windows.Forms.TableLayoutPanel pnlNexus;
        private System.Windows.Forms.Label lblNexus;
        private System.Windows.Forms.Button btnNexus;
        private System.Windows.Forms.Button btnTickAll;
        private System.Windows.Forms.Panel pnlMod;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblWarnings;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnInstall;
        private System.Windows.Forms.Button btnUninstall;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.LinkLabel lnkNexus;
        private System.Windows.Forms.Label lblNexusUse;
        private ModTether.Forms.ThemedTabControl tabsMod;
        private System.Windows.Forms.TabPage tabDetails;
        private System.Windows.Forms.TabPage tabFiles;
        private System.Windows.Forms.TabPage tabConflicts;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.TableLayoutPanel tableDetails;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblVersionValue;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblAuthorValue;
        private System.Windows.Forms.Label lblInstalled;
        private System.Windows.Forms.Label lblInstalledValue;
        private System.Windows.Forms.Label lblArchive;
        private System.Windows.Forms.Label lblArchiveValue;
        private System.Windows.Forms.Label lblPlugins;
        private System.Windows.Forms.Label lblPluginsValue;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Label lblNotes;
        private ModTether.Forms.ThemedComboBox cboCategory;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtHelp;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.ListView listFiles;
        private System.Windows.Forms.ListView listConflicts;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.ColumnHeader colConflictFile;
        private System.Windows.Forms.ColumnHeader colWinner;
        private System.Windows.Forms.ColumnHeader colLoser;
        private System.Windows.Forms.ContextMenuStrip contextMods;
        private System.Windows.Forms.ToolStripMenuItem menuNewPack;
        private System.Windows.Forms.ToolStripMenuItem menuAddToPack;
        private System.Windows.Forms.ToolStripMenuItem menuRemoveFromPack;
        private System.Windows.Forms.ToolStripSeparator menuModsSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuDeleteMods;
        private System.Windows.Forms.ToolStripMenuItem menuTickMods;
        private System.Windows.Forms.ContextMenuStrip contextPack;
        private System.Windows.Forms.ToolStripMenuItem menuPackInstall;
        private System.Windows.Forms.ToolStripMenuItem menuPackUpdate;
        private System.Windows.Forms.ToolStripMenuItem menuPackUninstall;
        private System.Windows.Forms.ToolStripSeparator menuPackSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuPackRename;
        private System.Windows.Forms.ToolStripMenuItem menuPackDelete;
        private System.Windows.Forms.TabPage tabPack;
        private System.Windows.Forms.TableLayoutPanel tablePack;
        private System.Windows.Forms.Label lblPackVersion;
        private System.Windows.Forms.TextBox txtPackVersion;
        private System.Windows.Forms.Label lblPackDescription;
        private System.Windows.Forms.TextBox txtPackDescription;
        private System.Windows.Forms.Label lblPackMods;
        private System.Windows.Forms.ListView listPack;
        private System.Windows.Forms.ColumnHeader colPackNumber;
        private System.Windows.Forms.ColumnHeader colPackMod;
        private System.Windows.Forms.ColumnHeader colPackVersion;
        private System.Windows.Forms.ColumnHeader colPackStatus;
        private System.Windows.Forms.FlowLayoutPanel pnlPackButtons;
        private System.Windows.Forms.Button btnPackUp;
        private System.Windows.Forms.Button btnPackDown;
        private System.Windows.Forms.Button btnPackRemove;
        private System.Windows.Forms.Button btnPackRename;
        private System.Windows.Forms.Button btnPackDelete;
        private System.Windows.Forms.Label lblPackHistory;
        private System.Windows.Forms.TextBox txtPackHistory;
        private System.Windows.Forms.ToolStripSeparator menuCategoriesSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuCategories;
        private System.Windows.Forms.ToolStripMenuItem menuHideEmpty;
        private System.Windows.Forms.ToolStripMenuItem menuResetCategories;
        private System.Windows.Forms.ContextMenuStrip contextCategory;
        private System.Windows.Forms.ToolStripMenuItem menuCategoryRename;
        private System.Windows.Forms.ToolStripMenuItem menuCategoryAdd;
        private System.Windows.Forms.ToolStripMenuItem menuCategoryDelete;
        private System.Windows.Forms.ToolStripSeparator menuCategorySeparator;
        private System.Windows.Forms.ToolStripMenuItem menuCategoryManage;
        private System.Windows.Forms.ToolStripMenuItem menuModpackFolder;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.ToolStripMenuItem menuModpack;
        private System.Windows.Forms.ToolStripMenuItem menuImportPack;
        private System.Windows.Forms.ToolStripMenuItem menuExportPack;
        private System.Windows.Forms.ToolStripMenuItem menuPackExport;
        private System.Windows.Forms.FlowLayoutPanel pnlLaunch;
        private System.Windows.Forms.LinkLabel lnkAccount;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnPlayF4se;
        private System.Windows.Forms.Label lblEmpty;
    }
}
