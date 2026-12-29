namespace ModTether.Forms
{
    partial class AboutForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblUnofficial = new System.Windows.Forms.Label();
            this.lnkReleases = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(460, 104);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Controls.Add(this.picIcon);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblVersion);
            // 
            // picIcon
            // 
            this.picIcon.Location = new System.Drawing.Point(20, 20);
            this.picIcon.Size = new System.Drawing.Size(64, 64);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIcon.TabIndex = 0;
            this.picIcon.TabStop = false;
            this.picIcon.Name = "picIcon";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(100, 24);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "ModTether";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVersion.Location = new System.Drawing.Point(103, 60);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "A mod manager for Fallout 4. Version 1.0 alpha";
            this.lblVersion.Name = "lblVersion";
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAuthor.Location = new System.Drawing.Point(20, 124);
            this.lblAuthor.TabIndex = 1;
            this.lblAuthor.Text = "Done by Adrian Tether, 2026";
            this.lblAuthor.Name = "lblAuthor";
            // 
            // lblMessage
            // 
            this.lblMessage.Location = new System.Drawing.Point(20, 156);
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMessage.Size = new System.Drawing.Size(420, 48);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.Text = "I've been wanting to do this for a long while now, and I've finally got it done!";
            this.lblMessage.Name = "lblMessage";
            // 
            // lblUnofficial
            // 
            this.lblUnofficial.Location = new System.Drawing.Point(20, 214);
            this.lblUnofficial.Size = new System.Drawing.Size(420, 38);
            this.lblUnofficial.TabIndex = 3;
            this.lblUnofficial.Text = "An unofficial, fan-made tool. Not connected with Bethesda or Nexus Mods.";
            this.lblUnofficial.Name = "lblUnofficial";
            // 
            // lnkReleases
            // 
            this.lnkReleases.Location = new System.Drawing.Point(20, 254);
            this.lnkReleases.Size = new System.Drawing.Size(420, 22);
            this.lnkReleases.TabIndex = 4;
            this.lnkReleases.TabStop = true;
            this.lnkReleases.Text = "https://github.com/adriantether/ModTether/releases";
            this.lnkReleases.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkReleases_LinkClicked);
            this.lnkReleases.Name = "lnkReleases";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(344, 290);
            this.btnClose.Size = new System.Drawing.Size(96, 32);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // AboutForm
            // 
            this.AcceptButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(460, 336);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblUnofficial);
            this.Controls.Add(this.lnkReleases);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "About ModTether";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblUnofficial;
        private System.Windows.Forms.LinkLabel lnkReleases;
        private System.Windows.Forms.Button btnClose;
    }
}
