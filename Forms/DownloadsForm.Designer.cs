namespace ModTether.Forms
{
    partial class DownloadsForm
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
            this.pnlTop = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCancelAll = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnFolder = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnPage = new System.Windows.Forms.Button();
            this.pnlLinks = new System.Windows.Forms.FlowLayoutPanel();
            this.chkLinks = new ModTether.Forms.ThemedCheckBox();
            this.lblLinks = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.listDownloads = new System.Windows.Forms.ListView();
            this.colFile = new System.Windows.Forms.ColumnHeader();
            this.colProgress = new System.Windows.Forms.ColumnHeader();
            this.colSize = new System.Windows.Forms.ColumnHeader();
            this.colSpeed = new System.Windows.Forms.ColumnHeader();
            this.colState = new System.Windows.Forms.ColumnHeader();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.pnlWarn = new System.Windows.Forms.FlowLayoutPanel();
            this.chkWarn = new ModTether.Forms.ThemedCheckBox();
            this.txtWarn = new System.Windows.Forms.TextBox();
            this.lblWarn = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlWarn.SuspendLayout();
            this.pnlLinks.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(742, 98);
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
            this.lblTitle.Location = new System.Drawing.Point(16, 24);
            this.lblTitle.Size = new System.Drawing.Size(420, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Downloads";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblAbout.Location = new System.Drawing.Point(18, 62);
            this.lblAbout.Size = new System.Drawing.Size(440, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "What's on its way from Nexus Mods";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(742, 44);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 10, 12, 4);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.btnCancel);
            this.pnlTop.Controls.Add(this.btnCancelAll);
            this.pnlTop.Controls.Add(this.btnRetry);
            this.pnlTop.Controls.Add(this.btnClear);
            this.pnlTop.Controls.Add(this.btnPage);
            this.pnlTop.Controls.Add(this.btnFolder);
            this.pnlTop.Controls.Add(this.btnFind);
            this.pnlTop.Name = "pnlTop";
            // 
            // btnCancel
            // 
            this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.toolTip.SetToolTip(this.btnCancel, "Stops the selected downloads, and removes what had arrived of them");
            this.btnCancel.Name = "btnCancel";
            // 
            // btnCancelAll
            // 
            this.btnCancelAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCancelAll.Size = new System.Drawing.Size(100, 32);
            this.btnCancelAll.TabIndex = 1;
            this.btnCancelAll.Text = "Cancel all";
            this.btnCancelAll.UseVisualStyleBackColor = true;
            this.btnCancelAll.Click += new System.EventHandler(this.btnCancelAll_Click);
            this.toolTip.SetToolTip(this.btnCancelAll, "Stops every download that is waiting or on its way");
            this.btnCancelAll.Name = "btnCancelAll";
            // 
            // btnRetry
            // 
            this.btnRetry.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnRetry.Size = new System.Drawing.Size(100, 32);
            this.btnRetry.TabIndex = 2;
            this.btnRetry.Text = "Try again";
            this.btnRetry.UseVisualStyleBackColor = true;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            this.toolTip.SetToolTip(this.btnRetry, "Puts the selected downloads back in the queue. After a lost connection they carry on from where they were.");
            this.btnRetry.Name = "btnRetry";
            // 
            // btnClear
            // 
            this.btnClear.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnClear.Size = new System.Drawing.Size(120, 32);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear finished";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.toolTip.SetToolTip(this.btnClear, "Takes the ones that are done, cancelled or failed off this list. Downloaded files stay in your mod folder.");
            this.btnClear.Name = "btnClear";
            // 
            // btnPage
            // 
            this.btnPage.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnPage.Size = new System.Drawing.Size(110, 32);
            this.btnPage.TabIndex = 4;
            this.btnPage.Text = "Nexus page";
            this.btnPage.UseVisualStyleBackColor = true;
            this.btnPage.Click += new System.EventHandler(this.btnPage_Click);
            this.toolTip.SetToolTip(this.btnPage, "Opens the files of the selected mod on the Nexus site, in your browser");
            this.btnPage.Name = "btnPage";
            // 
            // pnlLinks
            // 
            this.pnlLinks.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLinks.Size = new System.Drawing.Size(742, 36);
            this.pnlLinks.TabIndex = 6;
            this.pnlLinks.Padding = new System.Windows.Forms.Padding(12, 0, 12, 4);
            this.pnlLinks.AutoSize = true;
            this.pnlLinks.Controls.Add(this.chkLinks);
            this.pnlLinks.Controls.Add(this.btnTest);
            this.pnlLinks.Controls.Add(this.lblLinks);
            this.pnlLinks.Name = "pnlLinks";
            // 
            // chkLinks
            // 
            this.chkLinks.Margin = new System.Windows.Forms.Padding(0, 5, 8, 4);
            this.chkLinks.TabIndex = 0;
            this.chkLinks.Text = "Mod Manager Download on the Nexus site comes to ModTether";
            this.chkLinks.AutoSize = true;
            this.chkLinks.CheckedChanged += new System.EventHandler(this.chkLinks_CheckedChanged);
            this.toolTip.SetToolTip(this.chkLinks, "When you press Mod Manager Download on a mod's page, your browser gives the file to one program. This makes that ModTether. Untick it to give it back to the program that had it before.");
            this.chkLinks.Name = "chkLinks";
            // 
            // btnTest
            // 
            this.btnTest.Margin = new System.Windows.Forms.Padding(0, 1, 8, 4);
            this.btnTest.Size = new System.Drawing.Size(80, 28);
            this.btnTest.TabIndex = 1;
            this.btnTest.Text = "Test it";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            this.toolTip.SetToolTip(this.btnTest, "Has Windows open a link like the one behind that button, to see if it gets to ModTether. Nothing is downloaded.");
            this.btnTest.Name = "btnTest";
            // 
            // lblLinks
            // 
            this.lblLinks.Margin = new System.Windows.Forms.Padding(0, 7, 0, 4);
            this.lblLinks.TabIndex = 2;
            this.lblLinks.AutoSize = true;
            this.lblLinks.UseMnemonic = false;
            this.lblLinks.Name = "lblLinks";
            // 
            // btnFolder
            // 
            this.btnFolder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnFolder.Size = new System.Drawing.Size(140, 32);
            this.btnFolder.TabIndex = 4;
            this.btnFolder.Text = "Open mod folder";
            this.btnFolder.UseVisualStyleBackColor = true;
            this.btnFolder.Click += new System.EventHandler(this.btnFolder_Click);
            this.toolTip.SetToolTip(this.btnFolder, "Shows your mod folder in Windows, which is where the downloads go");
            this.btnFolder.Name = "btnFolder";
            // 
            // btnFind
            // 
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnFind.Size = new System.Drawing.Size(110, 32);
            this.btnFind.TabIndex = 5;
            this.btnFind.Text = "Find mods...";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            this.toolTip.SetToolTip(this.btnFind, "Goes to the Trading Post, to find more mods");
            this.btnFind.Name = "btnFind";
            // 
            // listDownloads
            // 
            this.listDownloads.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listDownloads.Size = new System.Drawing.Size(726, 360);
            this.listDownloads.TabIndex = 2;
            this.listDownloads.FullRowSelect = true;
            this.listDownloads.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listDownloads.HideSelection = false;
            this.listDownloads.MultiSelect = true;
            this.listDownloads.OwnerDraw = true;
            this.listDownloads.ShowItemToolTips = true;
            this.listDownloads.UseCompatibleStateImageBehavior = false;
            this.listDownloads.View = System.Windows.Forms.View.Details;
            this.listDownloads.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.list_DrawColumnHeader);
            this.listDownloads.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.list_DrawSubItem);
            this.listDownloads.SelectedIndexChanged += new System.EventHandler(this.listDownloads_SelectedIndexChanged);
            this.listDownloads.Resize += new System.EventHandler(this.list_Resize);
            this.listDownloads.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFile,
            this.colProgress,
            this.colSize,
            this.colSpeed,
            this.colState});
            this.listDownloads.Name = "listDownloads";
            // 
            // colFile
            // 
            this.colFile.Text = "File";
            this.colFile.Width = 240;
            // 
            // colProgress
            // 
            this.colProgress.Text = "Progress";
            this.colProgress.Width = 150;
            // 
            // colSize
            // 
            this.colSize.Text = "Size";
            this.colSize.Width = 90;
            // 
            // colSpeed
            // 
            this.colSpeed.Text = "Speed";
            this.colSpeed.Width = 90;
            // 
            // colState
            // 
            this.colState.Text = "How it's going";
            this.colState.Width = 170;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Size = new System.Drawing.Size(742, 300);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.UseMnemonic = false;
            this.lblEmpty.Name = "lblEmpty";
            // 
            // lblDetail
            // 
            this.lblDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDetail.Size = new System.Drawing.Size(742, 48);
            this.lblDetail.TabIndex = 4;
            this.lblDetail.Padding = new System.Windows.Forms.Padding(12, 8, 12, 0);
            this.lblDetail.AutoEllipsis = true;
            this.lblDetail.UseMnemonic = false;
            this.lblDetail.Name = "lblDetail";
            // 
            // pnlWarn
            // 
            this.pnlWarn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlWarn.Size = new System.Drawing.Size(742, 36);
            this.pnlWarn.TabIndex = 5;
            this.pnlWarn.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.pnlWarn.AutoSize = true;
            this.pnlWarn.Controls.Add(this.chkWarn);
            this.pnlWarn.Controls.Add(this.txtWarn);
            this.pnlWarn.Controls.Add(this.lblWarn);
            this.pnlWarn.Controls.Add(this.lblTotal);
            this.pnlWarn.Name = "pnlWarn";
            // 
            // chkWarn
            // 
            this.chkWarn.Margin = new System.Windows.Forms.Padding(0, 5, 4, 4);
            this.chkWarn.TabIndex = 0;
            this.chkWarn.Text = "Ask me first if a download is over";
            this.chkWarn.AutoSize = true;
            this.chkWarn.CheckedChanged += new System.EventHandler(this.warn_Changed);
            this.toolTip.SetToolTip(this.chkWarn, "Before a big download starts, says how big it is and lets you cancel it. Handy on a slow connection, or one with a limit.");
            this.chkWarn.Name = "chkWarn";
            // 
            // txtWarn
            // 
            this.txtWarn.Margin = new System.Windows.Forms.Padding(0, 4, 4, 4);
            this.txtWarn.Size = new System.Drawing.Size(56, 23);
            this.txtWarn.TabIndex = 1;
            this.txtWarn.MaxLength = 6;
            this.txtWarn.TextChanged += new System.EventHandler(this.warn_Changed);
            this.toolTip.SetToolTip(this.txtWarn, "How big a download can be before you are asked, in megabytes (MB)");
            this.txtWarn.Name = "txtWarn";
            // 
            // lblWarn
            // 
            this.lblWarn.Margin = new System.Windows.Forms.Padding(0, 7, 12, 4);
            this.lblWarn.TabIndex = 2;
            this.lblWarn.Text = "MB";
            this.lblWarn.AutoSize = true;
            this.lblWarn.Name = "lblWarn";
            // 
            // lblTotal
            // 
            this.lblTotal.Margin = new System.Windows.Forms.Padding(0, 7, 0, 4);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.AutoSize = true;
            this.lblTotal.UseMnemonic = false;
            this.lblTotal.Name = "lblTotal";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(742, 58);
            this.lblOff.TabIndex = 89;
            this.lblOff.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblOff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOff.UseMnemonic = false;
            this.lblOff.Name = "lblOff";
            // 
            // lblHelp
            // 
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHelp.Size = new System.Drawing.Size(742, 42);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // DownloadsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 628);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.Text = "Downloads";
            this.Controls.Add(this.listDownloads);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblDetail);
            this.Controls.Add(this.pnlLinks);
            this.Controls.Add(this.pnlWarn);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "DownloadsForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlWarn.ResumeLayout(false);
            this.pnlLinks.ResumeLayout(false);
            this.pnlLinks.PerformLayout();
            this.pnlWarn.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCancelAll;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnFolder;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnPage;
        private System.Windows.Forms.FlowLayoutPanel pnlLinks;
        private ModTether.Forms.ThemedCheckBox chkLinks;
        private System.Windows.Forms.Label lblLinks;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.ListView listDownloads;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colProgress;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.ColumnHeader colSpeed;
        private System.Windows.Forms.ColumnHeader colState;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.FlowLayoutPanel pnlWarn;
        private ModTether.Forms.ThemedCheckBox chkWarn;
        private System.Windows.Forms.TextBox txtWarn;
        private System.Windows.Forms.Label lblWarn;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
