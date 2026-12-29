namespace ModTether.Forms
{
    partial class TexturesForm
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
            this.lblColour = new System.Windows.Forms.Label();
            this.pnlColours = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAsItIs = new System.Windows.Forms.Button();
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
            this.lblSecond = new System.Windows.Forms.Label();
            this.pnlSecond = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSame2 = new System.Windows.Forms.Button();
            this.btnAsItIs2 = new System.Windows.Forms.Button();
            this.btnBlack2 = new System.Windows.Forms.Button();
            this.btnWhite2 = new System.Windows.Forms.Button();
            this.btnRed2 = new System.Windows.Forms.Button();
            this.btnOrange2 = new System.Windows.Forms.Button();
            this.btnYellow2 = new System.Windows.Forms.Button();
            this.btnGreen2 = new System.Windows.Forms.Button();
            this.btnBlue2 = new System.Windows.Forms.Button();
            this.btnPurple2 = new System.Windows.Forms.Button();
            this.btnPink2 = new System.Windows.Forms.Button();
            this.btnOther2 = new System.Windows.Forms.Button();
            this.lblNow = new System.Windows.Forms.Label();
            this.lblYours = new System.Windows.Forms.Label();
            this.picNow = new System.Windows.Forms.PictureBox();
            this.picYours = new System.Windows.Forms.PictureBox();
            this.cboPart = new ModTether.Forms.ThemedComboBox();
            this.cboUse = new ModTether.Forms.ThemedComboBox();
            this.lblLook = new System.Windows.Forms.Label();
            this.btnDone = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlColours.SuspendLayout();
            this.pnlSecond.SuspendLayout();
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
            this.lblTitle.Text = "2D options";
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
            // lblColour
            // 
            this.lblColour.Location = new System.Drawing.Point(15, 81);
            this.lblColour.TabIndex = 0;
            this.lblColour.Text = "Main colour";
            this.lblColour.AutoSize = true;
            this.lblColour.UseMnemonic = false;
            this.lblColour.Name = "lblColour";
            // 
            // pnlColours
            // 
            this.pnlColours.Location = new System.Drawing.Point(12, 100);
            this.pnlColours.Size = new System.Drawing.Size(498, 40);
            this.pnlColours.TabIndex = 1;
            this.pnlColours.WrapContents = false;
            this.pnlColours.Controls.Add(this.btnAsItIs);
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
            this.pnlColours.Name = "pnlColours";
            // 
            // btnAsItIs
            // 
            this.btnAsItIs.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnAsItIs.Size = new System.Drawing.Size(68, 32);
            this.btnAsItIs.TabIndex = 0;
            this.btnAsItIs.Text = "As it is";
            this.btnAsItIs.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnAsItIs, "Leaves the main colour as it is on the original.");
            this.btnAsItIs.Name = "btnAsItIs";
            // 
            // btnBlack
            // 
            this.btnBlack.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlack.Size = new System.Drawing.Size(25, 32);
            this.btnBlack.TabIndex = 1;
            this.btnBlack.Text = "";
            this.btnBlack.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlack, "Black for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnBlack.Name = "btnBlack";
            // 
            // btnWhite
            // 
            this.btnWhite.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnWhite.Size = new System.Drawing.Size(25, 32);
            this.btnWhite.TabIndex = 2;
            this.btnWhite.Text = "";
            this.btnWhite.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnWhite, "White for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnWhite.Name = "btnWhite";
            // 
            // btnRed
            // 
            this.btnRed.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnRed.Size = new System.Drawing.Size(25, 32);
            this.btnRed.TabIndex = 3;
            this.btnRed.Text = "";
            this.btnRed.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnRed, "Red for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnRed.Name = "btnRed";
            // 
            // btnOrange
            // 
            this.btnOrange.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOrange.Size = new System.Drawing.Size(25, 32);
            this.btnOrange.TabIndex = 4;
            this.btnOrange.Text = "";
            this.btnOrange.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOrange, "Orange for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnOrange.Name = "btnOrange";
            // 
            // btnYellow
            // 
            this.btnYellow.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnYellow.Size = new System.Drawing.Size(25, 32);
            this.btnYellow.TabIndex = 5;
            this.btnYellow.Text = "";
            this.btnYellow.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnYellow, "Yellow for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnYellow.Name = "btnYellow";
            // 
            // btnGreen
            // 
            this.btnGreen.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnGreen.Size = new System.Drawing.Size(25, 32);
            this.btnGreen.TabIndex = 6;
            this.btnGreen.Text = "";
            this.btnGreen.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnGreen, "Green for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnGreen.Name = "btnGreen";
            // 
            // btnBlue
            // 
            this.btnBlue.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlue.Size = new System.Drawing.Size(25, 32);
            this.btnBlue.TabIndex = 7;
            this.btnBlue.Text = "";
            this.btnBlue.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlue, "Blue for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnBlue.Name = "btnBlue";
            // 
            // btnPurple
            // 
            this.btnPurple.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPurple.Size = new System.Drawing.Size(25, 32);
            this.btnPurple.TabIndex = 8;
            this.btnPurple.Text = "";
            this.btnPurple.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPurple, "Purple for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnPurple.Name = "btnPurple";
            // 
            // btnPink
            // 
            this.btnPink.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPink.Size = new System.Drawing.Size(25, 32);
            this.btnPink.TabIndex = 9;
            this.btnPink.Text = "";
            this.btnPink.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPink, "Pink for most of it. The folds, scratches and dirt stay, in this colour.");
            this.btnPink.Name = "btnPink";
            // 
            // btnOther
            // 
            this.btnOther.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOther.Size = new System.Drawing.Size(68, 32);
            this.btnOther.TabIndex = 10;
            this.btnOther.Text = "Other...";
            this.btnOther.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOther, "Opens a window to pick any colour you like.");
            this.btnOther.Name = "btnOther";
            // 
            // lblSecond
            // 
            this.lblSecond.Location = new System.Drawing.Point(15, 144);
            this.lblSecond.TabIndex = 2;
            this.lblSecond.Text = "Second colour";
            this.lblSecond.AutoSize = true;
            this.lblSecond.UseMnemonic = false;
            this.lblSecond.Name = "lblSecond";
            // 
            // pnlSecond
            // 
            this.pnlSecond.Location = new System.Drawing.Point(12, 163);
            this.pnlSecond.Size = new System.Drawing.Size(498, 40);
            this.pnlSecond.TabIndex = 3;
            this.pnlSecond.WrapContents = false;
            this.pnlSecond.Controls.Add(this.btnSame2);
            this.pnlSecond.Controls.Add(this.btnAsItIs2);
            this.pnlSecond.Controls.Add(this.btnBlack2);
            this.pnlSecond.Controls.Add(this.btnWhite2);
            this.pnlSecond.Controls.Add(this.btnRed2);
            this.pnlSecond.Controls.Add(this.btnOrange2);
            this.pnlSecond.Controls.Add(this.btnYellow2);
            this.pnlSecond.Controls.Add(this.btnGreen2);
            this.pnlSecond.Controls.Add(this.btnBlue2);
            this.pnlSecond.Controls.Add(this.btnPurple2);
            this.pnlSecond.Controls.Add(this.btnPink2);
            this.pnlSecond.Controls.Add(this.btnOther2);
            this.pnlSecond.Name = "pnlSecond";
            // 
            // btnSame2
            // 
            this.btnSame2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnSame2.Size = new System.Drawing.Size(58, 32);
            this.btnSame2.TabIndex = 0;
            this.btnSame2.Text = "Same";
            this.btnSame2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnSame2, "The second colour is the same as the main one, so it all gets one colour.");
            this.btnSame2.Name = "btnSame2";
            // 
            // btnAsItIs2
            // 
            this.btnAsItIs2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnAsItIs2.Size = new System.Drawing.Size(68, 32);
            this.btnAsItIs2.TabIndex = 1;
            this.btnAsItIs2.Text = "As it is";
            this.btnAsItIs2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnAsItIs2, "Leaves the second colour as it is on the original.");
            this.btnAsItIs2.Name = "btnAsItIs2";
            // 
            // btnBlack2
            // 
            this.btnBlack2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlack2.Size = new System.Drawing.Size(25, 32);
            this.btnBlack2.TabIndex = 2;
            this.btnBlack2.Text = "";
            this.btnBlack2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlack2, "Black for the smaller bits, such as belts, straps and trim.");
            this.btnBlack2.Name = "btnBlack2";
            // 
            // btnWhite2
            // 
            this.btnWhite2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnWhite2.Size = new System.Drawing.Size(25, 32);
            this.btnWhite2.TabIndex = 3;
            this.btnWhite2.Text = "";
            this.btnWhite2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnWhite2, "White for the smaller bits, such as belts, straps and trim.");
            this.btnWhite2.Name = "btnWhite2";
            // 
            // btnRed2
            // 
            this.btnRed2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnRed2.Size = new System.Drawing.Size(25, 32);
            this.btnRed2.TabIndex = 4;
            this.btnRed2.Text = "";
            this.btnRed2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnRed2, "Red for the smaller bits, such as belts, straps and trim.");
            this.btnRed2.Name = "btnRed2";
            // 
            // btnOrange2
            // 
            this.btnOrange2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOrange2.Size = new System.Drawing.Size(25, 32);
            this.btnOrange2.TabIndex = 5;
            this.btnOrange2.Text = "";
            this.btnOrange2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOrange2, "Orange for the smaller bits, such as belts, straps and trim.");
            this.btnOrange2.Name = "btnOrange2";
            // 
            // btnYellow2
            // 
            this.btnYellow2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnYellow2.Size = new System.Drawing.Size(25, 32);
            this.btnYellow2.TabIndex = 6;
            this.btnYellow2.Text = "";
            this.btnYellow2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnYellow2, "Yellow for the smaller bits, such as belts, straps and trim.");
            this.btnYellow2.Name = "btnYellow2";
            // 
            // btnGreen2
            // 
            this.btnGreen2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnGreen2.Size = new System.Drawing.Size(25, 32);
            this.btnGreen2.TabIndex = 7;
            this.btnGreen2.Text = "";
            this.btnGreen2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnGreen2, "Green for the smaller bits, such as belts, straps and trim.");
            this.btnGreen2.Name = "btnGreen2";
            // 
            // btnBlue2
            // 
            this.btnBlue2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlue2.Size = new System.Drawing.Size(25, 32);
            this.btnBlue2.TabIndex = 8;
            this.btnBlue2.Text = "";
            this.btnBlue2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlue2, "Blue for the smaller bits, such as belts, straps and trim.");
            this.btnBlue2.Name = "btnBlue2";
            // 
            // btnPurple2
            // 
            this.btnPurple2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPurple2.Size = new System.Drawing.Size(25, 32);
            this.btnPurple2.TabIndex = 9;
            this.btnPurple2.Text = "";
            this.btnPurple2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPurple2, "Purple for the smaller bits, such as belts, straps and trim.");
            this.btnPurple2.Name = "btnPurple2";
            // 
            // btnPink2
            // 
            this.btnPink2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPink2.Size = new System.Drawing.Size(25, 32);
            this.btnPink2.TabIndex = 10;
            this.btnPink2.Text = "";
            this.btnPink2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPink2, "Pink for the smaller bits, such as belts, straps and trim.");
            this.btnPink2.Name = "btnPink2";
            // 
            // btnOther2
            // 
            this.btnOther2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOther2.Size = new System.Drawing.Size(68, 32);
            this.btnOther2.TabIndex = 11;
            this.btnOther2.Text = "Other...";
            this.btnOther2.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOther2, "Opens a window to pick any colour you like.");
            this.btnOther2.Name = "btnOther2";
            // 
            // lblNow
            // 
            this.lblNow.Location = new System.Drawing.Point(15, 209);
            this.lblNow.TabIndex = 4;
            this.lblNow.Text = "Now";
            this.lblNow.AutoSize = true;
            this.lblNow.UseMnemonic = false;
            this.lblNow.Name = "lblNow";
            // 
            // lblYours
            // 
            this.lblYours.Location = new System.Drawing.Point(265, 209);
            this.lblYours.TabIndex = 5;
            this.lblYours.Text = "Yours";
            this.lblYours.AutoSize = true;
            this.lblYours.UseMnemonic = false;
            this.lblYours.Name = "lblYours";
            // 
            // picNow
            // 
            this.picNow.Location = new System.Drawing.Point(15, 229);
            this.picNow.Size = new System.Drawing.Size(240, 240);
            this.picNow.TabIndex = 6;
            this.picNow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picNow.TabStop = false;
            this.toolTip.SetToolTip(this.picNow, "The original's texture: a flat sheet that the game wraps around it. That's why its pieces lie next to each other here.");
            this.picNow.Name = "picNow";
            // 
            // picYours
            // 
            this.picYours.Location = new System.Drawing.Point(265, 229);
            this.picYours.Size = new System.Drawing.Size(240, 240);
            this.picYours.TabIndex = 6;
            this.picYours.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picYours.TabStop = false;
            this.toolTip.SetToolTip(this.picYours, "The same sheet in your colours. This is what goes in your mod.");
            this.picYours.Name = "picYours";
            // 
            // cboPart
            // 
            this.cboPart.Location = new System.Drawing.Point(15, 477);
            this.cboPart.Size = new System.Drawing.Size(240, 24);
            this.cboPart.TabIndex = 7;
            this.cboPart.SelectedIndexChanged += new System.EventHandler(this.cboPart_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboPart, "This one has more than one texture. Choose which to look at. The names are Bethesda's own.");
            this.cboPart.Name = "cboPart";
            // 
            // cboUse
            // 
            this.cboUse.Location = new System.Drawing.Point(265, 477);
            this.cboUse.Size = new System.Drawing.Size(240, 24);
            this.cboUse.TabIndex = 8;
            this.cboUse.SelectedIndexChanged += new System.EventHandler(this.cboUse_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboUse, "Which of your colours this texture gets. Badges and numbers start with none, or you couldn't read them any more.");
            this.cboUse.Name = "cboUse";
            // 
            // lblLook
            // 
            this.lblLook.Location = new System.Drawing.Point(12, 510);
            this.lblLook.Size = new System.Drawing.Size(496, 72);
            this.lblLook.TabIndex = 9;
            this.lblLook.UseMnemonic = false;
            this.lblLook.Name = "lblLook";
            // 
            // btnDone
            // 
            this.btnDone.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnDone.Location = new System.Drawing.Point(282, 588);
            this.btnDone.Size = new System.Drawing.Size(110, 32);
            this.btnDone.TabIndex = 10;
            this.btnDone.Text = "Done";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            this.toolTip.SetToolTip(this.btnDone, "Goes back to the page before, with these colours. Nothing is made until you press Make it there.");
            this.btnDone.Name = "btnDone";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.Location = new System.Drawing.Point(398, 588);
            this.btnCancel.Size = new System.Drawing.Size(110, 32);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnCancel, "Goes back, and forgets what you changed here.");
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
            this.lblHelp.Size = new System.Drawing.Size(520, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.AutoEllipsis = true;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // TexturesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnDone;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 718);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Workshop";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblColour);
            this.Controls.Add(this.pnlColours);
            this.Controls.Add(this.lblSecond);
            this.Controls.Add(this.pnlSecond);
            this.Controls.Add(this.lblNow);
            this.Controls.Add(this.lblYours);
            this.Controls.Add(this.picNow);
            this.Controls.Add(this.picYours);
            this.Controls.Add(this.cboPart);
            this.Controls.Add(this.cboUse);
            this.Controls.Add(this.lblLook);
            this.Controls.Add(this.btnDone);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "TexturesForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlColours.ResumeLayout(false);
            this.pnlColours.PerformLayout();
            this.pnlSecond.ResumeLayout(false);
            this.pnlSecond.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.Label lblColour;
        private System.Windows.Forms.FlowLayoutPanel pnlColours;
        private System.Windows.Forms.Button btnAsItIs;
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
        private System.Windows.Forms.Label lblSecond;
        private System.Windows.Forms.FlowLayoutPanel pnlSecond;
        private System.Windows.Forms.Button btnSame2;
        private System.Windows.Forms.Button btnAsItIs2;
        private System.Windows.Forms.Button btnBlack2;
        private System.Windows.Forms.Button btnWhite2;
        private System.Windows.Forms.Button btnRed2;
        private System.Windows.Forms.Button btnOrange2;
        private System.Windows.Forms.Button btnYellow2;
        private System.Windows.Forms.Button btnGreen2;
        private System.Windows.Forms.Button btnBlue2;
        private System.Windows.Forms.Button btnPurple2;
        private System.Windows.Forms.Button btnPink2;
        private System.Windows.Forms.Button btnOther2;
        private System.Windows.Forms.Label lblNow;
        private System.Windows.Forms.Label lblYours;
        private System.Windows.Forms.PictureBox picNow;
        private System.Windows.Forms.PictureBox picYours;
        private ModTether.Forms.ThemedComboBox cboPart;
        private ModTether.Forms.ThemedComboBox cboUse;
        private System.Windows.Forms.Label lblLook;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
