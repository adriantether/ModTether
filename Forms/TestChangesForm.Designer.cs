namespace ModTether.Forms
{
    partial class TestChangesForm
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
            this.lblAsk = new System.Windows.Forms.Label();
            this.listChanges = new System.Windows.Forms.ListView();
            this.colKeep = new System.Windows.Forms.ColumnHeader();
            this.colFile = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.colWhat = new System.Windows.Forms.ColumnHeader();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnGo = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(760, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(736, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Changes from the game";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(734, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // lblAsk
            // 
            this.lblAsk.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAsk.Location = new System.Drawing.Point(12, 76);
            this.lblAsk.Size = new System.Drawing.Size(736, 44);
            this.lblAsk.TabIndex = 1;
            this.lblAsk.UseMnemonic = false;
            this.lblAsk.Name = "lblAsk";
            // 
            // listChanges
            // 
            this.listChanges.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.listChanges.Location = new System.Drawing.Point(12, 124);
            this.listChanges.Size = new System.Drawing.Size(736, 300);
            this.listChanges.TabIndex = 2;
            this.listChanges.FullRowSelect = true;
            this.listChanges.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listChanges.HideSelection = false;
            this.listChanges.MultiSelect = false;
            this.listChanges.OwnerDraw = true;
            this.listChanges.ShowItemToolTips = true;
            this.listChanges.UseCompatibleStateImageBehavior = false;
            this.listChanges.View = System.Windows.Forms.View.Details;
            this.listChanges.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listChanges_DrawColumnHeader);
            this.listChanges.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listChanges_DrawSubItem);
            this.listChanges.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listChanges_MouseClick);
            this.listChanges.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listChanges_KeyDown);
            this.listChanges.Resize += new System.EventHandler(this.listChanges_Resize);
            this.listChanges.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colKeep,
            this.colFile,
            this.colKind,
            this.colWhat});
            this.listChanges.Name = "listChanges";
            // 
            // colKeep
            // 
            this.colKeep.Text = "Keep";
            this.colKeep.Width = 46;
            // 
            // colFile
            // 
            this.colFile.Text = "File";
            this.colFile.Width = 360;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 90;
            // 
            // colWhat
            // 
            this.colWhat.Text = "What happened";
            this.colWhat.Width = 210;
            // 
            // lblNote
            // 
            this.lblNote.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.lblNote.Location = new System.Drawing.Point(12, 432);
            this.lblNote.Size = new System.Drawing.Size(736, 40);
            this.lblNote.TabIndex = 3;
            this.lblNote.UseMnemonic = false;
            this.lblNote.Name = "lblNote";
            // 
            // btnGo
            // 
            this.btnGo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnGo.Location = new System.Drawing.Point(492, 478);
            this.btnGo.Size = new System.Drawing.Size(150, 32);
            this.btnGo.TabIndex = 4;
            this.btnGo.Text = "Carry on";
            this.btnGo.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGo.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnGo, "Copies the ticked files to your project, and then carries on.");
            this.btnGo.Name = "btnGo";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.Location = new System.Drawing.Point(648, 478);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnCancel, "Stops here. Nothing is copied, and your project stays in the game as it is.");
            this.btnCancel.Name = "btnCancel";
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
            // TestChangesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnGo;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(760, 566);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(600, 444);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Test it";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblAsk);
            this.Controls.Add(this.listChanges);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblHelp);
            this.Name = "TestChangesForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.Label lblAsk;
        private System.Windows.Forms.ListView listChanges;
        private System.Windows.Forms.ColumnHeader colKeep;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colWhat;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.Button btnCancel;
    }
}
