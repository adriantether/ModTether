namespace ModTether.Forms
{
    partial class ThemedMessage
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
            this.pnlWarning = new System.Windows.Forms.Panel();
            this.picWarning = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblWarning = new System.Windows.Forms.Label();
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.pnlText = new System.Windows.Forms.Panel();
            this.lblText = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnSecond = new System.Windows.Forms.Button();
            this.btnThird = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWarning)).BeginInit();
            this.pnlWarning.SuspendLayout();
            this.pnlText.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlWarning
            // 
            this.pnlWarning.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWarning.Location = new System.Drawing.Point(0, 0);
            this.pnlWarning.Size = new System.Drawing.Size(484, 120);
            this.pnlWarning.TabIndex = 2;
            this.pnlWarning.Visible = false;
            this.pnlWarning.Name = "pnlWarning";
            this.pnlWarning.Controls.Add(this.picWarning);
            this.pnlWarning.Controls.Add(this.lblHeading);
            this.pnlWarning.Controls.Add(this.lblWarning);
            // 
            // picWarning
            // 
            this.picWarning.Location = new System.Drawing.Point(16, 14);
            this.picWarning.Size = new System.Drawing.Size(40, 40);
            this.picWarning.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picWarning.TabIndex = 0;
            this.picWarning.TabStop = false;
            this.picWarning.Name = "picWarning";
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = false;
            this.lblHeading.Location = new System.Drawing.Point(68, 14);
            this.lblHeading.Size = new System.Drawing.Size(400, 40);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "WARNING";
            this.lblHeading.UseMnemonic = false;
            this.lblHeading.Name = "lblHeading";
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = false;
            this.lblWarning.Location = new System.Drawing.Point(68, 60);
            this.lblWarning.Size = new System.Drawing.Size(400, 50);
            this.lblWarning.TabIndex = 2;
            this.lblWarning.Text = "";
            this.lblWarning.UseMnemonic = false;
            this.lblWarning.Name = "lblWarning";
            // 
            // picIcon
            // 
            this.picIcon.Location = new System.Drawing.Point(18, 18);
            this.picIcon.Size = new System.Drawing.Size(36, 36);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIcon.TabIndex = 0;
            this.picIcon.TabStop = false;
            this.picIcon.Name = "picIcon";
            // 
            // pnlText
            // 
            this.pnlText.AutoScroll = true;
            this.pnlText.Location = new System.Drawing.Point(68, 18);
            this.pnlText.Size = new System.Drawing.Size(400, 60);
            this.pnlText.TabIndex = 1;
            this.pnlText.Name = "pnlText";
            this.pnlText.Controls.Add(this.lblText);
            // 
            // lblText
            // 
            this.lblText.AutoSize = false;
            this.lblText.Location = new System.Drawing.Point(0, 0);
            this.lblText.Size = new System.Drawing.Size(380, 40);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "Message";
            this.lblText.UseMnemonic = false;
            this.lblText.Name = "lblText";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlButtons.Location = new System.Drawing.Point(0, 100);
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(12, 8, 12, 0);
            this.pnlButtons.Size = new System.Drawing.Size(484, 50);
            this.pnlButtons.TabIndex = 0;
            this.pnlButtons.WrapContents = false;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Controls.Add(this.btnThird);
            this.pnlButtons.Controls.Add(this.btnSecond);
            this.pnlButtons.Controls.Add(this.btnFirst);
            // 
            // btnFirst
            // 
            this.btnFirst.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnFirst.Size = new System.Drawing.Size(96, 32);
            this.btnFirst.TabIndex = 0;
            this.btnFirst.Text = "Yes";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Name = "btnFirst";
            // 
            // btnSecond
            // 
            this.btnSecond.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnSecond.Size = new System.Drawing.Size(96, 32);
            this.btnSecond.TabIndex = 1;
            this.btnSecond.Text = "No";
            this.btnSecond.UseVisualStyleBackColor = true;
            this.btnSecond.Name = "btnSecond";
            // 
            // btnThird
            // 
            this.btnThird.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnThird.Size = new System.Drawing.Size(96, 32);
            this.btnThird.TabIndex = 2;
            this.btnThird.Text = "Cancel";
            this.btnThird.UseVisualStyleBackColor = true;
            this.btnThird.Name = "btnThird";
            // 
            // ThemedMessage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 150);
            this.Controls.Add(this.pnlText);
            this.Controls.Add(this.picIcon);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlWarning);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ThemedMessage";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Message";
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWarning)).EndInit();
            this.pnlWarning.ResumeLayout(false);
            this.pnlText.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlWarning;
        private System.Windows.Forms.PictureBox picWarning;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Panel pnlText;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnSecond;
        private System.Windows.Forms.Button btnThird;
    }
}
