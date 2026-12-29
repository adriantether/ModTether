namespace ModTether.Forms
{
    partial class ProjectFilesForm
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
            this.keyTextures = new ModTether.Forms.TextureKey();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnLive = new System.Windows.Forms.Button();
            this.btnTakeOut = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.cboKind = new ModTether.Forms.ThemedComboBox();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.listFiles = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.colSize = new System.Windows.Forms.ColumnHeader();
            this.colPlace = new System.Windows.Forms.ColumnHeader();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblFile = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnFromGame = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnGuide = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(860, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(836, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Look inside";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(834, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // keyTextures
            // 
            this.keyTextures.Dock = System.Windows.Forms.DockStyle.Top;
            this.keyTextures.Size = new System.Drawing.Size(860, 30);
            this.keyTextures.TabIndex = 80;
            this.keyTextures.TabStop = false;
            this.keyTextures.Name = "keyTextures";
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(860, 50);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 10, 12, 4);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.btnOpen);
            this.pnlTop.Controls.Add(this.btnLive);
            this.pnlTop.Controls.Add(this.btnTakeOut);
            this.pnlTop.Controls.Add(this.btnShow);
            this.pnlTop.Controls.Add(this.cboKind);
            this.pnlTop.Controls.Add(this.lblFind);
            this.pnlTop.Controls.Add(this.txtFind);
            this.pnlTop.Name = "pnlTop";
            // 
            // btnOpen
            // 
            this.btnOpen.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnOpen.Size = new System.Drawing.Size(100, 32);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            this.toolTip.SetToolTip(this.btnOpen, "Opens the selected file in the right program, such as Paint.NET for a texture. Save it there with the same name in the same place.");
            this.btnOpen.Name = "btnOpen";
            // 
            // btnLive
            // 
            this.btnLive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnLive.Size = new System.Drawing.Size(110, 32);
            this.btnLive.TabIndex = 1;
            this.btnLive.Text = "Live view...";
            this.btnLive.UseVisualStyleBackColor = true;
            this.btnLive.Click += new System.EventHandler(this.btnLive_Click);
            this.toolTip.SetToolTip(this.btnLive, "For a texture: shows it in 3D on the item that it belongs to, and shows it again each time you save it in Paint.NET.");
            this.btnLive.Name = "btnLive";
            // 
            // btnTakeOut
            // 
            this.btnTakeOut.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnTakeOut.Size = new System.Drawing.Size(150, 32);
            this.btnTakeOut.TabIndex = 1;
            this.btnTakeOut.Text = "Take out of archive";
            this.btnTakeOut.UseVisualStyleBackColor = true;
            this.btnTakeOut.Click += new System.EventHandler(this.btnTakeOut_Click);
            this.toolTip.SetToolTip(this.btnTakeOut, "A file inside an archive can't be changed. This puts a copy of it in your project that can be, and the game uses your copy.");
            this.btnTakeOut.Name = "btnTakeOut";
            // 
            // btnShow
            // 
            this.btnShow.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnShow.Size = new System.Drawing.Size(130, 32);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Show in folder";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            this.toolTip.SetToolTip(this.btnShow, "Opens the folder with the selected file in Windows. With nothing selected, it opens the folder where your mod's files go.");
            this.btnShow.Name = "btnShow";
            // 
            // cboKind
            // 
            this.cboKind.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.cboKind.Size = new System.Drawing.Size(190, 24);
            this.cboKind.TabIndex = 3;
            this.cboKind.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            this.toolTip.SetToolTip(this.cboKind, "Shows only one kind of file, such as the colour textures.");
            this.cboKind.Name = "cboKind";
            // 
            // lblFind
            // 
            this.lblFind.Margin = new System.Windows.Forms.Padding(0, 8, 4, 4);
            this.lblFind.TabIndex = 4;
            this.lblFind.Text = "Find";
            this.lblFind.AutoSize = true;
            this.lblFind.Name = "lblFind";
            // 
            // txtFind
            // 
            this.txtFind.Margin = new System.Windows.Forms.Padding(0, 5, 0, 4);
            this.txtFind.Size = new System.Drawing.Size(150, 23);
            this.txtFind.TabIndex = 5;
            this.txtFind.TextChanged += new System.EventHandler(this.filter_Changed);
            this.toolTip.SetToolTip(this.txtFind, "Type part of a name to find a file in this project.");
            this.txtFind.Name = "txtFind";
            // 
            // listFiles
            // 
            this.listFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listFiles.Size = new System.Drawing.Size(860, 400);
            this.listFiles.TabIndex = 2;
            this.listFiles.FullRowSelect = true;
            this.listFiles.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listFiles.HideSelection = false;
            this.listFiles.OwnerDraw = true;
            this.listFiles.UseCompatibleStateImageBehavior = false;
            this.listFiles.View = System.Windows.Forms.View.Details;
            this.listFiles.VirtualMode = true;
            this.listFiles.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(this.listFiles_RetrieveVirtualItem);
            this.listFiles.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listFiles_DrawColumnHeader);
            this.listFiles.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listFiles_DrawSubItem);
            this.listFiles.SelectedIndexChanged += new System.EventHandler(this.listFiles_SelectedIndexChanged);
            this.listFiles.VirtualItemsSelectionRangeChanged += new System.Windows.Forms.ListViewVirtualItemsSelectionRangeChangedEventHandler(this.listFiles_VirtualItemsSelectionRangeChanged);
            this.listFiles.ItemActivate += new System.EventHandler(this.listFiles_ItemActivate);
            this.listFiles.Resize += new System.EventHandler(this.listFiles_Resize);
            this.listFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colKind,
            this.colSize,
            this.colPlace});
            this.listFiles.Name = "listFiles";
            // 
            // colName
            // 
            this.colName.Text = "File";
            this.colName.Width = 440;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 110;
            // 
            // colSize
            // 
            this.colSize.Text = "Size";
            this.colSize.Width = 80;
            this.colSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colPlace
            // 
            this.colPlace.Text = "Where";
            this.colPlace.Width = 190;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Size = new System.Drawing.Size(860, 400);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.UseMnemonic = false;
            this.lblEmpty.Visible = false;
            this.lblEmpty.Name = "lblEmpty";
            // 
            // lblFile
            // 
            this.lblFile.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFile.Size = new System.Drawing.Size(860, 100);
            this.lblFile.TabIndex = 4;
            this.lblFile.Padding = new System.Windows.Forms.Padding(12, 8, 12, 0);
            this.lblFile.AutoEllipsis = true;
            this.lblFile.UseMnemonic = false;
            this.lblFile.Name = "lblFile";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.Location = new System.Drawing.Point(748, 4);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // btnFromGame
            // 
            this.btnFromGame.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnFromGame.Location = new System.Drawing.Point(570, 4);
            this.btnFromGame.Size = new System.Drawing.Size(172, 32);
            this.btnFromGame.TabIndex = 1;
            this.btnFromGame.Text = "Add from the game...";
            this.btnFromGame.UseVisualStyleBackColor = true;
            this.btnFromGame.Click += new System.EventHandler(this.btnFromGame_Click);
            this.toolTip.SetToolTip(this.btnFromGame, "Finds one of the game's own textures, models or sounds, and puts a copy in your project for you to change.");
            this.btnFromGame.Name = "btnFromGame";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblStatus.Location = new System.Drawing.Point(12, 10);
            this.lblStatus.Size = new System.Drawing.Size(420, 22);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(860, 46);
            this.pnlBottom.TabIndex = 5;
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Controls.Add(this.btnFromGame);
            this.pnlBottom.Controls.Add(this.btnGuide);
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // btnGuide
            // 
            this.btnGuide.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnGuide.Location = new System.Drawing.Point(444, 4);
            this.btnGuide.Size = new System.Drawing.Size(120, 32);
            this.btnGuide.TabIndex = 6;
            this.btnGuide.Text = "How it works...";
            this.btnGuide.UseVisualStyleBackColor = true;
            this.btnGuide.Click += new System.EventHandler(this.btnGuide_Click);
            this.toolTip.SetToolTip(this.btnGuide, "Explains this in plain words: the steps, which file to change, and what to try if you can't see your change.");
            this.btnGuide.Name = "btnGuide";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(860, 42);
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
            // ProjectFilesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(860, 644);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(640, 464);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Look inside";
            this.Controls.Add(this.listFiles);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.lblFile);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.keyTextures);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Name = "ProjectFilesForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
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
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private ModTether.Forms.TextureKey keyTextures;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnLive;
        private System.Windows.Forms.Button btnTakeOut;
        private System.Windows.Forms.Button btnShow;
        private ModTether.Forms.ThemedComboBox cboKind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.ListView listFiles;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.ColumnHeader colPlace;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnFromGame;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlBottom;
    }
}
