namespace ModTether.Forms
{
    partial class NewProjectForm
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
            this.radEmpty = new System.Windows.Forms.RadioButton();
            this.radCopy = new System.Windows.Forms.RadioButton();
            this.cboMods = new ModTether.Forms.ThemedComboBox();
            this.lblCredit = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblVersion = new System.Windows.Forms.Label();
            this.txtVersion = new System.Windows.Forms.TextBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblProblem = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(520, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(496, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "New project";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(494, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // radEmpty
            // 
            this.radEmpty.Location = new System.Drawing.Point(15, 78);
            this.radEmpty.TabIndex = 1;
            this.radEmpty.Text = "Start from nothing";
            this.radEmpty.AutoSize = true;
            this.radEmpty.Checked = true;
            this.radEmpty.TabStop = true;
            this.radEmpty.UseVisualStyleBackColor = true;
            this.radEmpty.CheckedChanged += new System.EventHandler(this.start_CheckedChanged);
            this.toolTip.SetToolTip(this.radEmpty, "You get an empty project, and add files to it from the game or your own.");
            this.radEmpty.Name = "radEmpty";
            // 
            // radCopy
            // 
            this.radCopy.Location = new System.Drawing.Point(15, 104);
            this.radCopy.TabIndex = 2;
            this.radCopy.Text = "Start from a copy of:";
            this.radCopy.AutoSize = true;
            this.radCopy.UseVisualStyleBackColor = true;
            this.radCopy.CheckedChanged += new System.EventHandler(this.start_CheckedChanged);
            this.toolTip.SetToolTip(this.radCopy, "You get a project with all the files of a mod you have, to change as you like. The mod itself stays as it is.");
            this.radCopy.Name = "radCopy";
            // 
            // cboMods
            // 
            this.cboMods.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cboMods.Location = new System.Drawing.Point(180, 102);
            this.cboMods.Size = new System.Drawing.Size(325, 24);
            this.cboMods.TabIndex = 3;
            this.cboMods.SelectedIndexChanged += new System.EventHandler(this.cboMods_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboMods, "The mod to copy. All your mods are in here, installed or not.");
            this.cboMods.Name = "cboMods";
            // 
            // lblCredit
            // 
            this.lblCredit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblCredit.Location = new System.Drawing.Point(12, 134);
            this.lblCredit.Size = new System.Drawing.Size(493, 52);
            this.lblCredit.TabIndex = 4;
            this.lblCredit.UseMnemonic = false;
            this.lblCredit.Name = "lblCredit";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(12, 196);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "Name";
            this.lblName.AutoSize = true;
            this.lblName.Name = "lblName";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtName.Location = new System.Drawing.Point(110, 193);
            this.txtName.Size = new System.Drawing.Size(395, 23);
            this.txtName.TabIndex = 6;
            this.txtName.MaxLength = 80;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.toolTip.SetToolTip(this.txtName, "What your mod is called. It's the name of its folder too, and people see it in their mod list.");
            this.txtName.Name = "txtName";
            // 
            // lblVersion
            // 
            this.lblVersion.Location = new System.Drawing.Point(12, 228);
            this.lblVersion.TabIndex = 7;
            this.lblVersion.Text = "Version";
            this.lblVersion.AutoSize = true;
            this.lblVersion.Name = "lblVersion";
            // 
            // txtVersion
            // 
            this.txtVersion.Location = new System.Drawing.Point(110, 225);
            this.txtVersion.Size = new System.Drawing.Size(110, 23);
            this.txtVersion.TabIndex = 8;
            this.txtVersion.MaxLength = 20;
            this.toolTip.SetToolTip(this.txtVersion, "Which version this is. Start with 1.0, and make it higher each time you share a new one.");
            this.txtVersion.Name = "txtVersion";
            // 
            // lblAuthor
            // 
            this.lblAuthor.Location = new System.Drawing.Point(12, 260);
            this.lblAuthor.TabIndex = 9;
            this.lblAuthor.Text = "Author";
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Name = "lblAuthor";
            // 
            // txtAuthor
            // 
            this.txtAuthor.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtAuthor.Location = new System.Drawing.Point(110, 257);
            this.txtAuthor.Size = new System.Drawing.Size(395, 23);
            this.txtAuthor.TabIndex = 10;
            this.txtAuthor.MaxLength = 80;
            this.toolTip.SetToolTip(this.txtAuthor, "The name you want on your mod. It doesn't have to be your real one.");
            this.txtAuthor.Name = "txtAuthor";
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(12, 292);
            this.lblDescription.TabIndex = 11;
            this.lblDescription.Text = "Description";
            this.lblDescription.AutoSize = true;
            this.lblDescription.Name = "lblDescription";
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.txtDescription.Location = new System.Drawing.Point(110, 289);
            this.txtDescription.Size = new System.Drawing.Size(395, 90);
            this.txtDescription.TabIndex = 12;
            this.txtDescription.AcceptsReturn = true;
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.toolTip.SetToolTip(this.txtDescription, "What your mod does, in a sentence or two. It goes in the readme, so write it for somebody who has never seen it.");
            this.txtDescription.Name = "txtDescription";
            // 
            // lblProblem
            // 
            this.lblProblem.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.lblProblem.Location = new System.Drawing.Point(12, 390);
            this.lblProblem.Size = new System.Drawing.Size(493, 38);
            this.lblProblem.TabIndex = 13;
            this.lblProblem.UseMnemonic = false;
            this.lblProblem.Name = "lblProblem";
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnSave.Location = new System.Drawing.Point(289, 436);
            this.btnSave.Size = new System.Drawing.Size(110, 32);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Make it";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Name = "btnSave";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.Location = new System.Drawing.Point(405, 436);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Name = "btnCancel";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(520, 42);
            this.lblOff.TabIndex = 89;
            this.lblOff.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblOff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOff.AutoEllipsis = true;
            this.lblOff.UseMnemonic = false;
            this.lblOff.Name = "lblOff";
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
            // NewProjectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 566);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(480, 586);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New project";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.radEmpty);
            this.Controls.Add(this.radCopy);
            this.Controls.Add(this.cboMods);
            this.Controls.Add(this.lblCredit);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.txtVersion);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblProblem);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "NewProjectForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.RadioButton radEmpty;
        private System.Windows.Forms.RadioButton radCopy;
        private ModTether.Forms.ThemedComboBox cboMods;
        private System.Windows.Forms.Label lblCredit;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.TextBox txtVersion;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
