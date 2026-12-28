namespace ModTether.Forms
{
    partial class FlashbackPhotoForm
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
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblMods = new System.Windows.Forms.Label();
            this.txtMods = new System.Windows.Forms.TextBox();
            this.btnNewer = new System.Windows.Forms.Button();
            this.btnOlder = new System.Windows.Forms.Button();
            this.btnPicture = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(980, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(956, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(954, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // picPhoto
            // 
            this.picPhoto.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.picPhoto.Location = new System.Drawing.Point(12, 78);
            this.picPhoto.Size = new System.Drawing.Size(640, 384);
            this.picPhoto.TabIndex = 1;
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabStop = false;
            this.picPhoto.Paint += new System.Windows.Forms.PaintEventHandler(this.picPhoto_Paint);
            this.picPhoto.Name = "picPhoto";
            // 
            // lblDetails
            // 
            this.lblDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblDetails.Location = new System.Drawing.Point(664, 78);
            this.lblDetails.Size = new System.Drawing.Size(304, 172);
            this.lblDetails.TabIndex = 2;
            this.lblDetails.UseMnemonic = false;
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.Name = "lblDetails";
            // 
            // lblMods
            // 
            this.lblMods.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblMods.Location = new System.Drawing.Point(664, 254);
            this.lblMods.Size = new System.Drawing.Size(304, 36);
            this.lblMods.TabIndex = 3;
            this.lblMods.UseMnemonic = false;
            this.lblMods.Name = "lblMods";
            // 
            // txtMods
            // 
            this.txtMods.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.txtMods.Location = new System.Drawing.Point(664, 292);
            this.txtMods.Size = new System.Drawing.Size(304, 170);
            this.txtMods.TabIndex = 4;
            this.txtMods.Multiline = true;
            this.txtMods.ReadOnly = true;
            this.txtMods.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMods.WordWrap = false;
            this.txtMods.Name = "txtMods";
            // 
            // btnNewer
            // 
            this.btnNewer.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnNewer.Location = new System.Drawing.Point(12, 474);
            this.btnNewer.Size = new System.Drawing.Size(100, 32);
            this.btnNewer.TabIndex = 5;
            this.btnNewer.Text = "< Newer";
            this.btnNewer.UseVisualStyleBackColor = true;
            this.btnNewer.Click += new System.EventHandler(this.btnNewer_Click);
            this.toolTip.SetToolTip(this.btnNewer, "The save after this one");
            this.btnNewer.Name = "btnNewer";
            // 
            // btnOlder
            // 
            this.btnOlder.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnOlder.Location = new System.Drawing.Point(118, 474);
            this.btnOlder.Size = new System.Drawing.Size(100, 32);
            this.btnOlder.TabIndex = 6;
            this.btnOlder.Text = "Older >";
            this.btnOlder.UseVisualStyleBackColor = true;
            this.btnOlder.Click += new System.EventHandler(this.btnOlder_Click);
            this.toolTip.SetToolTip(this.btnOlder, "The save before this one");
            this.btnOlder.Name = "btnOlder";
            // 
            // btnPicture
            // 
            this.btnPicture.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnPicture.Location = new System.Drawing.Point(242, 474);
            this.btnPicture.Size = new System.Drawing.Size(130, 32);
            this.btnPicture.TabIndex = 7;
            this.btnPicture.Text = "Keep picture...";
            this.btnPicture.UseVisualStyleBackColor = true;
            this.btnPicture.Click += new System.EventHandler(this.btnPicture_Click);
            this.toolTip.SetToolTip(this.btnPicture, "Saves the picture as a file of its own");
            this.btnPicture.Name = "btnPicture";
            // 
            // btnShow
            // 
            this.btnShow.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnShow.Location = new System.Drawing.Point(378, 474);
            this.btnShow.Size = new System.Drawing.Size(120, 32);
            this.btnShow.TabIndex = 8;
            this.btnShow.Text = "Show in folder";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            this.toolTip.SetToolTip(this.btnShow, "Shows the save file in Windows");
            this.btnShow.Name = "btnShow";
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnDelete.Location = new System.Drawing.Point(504, 474);
            this.btnDelete.Size = new System.Drawing.Size(110, 32);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete...";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.toolTip.SetToolTip(this.btnDelete, "Puts this save in the Recycle Bin");
            this.btnDelete.Name = "btnDelete";
            // 
            // btnCopy
            // 
            this.btnCopy.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnCopy.Location = new System.Drawing.Point(620, 474);
            this.btnCopy.Size = new System.Drawing.Size(150, 32);
            this.btnCopy.TabIndex = 10;
            this.btnCopy.Text = "Copy to the game...";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            this.toolTip.SetToolTip(this.btnCopy, "Copies this save to the folder that the game uses");
            this.btnCopy.Name = "btnCopy";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.Location = new System.Drawing.Point(868, 474);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // FlashbackPhotoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(980, 518);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(910, 460);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Flashback";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.picPhoto);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.lblMods);
            this.Controls.Add(this.txtMods);
            this.Controls.Add(this.btnNewer);
            this.Controls.Add(this.btnOlder);
            this.Controls.Add(this.btnPicture);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnClose);
            this.Name = "FlashbackPhotoForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblMods;
        private System.Windows.Forms.TextBox txtMods;
        private System.Windows.Forms.Button btnNewer;
        private System.Windows.Forms.Button btnOlder;
        private System.Windows.Forms.Button btnPicture;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnClose;
    }
}
