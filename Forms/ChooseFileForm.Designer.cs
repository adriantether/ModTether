namespace ModTether.Forms
{
    partial class ChooseFileForm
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
            this.listFiles = new System.Windows.Forms.ListView();
            this.colFile = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.colVersion = new System.Windows.Forms.ColumnHeader();
            this.colSize = new System.Windows.Forms.ColumnHeader();
            this.colAdded = new System.Windows.Forms.ColumnHeader();
            this.colHere = new System.Windows.Forms.ColumnHeader();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblFile = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnPage = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkOld = new ModTether.Forms.ThemedCheckBox();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(760, 84);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Resize += new System.EventHandler(this.pnlHeader_Resize);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblAbout);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Size = new System.Drawing.Size(420, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Download";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblAbout.Location = new System.Drawing.Point(18, 50);
            this.lblAbout.Size = new System.Drawing.Size(440, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // listFiles
            // 
            this.listFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listFiles.Size = new System.Drawing.Size(726, 360);
            this.listFiles.TabIndex = 1;
            this.listFiles.FullRowSelect = true;
            this.listFiles.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listFiles.HideSelection = false;
            this.listFiles.MultiSelect = true;
            this.listFiles.OwnerDraw = true;
            this.listFiles.ShowItemToolTips = true;
            this.listFiles.UseCompatibleStateImageBehavior = false;
            this.listFiles.View = System.Windows.Forms.View.Details;
            this.listFiles.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listFiles.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listFiles.SelectedIndexChanged += new System.EventHandler(this.listFiles_SelectedIndexChanged);
            this.listFiles.ItemActivate += new System.EventHandler(this.listFiles_ItemActivate);
            this.listFiles.Resize += new System.EventHandler(this.list_Resize);
            this.listFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFile,
            this.colKind,
            this.colVersion,
            this.colSize,
            this.colAdded,
            this.colHere});
            this.listFiles.Name = "listFiles";
            // 
            // colFile
            // 
            this.colFile.Text = "File";
            this.colFile.Width = 270;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 100;
            // 
            // colVersion
            // 
            this.colVersion.Text = "Version";
            this.colVersion.Width = 90;
            // 
            // colSize
            // 
            this.colSize.Text = "Size";
            this.colSize.Width = 90;
            // 
            // colAdded
            // 
            this.colAdded.Text = "Added";
            this.colAdded.Width = 100;
            // 
            // colHere
            // 
            this.colHere.Text = "On this PC";
            this.colHere.Width = 90;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Size = new System.Drawing.Size(760, 200);
            this.lblEmpty.TabIndex = 2;
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.UseMnemonic = false;
            this.lblEmpty.Name = "lblEmpty";
            // 
            // lblFile
            // 
            this.lblFile.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFile.Size = new System.Drawing.Size(760, 72);
            this.lblFile.TabIndex = 3;
            this.lblFile.Padding = new System.Windows.Forms.Padding(12, 8, 12, 0);
            this.lblFile.AutoEllipsis = true;
            this.lblFile.UseMnemonic = false;
            this.lblFile.Name = "lblFile";
            // 
            // lblSize
            // 
            this.lblSize.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSize.Size = new System.Drawing.Size(760, 42);
            this.lblSize.TabIndex = 4;
            this.lblSize.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSize.UseMnemonic = false;
            this.lblSize.Name = "lblSize";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Size = new System.Drawing.Size(760, 46);
            this.pnlButtons.TabIndex = 5;
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(12, 8, 12, 4);
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.Controls.Add(this.btnDownload);
            this.pnlButtons.Controls.Add(this.btnPage);
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.chkOld);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnDownload
            // 
            this.btnDownload.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDownload.Size = new System.Drawing.Size(150, 32);
            this.btnDownload.TabIndex = 0;
            this.btnDownload.Text = "Download";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            this.toolTip.SetToolTip(this.btnDownload, "Downloads the selected file to your mod folder. It shows on the Downloads page, where you can cancel it at any time.");
            this.btnDownload.Name = "btnDownload";
            // 
            // btnPage
            // 
            this.btnPage.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnPage.Size = new System.Drawing.Size(170, 32);
            this.btnPage.TabIndex = 1;
            this.btnPage.Text = "Open its Nexus page";
            this.btnPage.UseVisualStyleBackColor = true;
            this.btnPage.Click += new System.EventHandler(this.btnPage_Click);
            this.toolTip.SetToolTip(this.btnPage, "Opens the files of this mod on the Nexus site, in your browser");
            this.btnPage.Name = "btnPage";
            // 
            // btnCancel
            // 
            this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.toolTip.SetToolTip(this.btnCancel, "Goes back without downloading anything");
            this.btnCancel.Name = "btnCancel";
            // 
            // chkOld
            // 
            this.chkOld.Margin = new System.Windows.Forms.Padding(6, 8, 0, 4);
            this.chkOld.TabIndex = 3;
            this.chkOld.Text = "Show old versions too";
            this.chkOld.AutoSize = true;
            this.chkOld.CheckedChanged += new System.EventHandler(this.chkOld_CheckedChanged);
            this.toolTip.SetToolTip(this.chkOld, "Also shows the files that the author replaced with newer ones. You only need those if another mod asks for one.");
            this.chkOld.Name = "chkOld";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(760, 42);
            this.lblOff.TabIndex = 89;
            this.lblOff.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblOff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOff.UseMnemonic = false;
            this.lblOff.Name = "lblOff";
            // 
            // lblHelp
            // 
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHelp.Size = new System.Drawing.Size(760, 42);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // ChooseFileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(760, 540);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(640, 480);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Download from Nexus Mods";
            this.Controls.Add(this.listFiles);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblFile);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "ChooseFileForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.ListView listFiles;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colVersion;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.ColumnHeader colAdded;
        private System.Windows.Forms.ColumnHeader colHere;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnPage;
        private System.Windows.Forms.Button btnCancel;
        private ModTether.Forms.ThemedCheckBox chkOld;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
