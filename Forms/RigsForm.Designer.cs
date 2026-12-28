namespace ModTether.Forms
{
    partial class RigsForm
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
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKeep = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.lblNotice = new System.Windows.Forms.Label();
            this.listRigs = new ModTether.Forms.RigList();
            this.contextRig = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextPacks = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuUpdate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRename = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.contextRig.SuspendLayout();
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
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Size = new System.Drawing.Size(718, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Rigs";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(716, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "Switch the whole game from one set of settings, and mods, to another";
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // pnlButtons
            // 
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Location = new System.Drawing.Point(0, 66);
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(0, 10, 0, 6);
            this.pnlButtons.Size = new System.Drawing.Size(742, 52);
            this.pnlButtons.TabIndex = 1;
            this.pnlButtons.Controls.Add(this.btnKeep);
            this.pnlButtons.Controls.Add(this.btnImport);
            this.pnlButtons.Controls.Add(this.btnUndo);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnKeep
            // 
            this.btnKeep.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnKeep.Size = new System.Drawing.Size(190, 32);
            this.btnKeep.TabIndex = 0;
            this.btnKeep.Text = "Save current as a rig...";
            this.btnKeep.UseVisualStyleBackColor = true;
            this.btnKeep.Click += new System.EventHandler(this.btnKeep_Click);
            this.btnKeep.Name = "btnKeep";
            this.toolTip.SetToolTip(this.btnKeep, "Keeps the settings the game has now, under a name");
            // 
            // btnImport
            // 
            this.btnImport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnImport.Size = new System.Drawing.Size(100, 32);
            this.btnImport.TabIndex = 1;
            this.btnImport.Text = "Import...";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            this.btnImport.Name = "btnImport";
            this.toolTip.SetToolTip(this.btnImport, "Adds a rig from a file");
            // 
            // btnUndo
            // 
            this.btnUndo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnUndo.Size = new System.Drawing.Size(140, 32);
            this.btnUndo.TabIndex = 2;
            this.btnUndo.Text = "Undo last change";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.btnUndo.Name = "btnUndo";
            this.toolTip.SetToolTip(this.btnUndo, "Puts the settings back to how they were before the last switch or save");
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblNotice.TabIndex = 2;
            this.lblNotice.Text = "Notice";
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Visible = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // listRigs
            // 
            this.listRigs.AutoScroll = true;
            this.listRigs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listRigs.Location = new System.Drawing.Point(0, 118);
            this.listRigs.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.listRigs.Size = new System.Drawing.Size(742, 501);
            this.listRigs.TabIndex = 3;
            this.listRigs.Name = "listRigs";
            // 
            // contextRig
            // 
            this.contextRig.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuUpdate,
            this.menuRename,
            this.menuExport,
            this.menuDelete});
            this.contextRig.Name = "contextRig";
            // 
            // contextPacks
            // 
            this.contextPacks.Name = "contextPacks";
            // 
            // menuUpdate
            // 
            this.menuUpdate.Text = "&Update with the current settings...";
            this.menuUpdate.Click += new System.EventHandler(this.menuUpdate_Click);
            this.menuUpdate.Name = "menuUpdate";
            // 
            // menuRename
            // 
            this.menuRename.Text = "&Rename...";
            this.menuRename.Click += new System.EventHandler(this.menuRename_Click);
            this.menuRename.Name = "menuRename";
            // 
            // menuExport
            // 
            this.menuExport.Text = "&Export...";
            this.menuExport.Click += new System.EventHandler(this.menuExport_Click);
            this.menuExport.Name = "menuExport";
            // 
            // menuDelete
            // 
            this.menuDelete.Text = "&Delete...";
            this.menuDelete.Click += new System.EventHandler(this.menuDelete_Click);
            this.menuDelete.Name = "menuDelete";
            // 
            // RigsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 619);
            this.Controls.Add(this.listRigs);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RigsForm";
            this.ShowInTaskbar = false;
            this.Text = "Rigs";
            this.pnlHeader.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.contextRig.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnKeep;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Label lblNotice;
        private ModTether.Forms.RigList listRigs;
        private System.Windows.Forms.ContextMenuStrip contextRig;
        private System.Windows.Forms.ContextMenuStrip contextPacks;
        private System.Windows.Forms.ToolStripMenuItem menuUpdate;
        private System.Windows.Forms.ToolStripMenuItem menuRename;
        private System.Windows.Forms.ToolStripMenuItem menuExport;
        private System.Windows.Forms.ToolStripMenuItem menuDelete;
    }
}
