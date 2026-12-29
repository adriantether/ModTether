namespace ModTether.Forms
{
    partial class TradingPostForm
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
            this.pnlTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTime = new System.Windows.Forms.Label();
            this.cboTime = new ModTether.Forms.ThemedComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.btnFrom = new System.Windows.Forms.Button();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.btnTo = new System.Windows.Forms.Button();
            this.btnGo = new System.Windows.Forms.Button();
            this.pnlSort = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSort = new System.Windows.Forms.Label();
            this.cboSort = new ModTether.Forms.ThemedComboBox();
            this.listMods = new System.Windows.Forms.ListView();
            this.colMod = new System.Windows.Forms.ColumnHeader();
            this.colCategory = new System.Windows.Forms.ColumnHeader();
            this.colAuthor = new System.Windows.Forms.ColumnHeader();
            this.colDownloads = new System.Windows.Forms.ColumnHeader();
            this.colLiked = new System.Windows.Forms.ColumnHeader();
            this.colAdded = new System.Windows.Forms.ColumnHeader();
            this.colHere = new System.Windows.Forms.ColumnHeader();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.pnlMod = new System.Windows.Forms.Panel();
            this.lblPicture = new System.Windows.Forms.Label();
            this.picMod = new System.Windows.Forms.PictureBox();
            this.lblMod = new System.Windows.Forms.Label();
            this.lblOwned = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlPaging = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.lblJump = new System.Windows.Forms.Label();
            this.txtPage = new System.Windows.Forms.TextBox();
            this.lblOf = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.pnlPages = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnDownloads = new System.Windows.Forms.Button();
            this.lblNoDownload = new System.Windows.Forms.Label();
            this.lblUse = new System.Windows.Forms.Label();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlSort.SuspendLayout();
            this.pnlMod.SuspendLayout();
            this.pnlPaging.SuspendLayout();
            this.pnlPages.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(742, 98);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Resize += new System.EventHandler(this.pnlHeader_Resize);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblAbout);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitle.Location = new System.Drawing.Point(16, 24);
            this.lblTitle.Size = new System.Drawing.Size(420, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Trading Post";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblAbout.Location = new System.Drawing.Point(18, 62);
            this.lblAbout.Size = new System.Drawing.Size(440, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "Find mods that other players share on Nexus Mods";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(742, 50);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 10, 12, 4);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.lblTime);
            this.pnlTop.Controls.Add(this.cboTime);
            this.pnlTop.Controls.Add(this.lblFrom);
            this.pnlTop.Controls.Add(this.txtFrom);
            this.pnlTop.Controls.Add(this.btnFrom);
            this.pnlTop.Controls.Add(this.lblTo);
            this.pnlTop.Controls.Add(this.txtTo);
            this.pnlTop.Controls.Add(this.btnTo);
            this.pnlTop.Controls.Add(this.btnGo);
            this.pnlTop.Controls.Add(this.pnlSort);
            this.pnlTop.Name = "pnlTop";
            // 
            // lblTime
            // 
            this.lblTime.Margin = new System.Windows.Forms.Padding(0, 8, 4, 4);
            this.lblTime.TabIndex = 0;
            this.lblTime.Text = "Added in";
            this.lblTime.AutoSize = true;
            this.lblTime.Name = "lblTime";
            // 
            // cboTime
            // 
            this.cboTime.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.cboTime.Size = new System.Drawing.Size(130, 24);
            this.cboTime.TabIndex = 1;
            this.cboTime.SelectedIndexChanged += new System.EventHandler(this.cboTime_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboTime, "How long ago the mods were put on Nexus. Choose one, and they show below.");
            this.cboTime.Name = "cboTime";
            // 
            // lblFrom
            // 
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 8, 4, 4);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "or from";
            this.lblFrom.AutoSize = true;
            this.lblFrom.Name = "lblFrom";
            // 
            // txtFrom
            // 
            this.txtFrom.Margin = new System.Windows.Forms.Padding(0, 5, 4, 4);
            this.txtFrom.Size = new System.Drawing.Size(84, 23);
            this.txtFrom.TabIndex = 3;
            this.txtFrom.MaxLength = 20;
            this.txtFrom.TextChanged += new System.EventHandler(this.date_TextChanged);
            this.txtFrom.KeyDown += new System.Windows.Forms.KeyEventHandler(this.date_KeyDown);
            this.toolTip.SetToolTip(this.txtFrom, "Mods from this day on. Type a date, or press Pick for a calendar. Leave it empty for no limit.");
            this.txtFrom.Name = "txtFrom";
            // 
            // btnFrom
            // 
            this.btnFrom.Margin = new System.Windows.Forms.Padding(0, 3, 10, 4);
            this.btnFrom.Size = new System.Drawing.Size(52, 28);
            this.btnFrom.TabIndex = 4;
            this.btnFrom.Text = "Pick";
            this.btnFrom.UseVisualStyleBackColor = true;
            this.btnFrom.Click += new System.EventHandler(this.btnFrom_Click);
            this.toolTip.SetToolTip(this.btnFrom, "Shows a calendar to pick the first day from");
            this.btnFrom.Name = "btnFrom";
            // 
            // lblTo
            // 
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 8, 4, 4);
            this.lblTo.TabIndex = 5;
            this.lblTo.Text = "to";
            this.lblTo.AutoSize = true;
            this.lblTo.Name = "lblTo";
            // 
            // txtTo
            // 
            this.txtTo.Margin = new System.Windows.Forms.Padding(0, 5, 4, 4);
            this.txtTo.Size = new System.Drawing.Size(84, 23);
            this.txtTo.TabIndex = 6;
            this.txtTo.MaxLength = 20;
            this.txtTo.TextChanged += new System.EventHandler(this.date_TextChanged);
            this.txtTo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.date_KeyDown);
            this.toolTip.SetToolTip(this.txtTo, "Mods up to and including this day. Type a date, or press Pick for a calendar. Leave it empty for no limit.");
            this.txtTo.Name = "txtTo";
            // 
            // btnTo
            // 
            this.btnTo.Margin = new System.Windows.Forms.Padding(0, 3, 10, 4);
            this.btnTo.Size = new System.Drawing.Size(52, 28);
            this.btnTo.TabIndex = 7;
            this.btnTo.Text = "Pick";
            this.btnTo.UseVisualStyleBackColor = true;
            this.btnTo.Click += new System.EventHandler(this.btnTo_Click);
            this.toolTip.SetToolTip(this.btnTo, "Shows a calendar to pick the last day from");
            this.btnTo.Name = "btnTo";
            // 
            // btnGo
            // 
            this.btnGo.Margin = new System.Windows.Forms.Padding(0, 3, 14, 4);
            this.btnGo.Size = new System.Drawing.Size(56, 28);
            this.btnGo.TabIndex = 8;
            this.btnGo.Text = "Go";
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            this.toolTip.SetToolTip(this.btnGo, "Shows the mods that were added between these two days");
            this.btnGo.Name = "btnGo";
            // 
            // pnlSort
            // 
            this.pnlSort.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlSort.AutoSize = true;
            this.pnlSort.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlSort.WrapContents = false;
            this.pnlSort.TabIndex = 9;
            this.pnlSort.Controls.Add(this.lblSort);
            this.pnlSort.Controls.Add(this.cboSort);
            this.pnlSort.Name = "pnlSort";
            // 
            // lblSort
            // 
            this.lblSort.Margin = new System.Windows.Forms.Padding(0, 8, 4, 4);
            this.lblSort.TabIndex = 9;
            this.lblSort.Text = "Show first";
            this.lblSort.AutoSize = true;
            this.lblSort.Name = "lblSort";
            // 
            // cboSort
            // 
            this.cboSort.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.cboSort.Size = new System.Drawing.Size(150, 24);
            this.cboSort.TabIndex = 10;
            this.cboSort.SelectedIndexChanged += new System.EventHandler(this.cboSort_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboSort, "Which of all the mods come first. Clicking a heading in the list only sorts the mods on the page that you're looking at.");
            this.cboSort.Name = "cboSort";
            // 
            // listMods
            // 
            this.listMods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listMods.Size = new System.Drawing.Size(726, 360);
            this.listMods.TabIndex = 2;
            this.listMods.FullRowSelect = true;
            this.listMods.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Clickable;
            this.listMods.HideSelection = false;
            this.listMods.MultiSelect = false;
            this.listMods.OwnerDraw = true;
            this.listMods.ShowItemToolTips = true;
            this.listMods.UseCompatibleStateImageBehavior = false;
            this.listMods.View = System.Windows.Forms.View.Details;
            this.listMods.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listMods.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listMods.SelectedIndexChanged += new System.EventHandler(this.listMods_SelectedIndexChanged);
            this.listMods.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listMods_ColumnClick);
            this.listMods.ItemActivate += new System.EventHandler(this.listMods_ItemActivate);
            this.listMods.Resize += new System.EventHandler(this.list_Resize);
            this.listMods.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMod,
            this.colCategory,
            this.colAuthor,
            this.colDownloads,
            this.colLiked,
            this.colAdded,
            this.colHere});
            this.listMods.Name = "listMods";
            // 
            // colMod
            // 
            this.colMod.Text = "Mod";
            this.colMod.Width = 220;
            // 
            // colCategory
            // 
            this.colCategory.Text = "Category";
            this.colCategory.Width = 130;
            // 
            // colAuthor
            // 
            this.colAuthor.Text = "By";
            this.colAuthor.Width = 110;
            // 
            // colDownloads
            // 
            this.colDownloads.Text = "Downloads";
            this.colDownloads.Width = 84;
            // 
            // colLiked
            // 
            this.colLiked.Text = "Endorsed";
            this.colLiked.Width = 76;
            // 
            // colAdded
            // 
            this.colAdded.Text = "Added";
            this.colAdded.Width = 96;
            // 
            // colHere
            // 
            this.colHere.Text = "On this PC";
            this.colHere.Width = 88;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Size = new System.Drawing.Size(742, 300);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.UseMnemonic = false;
            this.lblEmpty.Name = "lblEmpty";
            // 
            // pnlMod
            // 
            this.pnlMod.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlMod.Size = new System.Drawing.Size(742, 132);
            this.pnlMod.TabIndex = 4;
            this.pnlMod.Controls.Add(this.lblPicture);
            this.pnlMod.Controls.Add(this.picMod);
            this.pnlMod.Controls.Add(this.lblMod);
            this.pnlMod.Controls.Add(this.lblOwned);
            this.pnlMod.Controls.Add(this.lblSummary);
            this.pnlMod.Name = "pnlMod";
            // 
            // lblPicture
            // 
            this.lblPicture.Location = new System.Drawing.Point(18, 14);
            this.lblPicture.Size = new System.Drawing.Size(194, 104);
            this.lblPicture.TabIndex = 3;
            this.lblPicture.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPicture.UseMnemonic = false;
            this.lblPicture.Name = "lblPicture";
            // 
            // picMod
            // 
            this.picMod.Location = new System.Drawing.Point(12, 8);
            this.picMod.Size = new System.Drawing.Size(206, 116);
            this.picMod.TabIndex = 0;
            this.picMod.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMod.TabStop = false;
            this.picMod.Name = "picMod";
            // 
            // lblMod
            // 
            this.lblMod.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblMod.Location = new System.Drawing.Point(230, 8);
            this.lblMod.Size = new System.Drawing.Size(500, 24);
            this.lblMod.TabIndex = 1;
            this.lblMod.AutoEllipsis = true;
            this.lblMod.UseMnemonic = false;
            this.lblMod.Name = "lblMod";
            // 
            // lblOwned
            // 
            this.lblOwned.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.lblOwned.Location = new System.Drawing.Point(230, 104);
            this.lblOwned.Size = new System.Drawing.Size(500, 20);
            this.lblOwned.TabIndex = 4;
            this.lblOwned.AutoEllipsis = true;
            this.lblOwned.UseMnemonic = false;
            this.lblOwned.Name = "lblOwned";
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.lblSummary.Location = new System.Drawing.Point(230, 34);
            this.lblSummary.Size = new System.Drawing.Size(500, 68);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.AutoEllipsis = true;
            this.lblSummary.UseMnemonic = false;
            this.lblSummary.Name = "lblSummary";
            // 
            // pnlPaging
            // 
            this.pnlPaging.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaging.Size = new System.Drawing.Size(742, 42);
            this.pnlPaging.TabIndex = 3;
            this.pnlPaging.Padding = new System.Windows.Forms.Padding(12, 6, 12, 2);
            this.pnlPaging.AutoSize = true;
            this.pnlPaging.Controls.Add(this.btnFirst);
            this.pnlPaging.Controls.Add(this.btnPrevious);
            this.pnlPaging.Controls.Add(this.lblJump);
            this.pnlPaging.Controls.Add(this.txtPage);
            this.pnlPaging.Controls.Add(this.lblOf);
            this.pnlPaging.Controls.Add(this.btnNext);
            this.pnlPaging.Controls.Add(this.lblPage);
            this.pnlPaging.Name = "pnlPaging";
            // 
            // btnFirst
            // 
            this.btnFirst.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnFirst.Size = new System.Drawing.Size(64, 30);
            this.btnFirst.TabIndex = 0;
            this.btnFirst.Text = "First";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            this.toolTip.SetToolTip(this.btnFirst, "Goes back to the first page of mods");
            this.btnFirst.Name = "btnFirst";
            // 
            // btnPrevious
            // 
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnPrevious.Size = new System.Drawing.Size(84, 30);
            this.btnPrevious.TabIndex = 1;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            this.toolTip.SetToolTip(this.btnPrevious, "Shows the page of mods before this one");
            this.btnPrevious.Name = "btnPrevious";
            // 
            // lblJump
            // 
            this.lblJump.Margin = new System.Windows.Forms.Padding(2, 7, 4, 4);
            this.lblJump.TabIndex = 2;
            this.lblJump.Text = "Page";
            this.lblJump.AutoSize = true;
            this.lblJump.UseMnemonic = false;
            this.lblJump.Name = "lblJump";
            // 
            // txtPage
            // 
            this.txtPage.Margin = new System.Windows.Forms.Padding(0, 4, 4, 4);
            this.txtPage.Size = new System.Drawing.Size(56, 23);
            this.txtPage.TabIndex = 3;
            this.txtPage.MaxLength = 7;
            this.txtPage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPage.TextChanged += new System.EventHandler(this.txtPage_TextChanged);
            this.txtPage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPage_KeyDown);
            this.txtPage.Leave += new System.EventHandler(this.txtPage_Leave);
            this.toolTip.SetToolTip(this.txtPage, "The page you're on. To jump to another one, type its number here and press Enter.");
            this.txtPage.Name = "txtPage";
            // 
            // lblOf
            // 
            this.lblOf.Margin = new System.Windows.Forms.Padding(0, 7, 10, 4);
            this.lblOf.TabIndex = 4;
            this.lblOf.AutoSize = true;
            this.lblOf.UseMnemonic = false;
            this.lblOf.Name = "lblOf";
            // 
            // btnNext
            // 
            this.btnNext.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnNext.Size = new System.Drawing.Size(84, 30);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.toolTip.SetToolTip(this.btnNext, "Shows the next page of mods");
            this.btnNext.Name = "btnNext";
            // 
            // lblPage
            // 
            this.lblPage.Margin = new System.Windows.Forms.Padding(6, 7, 0, 4);
            this.lblPage.TabIndex = 6;
            this.lblPage.AutoSize = true;
            this.lblPage.UseMnemonic = false;
            this.lblPage.Name = "lblPage";
            // 
            // pnlPages
            // 
            this.pnlPages.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPages.Size = new System.Drawing.Size(742, 44);
            this.pnlPages.TabIndex = 5;
            this.pnlPages.Padding = new System.Windows.Forms.Padding(12, 2, 12, 4);
            this.pnlPages.AutoSize = true;
            this.pnlPages.Controls.Add(this.lblNoDownload);
            this.pnlPages.Controls.Add(this.btnDownload);
            this.pnlPages.Controls.Add(this.btnOpen);
            this.pnlPages.Controls.Add(this.btnDownloads);
            this.pnlPages.Controls.Add(this.lblUse);
            this.pnlPages.SetFlowBreak(this.lblNoDownload, true);
            this.pnlPages.Name = "pnlPages";
            // 
            // btnDownload
            // 
            this.btnDownload.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDownload.Size = new System.Drawing.Size(120, 32);
            this.btnDownload.TabIndex = 0;
            this.btnDownload.Text = "Download...";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            this.toolTip.SetToolTip(this.btnDownload, "Shows the files of this mod and how big they are, so you can choose which to download. Nothing is downloaded yet. Double-clicking it in the list does the same.");
            this.btnDownload.Name = "btnDownload";
            // 
            // btnDownloads
            // 
            this.btnDownloads.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDownloads.Size = new System.Drawing.Size(110, 32);
            this.btnDownloads.TabIndex = 4;
            this.btnDownloads.Text = "Downloads";
            this.btnDownloads.UseVisualStyleBackColor = true;
            this.btnDownloads.Click += new System.EventHandler(this.btnDownloads_Click);
            this.toolTip.SetToolTip(this.btnDownloads, "Shows what's being downloaded and how it's going. You can cancel downloads there.");
            this.btnDownloads.Name = "btnDownloads";
            // 
            // btnOpen
            // 
            this.btnOpen.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnOpen.Size = new System.Drawing.Size(160, 32);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "Open its Nexus page";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            this.toolTip.SetToolTip(this.btnOpen, "Opens the files of this mod on the Nexus site, in your browser");
            this.btnOpen.Name = "btnOpen";
            // 
            // lblNoDownload
            // 
            this.lblNoDownload.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblNoDownload.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblNoDownload.TabIndex = 7;
            this.lblNoDownload.AutoSize = true;
            this.lblNoDownload.UseMnemonic = false;
            this.lblNoDownload.Visible = false;
            this.lblNoDownload.Name = "lblNoDownload";
            // 
            // lblUse
            // 
            this.lblUse.Margin = new System.Windows.Forms.Padding(6, 9, 0, 6);
            this.lblUse.TabIndex = 6;
            this.lblUse.AutoSize = true;
            this.lblUse.UseMnemonic = false;
            this.toolTip.SetToolTip(this.lblUse, "Nexus only lets you ask it so many things in a day. Each page of mods is one. Going back to a page you've seen, and the pictures, are free.");
            this.lblUse.Name = "lblUse";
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
            // TradingPostForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 628);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Trading Post";
            this.Controls.Add(this.listMods);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlPaging);
            this.Controls.Add(this.pnlMod);
            this.Controls.Add(this.pnlPages);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "TradingPostForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSort.ResumeLayout(false);
            this.pnlSort.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlMod.ResumeLayout(false);
            this.pnlMod.PerformLayout();
            this.pnlPaging.ResumeLayout(false);
            this.pnlPaging.PerformLayout();
            this.pnlPages.ResumeLayout(false);
            this.pnlPages.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Label lblTime;
        private ModTether.Forms.ThemedComboBox cboTime;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.Button btnFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Button btnTo;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.FlowLayoutPanel pnlSort;
        private System.Windows.Forms.Label lblSort;
        private ModTether.Forms.ThemedComboBox cboSort;
        private System.Windows.Forms.ListView listMods;
        private System.Windows.Forms.ColumnHeader colMod;
        private System.Windows.Forms.ColumnHeader colCategory;
        private System.Windows.Forms.ColumnHeader colAuthor;
        private System.Windows.Forms.ColumnHeader colDownloads;
        private System.Windows.Forms.ColumnHeader colLiked;
        private System.Windows.Forms.ColumnHeader colAdded;
        private System.Windows.Forms.ColumnHeader colHere;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Panel pnlMod;
        private System.Windows.Forms.Label lblPicture;
        private System.Windows.Forms.PictureBox picMod;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.Label lblOwned;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.FlowLayoutPanel pnlPaging;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Label lblJump;
        private System.Windows.Forms.TextBox txtPage;
        private System.Windows.Forms.Label lblOf;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.FlowLayoutPanel pnlPages;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnDownloads;
        private System.Windows.Forms.Label lblNoDownload;
        private System.Windows.Forms.Label lblUse;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
