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
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.pnlText = new System.Windows.Forms.Panel();
            this.lblText = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnSecond = new System.Windows.Forms.Button();
            this.btnThird = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.pnlText.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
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
            this.pnlText.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Panel pnlText;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnSecond;
        private System.Windows.Forms.Button btnThird;
    }
}
