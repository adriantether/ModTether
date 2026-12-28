namespace ModTether.Forms
{
    partial class SortForm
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblIntro = new System.Windows.Forms.Label();
            this.chkChanges = new ModTether.Forms.ThemedCheckBox();
            this.chkKinds = new ModTether.Forms.ThemedCheckBox();
            this.listMoves = new System.Windows.Forms.ListView();
            this.pnlNothing = new System.Windows.Forms.TableLayoutPanel();
            this.lblNothing = new System.Windows.Forms.Label();
            this.lblChecked = new System.Windows.Forms.Label();
            this.colPlugin = new System.Windows.Forms.ColumnHeader();
            this.colFrom = new System.Windows.Forms.ColumnHeader();
            this.colTo = new System.Windows.Forms.ColumnHeader();
            this.colWhy = new System.Windows.Forms.ColumnHeader();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlNothing.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(760, 96);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Controls.Add(this.lblIntro);
            this.pnlTop.Controls.Add(this.chkChanges);
            this.pnlTop.Controls.Add(this.chkKinds);
            this.pnlTop.Name = "pnlTop";
            // 
            // lblIntro
            // 
            this.lblIntro.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblIntro.Location = new System.Drawing.Point(14, 12);
            this.lblIntro.Size = new System.Drawing.Size(732, 22);
            this.lblIntro.TabIndex = 0;
            this.lblIntro.Text = "What a plugin needs, your rules and your locks always count. Also look at:";
            this.lblIntro.Name = "lblIntro";
            // 
            // chkChanges
            // 
            this.chkChanges.AutoSize = true;
            this.chkChanges.Location = new System.Drawing.Point(16, 38);
            this.chkChanges.TabIndex = 1;
            this.chkChanges.Text = "What each plugin changes, so that small changes aren't hidden by big ones";
            this.chkChanges.UseVisualStyleBackColor = true;
            this.chkChanges.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            this.chkChanges.Name = "chkChanges";
            // 
            // chkKinds
            // 
            this.chkKinds.AutoSize = true;
            this.chkKinds.Location = new System.Drawing.Point(16, 64);
            this.chkKinds.TabIndex = 2;
            this.chkKinds.Text = "What kind of mod it is, going by its category: fixes early, patches late";
            this.chkKinds.UseVisualStyleBackColor = true;
            this.chkKinds.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            this.chkKinds.Name = "chkKinds";
            // 
            // listMoves
            // 
            this.listMoves.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listMoves.FullRowSelect = true;
            this.listMoves.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMoves.HideSelection = false;
            this.listMoves.MultiSelect = false;
            this.listMoves.OwnerDraw = true;
            this.listMoves.ShowItemToolTips = true;
            this.listMoves.TabIndex = 1;
            this.listMoves.UseCompatibleStateImageBehavior = false;
            this.listMoves.View = System.Windows.Forms.View.Details;
            this.listMoves.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPlugin,
            this.colFrom,
            this.colTo,
            this.colWhy});
            this.listMoves.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listMoves_DrawColumnHeader);
            this.listMoves.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listMoves_DrawSubItem);
            this.listMoves.Resize += new System.EventHandler(this.listMoves_Resize);
            this.listMoves.Name = "listMoves";
            // 
            // colPlugin
            // 
            this.colPlugin.Text = "Plugin";
            this.colPlugin.Width = 200;
            // 
            // colFrom
            // 
            this.colFrom.Text = "From";
            this.colFrom.Width = 50;
            // 
            // colTo
            // 
            this.colTo.Text = "To";
            this.colTo.Width = 50;
            // 
            // colWhy
            // 
            this.colWhy.Text = "Why";
            this.colWhy.Width = 380;
            // 
            // pnlNothing
            // 
            this.pnlNothing.ColumnCount = 1;
            this.pnlNothing.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlNothing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNothing.Padding = new System.Windows.Forms.Padding(40, 0, 40, 0);
            this.pnlNothing.RowCount = 2;
            this.pnlNothing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.pnlNothing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.pnlNothing.Size = new System.Drawing.Size(760, 328);
            this.pnlNothing.TabIndex = 3;
            this.pnlNothing.Visible = false;
            this.pnlNothing.Controls.Add(this.lblNothing, 0, 0);
            this.pnlNothing.Controls.Add(this.lblChecked, 0, 1);
            this.pnlNothing.Name = "pnlNothing";
            // 
            // lblNothing
            // 
            this.lblNothing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNothing.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblNothing.TabIndex = 0;
            this.lblNothing.Text = "Nothing needs to move";
            this.lblNothing.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblNothing.Name = "lblNothing";
            // 
            // lblChecked
            // 
            this.lblChecked.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChecked.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblChecked.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblChecked.TabIndex = 1;
            this.lblChecked.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblChecked.UseMnemonic = false;
            this.lblChecked.Name = "lblChecked";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(760, 56);
            this.pnlBottom.TabIndex = 2;
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Controls.Add(this.btnMove);
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(14, 8);
            this.lblStatus.Size = new System.Drawing.Size(506, 40);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // btnMove
            // 
            this.btnMove.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnMove.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnMove.Enabled = false;
            this.btnMove.Location = new System.Drawing.Point(530, 12);
            this.btnMove.Size = new System.Drawing.Size(106, 32);
            this.btnMove.TabIndex = 1;
            this.btnMove.Text = "Move them";
            this.btnMove.UseVisualStyleBackColor = true;
            this.btnMove.Name = "btnMove";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(644, 12);
            this.btnCancel.Size = new System.Drawing.Size(102, 32);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Name = "btnCancel";
            // 
            // SortForm
            // 
            this.AcceptButton = this.btnMove;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(760, 480);
            this.Controls.Add(this.listMoves);
            this.Controls.Add(this.pnlNothing);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.MinimumSize = new System.Drawing.Size(560, 360);
            this.Text = "Sort the load order";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SortForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlNothing.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblIntro;
        private ModTether.Forms.ThemedCheckBox chkChanges;
        private ModTether.Forms.ThemedCheckBox chkKinds;
        private System.Windows.Forms.ListView listMoves;
        private System.Windows.Forms.TableLayoutPanel pnlNothing;
        private System.Windows.Forms.Label lblNothing;
        private System.Windows.Forms.Label lblChecked;
        private System.Windows.Forms.ColumnHeader colPlugin;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.ColumnHeader colTo;
        private System.Windows.Forms.ColumnHeader colWhy;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnCancel;
    }
}
