namespace ModTether.Forms
{
    partial class PluginRulesForm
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
            this.lblPlugin = new System.Windows.Forms.Label();
            this.cboAfter = new ModTether.Forms.ThemedComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblProblem = new System.Windows.Forms.Label();
            this.listRules = new System.Windows.Forms.ListView();
            this.colAfter = new System.Windows.Forms.ColumnHeader();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(460, 102);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Controls.Add(this.lblPlugin);
            this.pnlTop.Controls.Add(this.cboAfter);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.lblProblem);
            this.pnlTop.Name = "pnlTop";
            // 
            // lblPlugin
            // 
            this.lblPlugin.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblPlugin.AutoEllipsis = true;
            this.lblPlugin.Location = new System.Drawing.Point(14, 12);
            this.lblPlugin.Size = new System.Drawing.Size(432, 22);
            this.lblPlugin.TabIndex = 0;
            this.lblPlugin.Text = "Always load it after:";
            this.lblPlugin.UseMnemonic = false;
            this.lblPlugin.Name = "lblPlugin";
            // 
            // cboAfter
            // 
            this.cboAfter.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cboAfter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAfter.Location = new System.Drawing.Point(16, 38);
            this.cboAfter.Size = new System.Drawing.Size(332, 23);
            this.cboAfter.TabIndex = 1;
            this.cboAfter.Name = "cboAfter";
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnAdd.Location = new System.Drawing.Point(356, 34);
            this.btnAdd.Size = new System.Drawing.Size(90, 32);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Name = "btnAdd";
            // 
            // lblProblem
            // 
            this.lblProblem.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblProblem.Location = new System.Drawing.Point(14, 66);
            this.lblProblem.Size = new System.Drawing.Size(432, 34);
            this.lblProblem.TabIndex = 3;
            this.lblProblem.UseMnemonic = false;
            this.lblProblem.Name = "lblProblem";
            // 
            // listRules
            // 
            this.listRules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listRules.FullRowSelect = true;
            this.listRules.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listRules.HideSelection = false;
            this.listRules.MultiSelect = false;
            this.listRules.OwnerDraw = true;
            this.listRules.ShowItemToolTips = true;
            this.listRules.TabIndex = 1;
            this.listRules.UseCompatibleStateImageBehavior = false;
            this.listRules.View = System.Windows.Forms.View.Details;
            this.listRules.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAfter});
            this.listRules.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listRules_DrawColumnHeader);
            this.listRules.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listRules_DrawSubItem);
            this.listRules.Resize += new System.EventHandler(this.listRules_Resize);
            this.listRules.SelectedIndexChanged += new System.EventHandler(this.listRules_SelectedIndexChanged);
            this.listRules.Name = "listRules";
            // 
            // colAfter
            // 
            this.colAfter.Text = "It always comes after";
            this.colAfter.Width = 300;
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(460, 56);
            this.pnlBottom.TabIndex = 2;
            this.pnlBottom.Controls.Add(this.btnRemove);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // btnRemove
            // 
            this.btnRemove.Enabled = false;
            this.btnRemove.Location = new System.Drawing.Point(14, 12);
            this.btnRemove.Size = new System.Drawing.Size(120, 32);
            this.btnRemove.TabIndex = 0;
            this.btnRemove.Text = "Remove rule";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            this.btnRemove.Name = "btnRemove";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(344, 12);
            this.btnClose.Size = new System.Drawing.Size(102, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // PluginRulesForm
            // 
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(460, 320);
            this.Controls.Add(this.listRules);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Text = "Your rules";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PluginRulesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblPlugin;
        private ModTether.Forms.ThemedComboBox cboAfter;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.ListView listRules;
        private System.Windows.Forms.ColumnHeader colAfter;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnClose;
    }
}
