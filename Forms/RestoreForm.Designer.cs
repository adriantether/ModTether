namespace ModTether.Forms
{
    partial class RestoreForm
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
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.lblUnknown = new System.Windows.Forms.Label();
            this.pnlParts = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.tableMain.SuspendLayout();
            this.pnlParts.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.AutoSize = true;
            this.tableMain.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableMain.Controls.Add(this.lblQuestion, 0, 0);
            this.tableMain.Controls.Add(this.lblUnknown, 0, 1);
            this.tableMain.Controls.Add(this.pnlParts, 0, 2);
            this.tableMain.Controls.Add(this.lblNote, 0, 3);
            this.tableMain.Controls.Add(this.pnlButtons, 0, 4);
            this.tableMain.Location = new System.Drawing.Point(0, 0);
            this.tableMain.Padding = new System.Windows.Forms.Padding(14, 14, 14, 10);
            this.tableMain.RowCount = 5;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableMain.Size = new System.Drawing.Size(460, 300);
            this.tableMain.TabIndex = 0;
            this.tableMain.Name = "tableMain";
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "What do you want back?";
            this.lblQuestion.UseMnemonic = false;
            this.lblQuestion.Name = "lblQuestion";
            // 
            // lblUnknown
            // 
            this.lblUnknown.AutoSize = true;
            this.lblUnknown.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblUnknown.MaximumSize = new System.Drawing.Size(440, 0);
            this.lblUnknown.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblUnknown.TabIndex = 1;
            this.lblUnknown.Text = "This backup isn't in the log on this PC, so it may have been made on another one. Its files are still checked before anything is changed.";
            this.lblUnknown.Name = "lblUnknown";
            // 
            // pnlParts
            // 
            this.pnlParts.AutoSize = true;
            this.pnlParts.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlParts.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlParts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlParts.MinimumSize = new System.Drawing.Size(440, 0);
            this.pnlParts.TabIndex = 2;
            this.pnlParts.WrapContents = false;
            this.pnlParts.Name = "pnlParts";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblNote.MaximumSize = new System.Drawing.Size(440, 0);
            this.lblNote.TabIndex = 3;
            this.lblNote.Text = "The installed mods and the main game folder go back to exactly how they were, so tick them together with the plugin list. Saved games you made since stay where they are.";
            this.lblNote.Name = "lblNote";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlButtons.Margin = new System.Windows.Forms.Padding(0);
            this.pnlButtons.TabIndex = 4;
            this.pnlButtons.Controls.Add(this.btnNext);
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Name = "btnCancel";
            // 
            // btnNext
            // 
            this.btnNext.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnNext.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnNext.Size = new System.Drawing.Size(100, 32);
            this.btnNext.TabIndex = 0;
            this.btnNext.Text = "Next...";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Name = "btnNext";
            // 
            // RestoreForm
            // 
            this.AcceptButton = this.btnNext;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(468, 300);
            this.Controls.Add(this.tableMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RestoreForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Restore a backup";
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.pnlParts.ResumeLayout(false);
            this.pnlParts.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Label lblUnknown;
        private System.Windows.Forms.FlowLayoutPanel pnlParts;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnNext;
    }
}
