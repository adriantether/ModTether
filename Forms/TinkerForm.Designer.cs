namespace ModTether.Forms
{
    partial class TinkerForm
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
            this.lblFolder = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDiscard = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.cardPc = new ModTether.Forms.PcCard();
            this.pnlQuality = new System.Windows.Forms.FlowLayoutPanel();
            this.lblQuality = new System.Windows.Forms.Label();
            this.cboQuality = new ModTether.Forms.ThemedComboBox();
            this.btnSuggest = new System.Windows.Forms.Button();
            this.lblNotice = new System.Windows.Forms.Label();
            this.tabsSettings = new ModTether.Forms.ThemedTabControl();
            this.tabScreen = new System.Windows.Forms.TabPage();
            this.rowsScreen = new ModTether.Forms.SettingRows();
            this.tabQuality = new System.Windows.Forms.TabPage();
            this.rowsQuality = new ModTether.Forms.SettingRows();
            this.tabDistance = new System.Windows.Forms.TabPage();
            this.rowsDistance = new ModTether.Forms.SettingRows();
            this.tabGame = new System.Windows.Forms.TabPage();
            this.rowsGame = new ModTether.Forms.SettingRows();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.tableHistory = new System.Windows.Forms.TableLayoutPanel();
            this.lblMost = new System.Windows.Forms.Label();
            this.listMost = new System.Windows.Forms.ListView();
            this.colMostSetting = new System.Windows.Forms.ColumnHeader();
            this.colMostTimes = new System.Windows.Forms.ColumnHeader();
            this.colMostBack = new System.Windows.Forms.ColumnHeader();
            this.colMostLast = new System.Windows.Forms.ColumnHeader();
            this.lblRecent = new System.Windows.Forms.Label();
            this.listRecent = new System.Windows.Forms.ListView();
            this.colRecentWhen = new System.Windows.Forms.ColumnHeader();
            this.colRecentSetting = new System.Windows.Forms.ColumnHeader();
            this.colRecentFrom = new System.Windows.Forms.ColumnHeader();
            this.colRecentTo = new System.Windows.Forms.ColumnHeader();
            this.colRecentBy = new System.Windows.Forms.ColumnHeader();
            this.pnlHistoryButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPutBack = new System.Windows.Forms.Button();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.tabSetups = new System.Windows.Forms.TabPage();
            this.tabText = new System.Windows.Forms.TabPage();
            this.lblSetups = new System.Windows.Forms.Label();
            this.listSetups = new System.Windows.Forms.ListView();
            this.colSetup = new System.Windows.Forms.ColumnHeader();
            this.colSetupSaved = new System.Windows.Forms.ColumnHeader();
            this.colSetupPc = new System.Windows.Forms.ColumnHeader();
            this.pnlSetupButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUse = new System.Windows.Forms.Button();
            this.btnKeep = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlFile = new System.Windows.Forms.FlowLayoutPanel();
            this.cboFile = new ModTether.Forms.ThemedComboBox();
            this.lblFile = new System.Windows.Forms.Label();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlQuality.SuspendLayout();
            this.tabsSettings.SuspendLayout();
            this.tabScreen.SuspendLayout();
            this.tabQuality.SuspendLayout();
            this.tabDistance.SuspendLayout();
            this.tabGame.SuspendLayout();
            this.tabHistory.SuspendLayout();
            this.tableHistory.SuspendLayout();
            this.pnlHistoryButtons.SuspendLayout();
            this.tabSetups.SuspendLayout();
            this.tabText.SuspendLayout();
            this.pnlSetupButtons.SuspendLayout();
            this.pnlFile.SuspendLayout();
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
            this.pnlHeader.Controls.Add(this.lblFolder);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Size = new System.Drawing.Size(718, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tinker";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblFolder
            // 
            this.lblFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblFolder.AutoEllipsis = true;
            this.lblFolder.Location = new System.Drawing.Point(14, 38);
            this.lblFolder.Size = new System.Drawing.Size(716, 18);
            this.lblFolder.TabIndex = 1;
            this.lblFolder.Text = "Your game settings";
            this.lblFolder.UseMnemonic = false;
            this.lblFolder.Name = "lblFolder";
            // 
            // pnlButtons
            // 
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 105);
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(0, 4, 0, 2);
            this.pnlButtons.Size = new System.Drawing.Size(742, 46);
            this.pnlButtons.TabIndex = 2;
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Controls.Add(this.btnDiscard);
            this.pnlButtons.Controls.Add(this.btnUndo);
            this.pnlButtons.Controls.Add(this.pnlQuality);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnSave
            // 
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnSave.Size = new System.Drawing.Size(110, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Name = "btnSave";
            this.toolTip.SetToolTip(this.btnSave, "Writes your changes to the game's files, after making a backup");
            // 
            // btnDiscard
            // 
            this.btnDiscard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDiscard.Size = new System.Drawing.Size(120, 32);
            this.btnDiscard.TabIndex = 1;
            this.btnDiscard.Text = "Forget changes";
            this.btnDiscard.UseVisualStyleBackColor = true;
            this.btnDiscard.Click += new System.EventHandler(this.btnDiscard_Click);
            this.btnDiscard.Name = "btnDiscard";
            this.toolTip.SetToolTip(this.btnDiscard, "Goes back to what is in the files now");
            // 
            // btnUndo
            // 
            this.btnUndo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnUndo.Size = new System.Drawing.Size(120, 32);
            this.btnUndo.TabIndex = 2;
            this.btnUndo.Text = "Undo last save";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.btnUndo.Name = "btnUndo";
            this.toolTip.SetToolTip(this.btnUndo, "Puts the files back to how they were before the last save");
            // 
            // cardPc
            // 
            this.cardPc.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardPc.Location = new System.Drawing.Point(0, 66);
            this.cardPc.Size = new System.Drawing.Size(742, 130);
            this.cardPc.TabIndex = 1;
            this.cardPc.Text = "Your PC";
            this.cardPc.Name = "cardPc";
            // 
            // pnlQuality
            // 
            this.pnlQuality.AutoSize = true;
            this.pnlQuality.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlQuality.Margin = new System.Windows.Forms.Padding(0);
            this.pnlQuality.WrapContents = false;
            this.pnlQuality.Location = new System.Drawing.Point(374, 4);
            this.pnlQuality.Size = new System.Drawing.Size(310, 36);
            this.pnlQuality.TabIndex = 3;
            this.pnlQuality.Controls.Add(this.lblQuality);
            this.pnlQuality.Controls.Add(this.cboQuality);
            this.pnlQuality.Controls.Add(this.btnSuggest);
            this.pnlQuality.Name = "pnlQuality";
            // 
            // lblQuality
            // 
            this.lblQuality.AutoSize = true;
            this.lblQuality.Margin = new System.Windows.Forms.Padding(6, 8, 6, 0);
            this.lblQuality.TabIndex = 1;
            this.lblQuality.Text = "Quality";
            this.lblQuality.Name = "lblQuality";
            // 
            // cboQuality
            // 
            this.cboQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuality.Margin = new System.Windows.Forms.Padding(0, 4, 8, 3);
            this.cboQuality.Size = new System.Drawing.Size(110, 23);
            this.cboQuality.TabIndex = 2;
            this.cboQuality.SelectedIndexChanged += new System.EventHandler(this.cboQuality_SelectedIndexChanged);
            this.cboQuality.Name = "cboQuality";
            this.toolTip.SetToolTip(this.cboQuality, "The same four sets that the game's own launcher uses");
            // 
            // btnSuggest
            // 
            this.btnSuggest.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnSuggest.Size = new System.Drawing.Size(130, 32);
            this.btnSuggest.TabIndex = 3;
            this.btnSuggest.Text = "Best for this PC";
            this.btnSuggest.UseVisualStyleBackColor = true;
            this.btnSuggest.Click += new System.EventHandler(this.btnSuggest_Click);
            this.btnSuggest.Name = "btnSuggest";
            this.toolTip.SetToolTip(this.btnSuggest, "Picks a quality set to suit your graphics card and resolution");
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblNotice.TabIndex = 4;
            this.lblNotice.Text = "Notice";
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Visible = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // tabsSettings
            // 
            this.tabsSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsSettings.Location = new System.Drawing.Point(0, 178);
            this.tabsSettings.SelectedIndex = 0;
            this.tabsSettings.Size = new System.Drawing.Size(742, 441);
            this.tabsSettings.TabIndex = 5;
            this.tabsSettings.Controls.Add(this.tabScreen);
            this.tabsSettings.Controls.Add(this.tabQuality);
            this.tabsSettings.Controls.Add(this.tabDistance);
            this.tabsSettings.Controls.Add(this.tabGame);
            this.tabsSettings.Controls.Add(this.tabHistory);
            this.tabsSettings.Controls.Add(this.tabSetups);
            this.tabsSettings.Controls.Add(this.tabText);
            this.tabsSettings.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabsSettings_Selecting);
            this.tabsSettings.SelectedIndexChanged += new System.EventHandler(this.tabsSettings_SelectedIndexChanged);
            this.tabsSettings.Name = "tabsSettings";
            // 
            // tabScreen
            // 
            this.tabScreen.Location = new System.Drawing.Point(4, 24);
            this.tabScreen.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabScreen.Size = new System.Drawing.Size(734, 413);
            this.tabScreen.TabIndex = 0;
            this.tabScreen.Text = "Screen";
            this.tabScreen.UseVisualStyleBackColor = true;
            this.tabScreen.Controls.Add(this.rowsScreen);
            this.tabScreen.Name = "tabScreen";
            // 
            // rowsScreen
            // 
            this.rowsScreen.AutoScroll = true;
            this.rowsScreen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowsScreen.Location = new System.Drawing.Point(4, 4);
            this.rowsScreen.Size = new System.Drawing.Size(726, 405);
            this.rowsScreen.TabIndex = 0;
            this.rowsScreen.Edited += new System.EventHandler(this.rows_Edited);
            this.rowsScreen.Name = "rowsScreen";
            // 
            // tabQuality
            // 
            this.tabQuality.Location = new System.Drawing.Point(4, 24);
            this.tabQuality.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabQuality.Size = new System.Drawing.Size(734, 413);
            this.tabQuality.TabIndex = 1;
            this.tabQuality.Text = "Quality";
            this.tabQuality.UseVisualStyleBackColor = true;
            this.tabQuality.Controls.Add(this.rowsQuality);
            this.tabQuality.Name = "tabQuality";
            // 
            // rowsQuality
            // 
            this.rowsQuality.AutoScroll = true;
            this.rowsQuality.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowsQuality.Location = new System.Drawing.Point(4, 4);
            this.rowsQuality.Size = new System.Drawing.Size(726, 405);
            this.rowsQuality.TabIndex = 0;
            this.rowsQuality.Edited += new System.EventHandler(this.rows_Edited);
            this.rowsQuality.Name = "rowsQuality";
            // 
            // tabDistance
            // 
            this.tabDistance.Location = new System.Drawing.Point(4, 24);
            this.tabDistance.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabDistance.Size = new System.Drawing.Size(734, 413);
            this.tabDistance.TabIndex = 2;
            this.tabDistance.Text = "Distance";
            this.tabDistance.UseVisualStyleBackColor = true;
            this.tabDistance.Controls.Add(this.rowsDistance);
            this.tabDistance.Name = "tabDistance";
            // 
            // rowsDistance
            // 
            this.rowsDistance.AutoScroll = true;
            this.rowsDistance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowsDistance.Location = new System.Drawing.Point(4, 4);
            this.rowsDistance.Size = new System.Drawing.Size(726, 405);
            this.rowsDistance.TabIndex = 0;
            this.rowsDistance.Edited += new System.EventHandler(this.rows_Edited);
            this.rowsDistance.Name = "rowsDistance";
            // 
            // tabGame
            // 
            this.tabGame.Location = new System.Drawing.Point(4, 24);
            this.tabGame.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabGame.Size = new System.Drawing.Size(734, 413);
            this.tabGame.TabIndex = 3;
            this.tabGame.Text = "Game";
            this.tabGame.UseVisualStyleBackColor = true;
            this.tabGame.Controls.Add(this.rowsGame);
            this.tabGame.Name = "tabGame";
            // 
            // rowsGame
            // 
            this.rowsGame.AutoScroll = true;
            this.rowsGame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowsGame.Location = new System.Drawing.Point(4, 4);
            this.rowsGame.Size = new System.Drawing.Size(726, 405);
            this.rowsGame.TabIndex = 0;
            this.rowsGame.Edited += new System.EventHandler(this.rows_Edited);
            this.rowsGame.Name = "rowsGame";
            // 
            // tabHistory
            // 
            this.tabHistory.Location = new System.Drawing.Point(4, 24);
            this.tabHistory.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tabHistory.Size = new System.Drawing.Size(734, 413);
            this.tabHistory.TabIndex = 4;
            this.tabHistory.Text = "History";
            this.tabHistory.UseVisualStyleBackColor = true;
            this.tabHistory.Controls.Add(this.tableHistory);
            this.tabHistory.Name = "tabHistory";
            // 
            // tableHistory
            // 
            this.tableHistory.ColumnCount = 1;
            this.tableHistory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableHistory.Controls.Add(this.lblMost, 0, 0);
            this.tableHistory.Controls.Add(this.listMost, 0, 1);
            this.tableHistory.Controls.Add(this.lblRecent, 0, 2);
            this.tableHistory.Controls.Add(this.listRecent, 0, 3);
            this.tableHistory.Controls.Add(this.pnlHistoryButtons, 0, 4);
            this.tableHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableHistory.Location = new System.Drawing.Point(8, 8);
            this.tableHistory.RowCount = 5;
            this.tableHistory.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableHistory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tableHistory.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableHistory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tableHistory.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableHistory.Size = new System.Drawing.Size(718, 397);
            this.tableHistory.TabIndex = 0;
            this.tableHistory.Name = "tableHistory";
            // 
            // lblMost
            // 
            this.lblMost.AutoSize = true;
            this.lblMost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMost.Margin = new System.Windows.Forms.Padding(0);
            this.lblMost.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblMost.TabIndex = 0;
            this.lblMost.Text = "The settings you change the most. Rigs and quality sets don't count.";
            this.lblMost.Name = "lblMost";
            // 
            // listMost
            // 
            this.listMost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listMost.FullRowSelect = true;
            this.listMost.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMost.HideSelection = false;
            this.listMost.Margin = new System.Windows.Forms.Padding(0);
            this.listMost.MultiSelect = false;
            this.listMost.OwnerDraw = true;
            this.listMost.ShowItemToolTips = true;
            this.listMost.Size = new System.Drawing.Size(718, 140);
            this.listMost.TabIndex = 1;
            this.listMost.UseCompatibleStateImageBehavior = false;
            this.listMost.View = System.Windows.Forms.View.Details;
            this.listMost.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMostSetting,
            this.colMostTimes,
            this.colMostBack,
            this.colMostLast});
            this.listMost.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listSetups_DrawColumnHeader);
            this.listMost.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listMost_DrawSubItem);
            this.listMost.Resize += new System.EventHandler(this.listMost_Resize);
            this.listMost.Name = "listMost";
            // 
            // colMostSetting
            // 
            this.colMostSetting.Text = "Setting";
            this.colMostSetting.Width = 170;
            // 
            // colMostTimes
            // 
            this.colMostTimes.Text = "Times changed";
            this.colMostTimes.Width = 150;
            // 
            // colMostBack
            // 
            this.colMostBack.Text = "Put back";
            this.colMostBack.Width = 80;
            // 
            // colMostLast
            // 
            this.colMostLast.Text = "Last change";
            this.colMostLast.Width = 300;
            // 
            // lblRecent
            // 
            this.lblRecent.AutoSize = true;
            this.lblRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRecent.Margin = new System.Windows.Forms.Padding(0);
            this.lblRecent.Padding = new System.Windows.Forms.Padding(0, 10, 0, 6);
            this.lblRecent.TabIndex = 2;
            this.lblRecent.Text = "What changed at each save, newest first.";
            this.lblRecent.Name = "lblRecent";
            // 
            // listRecent
            // 
            this.listRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listRecent.FullRowSelect = true;
            this.listRecent.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listRecent.HideSelection = false;
            this.listRecent.Margin = new System.Windows.Forms.Padding(0);
            this.listRecent.MultiSelect = false;
            this.listRecent.OwnerDraw = true;
            this.listRecent.ShowItemToolTips = true;
            this.listRecent.Size = new System.Drawing.Size(718, 140);
            this.listRecent.TabIndex = 3;
            this.listRecent.UseCompatibleStateImageBehavior = false;
            this.listRecent.View = System.Windows.Forms.View.Details;
            this.listRecent.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRecentWhen,
            this.colRecentSetting,
            this.colRecentFrom,
            this.colRecentTo,
            this.colRecentBy});
            this.listRecent.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listSetups_DrawColumnHeader);
            this.listRecent.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listSetups_DrawSubItem);
            this.listRecent.SelectedIndexChanged += new System.EventHandler(this.listRecent_SelectedIndexChanged);
            this.listRecent.DoubleClick += new System.EventHandler(this.btnPutBack_Click);
            this.listRecent.Resize += new System.EventHandler(this.listRecent_Resize);
            this.listRecent.Name = "listRecent";
            // 
            // colRecentWhen
            // 
            this.colRecentWhen.Text = "When";
            this.colRecentWhen.Width = 105;
            // 
            // colRecentSetting
            // 
            this.colRecentSetting.Text = "Setting";
            this.colRecentSetting.Width = 170;
            // 
            // colRecentFrom
            // 
            this.colRecentFrom.Text = "From";
            this.colRecentFrom.Width = 130;
            // 
            // colRecentTo
            // 
            this.colRecentTo.Text = "To";
            this.colRecentTo.Width = 130;
            // 
            // colRecentBy
            // 
            this.colRecentBy.Text = "Changed by";
            this.colRecentBy.Width = 165;
            // 
            // pnlHistoryButtons
            // 
            this.pnlHistoryButtons.AutoSize = true;
            this.pnlHistoryButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistoryButtons.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHistoryButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlHistoryButtons.Size = new System.Drawing.Size(718, 44);
            this.pnlHistoryButtons.TabIndex = 4;
            this.pnlHistoryButtons.Controls.Add(this.btnPutBack);
            this.pnlHistoryButtons.Controls.Add(this.btnClearHistory);
            this.pnlHistoryButtons.Name = "pnlHistoryButtons";
            // 
            // btnPutBack
            // 
            this.btnPutBack.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnPutBack.Size = new System.Drawing.Size(140, 32);
            this.btnPutBack.TabIndex = 0;
            this.btnPutBack.Text = "Put this one back";
            this.btnPutBack.UseVisualStyleBackColor = true;
            this.btnPutBack.Click += new System.EventHandler(this.btnPutBack_Click);
            this.btnPutBack.Name = "btnPutBack";
            this.toolTip.SetToolTip(this.btnPutBack, "Gives the setting picked above the value it had before that change");
            // 
            // btnClearHistory
            // 
            this.btnClearHistory.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnClearHistory.Size = new System.Drawing.Size(130, 32);
            this.btnClearHistory.TabIndex = 1;
            this.btnClearHistory.Text = "Clear history...";
            this.btnClearHistory.UseVisualStyleBackColor = true;
            this.btnClearHistory.Click += new System.EventHandler(this.btnClearHistory_Click);
            this.btnClearHistory.Name = "btnClearHistory";
            this.toolTip.SetToolTip(this.btnClearHistory, "Forgets everything on this page. The settings stay as they are");
            // 
            // tabSetups
            // 
            this.tabSetups.Location = new System.Drawing.Point(4, 24);
            this.tabSetups.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tabSetups.Size = new System.Drawing.Size(734, 413);
            this.tabSetups.TabIndex = 5;
            this.tabSetups.Text = "Saved setups";
            this.tabSetups.UseVisualStyleBackColor = true;
            this.tabSetups.Controls.Add(this.listSetups);
            this.tabSetups.Controls.Add(this.pnlSetupButtons);
            this.tabSetups.Controls.Add(this.lblSetups);
            this.tabSetups.Name = "tabSetups";
            // 
            // tabText
            // 
            this.tabText.Location = new System.Drawing.Point(4, 24);
            this.tabText.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tabText.Size = new System.Drawing.Size(734, 413);
            this.tabText.TabIndex = 6;
            this.tabText.Text = "Text files";
            this.tabText.UseVisualStyleBackColor = true;
            this.tabText.Controls.Add(this.txtFile);
            this.tabText.Controls.Add(this.pnlFile);
            this.tabText.Name = "tabText";
            // 
            // lblSetups
            // 
            this.lblSetups.AutoSize = true;
            this.lblSetups.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSetups.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblSetups.TabIndex = 0;
            this.lblSetups.Text = "Choose a setup and press Use. Nothing changes in the game until you press Save.";
            this.lblSetups.Name = "lblSetups";
            // 
            // listSetups
            // 
            this.listSetups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listSetups.FullRowSelect = true;
            this.listSetups.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listSetups.HideSelection = false;
            this.listSetups.MultiSelect = false;
            this.listSetups.OwnerDraw = true;
            this.listSetups.ShowItemToolTips = true;
            this.listSetups.Size = new System.Drawing.Size(718, 300);
            this.listSetups.TabIndex = 1;
            this.listSetups.UseCompatibleStateImageBehavior = false;
            this.listSetups.View = System.Windows.Forms.View.Details;
            this.listSetups.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSetup,
            this.colSetupSaved,
            this.colSetupPc});
            this.listSetups.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listSetups_DrawColumnHeader);
            this.listSetups.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listSetups_DrawSubItem);
            this.listSetups.SelectedIndexChanged += new System.EventHandler(this.listSetups_SelectedIndexChanged);
            this.listSetups.DoubleClick += new System.EventHandler(this.btnUse_Click);
            this.listSetups.Resize += new System.EventHandler(this.listSetups_Resize);
            this.listSetups.Name = "listSetups";
            // 
            // colSetup
            // 
            this.colSetup.Text = "Setup";
            this.colSetup.Width = 280;
            // 
            // colSetupSaved
            // 
            this.colSetupSaved.Text = "Saved";
            this.colSetupSaved.Width = 140;
            // 
            // colSetupPc
            // 
            this.colSetupPc.Text = "Made on";
            this.colSetupPc.Width = 260;
            // 
            // pnlSetupButtons
            // 
            this.pnlSetupButtons.AutoSize = true;
            this.pnlSetupButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSetupButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlSetupButtons.Size = new System.Drawing.Size(718, 44);
            this.pnlSetupButtons.TabIndex = 2;
            this.pnlSetupButtons.Controls.Add(this.btnUse);
            this.pnlSetupButtons.Controls.Add(this.btnKeep);
            this.pnlSetupButtons.Controls.Add(this.btnImport);
            this.pnlSetupButtons.Controls.Add(this.btnExport);
            this.pnlSetupButtons.Controls.Add(this.btnDelete);
            this.pnlSetupButtons.Name = "pnlSetupButtons";
            // 
            // btnUse
            // 
            this.btnUse.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnUse.Size = new System.Drawing.Size(90, 32);
            this.btnUse.TabIndex = 0;
            this.btnUse.Text = "Use";
            this.btnUse.UseVisualStyleBackColor = true;
            this.btnUse.Click += new System.EventHandler(this.btnUse_Click);
            this.btnUse.Name = "btnUse";
            this.toolTip.SetToolTip(this.btnUse, "Fills in the settings from this setup, for you to look over and save");
            // 
            // btnKeep
            // 
            this.btnKeep.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnKeep.Size = new System.Drawing.Size(150, 32);
            this.btnKeep.TabIndex = 1;
            this.btnKeep.Text = "Save current as...";
            this.btnKeep.UseVisualStyleBackColor = true;
            this.btnKeep.Click += new System.EventHandler(this.btnKeep_Click);
            this.btnKeep.Name = "btnKeep";
            this.toolTip.SetToolTip(this.btnKeep, "Keeps the settings as they are on screen now, under a name");
            // 
            // btnImport
            // 
            this.btnImport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnImport.Size = new System.Drawing.Size(100, 32);
            this.btnImport.TabIndex = 2;
            this.btnImport.Text = "Import...";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            this.btnImport.Name = "btnImport";
            this.toolTip.SetToolTip(this.btnImport, "Adds a setup from a file");
            // 
            // btnExport
            // 
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnExport.Size = new System.Drawing.Size(100, 32);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export...";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Name = "btnExport";
            this.toolTip.SetToolTip(this.btnExport, "Makes a copy of this setup to share or take to another PC");
            // 
            // btnDelete
            // 
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Name = "btnDelete";
            // 
            // pnlFile
            // 
            this.pnlFile.AutoSize = true;
            this.pnlFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFile.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlFile.Size = new System.Drawing.Size(718, 34);
            this.pnlFile.TabIndex = 0;
            this.pnlFile.Controls.Add(this.cboFile);
            this.pnlFile.Controls.Add(this.lblFile);
            this.pnlFile.Name = "pnlFile";
            // 
            // cboFile
            // 
            this.cboFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFile.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboFile.Size = new System.Drawing.Size(190, 23);
            this.cboFile.TabIndex = 0;
            this.cboFile.SelectedIndexChanged += new System.EventHandler(this.cboFile_SelectedIndexChanged);
            this.cboFile.Name = "cboFile";
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = true;
            this.lblFile.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblFile.TabIndex = 1;
            this.lblFile.Text = "For anything that isn't on the other pages.";
            this.lblFile.Name = "lblFile";
            // 
            // txtFile
            // 
            this.txtFile.AcceptsReturn = true;
            this.txtFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFile.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtFile.MaxLength = 0;
            this.txtFile.Multiline = true;
            this.txtFile.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtFile.Size = new System.Drawing.Size(718, 360);
            this.txtFile.TabIndex = 1;
            this.txtFile.WordWrap = false;
            this.txtFile.TextChanged += new System.EventHandler(this.txtFile_TextChanged);
            this.txtFile.Name = "txtFile";
            // 
            // TinkerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 619);
            this.Controls.Add(this.tabsSettings);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.cardPc);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TinkerForm";
            this.ShowInTaskbar = false;
            this.Text = "Tinker";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlQuality.ResumeLayout(false);
            this.pnlQuality.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.tabsSettings.ResumeLayout(false);
            this.tabsSettings.PerformLayout();
            this.tabScreen.ResumeLayout(false);
            this.tabScreen.PerformLayout();
            this.tabQuality.ResumeLayout(false);
            this.tabQuality.PerformLayout();
            this.tabDistance.ResumeLayout(false);
            this.tabDistance.PerformLayout();
            this.tabGame.ResumeLayout(false);
            this.tabGame.PerformLayout();
            this.pnlHistoryButtons.ResumeLayout(false);
            this.pnlHistoryButtons.PerformLayout();
            this.tableHistory.ResumeLayout(false);
            this.tableHistory.PerformLayout();
            this.tabHistory.ResumeLayout(false);
            this.tabHistory.PerformLayout();
            this.tabSetups.ResumeLayout(false);
            this.tabSetups.PerformLayout();
            this.tabText.ResumeLayout(false);
            this.tabText.PerformLayout();
            this.pnlSetupButtons.ResumeLayout(false);
            this.pnlSetupButtons.PerformLayout();
            this.pnlFile.ResumeLayout(false);
            this.pnlFile.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDiscard;
        private System.Windows.Forms.Button btnUndo;
        private ModTether.Forms.PcCard cardPc;
        private System.Windows.Forms.FlowLayoutPanel pnlQuality;
        private System.Windows.Forms.Label lblQuality;
        private ModTether.Forms.ThemedComboBox cboQuality;
        private System.Windows.Forms.Button btnSuggest;
        private System.Windows.Forms.Label lblNotice;
        private ModTether.Forms.ThemedTabControl tabsSettings;
        private System.Windows.Forms.TabPage tabScreen;
        private ModTether.Forms.SettingRows rowsScreen;
        private System.Windows.Forms.TabPage tabQuality;
        private ModTether.Forms.SettingRows rowsQuality;
        private System.Windows.Forms.TabPage tabDistance;
        private ModTether.Forms.SettingRows rowsDistance;
        private System.Windows.Forms.TabPage tabGame;
        private ModTether.Forms.SettingRows rowsGame;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.TableLayoutPanel tableHistory;
        private System.Windows.Forms.Label lblMost;
        private System.Windows.Forms.ListView listMost;
        private System.Windows.Forms.ColumnHeader colMostSetting;
        private System.Windows.Forms.ColumnHeader colMostTimes;
        private System.Windows.Forms.ColumnHeader colMostBack;
        private System.Windows.Forms.ColumnHeader colMostLast;
        private System.Windows.Forms.Label lblRecent;
        private System.Windows.Forms.ListView listRecent;
        private System.Windows.Forms.ColumnHeader colRecentWhen;
        private System.Windows.Forms.ColumnHeader colRecentSetting;
        private System.Windows.Forms.ColumnHeader colRecentFrom;
        private System.Windows.Forms.ColumnHeader colRecentTo;
        private System.Windows.Forms.ColumnHeader colRecentBy;
        private System.Windows.Forms.FlowLayoutPanel pnlHistoryButtons;
        private System.Windows.Forms.Button btnPutBack;
        private System.Windows.Forms.Button btnClearHistory;
        private System.Windows.Forms.TabPage tabSetups;
        private System.Windows.Forms.TabPage tabText;
        private System.Windows.Forms.Label lblSetups;
        private System.Windows.Forms.ListView listSetups;
        private System.Windows.Forms.ColumnHeader colSetup;
        private System.Windows.Forms.ColumnHeader colSetupSaved;
        private System.Windows.Forms.ColumnHeader colSetupPc;
        private System.Windows.Forms.FlowLayoutPanel pnlSetupButtons;
        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnKeep;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.FlowLayoutPanel pnlFile;
        private ModTether.Forms.ThemedComboBox cboFile;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.TextBox txtFile;
    }
}
