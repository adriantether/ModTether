namespace ModTether.Forms
{
    partial class LiveTextureForm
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
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnTurn = new System.Windows.Forms.Button();
            this.chkOnTop = new ModTether.Forms.ThemedCheckBox();
            this.lblAdvice = new System.Windows.Forms.Label();
            this.tblViews = new System.Windows.Forms.TableLayoutPanel();
            this.lblFlat = new System.Windows.Forms.Label();
            this.pnlModel = new System.Windows.Forms.Panel();
            this.picFlat = new System.Windows.Forms.PictureBox();
            this.pnlView = new System.Windows.Forms.Panel();
            this.cboModel = new ModTether.Forms.ThemedComboBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblNoView = new System.Windows.Forms.Label();
            this.picView = new System.Windows.Forms.PictureBox();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblSaved = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.timFile = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.tblViews.SuspendLayout();
            this.pnlModel.SuspendLayout();
            this.pnlView.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(980, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(956, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Live view";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(954, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "See your texture on the item every time you save it";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(980, 46);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 8, 12, 2);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnBack);
            this.pnlTop.Controls.Add(this.btnTurn);
            this.pnlTop.Controls.Add(this.chkOnTop);
            this.pnlTop.Name = "pnlTop";
            // 
            // btnEdit
            // 
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnEdit.Size = new System.Drawing.Size(170, 32);
            this.btnEdit.TabIndex = 0;
            this.btnEdit.Text = "Open in Paint.NET";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.toolTip.SetToolTip(this.btnEdit, "Opens this texture in your paint program. Each time you save it there, this window shows the new one.");
            this.btnEdit.Name = "btnEdit";
            // 
            // btnBack
            // 
            this.btnBack.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnBack.Size = new System.Drawing.Size(150, 32);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Put the old one back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.toolTip.SetToolTip(this.btnBack, "Puts the texture back to how it was when you opened this window");
            this.btnBack.Name = "btnBack";
            // 
            // btnTurn
            // 
            this.btnTurn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnTurn.Size = new System.Drawing.Size(110, 32);
            this.btnTurn.TabIndex = 2;
            this.btnTurn.Text = "Turn it round";
            this.btnTurn.UseVisualStyleBackColor = true;
            this.btnTurn.Click += new System.EventHandler(this.btnTurn_Click);
            this.toolTip.SetToolTip(this.btnTurn, "Shows the other side of the item");
            this.btnTurn.Name = "btnTurn";
            // 
            // chkOnTop
            // 
            this.chkOnTop.Margin = new System.Windows.Forms.Padding(6, 8, 0, 4);
            this.chkOnTop.TabIndex = 3;
            this.chkOnTop.Text = "Keep this window on top";
            this.chkOnTop.AutoSize = true;
            this.chkOnTop.CheckedChanged += new System.EventHandler(this.chkOnTop_CheckedChanged);
            this.toolTip.SetToolTip(this.chkOnTop, "Keeps this window in front of your paint program, so you can see both at the same time");
            this.chkOnTop.Name = "chkOnTop";
            // 
            // lblAdvice
            // 
            this.lblAdvice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAdvice.Size = new System.Drawing.Size(980, 44);
            this.lblAdvice.TabIndex = 2;
            this.lblAdvice.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            this.lblAdvice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdvice.UseMnemonic = false;
            this.lblAdvice.Visible = false;
            this.lblAdvice.Name = "lblAdvice";
            // 
            // tblViews
            // 
            this.tblViews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblViews.Size = new System.Drawing.Size(980, 420);
            this.tblViews.TabIndex = 3;
            this.tblViews.Padding = new System.Windows.Forms.Padding(12, 6, 12, 4);
            this.tblViews.ColumnCount = 2;
            this.tblViews.RowCount = 2;
            this.tblViews.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tblViews.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tblViews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblViews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblViews.Controls.Add(this.lblFlat, 0, 0);
            this.tblViews.Controls.Add(this.pnlModel, 1, 0);
            this.tblViews.Controls.Add(this.picFlat, 0, 1);
            this.tblViews.Controls.Add(this.pnlView, 1, 1);
            this.tblViews.Name = "tblViews";
            // 
            // lblFlat
            // 
            this.lblFlat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFlat.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblFlat.TabIndex = 0;
            this.lblFlat.Text = "The texture, flat";
            this.lblFlat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFlat.AutoEllipsis = true;
            this.lblFlat.UseMnemonic = false;
            this.lblFlat.Name = "lblFlat";
            // 
            // pnlModel
            // 
            this.pnlModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlModel.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlModel.TabIndex = 1;
            this.pnlModel.Controls.Add(this.cboModel);
            this.pnlModel.Controls.Add(this.lblModel);
            this.pnlModel.Name = "pnlModel";
            // 
            // picFlat
            // 
            this.picFlat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFlat.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.picFlat.TabIndex = 2;
            this.picFlat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFlat.TabStop = false;
            this.picFlat.Name = "picFlat";
            // 
            // pnlView
            // 
            this.pnlView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlView.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlView.TabIndex = 3;
            this.pnlView.Controls.Add(this.picView);
            this.pnlView.Controls.Add(this.lblNoView);
            this.pnlView.Name = "pnlView";
            // 
            // cboModel
            // 
            this.cboModel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cboModel.Location = new System.Drawing.Point(76, 3);
            this.cboModel.Size = new System.Drawing.Size(470, 24);
            this.cboModel.TabIndex = 1;
            this.cboModel.SelectedIndexChanged += new System.EventHandler(this.cboModel_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboModel, "The items in the game that this texture is on. Choose another to see it there.");
            this.cboModel.Name = "cboModel";
            // 
            // lblModel
            // 
            this.lblModel.Location = new System.Drawing.Point(0, 7);
            this.lblModel.TabIndex = 0;
            this.lblModel.Text = "Shown on";
            this.lblModel.AutoSize = true;
            this.lblModel.Name = "lblModel";
            // 
            // lblNoView
            // 
            this.lblNoView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoView.TabIndex = 0;
            this.lblNoView.Padding = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.lblNoView.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoView.UseMnemonic = false;
            this.lblNoView.Name = "lblNoView";
            // 
            // picView
            // 
            this.picView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picView.TabIndex = 1;
            this.picView.TabStop = false;
            this.picView.Name = "picView";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(980, 44);
            this.pnlBottom.TabIndex = 4;
            this.pnlBottom.Controls.Add(this.lblSaved);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // lblSaved
            // 
            this.lblSaved.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblSaved.Location = new System.Drawing.Point(12, 12);
            this.lblSaved.Size = new System.Drawing.Size(840, 22);
            this.lblSaved.TabIndex = 0;
            this.lblSaved.AutoEllipsis = true;
            this.lblSaved.UseMnemonic = false;
            this.lblSaved.Name = "lblSaved";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.Location = new System.Drawing.Point(868, 4);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(980, 42);
            this.lblOff.TabIndex = 89;
            this.lblOff.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblOff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOff.UseMnemonic = false;
            this.lblOff.Name = "lblOff";
            // 
            // lblHelp
            // 
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHelp.Size = new System.Drawing.Size(980, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // timFile
            // 
            this.timFile.Interval = 500;
            this.timFile.Tick += new System.EventHandler(this.timFile_Tick);
            // 
            // LiveTextureForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(980, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(720, 540);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Live view";
            this.Controls.Add(this.tblViews);
            this.Controls.Add(this.lblAdvice);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "LiveTextureForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tblViews.ResumeLayout(false);
            this.tblViews.PerformLayout();
            this.pnlModel.ResumeLayout(false);
            this.pnlModel.PerformLayout();
            this.pnlView.ResumeLayout(false);
            this.pnlView.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnTurn;
        private ModTether.Forms.ThemedCheckBox chkOnTop;
        private System.Windows.Forms.Label lblAdvice;
        private System.Windows.Forms.TableLayoutPanel tblViews;
        private System.Windows.Forms.Label lblFlat;
        private System.Windows.Forms.Panel pnlModel;
        private System.Windows.Forms.PictureBox picFlat;
        private System.Windows.Forms.Panel pnlView;
        private ModTether.Forms.ThemedComboBox cboModel;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblNoView;
        private System.Windows.Forms.PictureBox picView;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblSaved;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Timer timFile;
    }
}
