namespace ModTether.Forms
{
    partial class LoadOrderForm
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
            this.iconsOn = new System.Windows.Forms.ImageList(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDiscard = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.lblNotice = new System.Windows.Forms.Label();
            this.listPlugins = new System.Windows.Forms.ListView();
            this.colOn = new System.Windows.Forms.ColumnHeader();
            this.colNumber = new System.Windows.Forms.ColumnHeader();
            this.colPlugin = new System.Windows.Forms.ColumnHeader();
            this.colMod = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.colNote = new System.Windows.Forms.ColumnHeader();
            this.lblDetail = new System.Windows.Forms.Label();
            this.pnlMove = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnSwitch = new System.Windows.Forms.Button();
            this.btnLock = new System.Windows.Forms.Button();
            this.btnRules = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlMove.SuspendLayout();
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
            this.lblTitle.Text = "Load order";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(716, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "The game reads plugins from the top down. If two change the same thing, the lower one wins";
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
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Controls.Add(this.btnDiscard);
            this.pnlButtons.Controls.Add(this.btnSort);
            this.pnlButtons.Controls.Add(this.btnUndo);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnSave
            // 
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnSave.Size = new System.Drawing.Size(140, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.toolTip.SetToolTip(this.btnSave, "Writes the order to the game's own list");
            this.btnSave.Name = "btnSave";
            // 
            // btnDiscard
            // 
            this.btnDiscard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDiscard.Size = new System.Drawing.Size(100, 32);
            this.btnDiscard.TabIndex = 1;
            this.btnDiscard.Text = "Discard";
            this.btnDiscard.UseVisualStyleBackColor = true;
            this.btnDiscard.Click += new System.EventHandler(this.btnDiscard_Click);
            this.toolTip.SetToolTip(this.btnDiscard, "Forgets your changes and reads the order again");
            this.btnDiscard.Name = "btnDiscard";
            // 
            // btnSort
            // 
            this.btnSort.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnSort.Size = new System.Drawing.Size(100, 32);
            this.btnSort.TabIndex = 2;
            this.btnSort.Text = "Sort...";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            this.toolTip.SetToolTip(this.btnSort, "Works out a better order, and shows what it would move and why before it moves anything");
            this.btnSort.Name = "btnSort";
            // 
            // btnUndo
            // 
            this.btnUndo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnUndo.Size = new System.Drawing.Size(130, 32);
            this.btnUndo.TabIndex = 3;
            this.btnUndo.Text = "Undo last save";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.toolTip.SetToolTip(this.btnUndo, "Puts back the order from before the last save");
            this.btnUndo.Name = "btnUndo";
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Location = new System.Drawing.Point(0, 118);
            this.lblNotice.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblNotice.Size = new System.Drawing.Size(16, 27);
            this.lblNotice.TabIndex = 2;
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Visible = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // listPlugins
            // 
            this.listPlugins.AllowDrop = true;
            this.listPlugins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listPlugins.FullRowSelect = true;
            this.listPlugins.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listPlugins.HideSelection = false;
            this.listPlugins.OwnerDraw = true;
            this.listPlugins.ShowItemToolTips = true;
            this.listPlugins.Size = new System.Drawing.Size(742, 380);
            this.listPlugins.TabIndex = 3;
            this.listPlugins.UseCompatibleStateImageBehavior = false;
            this.listPlugins.View = System.Windows.Forms.View.Details;
            this.listPlugins.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colOn,
            this.colNumber,
            this.colPlugin,
            this.colMod,
            this.colKind,
            this.colNote});
            this.listPlugins.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listPlugins_DrawColumnHeader);
            this.listPlugins.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listPlugins_DrawSubItem);
            this.listPlugins.SelectedIndexChanged += new System.EventHandler(this.listPlugins_SelectedIndexChanged);
            this.listPlugins.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listPlugins_MouseClick);
            this.listPlugins.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listPlugins_KeyDown);
            this.listPlugins.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.listPlugins_ItemDrag);
            this.listPlugins.DragOver += new System.Windows.Forms.DragEventHandler(this.listPlugins_DragOver);
            this.listPlugins.DragLeave += new System.EventHandler(this.listPlugins_DragLeave);
            this.listPlugins.DragDrop += new System.Windows.Forms.DragEventHandler(this.listPlugins_DragDrop);
            this.listPlugins.Resize += new System.EventHandler(this.listPlugins_Resize);
            this.listPlugins.Name = "listPlugins";
            // 
            // colOn
            // 
            this.colOn.Text = "On";
            this.colOn.Width = 36;
            // 
            // colNumber
            // 
            this.colNumber.Text = "No.";
            this.colNumber.Width = 58;
            // 
            // colPlugin
            // 
            this.colPlugin.Text = "Plugin";
            this.colPlugin.Width = 200;
            // 
            // colMod
            // 
            this.colMod.Text = "From";
            this.colMod.Width = 170;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 92;
            // 
            // colNote
            // 
            this.colNote.Text = "To check";
            this.colNote.Width = 210;
            // 
            // lblDetail
            // 
            this.lblDetail.AutoEllipsis = true;
            this.lblDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDetail.Location = new System.Drawing.Point(0, 506);
            this.lblDetail.Padding = new System.Windows.Forms.Padding(2, 6, 2, 0);
            this.lblDetail.Size = new System.Drawing.Size(742, 80);
            this.lblDetail.TabIndex = 4;
            this.lblDetail.UseMnemonic = false;
            this.lblDetail.Name = "lblDetail";
            // 
            // pnlMove
            // 
            this.pnlMove.AutoSize = true;
            this.pnlMove.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlMove.Location = new System.Drawing.Point(0, 586);
            this.pnlMove.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pnlMove.Size = new System.Drawing.Size(742, 42);
            this.pnlMove.TabIndex = 5;
            this.pnlMove.Controls.Add(this.btnFirst);
            this.pnlMove.Controls.Add(this.btnUp);
            this.pnlMove.Controls.Add(this.btnDown);
            this.pnlMove.Controls.Add(this.btnLast);
            this.pnlMove.Controls.Add(this.btnSwitch);
            this.pnlMove.Controls.Add(this.btnLock);
            this.pnlMove.Controls.Add(this.btnRules);
            this.pnlMove.Name = "pnlMove";
            // 
            // btnFirst
            // 
            this.btnFirst.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnFirst.Size = new System.Drawing.Size(70, 32);
            this.btnFirst.TabIndex = 0;
            this.btnFirst.Text = "Top";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            this.toolTip.SetToolTip(this.btnFirst, "Moves the selected plugins as early as they can go");
            this.btnFirst.Name = "btnFirst";
            // 
            // btnUp
            // 
            this.btnUp.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnUp.Size = new System.Drawing.Size(70, 32);
            this.btnUp.TabIndex = 1;
            this.btnUp.Text = "Up";
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            this.toolTip.SetToolTip(this.btnUp, "Moves the selected plugins one place earlier (Alt+Up)");
            this.btnUp.Name = "btnUp";
            // 
            // btnDown
            // 
            this.btnDown.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnDown.Size = new System.Drawing.Size(70, 32);
            this.btnDown.TabIndex = 2;
            this.btnDown.Text = "Down";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            this.toolTip.SetToolTip(this.btnDown, "Moves the selected plugins one place later (Alt+Down)");
            this.btnDown.Name = "btnDown";
            // 
            // btnLast
            // 
            this.btnLast.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnLast.Size = new System.Drawing.Size(80, 32);
            this.btnLast.TabIndex = 3;
            this.btnLast.Text = "Bottom";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            this.toolTip.SetToolTip(this.btnLast, "Moves the selected plugins to the end. Of two that change the same thing, the later one wins");
            this.btnLast.Name = "btnLast";
            // 
            // btnSwitch
            // 
            this.btnSwitch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnSwitch.Size = new System.Drawing.Size(110, 32);
            this.btnSwitch.TabIndex = 4;
            this.btnSwitch.Text = "Switch off";
            this.btnSwitch.UseVisualStyleBackColor = true;
            this.btnSwitch.Click += new System.EventHandler(this.btnSwitch_Click);
            this.toolTip.SetToolTip(this.btnSwitch, "Switches the selected plugins on or off, without uninstalling them (space bar)");
            this.btnSwitch.Name = "btnSwitch";
            // 
            // btnLock
            // 
            this.btnLock.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnLock.Size = new System.Drawing.Size(80, 32);
            this.btnLock.TabIndex = 5;
            this.btnLock.Text = "Lock";
            this.btnLock.UseVisualStyleBackColor = true;
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);
            this.toolTip.SetToolTip(this.btnLock, "A locked plugin keeps its number when you use Sort");
            this.btnLock.Name = "btnLock";
            // 
            // btnRules
            // 
            this.btnRules.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnRules.Size = new System.Drawing.Size(80, 32);
            this.btnRules.TabIndex = 6;
            this.btnRules.Text = "Rules...";
            this.btnRules.UseVisualStyleBackColor = true;
            this.btnRules.Click += new System.EventHandler(this.btnRules_Click);
            this.toolTip.SetToolTip(this.btnRules, "Choose what this plugin always has to come after");
            this.btnRules.Name = "btnRules";
            // 
            // LoadOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 628);
            this.Controls.Add(this.listPlugins);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblDetail);
            this.Controls.Add(this.pnlMove);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoadOrderForm";
            this.ShowInTaskbar = false;
            this.Text = "Load order";
            this.pnlHeader.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlMove.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ImageList iconsOn;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDiscard;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.ListView listPlugins;
        private System.Windows.Forms.ColumnHeader colOn;
        private System.Windows.Forms.ColumnHeader colNumber;
        private System.Windows.Forms.ColumnHeader colPlugin;
        private System.Windows.Forms.ColumnHeader colMod;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colNote;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.FlowLayoutPanel pnlMove;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnSwitch;
        private System.Windows.Forms.Button btnLock;
        private System.Windows.Forms.Button btnRules;
    }
}
