namespace ModTether.Forms
{
    partial class InstallOptionsForm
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
            this.lblStep = new System.Windows.Forms.Label();
            this.lblOptionName = new System.Windows.Forms.Label();
            this.splitOptions = new System.Windows.Forms.SplitContainer();
            this.pnlOptions = new System.Windows.Forms.FlowLayoutPanel();
            this.picOption = new System.Windows.Forms.PictureBox();
            this.txtOption = new System.Windows.Forms.TextBox();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitOptions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOption)).BeginInit();
            this.splitOptions.Panel1.SuspendLayout();
            this.splitOptions.Panel2.SuspendLayout();
            this.splitOptions.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStep
            // 
            this.lblStep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(38)))), ((int)(((byte)(32)))));
            this.lblStep.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStep.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(240)))), ((int)(((byte)(170)))));
            this.lblStep.Location = new System.Drawing.Point(0, 0);
            this.lblStep.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblStep.Size = new System.Drawing.Size(844, 42);
            this.lblStep.TabIndex = 0;
            this.lblStep.Text = "Step";
            this.lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStep.UseMnemonic = false;
            this.lblStep.Name = "lblStep";
            // 
            // splitOptions
            // 
            this.splitOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitOptions.Location = new System.Drawing.Point(0, 42);
            this.splitOptions.Size = new System.Drawing.Size(844, 471);
            this.splitOptions.SplitterDistance = 400;
            this.splitOptions.TabIndex = 1;
            this.splitOptions.Name = "splitOptions";
            this.splitOptions.Panel1.Controls.Add(this.pnlOptions);
            this.splitOptions.Panel2.Controls.Add(this.txtOption);
            this.splitOptions.Panel2.Controls.Add(this.picOption);
            this.splitOptions.Panel2.Controls.Add(this.lblOptionName);
            this.splitOptions.Panel2.Padding = new System.Windows.Forms.Padding(4, 10, 12, 0);
            // 
            // pnlOptions
            // 
            this.pnlOptions.AutoScroll = true;
            this.pnlOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOptions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlOptions.Padding = new System.Windows.Forms.Padding(10);
            this.pnlOptions.Size = new System.Drawing.Size(400, 471);
            this.pnlOptions.TabIndex = 0;
            this.pnlOptions.WrapContents = false;
            this.pnlOptions.Name = "pnlOptions";
            // 
            // lblOptionName
            // 
            this.lblOptionName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOptionName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblOptionName.Location = new System.Drawing.Point(4, 10);
            this.lblOptionName.Size = new System.Drawing.Size(424, 24);
            this.lblOptionName.TabIndex = 0;
            this.lblOptionName.UseMnemonic = false;
            this.lblOptionName.Name = "lblOptionName";
            // 
            // picOption
            // 
            this.picOption.Dock = System.Windows.Forms.DockStyle.Top;
            this.picOption.Location = new System.Drawing.Point(4, 34);
            this.picOption.Size = new System.Drawing.Size(424, 240);
            this.picOption.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOption.TabIndex = 1;
            this.picOption.TabStop = false;
            this.picOption.Visible = false;
            this.picOption.Name = "picOption";
            // 
            // txtOption
            // 
            this.txtOption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOption.Multiline = true;
            this.txtOption.ReadOnly = true;
            this.txtOption.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOption.TabIndex = 2;
            this.txtOption.Name = "txtOption";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 513);
            this.pnlBottom.Size = new System.Drawing.Size(844, 52);
            this.pnlBottom.TabIndex = 2;
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Controls.Add(this.btnBack);
            this.pnlBottom.Controls.Add(this.btnNext);
            this.pnlBottom.Controls.Add(this.btnCancel);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.Location = new System.Drawing.Point(516, 10);
            this.btnBack.Size = new System.Drawing.Size(100, 32);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "< Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Name = "btnBack";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.Location = new System.Drawing.Point(622, 10);
            this.btnNext.Size = new System.Drawing.Size(100, 32);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Next >";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Name = "btnNext";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(732, 10);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Name = "btnCancel";
            // 
            // InstallOptionsForm
            // 
            this.AcceptButton = this.btnNext;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(844, 565);
            this.Controls.Add(this.splitOptions);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.lblStep);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(640, 440);
            this.Name = "InstallOptionsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Install options";
            this.splitOptions.Panel1.ResumeLayout(false);
            this.splitOptions.Panel2.ResumeLayout(false);
            this.splitOptions.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitOptions)).EndInit();
            this.splitOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOption)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Label lblOptionName;
        private System.Windows.Forms.SplitContainer splitOptions;
        private System.Windows.Forms.FlowLayoutPanel pnlOptions;
        private System.Windows.Forms.PictureBox picOption;
        private System.Windows.Forms.TextBox txtOption;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnCancel;
    }
}
