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
            this.colFrom = new System.Windows.Forms.ColumnHeader();
            this.colChanged = new System.Windows.Forms.ColumnHeader();
            this.lblNoProjects = new System.Windows.Forms.Label();
            this.lblProject = new System.Windows.Forms.Label();
            this.pnlProjects = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnLook = new System.Windows.Forms.Button();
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
            // colFrom
            // 
            this.colFrom.Text = "Started from";
            this.colFrom.Width = 200;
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
            this.lblProject.Size = new System.Drawing.Size(718, 92);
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
            this.pnlProjects.Controls.Add(this.btnTest);
            this.pnlProjects.Controls.Add(this.btnTakeOut);
            this.pnlProjects.Controls.Add(this.btnPack);
            this.pnlProjects.Controls.Add(this.btnOpenProject);
            this.pnlProjects.Controls.Add(this.btnDetails);
            this.pnlProjects.Controls.Add(this.btnDelete);
            this.pnlProjects.Controls.Add(this.btnProjectFolder);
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
            this.toolTip.SetToolTip(this.btnNew, "Starts a new mod, from nothing or from a copy of one you have");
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
            this.toolTip.SetToolTip(this.btnLook, "Lists the project's files, and opens them in the right tools");
            this.btnLook.Name = "btnLook";
            // 
            // btnTest
            // 
            this.btnTest.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnTest.Size = new System.Drawing.Size(140, 32);
            this.btnTest.TabIndex = 2;
            this.btnTest.Text = "Put in the game";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            this.toolTip.SetToolTip(this.btnTest, "Installs the project like any other mod, so that you can try it");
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
            this.toolTip.SetToolTip(this.btnTakeOut, "Uninstalls it, and brings back what you changed there");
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
            this.toolTip.SetToolTip(this.btnPack, "Makes one file of the project, to install or share");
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
            this.toolTip.SetToolTip(this.btnOpenProject, "Shows the project's files in Windows");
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
            this.toolTip.SetToolTip(this.btnDetails, "Changes the name, version, author and description");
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
            this.toolTip.SetToolTip(this.btnDelete, "Sends the project to the Recycle Bin");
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
            this.toolTip.SetToolTip(this.btnProjectFolder, "Chooses the folder for your projects");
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
            this.toolTip.SetToolTip(this.btnOpenTool, "Opens the selected tool");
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
            this.toolTip.SetToolTip(this.btnGet, "Opens the tool's own page in your browser");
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
            this.toolTip.SetToolTip(this.btnShow, "Shows where the tool is on this PC");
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
            this.toolTip.SetToolTip(this.btnChoose, "Points ModTether to a tool that it didn't find");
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
            this.toolTip.SetToolTip(this.btnSearch, "Looks through a folder of yours for any tools that are missing from the list");
            this.btnSearch.Name = "btnSearch";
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
        private System.Windows.Forms.Label lblAbout;
        private ModTether.Forms.ThemedTabControl tabsWorkshop;
        private System.Windows.Forms.TabPage tabProjects;
        private System.Windows.Forms.TabPage tabTools;
        private System.Windows.Forms.ListView listProjects;
        private System.Windows.Forms.ColumnHeader colProject;
        private System.Windows.Forms.ColumnHeader colInGame;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.ColumnHeader colChanged;
        private System.Windows.Forms.Label lblNoProjects;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.FlowLayoutPanel pnlProjects;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnLook;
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
