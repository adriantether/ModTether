namespace ModTether.Forms
{
    partial class WorkshopGuideForm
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
            this.listPages = new System.Windows.Forms.ListView();
            this.colPage = new System.Windows.Forms.ColumnHeader();
            this.pnlText = new System.Windows.Forms.Panel();
            this.txtPage = new System.Windows.Forms.RichTextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlText.SuspendLayout();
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
            this.lblTitle.Text = "How it works";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(734, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "Making mods, in plain words";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // listPages
            // 
            this.listPages.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom));
            this.listPages.Location = new System.Drawing.Point(12, 78);
            this.listPages.Size = new System.Drawing.Size(190, 430);
            this.listPages.TabIndex = 1;
            this.listPages.FullRowSelect = true;
            this.listPages.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listPages.HideSelection = false;
            this.listPages.MultiSelect = false;
            this.listPages.OwnerDraw = true;
            this.listPages.UseCompatibleStateImageBehavior = false;
            this.listPages.View = System.Windows.Forms.View.Details;
            this.listPages.Scrollable = false;
            this.listPages.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listPages_DrawSubItem);
            this.listPages.SelectedIndexChanged += new System.EventHandler(this.listPages_SelectedIndexChanged);
            this.listPages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPage});
            this.listPages.Name = "listPages";
            // 
            // colPage
            // 
            this.colPage.Text = "Page";
            this.colPage.Width = 186;
            // 
            // pnlText
            // 
            this.pnlText.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.pnlText.Location = new System.Drawing.Point(212, 78);
            this.pnlText.Size = new System.Drawing.Size(536, 430);
            this.pnlText.TabIndex = 2;
            this.pnlText.Padding = new System.Windows.Forms.Padding(14, 10, 4, 10);
            this.pnlText.Controls.Add(this.txtPage);
            this.pnlText.Name = "pnlText";
            // 
            // txtPage
            // 
            this.txtPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPage.Size = new System.Drawing.Size(518, 410);
            this.txtPage.TabIndex = 0;
            this.txtPage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPage.DetectUrls = false;
            this.txtPage.ReadOnly = true;
            this.txtPage.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtPage.Name = "txtPage";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.Location = new System.Drawing.Point(648, 518);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // WorkshopGuideForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnClose;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 562);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(600, 420);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Workshop";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.listPages);
            this.Controls.Add(this.pnlText);
            this.Controls.Add(this.btnClose);
            this.Name = "WorkshopGuideForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlText.ResumeLayout(false);
            this.pnlText.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.ListView listPages;
        private System.Windows.Forms.ColumnHeader colPage;
        private System.Windows.Forms.Panel pnlText;
        private System.Windows.Forms.RichTextBox txtPage;
        private System.Windows.Forms.Button btnClose;
    }
}
