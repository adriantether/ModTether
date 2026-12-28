namespace ModTether.Forms
{
    partial class NexusForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblIntro = new System.Windows.Forms.Label();
            this.lblKey = new System.Windows.Forms.Label();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.chkShow = new ModTether.Forms.ThemedCheckBox();
            this.chkRemember = new ModTether.Forms.ThemedCheckBox();
            this.lnkKeyPage = new System.Windows.Forms.LinkLabel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnLogIn = new System.Windows.Forms.Button();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.btnForget = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(464, 48);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(16, 10);
            this.lblTitle.Size = new System.Drawing.Size(430, 30);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Nexus Mods account";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblIntro
            // 
            this.lblIntro.Location = new System.Drawing.Point(18, 62);
            this.lblIntro.Size = new System.Drawing.Size(428, 42);
            this.lblIntro.TabIndex = 1;
            this.lblIntro.Text = "Paste in your personal API key from Nexus Mods.";
            this.lblIntro.UseMnemonic = false;
            this.lblIntro.Name = "lblIntro";
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.Location = new System.Drawing.Point(18, 114);
            this.lblKey.TabIndex = 2;
            this.lblKey.Text = "&API key";
            this.lblKey.Name = "lblKey";
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(20, 136);
            this.txtKey.MaxLength = 1000;
            this.txtKey.Size = new System.Drawing.Size(350, 23);
            this.txtKey.TabIndex = 3;
            this.txtKey.TextChanged += new System.EventHandler(this.txtKey_TextChanged);
            this.txtKey.Name = "txtKey";
            // 
            // chkShow
            // 
            this.chkShow.Location = new System.Drawing.Point(380, 135);
            this.chkShow.Size = new System.Drawing.Size(70, 24);
            this.chkShow.TabIndex = 4;
            this.chkShow.Text = "Show";
            this.chkShow.CheckedChanged += new System.EventHandler(this.chkShow_CheckedChanged);
            this.chkShow.Name = "chkShow";
            // 
            // chkRemember
            // 
            this.chkRemember.Checked = true;
            this.chkRemember.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRemember.Location = new System.Drawing.Point(20, 168);
            this.chkRemember.Size = new System.Drawing.Size(230, 24);
            this.chkRemember.TabIndex = 5;
            this.chkRemember.Text = "Remember me on this PC";
            this.chkRemember.Name = "chkRemember";
            // 
            // lnkKeyPage
            // 
            this.lnkKeyPage.AutoSize = true;
            this.lnkKeyPage.Location = new System.Drawing.Point(300, 171);
            this.lnkKeyPage.TabIndex = 6;
            this.lnkKeyPage.TabStop = true;
            this.lnkKeyPage.Text = "Get a key from Nexus";
            this.lnkKeyPage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkKeyPage_LinkClicked);
            this.lnkKeyPage.Name = "lnkKeyPage";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(18, 202);
            this.lblStatus.Size = new System.Drawing.Size(428, 40);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "";
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // btnLogIn
            // 
            this.btnLogIn.Location = new System.Drawing.Point(226, 252);
            this.btnLogIn.Size = new System.Drawing.Size(106, 32);
            this.btnLogIn.TabIndex = 8;
            this.btnLogIn.Text = "Log in";
            this.btnLogIn.UseVisualStyleBackColor = true;
            this.btnLogIn.Click += new System.EventHandler(this.btnLogIn_Click);
            this.btnLogIn.Name = "btnLogIn";
            // 
            // btnSignOut
            // 
            this.btnSignOut.Location = new System.Drawing.Point(226, 252);
            this.btnSignOut.Size = new System.Drawing.Size(106, 32);
            this.btnSignOut.TabIndex = 9;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = true;
            this.btnSignOut.Visible = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            this.btnSignOut.Name = "btnSignOut";
            // 
            // btnForget
            // 
            this.btnForget.Location = new System.Drawing.Point(20, 252);
            this.btnForget.Size = new System.Drawing.Size(106, 32);
            this.btnForget.TabIndex = 11;
            this.btnForget.Text = "Forget key...";
            this.btnForget.UseVisualStyleBackColor = true;
            this.btnForget.Visible = false;
            this.btnForget.Click += new System.EventHandler(this.btnForget_Click);
            this.btnForget.Name = "btnForget";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(340, 252);
            this.btnClose.Size = new System.Drawing.Size(106, 32);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // NexusForm
            // 
            this.AcceptButton = this.btnLogIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(464, 298);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblIntro);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.chkShow);
            this.Controls.Add(this.chkRemember);
            this.Controls.Add(this.lnkKeyPage);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnLogIn);
            this.Controls.Add(this.btnSignOut);
            this.Controls.Add(this.btnForget);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NexusForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nexus Mods account";
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private ModTether.Forms.ThemedCheckBox chkShow;
        private ModTether.Forms.ThemedCheckBox chkRemember;
        private System.Windows.Forms.LinkLabel lnkKeyPage;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnLogIn;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Button btnForget;
        private System.Windows.Forms.Button btnClose;
    }
}
