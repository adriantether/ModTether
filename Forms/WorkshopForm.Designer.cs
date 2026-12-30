namespace ModTether.Forms
{
    partial class WorkshopForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.tabsWorkshop = new ModTether.Forms.ThemedTabControl();
            this.tabProjects = new System.Windows.Forms.TabPage();
            this.tabTools = new System.Windows.Forms.TabPage();
            this.listProjects = new System.Windows.Forms.ListView();
            this.colProject = new System.Windows.Forms.ColumnHeader();
            this.colInGame = new System.Windows.Forms.ColumnHeader();
            this.colFor = new System.Windows.Forms.ColumnHeader();
            this.colFrom = new System.Windows.Forms.ColumnHeader();
            this.colChanged = new System.Windows.Forms.ColumnHeader();
            this.lblNoProjects = new System.Windows.Forms.Label();
            this.lblProject = new System.Windows.Forms.Label();
            this.pnlProjects = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnLook = new System.Windows.Forms.Button();
            this.btnEasy = new System.Windows.Forms.Button();
            this.btnCreatures = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnTakeOut = new System.Windows.Forms.Button();
            this.btnPack = new System.Windows.Forms.Button();
            this.btnOpenProject = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnProjectFolder = new System.Windows.Forms.Button();
            this.listTools = new System.Windows.Forms.ListView();
            this.colTool = new System.Windows.Forms.ColumnHeader();
            this.colPurpose = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.colFound = new System.Windows.Forms.ColumnHeader();
            this.lblNotice = new System.Windows.Forms.Label();
            this.lblTool = new System.Windows.Forms.Label();
            this.pnlTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOpenTool = new System.Windows.Forms.Button();
            this.btnGet = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnChoose = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnGuide = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.tabsWorkshop.SuspendLayout();
            this.tabProjects.SuspendLayout();
            this.tabTools.SuspendLayout();
            this.pnlProjects.SuspendLayout();
            this.pnlTools.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(742, 66);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Resize += new System.EventHandler(this.pnlHeader_Resize);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblAbout);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Size = new System.Drawing.Size(718, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Workshop";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(716, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "Make your own mods, or change a copy of somebody else's";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // tabsWorkshop
            // 
            this.tabsWorkshop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsWorkshop.Size = new System.Drawing.Size(742, 562);
            this.tabsWorkshop.TabIndex = 1;
            this.tabsWorkshop.SelectedIndexChanged += new System.EventHandler(this.tabsWorkshop_SelectedIndexChanged);
            this.tabsWorkshop.Controls.Add(this.tabProjects);
            this.tabsWorkshop.Controls.Add(this.tabTools);
            this.tabsWorkshop.Name = "tabsWorkshop";
            // 
            // tabProjects
            // 
            this.tabProjects.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tabProjects.Size = new System.Drawing.Size(734, 534);
            this.tabProjects.TabIndex = 0;
            this.tabProjects.Text = "My projects";
            this.tabProjects.UseVisualStyleBackColor = true;
            this.tabProjects.Controls.Add(this.listProjects);
            this.tabProjects.Controls.Add(this.lblNoProjects);
            this.tabProjects.Controls.Add(this.lblProject);
            this.tabProjects.Controls.Add(this.pnlProjects);
            this.tabProjects.Name = "tabProjects";
            // 
            // tabTools
            // 
            this.tabTools.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tabTools.Size = new System.Drawing.Size(734, 534);
            this.tabTools.TabIndex = 1;
            this.tabTools.Text = "Tools";
            this.tabTools.UseVisualStyleBackColor = true;
            this.tabTools.Controls.Add(this.listTools);
            this.tabTools.Controls.Add(this.lblNotice);
            this.tabTools.Controls.Add(this.lblTool);
            this.tabTools.Controls.Add(this.pnlTools);
            this.tabTools.Name = "tabTools";
            // 
            // listProjects
            // 
            this.listProjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listProjects.Size = new System.Drawing.Size(726, 360);
            this.listProjects.TabIndex = 1;
            this.listProjects.FullRowSelect = true;
            this.listProjects.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listProjects.HideSelection = false;
            this.listProjects.MultiSelect = false;
            this.listProjects.OwnerDraw = true;
            this.listProjects.ShowItemToolTips = true;
            this.listProjects.UseCompatibleStateImageBehavior = false;
            this.listProjects.View = System.Windows.Forms.View.Details;
            this.listProjects.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listProjects.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listProjects.SelectedIndexChanged += new System.EventHandler(this.listProjects_SelectedIndexChanged);
            this.listProjects.ItemActivate += new System.EventHandler(this.listProjects_ItemActivate);
            this.listProjects.Resize += new System.EventHandler(this.list_Resize);
            this.listProjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colProject,
            this.colInGame,
            this.colFor,
            this.colFrom,
            this.colChanged});
            this.listProjects.Name = "listProjects";
            // 
            // colProject
            // 
            this.colProject.Text = "Project";
            this.colProject.Width = 200;
            // 
            // colInGame
            // 
            this.colInGame.Text = "In the game";
            this.colInGame.Width = 95;
            // 
            // colFor
            // 
            this.colFor.Text = "Made for";
            this.colFor.Width = 150;
            // 
            // colFrom
            // 
            this.colFrom.Text = "Started from";
            this.colFrom.Width = 160;
            // 
            // colChanged
            // 
            this.colChanged.Text = "Last changed";
            this.colChanged.Width = 140;
            // 
            // lblNoProjects
            // 
            this.lblNoProjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoProjects.Size = new System.Drawing.Size(718, 360);
            this.lblNoProjects.TabIndex = 2;
            this.lblNoProjects.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblNoProjects.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoProjects.UseMnemonic = false;
            this.lblNoProjects.Visible = false;
            this.lblNoProjects.Name = "lblNoProjects";
            // 
            // lblProject
            // 
            this.lblProject.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblProject.Size = new System.Drawing.Size(718, 76);
            this.lblProject.TabIndex = 3;
            this.lblProject.Padding = new System.Windows.Forms.Padding(2, 8, 2, 0);
            this.lblProject.AutoEllipsis = true;
            this.lblProject.UseMnemonic = false;
            this.lblProject.Name = "lblProject";
            // 
            // pnlProjects
            // 
            this.pnlProjects.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProjects.Size = new System.Drawing.Size(718, 44);
            this.pnlProjects.TabIndex = 0;
            this.pnlProjects.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlProjects.AutoSize = true;
            this.pnlProjects.Controls.Add(this.btnNew);
            this.pnlProjects.Controls.Add(this.btnLook);
            this.pnlProjects.Controls.Add(this.btnEasy);
            this.pnlProjects.Controls.Add(this.btnCreatures);
            this.pnlProjects.Controls.Add(this.btnTest);
            this.pnlProjects.Controls.Add(this.btnTakeOut);
            this.pnlProjects.Controls.Add(this.btnPack);
            this.pnlProjects.Controls.Add(this.btnOpenProject);
            this.pnlProjects.Controls.Add(this.btnDetails);
            this.pnlProjects.Controls.Add(this.btnDelete);
            this.pnlProjects.Controls.Add(this.btnProjectFolder);
            this.pnlProjects.Controls.Add(this.btnGuide);
            this.pnlProjects.Name = "pnlProjects";
            // 
            // btnNew
            // 
            this.btnNew.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnNew.Size = new System.Drawing.Size(130, 32);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "New project...";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.toolTip.SetToolTip(this.btnNew, "Makes a folder for a new mod. Start from nothing, or from a copy of a mod you have. Nothing goes in the game yet.");
            this.btnNew.Name = "btnNew";
            // 
            // btnLook
            // 
            this.btnLook.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnLook.Size = new System.Drawing.Size(120, 32);
            this.btnLook.TabIndex = 1;
            this.btnLook.Text = "Look inside...";
            this.btnLook.UseVisualStyleBackColor = true;
            this.btnLook.Click += new System.EventHandler(this.btnLook_Click);
            this.toolTip.SetToolTip(this.btnLook, "Shows the files in this project. This is where you add files, see what each one is, and open them to change them.");
            this.btnLook.Name = "btnLook";
            // 
            // btnEasy
            // 
            this.btnEasy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnEasy.Size = new System.Drawing.Size(120, 32);
            this.btnEasy.TabIndex = 1;
            this.btnEasy.Text = "Easy edits...";
            this.btnEasy.UseVisualStyleBackColor = true;
            this.btnEasy.Click += new System.EventHandler(this.btnEasy_Click);
            this.toolTip.SetToolTip(this.btnEasy, "Changes weapons, armour and clothing in plain boxes, or makes new ones of your own from them.");
            this.btnEasy.Name = "btnEasy";
            // 
            // btnCreatures
            // 
            this.btnCreatures.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCreatures.Size = new System.Drawing.Size(110, 32);
            this.btnCreatures.TabIndex = 1;
            this.btnCreatures.Text = "Creatures...";
            this.btnCreatures.UseVisualStyleBackColor = true;
            this.btnCreatures.Click += new System.EventHandler(this.btnCreatures_Click);
            this.toolTip.SetToolTip(this.btnCreatures, "Changes the health, damage, level and colours of the game's creatures, or makes new ones of your own from them.");
            this.btnCreatures.Name = "btnCreatures";
            // 
            // btnTest
            // 
            this.btnTest.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnTest.Size = new System.Drawing.Size(140, 32);
            this.btnTest.TabIndex = 2;
            this.btnTest.Text = "Put in the game";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            this.toolTip.SetToolTip(this.btnTest, "Copies your files into the game so that you can try them. It's easy to take them out again, and your other mods stay as they are.");
            this.btnTest.Name = "btnTest";
            // 
            // btnTakeOut
            // 
            this.btnTakeOut.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnTakeOut.Size = new System.Drawing.Size(150, 32);
            this.btnTakeOut.TabIndex = 3;
            this.btnTakeOut.Text = "Take out of the game";
            this.btnTakeOut.UseVisualStyleBackColor = true;
            this.btnTakeOut.Click += new System.EventHandler(this.btnTakeOut_Click);
            this.toolTip.SetToolTip(this.btnTakeOut, "Takes your files out and puts back what was there before. If you changed anything in the game's folder, it asks what to bring back to the project.");
            this.btnTakeOut.Name = "btnTakeOut";
            // 
            // btnPack
            // 
            this.btnPack.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnPack.Size = new System.Drawing.Size(120, 32);
            this.btnPack.TabIndex = 4;
            this.btnPack.Text = "Pack it up...";
            this.btnPack.UseVisualStyleBackColor = true;
            this.btnPack.Click += new System.EventHandler(this.btnPack_Click);
            this.toolTip.SetToolTip(this.btnPack, "Makes one file of your finished mod. It goes in your mod list to install like any other, and it's the file to share.");
            this.btnPack.Name = "btnPack";
            // 
            // btnOpenProject
            // 
            this.btnOpenProject.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnOpenProject.Size = new System.Drawing.Size(110, 32);
            this.btnOpenProject.TabIndex = 5;
            this.btnOpenProject.Text = "Open folder";
            this.btnOpenProject.UseVisualStyleBackColor = true;
            this.btnOpenProject.Click += new System.EventHandler(this.btnOpenProject_Click);
            this.toolTip.SetToolTip(this.btnOpenProject, "Opens this project's folder in Windows, to add your own files or make a copy of your work.");
            this.btnOpenProject.Name = "btnOpenProject";
            // 
            // btnDetails
            // 
            this.btnDetails.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDetails.Size = new System.Drawing.Size(100, 32);
            this.btnDetails.TabIndex = 6;
            this.btnDetails.Text = "Details...";
            this.btnDetails.UseVisualStyleBackColor = true;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            this.toolTip.SetToolTip(this.btnDetails, "Changes the name, version, author and description. Those go in the readme when you pack it up.");
            this.btnDetails.Name = "btnDetails";
            // 
            // btnDelete
            // 
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete...";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.toolTip.SetToolTip(this.btnDelete, "Sends this project's folder to the Recycle Bin, after asking. Mods you packed from it stay in your mod list.");
            this.btnDelete.Name = "btnDelete";
            // 
            // btnProjectFolder
            // 
            this.btnProjectFolder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnProjectFolder.Size = new System.Drawing.Size(160, 32);
            this.btnProjectFolder.TabIndex = 8;
            this.btnProjectFolder.Text = "Where they're kept...";
            this.btnProjectFolder.UseVisualStyleBackColor = true;
            this.btnProjectFolder.Click += new System.EventHandler(this.btnProjectFolder_Click);
            this.toolTip.SetToolTip(this.btnProjectFolder, "Chooses the folder on your PC for new projects. The ones you have stay where they are.");
            this.btnProjectFolder.Name = "btnProjectFolder";
            // 
            // listTools
            // 
            this.listTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listTools.Size = new System.Drawing.Size(726, 360);
            this.listTools.TabIndex = 2;
            this.listTools.FullRowSelect = true;
            this.listTools.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listTools.HideSelection = false;
            this.listTools.MultiSelect = false;
            this.listTools.OwnerDraw = true;
            this.listTools.ShowItemToolTips = true;
            this.listTools.UseCompatibleStateImageBehavior = false;
            this.listTools.View = System.Windows.Forms.View.Details;
            this.listTools.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listTools.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listTools.SelectedIndexChanged += new System.EventHandler(this.listTools_SelectedIndexChanged);
            this.listTools.ItemActivate += new System.EventHandler(this.listTools_ItemActivate);
            this.listTools.Resize += new System.EventHandler(this.list_Resize);
            this.listTools.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTool,
            this.colPurpose,
            this.colKind,
            this.colFound});
            this.listTools.Name = "listTools";
            // 
            // colTool
            // 
            this.colTool.Text = "Tool";
            this.colTool.Width = 210;
            // 
            // colPurpose
            // 
            this.colPurpose.Text = "What it's for";
            this.colPurpose.Width = 300;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 130;
            // 
            // colFound
            // 
            this.colFound.Text = "On this PC";
            this.colFound.Width = 90;
            // 
            // lblNotice
            // 
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Size = new System.Drawing.Size(16, 27);
            this.lblNotice.TabIndex = 1;
            this.lblNotice.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblNotice.AutoSize = true;
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Visible = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // lblTool
            // 
            this.lblTool.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTool.Size = new System.Drawing.Size(718, 92);
            this.lblTool.TabIndex = 3;
            this.lblTool.Padding = new System.Windows.Forms.Padding(2, 8, 2, 0);
            this.lblTool.AutoEllipsis = true;
            this.lblTool.UseMnemonic = false;
            this.lblTool.Name = "lblTool";
            // 
            // pnlTools
            // 
            this.pnlTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTools.Size = new System.Drawing.Size(718, 44);
            this.pnlTools.TabIndex = 0;
            this.pnlTools.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlTools.AutoSize = true;
            this.pnlTools.Controls.Add(this.btnOpenTool);
            this.pnlTools.Controls.Add(this.btnGet);
            this.pnlTools.Controls.Add(this.btnShow);
            this.pnlTools.Controls.Add(this.btnChoose);
            this.pnlTools.Controls.Add(this.btnSearch);
            this.pnlTools.Name = "pnlTools";
            // 
            // btnOpenTool
            // 
            this.btnOpenTool.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnOpenTool.Size = new System.Drawing.Size(110, 32);
            this.btnOpenTool.TabIndex = 0;
            this.btnOpenTool.Text = "Open";
            this.btnOpenTool.UseVisualStyleBackColor = true;
            this.btnOpenTool.Click += new System.EventHandler(this.btnOpenTool_Click);
            this.toolTip.SetToolTip(this.btnOpenTool, "Starts the selected program.");
            this.btnOpenTool.Name = "btnOpenTool";
            // 
            // btnGet
            // 
            this.btnGet.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnGet.Size = new System.Drawing.Size(110, 32);
            this.btnGet.TabIndex = 1;
            this.btnGet.Text = "Get it";
            this.btnGet.UseVisualStyleBackColor = true;
            this.btnGet.Click += new System.EventHandler(this.btnGet_Click);
            this.toolTip.SetToolTip(this.btnGet, "Opens this program's own web page, where you can read about it and download it. ModTether finds it once it's installed.");
            this.btnGet.Name = "btnGet";
            // 
            // btnShow
            // 
            this.btnShow.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnShow.Size = new System.Drawing.Size(130, 32);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Show in folder";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            this.toolTip.SetToolTip(this.btnShow, "Opens the folder on your PC where this program is.");
            this.btnShow.Name = "btnShow";
            // 
            // btnChoose
            // 
            this.btnChoose.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnChoose.Size = new System.Drawing.Size(130, 32);
            this.btnChoose.TabIndex = 3;
            this.btnChoose.Text = "I have it here...";
            this.btnChoose.UseVisualStyleBackColor = true;
            this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
            this.toolTip.SetToolTip(this.btnChoose, "For a program you have already, but that wasn't found. Show ModTether where its file is.");
            this.btnChoose.Name = "btnChoose";
            // 
            // btnSearch
            // 
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnSearch.Size = new System.Drawing.Size(150, 32);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search a folder...";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.toolTip.SetToolTip(this.btnSearch, "Choose a folder, and ModTether looks through it for any programs on this list that it hasn't found yet.");
            this.btnSearch.Name = "btnSearch";
            // 
            // btnGuide
            // 
            this.btnGuide.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnGuide.Size = new System.Drawing.Size(120, 32);
            this.btnGuide.TabIndex = 9;
            this.btnGuide.Text = "How it works...";
            this.btnGuide.UseVisualStyleBackColor = true;
            this.btnGuide.Click += new System.EventHandler(this.btnGuide_Click);
            this.toolTip.SetToolTip(this.btnGuide, "Explains this in plain words: the steps, which file to change, and what to try if you can't see your change.");
            this.btnGuide.Name = "btnGuide";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(742, 42);
            this.lblOff.TabIndex = 89;
            this.lblOff.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblOff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOff.AutoEllipsis = true;
            this.lblOff.UseMnemonic = false;
            this.lblOff.Name = "lblOff";
            // 
            // lblHelp
            // 
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHelp.Size = new System.Drawing.Size(742, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.AutoEllipsis = true;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // WorkshopForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 628);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Workshop";
            this.Controls.Add(this.tabsWorkshop);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.pnlHeader);
            this.Name = "WorkshopForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabsWorkshop.ResumeLayout(false);
            this.tabsWorkshop.PerformLayout();
            this.tabProjects.ResumeLayout(false);
            this.tabProjects.PerformLayout();
            this.tabTools.ResumeLayout(false);
            this.tabTools.PerformLayout();
            this.pnlProjects.ResumeLayout(false);
            this.pnlProjects.PerformLayout();
            this.pnlTools.ResumeLayout(false);
            this.pnlTools.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnGuide;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Label lblAbout;
        private ModTether.Forms.ThemedTabControl tabsWorkshop;
        private System.Windows.Forms.TabPage tabProjects;
        private System.Windows.Forms.TabPage tabTools;
        private System.Windows.Forms.ListView listProjects;
        private System.Windows.Forms.ColumnHeader colProject;
        private System.Windows.Forms.ColumnHeader colInGame;
        private System.Windows.Forms.ColumnHeader colFor;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.ColumnHeader colChanged;
        private System.Windows.Forms.Label lblNoProjects;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.FlowLayoutPanel pnlProjects;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnLook;
        private System.Windows.Forms.Button btnEasy;
        private System.Windows.Forms.Button btnCreatures;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnTakeOut;
        private System.Windows.Forms.Button btnPack;
        private System.Windows.Forms.Button btnOpenProject;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnProjectFolder;
        private System.Windows.Forms.ListView listTools;
        private System.Windows.Forms.ColumnHeader colTool;
        private System.Windows.Forms.ColumnHeader colPurpose;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colFound;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Label lblTool;
        private System.Windows.Forms.FlowLayoutPanel pnlTools;
        private System.Windows.Forms.Button btnOpenTool;
        private System.Windows.Forms.Button btnGet;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnChoose;
        private System.Windows.Forms.Button btnSearch;
    }
}
