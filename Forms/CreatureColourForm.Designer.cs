namespace ModTether.Forms
{
    partial class CreatureColourForm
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
            this.picView = new System.Windows.Forms.PictureBox();
            this.lblView = new System.Windows.Forms.Label();
            this.cboView = new ModTether.Forms.ThemedComboBox();
            this.btnFront = new System.Windows.Forms.Button();
            this.btnBehind = new System.Windows.Forms.Button();
            this.lblPick = new System.Windows.Forms.Label();
            this.pnlColours = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBlack = new System.Windows.Forms.Button();
            this.btnWhite = new System.Windows.Forms.Button();
            this.btnRed = new System.Windows.Forms.Button();
            this.btnOrange = new System.Windows.Forms.Button();
            this.btnYellow = new System.Windows.Forms.Button();
            this.btnGreen = new System.Windows.Forms.Button();
            this.btnBlue = new System.Windows.Forms.Button();
            this.btnPurple = new System.Windows.Forms.Button();
            this.btnPink = new System.Windows.Forms.Button();
            this.btnOther = new System.Windows.Forms.Button();
            this.btnAsItIs = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnOwn = new System.Windows.Forms.Button();
            this.lblClick = new System.Windows.Forms.Label();
            this.chkPatch = new ModTether.Forms.ThemedCheckBox();
            this.lblHow = new System.Windows.Forms.Label();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDone = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlColours.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(880, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(856, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Change its colours";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(854, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // picView
            // 
            this.picView.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom));
            this.picView.Location = new System.Drawing.Point(12, 78);
            this.picView.Size = new System.Drawing.Size(590, 530);
            this.picView.TabIndex = 0;
            this.picView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picView.TabStop = false;
            this.picView.Name = "picView";
            // 
            // lblView
            // 
            this.lblView.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblView.Location = new System.Drawing.Point(616, 80);
            this.lblView.TabIndex = 1;
            this.lblView.Text = "Show it";
            this.lblView.AutoSize = true;
            this.lblView.UseMnemonic = false;
            this.lblView.Name = "lblView";
            // 
            // cboView
            // 
            this.cboView.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.cboView.Location = new System.Drawing.Point(616, 100);
            this.cboView.Size = new System.Drawing.Size(252, 24);
            this.cboView.TabIndex = 2;
            this.cboView.SelectedIndexChanged += new System.EventHandler(this.cboView_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboView, "The game has a model of its own for each of these.");
            this.cboView.Name = "cboView";
            // 
            // btnFront
            // 
            this.btnFront.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnFront.Location = new System.Drawing.Point(616, 132);
            this.btnFront.Size = new System.Drawing.Size(122, 30);
            this.btnFront.TabIndex = 3;
            this.btnFront.Text = "Front";
            this.btnFront.UseVisualStyleBackColor = true;
            this.btnFront.Click += new System.EventHandler(this.btnFront_Click);
            this.toolTip.SetToolTip(this.btnFront, "Turns it to the front.");
            this.btnFront.Name = "btnFront";
            // 
            // btnBehind
            // 
            this.btnBehind.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnBehind.Location = new System.Drawing.Point(746, 132);
            this.btnBehind.Size = new System.Drawing.Size(122, 30);
            this.btnBehind.TabIndex = 4;
            this.btnBehind.Text = "Back";
            this.btnBehind.UseVisualStyleBackColor = true;
            this.btnBehind.Click += new System.EventHandler(this.btnBehind_Click);
            this.toolTip.SetToolTip(this.btnBehind, "Turns it to the back.");
            this.btnBehind.Name = "btnBehind";
            // 
            // lblPick
            // 
            this.lblPick.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblPick.Location = new System.Drawing.Point(616, 176);
            this.lblPick.TabIndex = 5;
            this.lblPick.Text = "1. Pick a colour";
            this.lblPick.AutoSize = true;
            this.lblPick.UseMnemonic = false;
            this.lblPick.Name = "lblPick";
            // 
            // pnlColours
            // 
            this.pnlColours.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.pnlColours.Location = new System.Drawing.Point(613, 196);
            this.pnlColours.Size = new System.Drawing.Size(262, 120);
            this.pnlColours.TabIndex = 6;
            this.pnlColours.Controls.Add(this.btnBlack);
            this.pnlColours.Controls.Add(this.btnWhite);
            this.pnlColours.Controls.Add(this.btnRed);
            this.pnlColours.Controls.Add(this.btnOrange);
            this.pnlColours.Controls.Add(this.btnYellow);
            this.pnlColours.Controls.Add(this.btnGreen);
            this.pnlColours.Controls.Add(this.btnBlue);
            this.pnlColours.Controls.Add(this.btnPurple);
            this.pnlColours.Controls.Add(this.btnPink);
            this.pnlColours.Controls.Add(this.btnOther);
            this.pnlColours.Controls.Add(this.btnAsItIs);
            this.pnlColours.Controls.Add(this.btnBack);
            this.pnlColours.Name = "pnlColours";
            // 
            // btnBlack
            // 
            this.btnBlack.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlack.Size = new System.Drawing.Size(37, 32);
            this.btnBlack.TabIndex = 0;
            this.btnBlack.Text = "";
            this.btnBlack.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlack, "Black. Pick this, and then click the pieces that should have it.");
            this.btnBlack.Name = "btnBlack";
            // 
            // btnWhite
            // 
            this.btnWhite.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnWhite.Size = new System.Drawing.Size(37, 32);
            this.btnWhite.TabIndex = 1;
            this.btnWhite.Text = "";
            this.btnWhite.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnWhite, "White. Pick this, and then click the pieces that should have it.");
            this.btnWhite.Name = "btnWhite";
            // 
            // btnRed
            // 
            this.btnRed.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnRed.Size = new System.Drawing.Size(37, 32);
            this.btnRed.TabIndex = 2;
            this.btnRed.Text = "";
            this.btnRed.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnRed, "Red. Pick this, and then click the pieces that should have it.");
            this.btnRed.Name = "btnRed";
            // 
            // btnOrange
            // 
            this.btnOrange.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOrange.Size = new System.Drawing.Size(37, 32);
            this.btnOrange.TabIndex = 3;
            this.btnOrange.Text = "";
            this.btnOrange.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOrange, "Orange. Pick this, and then click the pieces that should have it.");
            this.btnOrange.Name = "btnOrange";
            // 
            // btnYellow
            // 
            this.btnYellow.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnYellow.Size = new System.Drawing.Size(37, 32);
            this.btnYellow.TabIndex = 4;
            this.btnYellow.Text = "";
            this.btnYellow.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnYellow, "Yellow. Pick this, and then click the pieces that should have it.");
            this.btnYellow.Name = "btnYellow";
            // 
            // btnGreen
            // 
            this.btnGreen.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnGreen.Size = new System.Drawing.Size(37, 32);
            this.btnGreen.TabIndex = 5;
            this.btnGreen.Text = "";
            this.btnGreen.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnGreen, "Green. Pick this, and then click the pieces that should have it.");
            this.btnGreen.Name = "btnGreen";
            // 
            // btnBlue
            // 
            this.btnBlue.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlue.Size = new System.Drawing.Size(37, 32);
            this.btnBlue.TabIndex = 6;
            this.btnBlue.Text = "";
            this.btnBlue.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlue, "Blue. Pick this, and then click the pieces that should have it.");
            this.btnBlue.Name = "btnBlue";
            // 
            // btnPurple
            // 
            this.btnPurple.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPurple.Size = new System.Drawing.Size(37, 32);
            this.btnPurple.TabIndex = 7;
            this.btnPurple.Text = "";
            this.btnPurple.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPurple, "Purple. Pick this, and then click the pieces that should have it.");
            this.btnPurple.Name = "btnPurple";
            // 
            // btnPink
            // 
            this.btnPink.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPink.Size = new System.Drawing.Size(37, 32);
            this.btnPink.TabIndex = 8;
            this.btnPink.Text = "";
            this.btnPink.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPink, "Pink. Pick this, and then click the pieces that should have it.");
            this.btnPink.Name = "btnPink";
            // 
            // btnOther
            // 
            this.btnOther.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOther.Size = new System.Drawing.Size(79, 32);
            this.btnOther.TabIndex = 9;
            this.btnOther.Text = "Other...";
            this.btnOther.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOther, "Opens a window to pick any colour you like.");
            this.btnOther.Name = "btnOther";
            // 
            // btnAsItIs
            // 
            this.btnAsItIs.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnAsItIs.Size = new System.Drawing.Size(79, 32);
            this.btnAsItIs.TabIndex = 10;
            this.btnAsItIs.Text = "As it is";
            this.btnAsItIs.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnAsItIs, "Gives a piece the colours that it has on the original.");
            this.btnAsItIs.Name = "btnAsItIs";
            // 
            // btnBack
            // 
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBack.Size = new System.Drawing.Size(79, 32);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "Take off";
            this.btnBack.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBack, "Takes the colour off a piece again, so that it has the colour that the rest has.");
            this.btnBack.Name = "btnBack";
            // 
            // btnAll
            // 
            this.btnAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnAll.Location = new System.Drawing.Point(616, 324);
            this.btnAll.Size = new System.Drawing.Size(252, 30);
            this.btnAll.TabIndex = 7;
            this.btnAll.Text = "2. Paint all of it";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            this.toolTip.SetToolTip(this.btnAll, "Gives the whole creature the colour you picked. Its scales, fur and shadows still show.");
            this.btnAll.Name = "btnAll";
            // 
            // btnOwn
            // 
            this.btnOwn.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnOwn.Location = new System.Drawing.Point(616, 520);
            this.btnOwn.Size = new System.Drawing.Size(252, 30);
            this.btnOwn.TabIndex = 11;
            this.btnOwn.Text = "Give it its own colours back...";
            this.btnOwn.UseVisualStyleBackColor = true;
            this.btnOwn.Click += new System.EventHandler(this.btnOwn_Click);
            this.toolTip.SetToolTip(this.btnOwn, "Takes the colours that you saved earlier off this creature. Its numbers stay as you made them.");
            this.btnOwn.Name = "btnOwn";
            // 
            // lblClick
            // 
            this.lblClick.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblClick.Location = new System.Drawing.Point(616, 362);
            this.lblClick.TabIndex = 7;
            this.lblClick.Text = "Or click a piece to paint just that";
            this.lblClick.AutoSize = true;
            this.lblClick.UseMnemonic = false;
            this.lblClick.Name = "lblClick";
            // 
            // chkPatch
            // 
            this.chkPatch.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.chkPatch.Location = new System.Drawing.Point(616, 384);
            this.chkPatch.TabIndex = 46;
            this.chkPatch.Text = "Just this patch";
            this.chkPatch.Size = new System.Drawing.Size(250, 24);
            this.chkPatch.UseVisualStyleBackColor = true;
            this.chkPatch.CheckedChanged += new System.EventHandler(this.chkPatch_CheckedChanged);
            this.toolTip.SetToolTip(this.chkPatch, "Paints only the bit you click, and what has the same colour around it. Most creatures are one large piece, so this is how to paint only their eyes, claws or a stripe.");
            this.chkPatch.Name = "chkPatch";
            // 
            // lblHow
            // 
            this.lblHow.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblHow.Location = new System.Drawing.Point(613, 410);
            this.lblHow.Size = new System.Drawing.Size(262, 70);
            this.lblHow.TabIndex = 8;
            this.lblHow.UseMnemonic = false;
            this.lblHow.Name = "lblHow";
            // 
            // btnUndo
            // 
            this.btnUndo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnUndo.Location = new System.Drawing.Point(616, 484);
            this.btnUndo.Size = new System.Drawing.Size(122, 30);
            this.btnUndo.TabIndex = 9;
            this.btnUndo.Text = "Undo last";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.toolTip.SetToolTip(this.btnUndo, "Takes back only the last piece you painted.");
            this.btnUndo.Name = "btnUndo";
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClear.Location = new System.Drawing.Point(746, 484);
            this.btnClear.Size = new System.Drawing.Size(122, 30);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Undo all...";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.toolTip.SetToolTip(this.btnClear, "Takes the colour off every piece again. It asks you first.");
            this.btnClear.Name = "btnClear";
            // 
            // btnDone
            // 
            this.btnDone.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnDone.Location = new System.Drawing.Point(628, 576);
            this.btnDone.Size = new System.Drawing.Size(122, 32);
            this.btnDone.TabIndex = 11;
            this.btnDone.Text = "Save its colours";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            this.toolTip.SetToolTip(this.btnDone, "Makes textures with these colours in your project, and gives them to this creature. The game's own stay as they are.");
            this.btnDone.Name = "btnDone";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.Location = new System.Drawing.Point(758, 576);
            this.btnCancel.Size = new System.Drawing.Size(110, 32);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnCancel, "Goes back without changing its colours.");
            this.btnCancel.Name = "btnCancel";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(880, 26);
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
            this.lblHelp.Size = new System.Drawing.Size(880, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.AutoEllipsis = true;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // CreatureColourForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(880, 690);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(780, 716);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Workshop";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.picView);
            this.Controls.Add(this.lblView);
            this.Controls.Add(this.cboView);
            this.Controls.Add(this.btnFront);
            this.Controls.Add(this.btnBehind);
            this.Controls.Add(this.lblPick);
            this.Controls.Add(this.pnlColours);
            this.Controls.Add(this.btnAll);
            this.Controls.Add(this.btnOwn);
            this.Controls.Add(this.lblClick);
            this.Controls.Add(this.chkPatch);
            this.Controls.Add(this.lblHow);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDone);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "CreatureColourForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlColours.ResumeLayout(false);
            this.pnlColours.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.PictureBox picView;
        private System.Windows.Forms.Label lblView;
        private ModTether.Forms.ThemedComboBox cboView;
        private System.Windows.Forms.Button btnFront;
        private System.Windows.Forms.Button btnBehind;
        private System.Windows.Forms.Label lblPick;
        private System.Windows.Forms.FlowLayoutPanel pnlColours;
        private System.Windows.Forms.Button btnBlack;
        private System.Windows.Forms.Button btnWhite;
        private System.Windows.Forms.Button btnRed;
        private System.Windows.Forms.Button btnOrange;
        private System.Windows.Forms.Button btnYellow;
        private System.Windows.Forms.Button btnGreen;
        private System.Windows.Forms.Button btnBlue;
        private System.Windows.Forms.Button btnPurple;
        private System.Windows.Forms.Button btnPink;
        private System.Windows.Forms.Button btnOther;
        private System.Windows.Forms.Button btnAsItIs;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnOwn;
        private System.Windows.Forms.Label lblClick;
        private ModTether.Forms.ThemedCheckBox chkPatch;
        private System.Windows.Forms.Label lblHow;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
