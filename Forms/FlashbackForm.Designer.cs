namespace ModTether.Forms
{
    partial class FlashbackForm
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
            this.btnSaves = new System.Windows.Forms.Button();
            this.btnPictures = new System.Windows.Forms.Button();
            this.cboFolder = new ModTether.Forms.ThemedComboBox();
            this.cboGroup = new ModTether.Forms.ThemedComboBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.album = new ModTether.Forms.PhotoAlbum();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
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
            this.lblTitle.Text = "Flashback";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(716, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "Your saved games, as you left them";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(742, 46);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.btnSaves);
            this.pnlTop.Controls.Add(this.btnPictures);
            this.pnlTop.Controls.Add(this.cboFolder);
            this.pnlTop.Controls.Add(this.cboGroup);
            this.pnlTop.Controls.Add(this.btnShow);
            this.pnlTop.Controls.Add(this.btnCopy);
            this.pnlTop.Controls.Add(this.lblCount);
            this.pnlTop.Name = "pnlTop";
            // 
            // btnSaves
            // 
            this.btnSaves.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnSaves.Size = new System.Drawing.Size(110, 32);
            this.btnSaves.TabIndex = 0;
            this.btnSaves.Text = "Saved games";
            this.btnSaves.UseVisualStyleBackColor = true;
            this.btnSaves.Click += new System.EventHandler(this.btnSaves_Click);
            this.toolTip.SetToolTip(this.btnSaves, "The picture that the game took each time you saved");
            this.btnSaves.Name = "btnSaves";
            // 
            // btnPictures
            // 
            this.btnPictures.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.btnPictures.Size = new System.Drawing.Size(90, 32);
            this.btnPictures.TabIndex = 1;
            this.btnPictures.Text = "Pictures";
            this.btnPictures.UseVisualStyleBackColor = true;
            this.btnPictures.Click += new System.EventHandler(this.btnPictures_Click);
            this.toolTip.SetToolTip(this.btnPictures, "The pictures you took while playing, with Print Screen or Steam");
            this.btnPictures.Name = "btnPictures";
            // 
            // cboFolder
            // 
            this.cboFolder.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.cboFolder.Size = new System.Drawing.Size(170, 24);
            this.cboFolder.TabIndex = 2;
            this.cboFolder.SelectedIndexChanged += new System.EventHandler(this.cboFolder_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboFolder, "Which folder of saves to look at");
            this.cboFolder.Name = "cboFolder";
            // 
            // cboGroup
            // 
            this.cboGroup.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.cboGroup.Size = new System.Drawing.Size(130, 24);
            this.cboGroup.TabIndex = 3;
            this.cboGroup.SelectedIndexChanged += new System.EventHandler(this.cboGroup_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboGroup, "Shows only some of them");
            this.cboGroup.Name = "cboGroup";
            // 
            // btnShow
            // 
            this.btnShow.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnShow.Size = new System.Drawing.Size(120, 32);
            this.btnShow.TabIndex = 4;
            this.btnShow.Text = "Open folder";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            this.toolTip.SetToolTip(this.btnShow, "Shows the files in Windows");
            this.btnShow.Name = "btnShow";
            // 
            // btnCopy
            // 
            this.btnCopy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCopy.Size = new System.Drawing.Size(150, 32);
            this.btnCopy.TabIndex = 5;
            this.btnCopy.Text = "Copy to the game...";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Visible = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            this.toolTip.SetToolTip(this.btnCopy, "Copies the saves shown here to the folder that the game uses");
            this.btnCopy.Name = "btnCopy";
            // 
            // lblCount
            // 
            this.lblCount.Margin = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.lblCount.TabIndex = 6;
            this.lblCount.AutoSize = true;
            this.lblCount.UseMnemonic = false;
            this.lblCount.Name = "lblCount";
            // 
            // lblNote
            // 
            this.lblNote.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNote.Size = new System.Drawing.Size(16, 27);
            this.lblNote.TabIndex = 2;
            this.lblNote.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblNote.AutoSize = true;
            this.lblNote.UseMnemonic = false;
            this.lblNote.Visible = false;
            this.lblNote.Name = "lblNote";
            // 
            // album
            // 
            this.album.Dock = System.Windows.Forms.DockStyle.Fill;
            this.album.Size = new System.Drawing.Size(742, 500);
            this.album.TabIndex = 3;
            this.album.Name = "album";
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Size = new System.Drawing.Size(742, 500);
            this.lblEmpty.TabIndex = 4;
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.UseMnemonic = false;
            this.lblEmpty.Visible = false;
            this.lblEmpty.Name = "lblEmpty";
            // 
            // FlashbackForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 628);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Flashback";
            this.Controls.Add(this.album);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FlashbackForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Button btnSaves;
        private System.Windows.Forms.Button btnPictures;
        private ModTether.Forms.ThemedComboBox cboFolder;
        private ModTether.Forms.ThemedComboBox cboGroup;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblNote;
        private ModTether.Forms.PhotoAlbum album;
        private System.Windows.Forms.Label lblEmpty;
    }
}
