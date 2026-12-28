namespace ModTether.Forms
{
    partial class StrongboxForm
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
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBackUp = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.lblRoom = new System.Windows.Forms.Label();
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.lblProgress = new System.Windows.Forms.Label();
            this.pnlBar = new System.Windows.Forms.Panel();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblNotice = new System.Windows.Forms.Label();
            this.tabsStrongbox = new ModTether.Forms.ThemedTabControl();
            this.tabOptions = new System.Windows.Forms.TabPage();
            this.rowsOptions = new ModTether.Forms.OptionRows();
            this.tabBackups = new System.Windows.Forms.TabPage();
            this.lblBackups = new System.Windows.Forms.Label();
            this.listBackups = new System.Windows.Forms.ListView();
            this.colMade = new System.Windows.Forms.ColumnHeader();
            this.colWhat = new System.Windows.Forms.ColumnHeader();
            this.colSize = new System.Windows.Forms.ColumnHeader();
            this.colWhy = new System.Windows.Forms.ColumnHeader();
            this.colMatch = new System.Windows.Forms.ColumnHeader();
            this.pnlBackupButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnKeep = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlProgress.SuspendLayout();
            this.tabsStrongbox.SuspendLayout();
            this.tabOptions.SuspendLayout();
            this.tabBackups.SuspendLayout();
            this.pnlBackupButtons.SuspendLayout();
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
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Size = new System.Drawing.Size(718, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Strongbox";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(716, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "Back up your game, saves and settings, and put them back if something goes wrong";
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // pnlButtons
            // 
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 66);
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(0, 10, 0, 6);
            this.pnlButtons.Size = new System.Drawing.Size(742, 52);
            this.pnlButtons.TabIndex = 1;
            this.pnlButtons.Controls.Add(this.btnBackUp);
            this.pnlButtons.Controls.Add(this.btnOpen);
            this.pnlButtons.Controls.Add(this.lblRoom);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnBackUp
            // 
            this.btnBackUp.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnBackUp.Size = new System.Drawing.Size(140, 32);
            this.btnBackUp.TabIndex = 0;
            this.btnBackUp.Text = "Back up now...";
            this.btnBackUp.UseVisualStyleBackColor = true;
            this.btnBackUp.Click += new System.EventHandler(this.btnBackUp_Click);
            this.toolTip.SetToolTip(this.btnBackUp, "Shows what will be backed up, and asks before it starts");
            this.btnBackUp.Name = "btnBackUp";
            // 
            // btnOpen
            // 
            this.btnOpen.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnOpen.Size = new System.Drawing.Size(120, 32);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "Open folder";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            this.toolTip.SetToolTip(this.btnOpen, "Opens the chosen backup, or the folder they are all in");
            this.btnOpen.Name = "btnOpen";
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Margin = new System.Windows.Forms.Padding(6, 0, 0, 4);
            this.lblRoom.TabIndex = 2;
            this.lblRoom.Text = "Ticked:";
            this.lblRoom.UseMnemonic = false;
            this.lblRoom.Name = "lblRoom";
            this.toolTip.SetToolTip(this.lblRoom, "The full size of what is ticked. Files that haven't changed since an earlier backup don't need the room again");
            // 
            // pnlProgress
            // 
            this.pnlProgress.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProgress.Location = new System.Drawing.Point(0, 118);
            this.pnlProgress.Size = new System.Drawing.Size(742, 60);
            this.pnlProgress.TabIndex = 2;
            this.pnlProgress.Visible = false;
            this.pnlProgress.Controls.Add(this.lblProgress);
            this.pnlProgress.Controls.Add(this.pnlBar);
            this.pnlProgress.Controls.Add(this.btnStop);
            this.pnlProgress.Name = "pnlProgress";
            // 
            // lblProgress
            // 
            this.lblProgress.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblProgress.AutoEllipsis = true;
            this.lblProgress.Location = new System.Drawing.Point(4, 4);
            this.lblProgress.Size = new System.Drawing.Size(620, 20);
            this.lblProgress.TabIndex = 0;
            this.lblProgress.Text = "Working...";
            this.lblProgress.UseMnemonic = false;
            this.lblProgress.Name = "lblProgress";
            // 
            // pnlBar
            // 
            this.pnlBar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlBar.Location = new System.Drawing.Point(6, 30);
            this.pnlBar.Size = new System.Drawing.Size(616, 16);
            this.pnlBar.TabIndex = 1;
            this.pnlBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBar_Paint);
            this.pnlBar.Name = "pnlBar";
            // 
            // btnStop
            // 
            this.btnStop.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnStop.Location = new System.Drawing.Point(632, 14);
            this.btnStop.Size = new System.Drawing.Size(100, 32);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "Stop...";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            this.toolTip.SetToolTip(this.btnStop, "Pauses, and asks whether to carry on or to stop and undo it");
            this.btnStop.Name = "btnStop";
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Margin = new System.Windows.Forms.Padding(0);
            this.lblNotice.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblNotice.TabIndex = 3;
            this.lblNotice.Text = "";
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Visible = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // tabsStrongbox
            // 
            this.tabsStrongbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsStrongbox.Location = new System.Drawing.Point(0, 178);
            this.tabsStrongbox.SelectedIndex = 0;
            this.tabsStrongbox.Size = new System.Drawing.Size(742, 441);
            this.tabsStrongbox.TabIndex = 4;
            this.tabsStrongbox.Controls.Add(this.tabOptions);
            this.tabsStrongbox.Controls.Add(this.tabBackups);
            this.tabsStrongbox.SelectedIndexChanged += new System.EventHandler(this.tabsStrongbox_SelectedIndexChanged);
            this.tabsStrongbox.Name = "tabsStrongbox";
            // 
            // tabOptions
            // 
            this.tabOptions.Location = new System.Drawing.Point(4, 24);
            this.tabOptions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabOptions.Size = new System.Drawing.Size(734, 413);
            this.tabOptions.TabIndex = 0;
            this.tabOptions.Text = "What to back up";
            this.tabOptions.UseVisualStyleBackColor = true;
            this.tabOptions.Controls.Add(this.rowsOptions);
            this.tabOptions.Name = "tabOptions";
            // 
            // rowsOptions
            // 
            this.rowsOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowsOptions.Location = new System.Drawing.Point(4, 4);
            this.rowsOptions.Size = new System.Drawing.Size(726, 405);
            this.rowsOptions.TabIndex = 0;
            this.rowsOptions.Name = "rowsOptions";
            // 
            // tabBackups
            // 
            this.tabBackups.Location = new System.Drawing.Point(4, 24);
            this.tabBackups.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tabBackups.Size = new System.Drawing.Size(734, 413);
            this.tabBackups.TabIndex = 1;
            this.tabBackups.Text = "Your backups";
            this.tabBackups.UseVisualStyleBackColor = true;
            this.tabBackups.Controls.Add(this.listBackups);
            this.tabBackups.Controls.Add(this.pnlBackupButtons);
            this.tabBackups.Controls.Add(this.lblBackups);
            this.tabBackups.Name = "tabBackups";
            // 
            // lblBackups
            // 
            this.lblBackups.AutoSize = true;
            this.lblBackups.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBackups.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblBackups.TabIndex = 0;
            this.lblBackups.Text = "No backups in this folder yet.";
            this.lblBackups.Name = "lblBackups";
            // 
            // listBackups
            // 
            this.listBackups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBackups.FullRowSelect = true;
            this.listBackups.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listBackups.HideSelection = false;
            this.listBackups.MultiSelect = false;
            this.listBackups.OwnerDraw = true;
            this.listBackups.ShowItemToolTips = true;
            this.listBackups.Size = new System.Drawing.Size(718, 300);
            this.listBackups.TabIndex = 1;
            this.listBackups.UseCompatibleStateImageBehavior = false;
            this.listBackups.View = System.Windows.Forms.View.Details;
            this.listBackups.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMade,
            this.colWhat,
            this.colSize,
            this.colWhy,
            this.colMatch});
            this.listBackups.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listBackups_DrawColumnHeader);
            this.listBackups.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listBackups_DrawSubItem);
            this.listBackups.SelectedIndexChanged += new System.EventHandler(this.listBackups_SelectedIndexChanged);
            this.listBackups.DoubleClick += new System.EventHandler(this.btnRestore_Click);
            this.listBackups.Resize += new System.EventHandler(this.listBackups_Resize);
            this.listBackups.Name = "listBackups";
            // 
            // colMade
            // 
            this.colMade.Text = "Made";
            this.colMade.Width = 110;
            // 
            // colWhat
            // 
            this.colWhat.Text = "What is in it";
            this.colWhat.Width = 240;
            // 
            // colSize
            // 
            this.colSize.Text = "Size";
            this.colSize.Width = 80;
            // 
            // colWhy
            // 
            this.colWhy.Text = "Why";
            this.colWhy.Width = 150;
            // 
            // colMatch
            // 
            this.colMatch.Text = "Check";
            this.colMatch.Width = 120;
            // 
            // pnlBackupButtons
            // 
            this.pnlBackupButtons.AutoSize = true;
            this.pnlBackupButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBackupButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlBackupButtons.Size = new System.Drawing.Size(718, 44);
            this.pnlBackupButtons.TabIndex = 2;
            this.pnlBackupButtons.Controls.Add(this.btnRestore);
            this.pnlBackupButtons.Controls.Add(this.btnCheck);
            this.pnlBackupButtons.Controls.Add(this.btnKeep);
            this.pnlBackupButtons.Controls.Add(this.btnDelete);
            this.pnlBackupButtons.Name = "pnlBackupButtons";
            // 
            // btnRestore
            // 
            this.btnRestore.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnRestore.Size = new System.Drawing.Size(110, 32);
            this.btnRestore.TabIndex = 0;
            this.btnRestore.Text = "Restore...";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            this.toolTip.SetToolTip(this.btnRestore, "Choose what to put back. It asks again before anything is changed");
            this.btnRestore.Name = "btnRestore";
            // 
            // btnCheck
            // 
            this.btnCheck.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCheck.Size = new System.Drawing.Size(110, 32);
            this.btnCheck.TabIndex = 1;
            this.btnCheck.Text = "Check it...";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            this.toolTip.SetToolTip(this.btnCheck, "Reads every file in the backup and compares it with its checksum");
            this.btnCheck.Name = "btnCheck";
            // 
            // btnKeep
            // 
            this.btnKeep.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnKeep.Size = new System.Drawing.Size(110, 32);
            this.btnKeep.TabIndex = 2;
            this.btnKeep.Text = "Keep";
            this.btnKeep.UseVisualStyleBackColor = true;
            this.btnKeep.Click += new System.EventHandler(this.btnKeep_Click);
            this.toolTip.SetToolTip(this.btnKeep, "Kept backups are never deleted to make room for new ones");
            this.btnKeep.Name = "btnKeep";
            // 
            // btnDelete
            // 
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete...";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.toolTip.SetToolTip(this.btnDelete, "Deletes this backup");
            this.btnDelete.Name = "btnDelete";
            // 
            // StrongboxForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 619);
            this.Controls.Add(this.tabsStrongbox);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StrongboxForm";
            this.ShowInTaskbar = false;
            this.Text = "Strongbox";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.pnlProgress.ResumeLayout(false);
            this.pnlProgress.PerformLayout();
            this.tabsStrongbox.ResumeLayout(false);
            this.tabsStrongbox.PerformLayout();
            this.tabOptions.ResumeLayout(false);
            this.tabOptions.PerformLayout();
            this.tabBackups.ResumeLayout(false);
            this.tabBackups.PerformLayout();
            this.pnlBackupButtons.ResumeLayout(false);
            this.pnlBackupButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnBackUp;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Panel pnlBar;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblNotice;
        private ModTether.Forms.ThemedTabControl tabsStrongbox;
        private System.Windows.Forms.TabPage tabOptions;
        private ModTether.Forms.OptionRows rowsOptions;
        private System.Windows.Forms.TabPage tabBackups;
        private System.Windows.Forms.Label lblBackups;
        private System.Windows.Forms.ListView listBackups;
        private System.Windows.Forms.ColumnHeader colMade;
        private System.Windows.Forms.ColumnHeader colWhat;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.ColumnHeader colWhy;
        private System.Windows.Forms.ColumnHeader colMatch;
        private System.Windows.Forms.FlowLayoutPanel pnlBackupButtons;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnKeep;
        private System.Windows.Forms.Button btnDelete;
    }
}
