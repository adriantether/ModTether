namespace ModTether.Forms
{
    partial class OwnWeaponForm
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
            this.lblKind = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new ModTether.Forms.ThemedComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cboFrom = new ModTether.Forms.ThemedComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDamage = new System.Windows.Forms.Label();
            this.txtDamage = new System.Windows.Forms.TextBox();
            this.lblDamageWas = new System.Windows.Forms.Label();
            this.lblExtra = new System.Windows.Forms.Label();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.lblExtraWas = new System.Windows.Forms.Label();
            this.lblRadiation = new System.Windows.Forms.Label();
            this.txtRadiation = new System.Windows.Forms.TextBox();
            this.lblRadiationWas = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.lblValueWas = new System.Windows.Forms.Label();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.lblWeightWas = new System.Windows.Forms.Label();
            this.lblAboutIt = new System.Windows.Forms.Label();
            this.lblColour = new System.Windows.Forms.Label();
            this.chkColour = new ModTether.Forms.ThemedCheckBox();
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
            this.lblClick = new System.Windows.Forms.Label();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.picYours = new System.Windows.Forms.PictureBox();
            this.chkPatch = new ModTether.Forms.ThemedCheckBox();
            this.lblNow = new System.Windows.Forms.Label();
            this.picNow = new System.Windows.Forms.PictureBox();
            this.cboView = new ModTether.Forms.ThemedComboBox();
            this.btnFront = new System.Windows.Forms.Button();
            this.btnBehind = new System.Windows.Forms.Button();
            this.btnPieces = new System.Windows.Forms.Button();
            this.btnTextures = new System.Windows.Forms.Button();
            this.lblNoColour = new System.Windows.Forms.Label();
            this.lblLook = new System.Windows.Forms.Label();
            this.lblBlastDamage = new System.Windows.Forms.Label();
            this.txtBlastDamage = new System.Windows.Forms.TextBox();
            this.lblBlastDamageWas = new System.Windows.Forms.Label();
            this.lblBlastFull = new System.Windows.Forms.Label();
            this.txtBlastFull = new System.Windows.Forms.TextBox();
            this.lblBlastFullWas = new System.Windows.Forms.Label();
            this.lblBlastReach = new System.Windows.Forms.Label();
            this.txtBlastReach = new System.Windows.Forms.TextBox();
            this.lblBlastReachWas = new System.Windows.Forms.Label();
            this.lblProblem = new System.Windows.Forms.Label();
            this.btnMake = new System.Windows.Forms.Button();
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
            this.pnlHeader.Size = new System.Drawing.Size(930, 66);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.Resize += new System.EventHandler(this.pnlHeader_Resize);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblAbout);
            this.pnlHeader.Controls.Add(this.lblKind);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Size = new System.Drawing.Size(906, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Make your own version";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(904, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // lblKind
            // 
            this.lblKind.Location = new System.Drawing.Point(300, 14);
            this.lblKind.TabIndex = 2;
            this.lblKind.Text = "[GUN]";
            this.lblKind.AutoSize = true;
            this.lblKind.UseMnemonic = false;
            this.lblKind.Name = "lblKind";
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(15, 81);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Type";
            this.lblType.AutoSize = true;
            this.lblType.UseMnemonic = false;
            this.lblType.Name = "lblType";
            // 
            // cboType
            // 
            this.cboType.Location = new System.Drawing.Point(160, 78);
            this.cboType.Size = new System.Drawing.Size(215, 24);
            this.cboType.TabIndex = 1;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.cboType_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboType, "What sort of thing you're making. This decides what you can start from.");
            this.cboType.Name = "cboType";
            // 
            // lblFrom
            // 
            this.lblFrom.Location = new System.Drawing.Point(15, 113);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "Start from";
            this.lblFrom.AutoSize = true;
            this.lblFrom.UseMnemonic = false;
            this.lblFrom.Name = "lblFrom";
            // 
            // cboFrom
            // 
            this.cboFrom.Location = new System.Drawing.Point(160, 110);
            this.cboFrom.Size = new System.Drawing.Size(215, 24);
            this.cboFrom.TabIndex = 3;
            this.cboFrom.SelectedIndexChanged += new System.EventHandler(this.cboFrom_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboFrom, "The one that yours is a copy of. It has the same shape, and works the same. Click here and type the first letters to find one quickly.");
            this.cboFrom.Name = "cboFrom";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(15, 145);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Name";
            this.lblName.AutoSize = true;
            this.lblName.UseMnemonic = false;
            this.lblName.Name = "lblName";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(160, 142);
            this.txtName.Size = new System.Drawing.Size(215, 23);
            this.txtName.TabIndex = 5;
            this.txtName.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtName, "What yours is called. The game may add words to it for the parts that are on it, such as Automatic for a gun.");
            this.txtName.Name = "txtName";
            // 
            // lblDamage
            // 
            this.lblDamage.Location = new System.Drawing.Point(15, 185);
            this.lblDamage.TabIndex = 6;
            this.lblDamage.Text = "Damage";
            this.lblDamage.AutoSize = true;
            this.lblDamage.UseMnemonic = false;
            this.lblDamage.Name = "lblDamage";
            // 
            // txtDamage
            // 
            this.txtDamage.Location = new System.Drawing.Point(160, 182);
            this.txtDamage.Size = new System.Drawing.Size(90, 23);
            this.txtDamage.TabIndex = 7;
            this.txtDamage.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtDamage, "How much each hit does, or for armour, how well it protects against bullets and blows.");
            this.txtDamage.Name = "txtDamage";
            // 
            // lblDamageWas
            // 
            this.lblDamageWas.Location = new System.Drawing.Point(258, 185);
            this.lblDamageWas.TabIndex = 8;
            this.lblDamageWas.Text = "";
            this.lblDamageWas.AutoSize = true;
            this.lblDamageWas.UseMnemonic = false;
            this.lblDamageWas.Name = "lblDamageWas";
            // 
            // lblExtra
            // 
            this.lblExtra.Location = new System.Drawing.Point(15, 215);
            this.lblExtra.TabIndex = 9;
            this.lblExtra.Text = "Energy damage";
            this.lblExtra.AutoSize = true;
            this.lblExtra.UseMnemonic = false;
            this.lblExtra.Name = "lblExtra";
            // 
            // txtExtra
            // 
            this.txtExtra.Location = new System.Drawing.Point(160, 212);
            this.txtExtra.Size = new System.Drawing.Size(90, 23);
            this.txtExtra.TabIndex = 10;
            this.txtExtra.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtExtra, "A second sort of damage, or for armour, how well it protects against lasers and other energy weapons.");
            this.txtExtra.Name = "txtExtra";
            // 
            // lblExtraWas
            // 
            this.lblExtraWas.Location = new System.Drawing.Point(258, 215);
            this.lblExtraWas.TabIndex = 11;
            this.lblExtraWas.Text = "";
            this.lblExtraWas.AutoSize = true;
            this.lblExtraWas.UseMnemonic = false;
            this.lblExtraWas.Name = "lblExtraWas";
            // 
            // lblRadiation
            // 
            this.lblRadiation.Location = new System.Drawing.Point(15, 245);
            this.lblRadiation.TabIndex = 12;
            this.lblRadiation.Text = "Radiation protection";
            this.lblRadiation.AutoSize = true;
            this.lblRadiation.UseMnemonic = false;
            this.lblRadiation.Name = "lblRadiation";
            // 
            // txtRadiation
            // 
            this.txtRadiation.Location = new System.Drawing.Point(160, 242);
            this.txtRadiation.Size = new System.Drawing.Size(90, 23);
            this.txtRadiation.TabIndex = 13;
            this.txtRadiation.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtRadiation, "How well it keeps out rads.");
            this.txtRadiation.Name = "txtRadiation";
            // 
            // lblRadiationWas
            // 
            this.lblRadiationWas.Location = new System.Drawing.Point(258, 245);
            this.lblRadiationWas.TabIndex = 14;
            this.lblRadiationWas.Text = "";
            this.lblRadiationWas.AutoSize = true;
            this.lblRadiationWas.UseMnemonic = false;
            this.lblRadiationWas.Name = "lblRadiationWas";
            // 
            // lblValue
            // 
            this.lblValue.Location = new System.Drawing.Point(15, 275);
            this.lblValue.TabIndex = 15;
            this.lblValue.Text = "Value";
            this.lblValue.AutoSize = true;
            this.lblValue.UseMnemonic = false;
            this.lblValue.Name = "lblValue";
            // 
            // txtValue
            // 
            this.txtValue.Location = new System.Drawing.Point(160, 272);
            this.txtValue.Size = new System.Drawing.Size(90, 23);
            this.txtValue.TabIndex = 16;
            this.txtValue.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtValue, "What it's worth in caps, before your perks and the trader's price.");
            this.txtValue.Name = "txtValue";
            // 
            // lblValueWas
            // 
            this.lblValueWas.Location = new System.Drawing.Point(258, 275);
            this.lblValueWas.TabIndex = 17;
            this.lblValueWas.Text = "";
            this.lblValueWas.AutoSize = true;
            this.lblValueWas.UseMnemonic = false;
            this.lblValueWas.Name = "lblValueWas";
            // 
            // lblWeight
            // 
            this.lblWeight.Location = new System.Drawing.Point(15, 305);
            this.lblWeight.TabIndex = 18;
            this.lblWeight.Text = "Weight";
            this.lblWeight.AutoSize = true;
            this.lblWeight.UseMnemonic = false;
            this.lblWeight.Name = "lblWeight";
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(160, 302);
            this.txtWeight.Size = new System.Drawing.Size(90, 23);
            this.txtWeight.TabIndex = 19;
            this.txtWeight.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtWeight, "How much of what you can carry it takes up.");
            this.txtWeight.Name = "txtWeight";
            // 
            // lblWeightWas
            // 
            this.lblWeightWas.Location = new System.Drawing.Point(258, 305);
            this.lblWeightWas.TabIndex = 20;
            this.lblWeightWas.Text = "";
            this.lblWeightWas.AutoSize = true;
            this.lblWeightWas.UseMnemonic = false;
            this.lblWeightWas.Name = "lblWeightWas";
            // 
            // lblAboutIt
            // 
            this.lblAboutIt.Location = new System.Drawing.Point(12, 350);
            this.lblAboutIt.Size = new System.Drawing.Size(368, 200);
            this.lblAboutIt.TabIndex = 30;
            this.lblAboutIt.UseMnemonic = false;
            this.lblAboutIt.Name = "lblAboutIt";
            // 
            // lblColour
            // 
            this.lblColour.Location = new System.Drawing.Point(400, 81);
            this.lblColour.TabIndex = 40;
            this.lblColour.Text = "1. Pick a colour";
            this.lblColour.AutoSize = true;
            this.lblColour.UseMnemonic = false;
            this.lblColour.Name = "lblColour";
            // 
            // chkColour
            // 
            this.chkColour.Location = new System.Drawing.Point(730, 79);
            this.chkColour.TabIndex = 41;
            this.chkColour.Text = "Change its colour";
            this.chkColour.AutoSize = true;
            this.chkColour.UseVisualStyleBackColor = true;
            this.chkColour.Visible = false;
            this.chkColour.CheckedChanged += new System.EventHandler(this.chkColour_CheckedChanged);
            this.toolTip.SetToolTip(this.chkColour, "Tick this to paint your power armour. Without it, yours looks the same as the original.");
            this.chkColour.Name = "chkColour";
            // 
            // pnlColours
            // 
            this.pnlColours.Location = new System.Drawing.Point(397, 100);
            this.pnlColours.Size = new System.Drawing.Size(498, 40);
            this.pnlColours.TabIndex = 42;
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
            this.toolTip.SetToolTip(this.btnAsItIs, "Gives a piece the colours that it has on the original.");
            this.btnAsItIs.Name = "btnAsItIs";
            // 
            // btnBlack
            // 
            this.btnBlack.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlack.Size = new System.Drawing.Size(25, 32);
            this.btnBlack.TabIndex = 1;
            this.btnBlack.Text = "";
            this.btnBlack.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlack, "Black. Pick this, and then click the pieces that should have it.");
            this.btnBlack.Name = "btnBlack";
            // 
            // btnWhite
            // 
            this.btnWhite.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnWhite.Size = new System.Drawing.Size(25, 32);
            this.btnWhite.TabIndex = 2;
            this.btnWhite.Text = "";
            this.btnWhite.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnWhite, "White. Pick this, and then click the pieces that should have it.");
            this.btnWhite.Name = "btnWhite";
            // 
            // btnRed
            // 
            this.btnRed.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnRed.Size = new System.Drawing.Size(25, 32);
            this.btnRed.TabIndex = 3;
            this.btnRed.Text = "";
            this.btnRed.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnRed, "Red. Pick this, and then click the pieces that should have it.");
            this.btnRed.Name = "btnRed";
            // 
            // btnOrange
            // 
            this.btnOrange.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnOrange.Size = new System.Drawing.Size(25, 32);
            this.btnOrange.TabIndex = 4;
            this.btnOrange.Text = "";
            this.btnOrange.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnOrange, "Orange. Pick this, and then click the pieces that should have it.");
            this.btnOrange.Name = "btnOrange";
            // 
            // btnYellow
            // 
            this.btnYellow.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnYellow.Size = new System.Drawing.Size(25, 32);
            this.btnYellow.TabIndex = 5;
            this.btnYellow.Text = "";
            this.btnYellow.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnYellow, "Yellow. Pick this, and then click the pieces that should have it.");
            this.btnYellow.Name = "btnYellow";
            // 
            // btnGreen
            // 
            this.btnGreen.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnGreen.Size = new System.Drawing.Size(25, 32);
            this.btnGreen.TabIndex = 6;
            this.btnGreen.Text = "";
            this.btnGreen.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnGreen, "Green. Pick this, and then click the pieces that should have it.");
            this.btnGreen.Name = "btnGreen";
            // 
            // btnBlue
            // 
            this.btnBlue.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBlue.Size = new System.Drawing.Size(25, 32);
            this.btnBlue.TabIndex = 7;
            this.btnBlue.Text = "";
            this.btnBlue.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnBlue, "Blue. Pick this, and then click the pieces that should have it.");
            this.btnBlue.Name = "btnBlue";
            // 
            // btnPurple
            // 
            this.btnPurple.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPurple.Size = new System.Drawing.Size(25, 32);
            this.btnPurple.TabIndex = 8;
            this.btnPurple.Text = "";
            this.btnPurple.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPurple, "Purple. Pick this, and then click the pieces that should have it.");
            this.btnPurple.Name = "btnPurple";
            // 
            // btnPink
            // 
            this.btnPink.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnPink.Size = new System.Drawing.Size(25, 32);
            this.btnPink.TabIndex = 9;
            this.btnPink.Text = "";
            this.btnPink.UseVisualStyleBackColor = false;
            this.toolTip.SetToolTip(this.btnPink, "Pink. Pick this, and then click the pieces that should have it.");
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
            // lblClick
            // 
            this.lblClick.Location = new System.Drawing.Point(400, 150);
            this.lblClick.TabIndex = 43;
            this.lblClick.Text = "2. Click a piece, or";
            this.lblClick.AutoSize = true;
            this.lblClick.UseMnemonic = false;
            this.lblClick.Name = "lblClick";
            // 
            // btnAll
            // 
            this.btnAll.Location = new System.Drawing.Point(545, 143);
            this.btnAll.Size = new System.Drawing.Size(130, 30);
            this.btnAll.TabIndex = 44;
            this.btnAll.Text = "Paint all of it";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            this.toolTip.SetToolTip(this.btnAll, "Gives the whole item the colour you picked. You can click pieces to give them another colour after that.");
            this.btnAll.Name = "btnAll";
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(681, 143);
            this.btnUndo.Size = new System.Drawing.Size(90, 30);
            this.btnUndo.TabIndex = 45;
            this.btnUndo.Text = "Undo last";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.toolTip.SetToolTip(this.btnUndo, "Takes back only the last thing you painted.");
            this.btnUndo.Name = "btnUndo";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(777, 143);
            this.btnClear.Size = new System.Drawing.Size(115, 30);
            this.btnClear.TabIndex = 46;
            this.btnClear.Text = "Undo all...";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.toolTip.SetToolTip(this.btnClear, "Takes all your painting off again. It asks you first.");
            this.btnClear.Name = "btnClear";
            // 
            // picYours
            // 
            this.picYours.Location = new System.Drawing.Point(400, 182);
            this.picYours.Size = new System.Drawing.Size(350, 330);
            this.picYours.TabIndex = 47;
            this.picYours.TabStop = false;
            this.toolTip.SetToolTip(this.picYours, "Yours. Hold the mouse button down and move to turn it, use the wheel to zoom, and click a piece to paint it.");
            this.picYours.Name = "picYours";
            // 
            // chkPatch
            // 
            this.chkPatch.Location = new System.Drawing.Point(762, 452);
            this.chkPatch.TabIndex = 46;
            this.chkPatch.Text = "Just this patch";
            this.chkPatch.Size = new System.Drawing.Size(155, 24);
            this.chkPatch.UseVisualStyleBackColor = true;
            this.chkPatch.CheckedChanged += new System.EventHandler(this.chkPatch_CheckedChanged);
            this.toolTip.SetToolTip(this.chkPatch, "Paints only the bit you click, and what has the same colour around it. That's for a pocket, a badge or a label that's painted on, and isn't a piece of its own.");
            this.chkPatch.Name = "chkPatch";
            // 
            // lblNow
            // 
            this.lblNow.Location = new System.Drawing.Point(762, 180);
            this.lblNow.TabIndex = 48;
            this.lblNow.Text = "The original";
            this.lblNow.AutoSize = true;
            this.lblNow.UseMnemonic = false;
            this.lblNow.Name = "lblNow";
            // 
            // picNow
            // 
            this.picNow.Location = new System.Drawing.Point(762, 200);
            this.picNow.Size = new System.Drawing.Size(156, 140);
            this.picNow.TabIndex = 49;
            this.picNow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picNow.TabStop = false;
            this.toolTip.SetToolTip(this.picNow, "What it looks like now, from the same side as yours.");
            this.picNow.Name = "picNow";
            // 
            // cboView
            // 
            this.cboView.Location = new System.Drawing.Point(762, 348);
            this.cboView.Size = new System.Drawing.Size(156, 24);
            this.cboView.TabIndex = 50;
            this.cboView.SelectedIndexChanged += new System.EventHandler(this.cboView_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboView, "The game has a model of its own for each of these. They can have different textures, so check them all.");
            this.cboView.Name = "cboView";
            // 
            // btnFront
            // 
            this.btnFront.Location = new System.Drawing.Point(762, 380);
            this.btnFront.Size = new System.Drawing.Size(75, 30);
            this.btnFront.TabIndex = 51;
            this.btnFront.Text = "Front";
            this.btnFront.UseVisualStyleBackColor = true;
            this.btnFront.Click += new System.EventHandler(this.btnFront_Click);
            this.toolTip.SetToolTip(this.btnFront, "Turns it to the front.");
            this.btnFront.Name = "btnFront";
            // 
            // btnBehind
            // 
            this.btnBehind.Location = new System.Drawing.Point(843, 380);
            this.btnBehind.Size = new System.Drawing.Size(75, 30);
            this.btnBehind.TabIndex = 52;
            this.btnBehind.Text = "Back";
            this.btnBehind.UseVisualStyleBackColor = true;
            this.btnBehind.Click += new System.EventHandler(this.btnBehind_Click);
            this.toolTip.SetToolTip(this.btnBehind, "Turns it to the back.");
            this.btnBehind.Name = "btnBehind";
            // 
            // btnPieces
            // 
            this.btnPieces.Location = new System.Drawing.Point(762, 416);
            this.btnPieces.Size = new System.Drawing.Size(156, 30);
            this.btnPieces.TabIndex = 53;
            this.btnPieces.Text = "Paint it bigger...";
            this.btnPieces.UseVisualStyleBackColor = true;
            this.btnPieces.Click += new System.EventHandler(this.btnPieces_Click);
            this.toolTip.SetToolTip(this.btnPieces, "Opens the same thing in a large window, for the small pieces.");
            this.btnPieces.Name = "btnPieces";
            // 
            // btnTextures
            // 
            this.btnTextures.Location = new System.Drawing.Point(762, 482);
            this.btnTextures.Size = new System.Drawing.Size(156, 30);
            this.btnTextures.TabIndex = 54;
            this.btnTextures.Text = "2D options...";
            this.btnTextures.UseVisualStyleBackColor = true;
            this.btnTextures.Click += new System.EventHandler(this.btnTextures_Click);
            this.toolTip.SetToolTip(this.btnTextures, "Shows the flat textures, with a main and a second colour, and what each texture gets. You can do without these.");
            this.btnTextures.Name = "btnTextures";
            // 
            // lblNoColour
            // 
            this.lblNoColour.Location = new System.Drawing.Point(400, 182);
            this.lblNoColour.Size = new System.Drawing.Size(518, 200);
            this.lblNoColour.TabIndex = 55;
            this.lblNoColour.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.lblNoColour.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNoColour.UseMnemonic = false;
            this.lblNoColour.Visible = false;
            this.lblNoColour.Name = "lblNoColour";
            // 
            // lblLook
            // 
            this.lblLook.Location = new System.Drawing.Point(397, 520);
            this.lblLook.Size = new System.Drawing.Size(521, 56);
            this.lblLook.TabIndex = 56;
            this.lblLook.UseMnemonic = false;
            this.lblLook.Name = "lblLook";
            // 
            // lblBlastDamage
            // 
            this.lblBlastDamage.Location = new System.Drawing.Point(15, 305);
            this.lblBlastDamage.Size = new System.Drawing.Size(143, 20);
            this.lblBlastDamage.TabIndex = 0;
            this.lblBlastDamage.Text = "Explosion damage";
            this.lblBlastDamage.UseMnemonic = false;
            this.lblBlastDamage.AutoEllipsis = true;
            this.lblBlastDamage.Visible = false;
            this.lblBlastDamage.Name = "lblBlastDamage";
            // 
            // txtBlastDamage
            // 
            this.txtBlastDamage.Location = new System.Drawing.Point(160, 302);
            this.txtBlastDamage.Size = new System.Drawing.Size(90, 23);
            this.txtBlastDamage.TabIndex = 20;
            this.txtBlastDamage.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtBlastDamage, "How much the explosion does to everything close to it. A frag grenade has 150, and a Fat Man 450. Perks go on top.");
            this.txtBlastDamage.Visible = false;
            this.txtBlastDamage.Name = "txtBlastDamage";
            // 
            // lblBlastDamageWas
            // 
            this.lblBlastDamageWas.Location = new System.Drawing.Point(258, 305);
            this.lblBlastDamageWas.Size = new System.Drawing.Size(122, 20);
            this.lblBlastDamageWas.TabIndex = 0;
            this.lblBlastDamageWas.Text = "";
            this.lblBlastDamageWas.UseMnemonic = false;
            this.lblBlastDamageWas.AutoEllipsis = true;
            this.lblBlastDamageWas.Visible = false;
            this.lblBlastDamageWas.Name = "lblBlastDamageWas";
            // 
            // lblBlastFull
            // 
            this.lblBlastFull.Location = new System.Drawing.Point(15, 335);
            this.lblBlastFull.Size = new System.Drawing.Size(143, 20);
            this.lblBlastFull.TabIndex = 1;
            this.lblBlastFull.Text = "Full damage within";
            this.lblBlastFull.UseMnemonic = false;
            this.lblBlastFull.AutoEllipsis = true;
            this.lblBlastFull.Visible = false;
            this.lblBlastFull.Name = "lblBlastFull";
            // 
            // txtBlastFull
            // 
            this.txtBlastFull.Location = new System.Drawing.Point(160, 332);
            this.txtBlastFull.Size = new System.Drawing.Size(90, 23);
            this.txtBlastFull.TabIndex = 21;
            this.txtBlastFull.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtBlastFull, "In metres. Everything this close gets all of the explosion damage. Farther away it gets less and less.");
            this.txtBlastFull.Visible = false;
            this.txtBlastFull.Name = "txtBlastFull";
            // 
            // lblBlastFullWas
            // 
            this.lblBlastFullWas.Location = new System.Drawing.Point(258, 335);
            this.lblBlastFullWas.Size = new System.Drawing.Size(122, 20);
            this.lblBlastFullWas.TabIndex = 1;
            this.lblBlastFullWas.Text = "";
            this.lblBlastFullWas.UseMnemonic = false;
            this.lblBlastFullWas.AutoEllipsis = true;
            this.lblBlastFullWas.Visible = false;
            this.lblBlastFullWas.Name = "lblBlastFullWas";
            // 
            // lblBlastReach
            // 
            this.lblBlastReach.Location = new System.Drawing.Point(15, 365);
            this.lblBlastReach.Size = new System.Drawing.Size(143, 20);
            this.lblBlastReach.TabIndex = 2;
            this.lblBlastReach.Text = "Reaches";
            this.lblBlastReach.UseMnemonic = false;
            this.lblBlastReach.AutoEllipsis = true;
            this.lblBlastReach.Visible = false;
            this.lblBlastReach.Name = "lblBlastReach";
            // 
            // txtBlastReach
            // 
            this.txtBlastReach.Location = new System.Drawing.Point(160, 362);
            this.txtBlastReach.Size = new System.Drawing.Size(90, 23);
            this.txtBlastReach.TabIndex = 22;
            this.txtBlastReach.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtBlastReach, "In metres. How far from the middle the explosion still does some damage. You can get hurt by it too, so be careful with a big one.");
            this.txtBlastReach.Visible = false;
            this.txtBlastReach.Name = "txtBlastReach";
            // 
            // lblBlastReachWas
            // 
            this.lblBlastReachWas.Location = new System.Drawing.Point(258, 365);
            this.lblBlastReachWas.Size = new System.Drawing.Size(122, 20);
            this.lblBlastReachWas.TabIndex = 2;
            this.lblBlastReachWas.Text = "";
            this.lblBlastReachWas.UseMnemonic = false;
            this.lblBlastReachWas.AutoEllipsis = true;
            this.lblBlastReachWas.Visible = false;
            this.lblBlastReachWas.Name = "lblBlastReachWas";
            // 
            // lblProblem
            // 
            this.lblProblem.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblProblem.Location = new System.Drawing.Point(12, 582);
            this.lblProblem.Size = new System.Drawing.Size(660, 32);
            this.lblProblem.TabIndex = 60;
            this.lblProblem.AutoEllipsis = true;
            this.lblProblem.UseMnemonic = false;
            this.lblProblem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProblem.Name = "lblProblem";
            // 
            // btnMake
            // 
            this.btnMake.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnMake.Location = new System.Drawing.Point(702, 582);
            this.btnMake.Size = new System.Drawing.Size(110, 32);
            this.btnMake.TabIndex = 61;
            this.btnMake.Text = "Make it";
            this.btnMake.UseVisualStyleBackColor = true;
            this.btnMake.Click += new System.EventHandler(this.btnMake_Click);
            this.toolTip.SetToolTip(this.btnMake, "Adds the new item to your project. You can change its name and numbers after that, as often as you like. For another colour, make another one.");
            this.btnMake.Name = "btnMake";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.Location = new System.Drawing.Point(818, 582);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 62;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.toolTip.SetToolTip(this.btnCancel, "Closes this without making anything.");
            this.btnCancel.Name = "btnCancel";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(930, 42);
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
            this.lblHelp.Size = new System.Drawing.Size(930, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.AutoEllipsis = true;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // OwnWeaponForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnMake;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(930, 712);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Workshop";
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cboType);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.cboFrom);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblDamage);
            this.Controls.Add(this.txtDamage);
            this.Controls.Add(this.lblDamageWas);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.lblExtraWas);
            this.Controls.Add(this.lblRadiation);
            this.Controls.Add(this.txtRadiation);
            this.Controls.Add(this.lblRadiationWas);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.lblValueWas);
            this.Controls.Add(this.lblWeight);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.lblWeightWas);
            this.Controls.Add(this.lblAboutIt);
            this.Controls.Add(this.lblColour);
            this.Controls.Add(this.chkColour);
            this.Controls.Add(this.pnlColours);
            this.Controls.Add(this.lblClick);
            this.Controls.Add(this.btnAll);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.picYours);
            this.Controls.Add(this.chkPatch);
            this.Controls.Add(this.lblNow);
            this.Controls.Add(this.picNow);
            this.Controls.Add(this.cboView);
            this.Controls.Add(this.btnFront);
            this.Controls.Add(this.btnBehind);
            this.Controls.Add(this.btnPieces);
            this.Controls.Add(this.btnTextures);
            this.Controls.Add(this.lblNoColour);
            this.Controls.Add(this.lblLook);
            this.Controls.Add(this.lblBlastDamage);
            this.Controls.Add(this.txtBlastDamage);
            this.Controls.Add(this.lblBlastDamageWas);
            this.Controls.Add(this.lblBlastFull);
            this.Controls.Add(this.txtBlastFull);
            this.Controls.Add(this.lblBlastFullWas);
            this.Controls.Add(this.lblBlastReach);
            this.Controls.Add(this.txtBlastReach);
            this.Controls.Add(this.lblBlastReachWas);
            this.Controls.Add(this.lblProblem);
            this.Controls.Add(this.btnMake);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Name = "OwnWeaponForm";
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
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.Label lblType;
        private ModTether.Forms.ThemedComboBox cboType;
        private System.Windows.Forms.Label lblFrom;
        private ModTether.Forms.ThemedComboBox cboFrom;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDamage;
        private System.Windows.Forms.TextBox txtDamage;
        private System.Windows.Forms.Label lblDamageWas;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Label lblExtraWas;
        private System.Windows.Forms.Label lblRadiation;
        private System.Windows.Forms.TextBox txtRadiation;
        private System.Windows.Forms.Label lblRadiationWas;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Label lblValueWas;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Label lblWeightWas;
        private System.Windows.Forms.Label lblAboutIt;
        private System.Windows.Forms.Label lblColour;
        private ModTether.Forms.ThemedCheckBox chkColour;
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
        private System.Windows.Forms.Label lblClick;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.PictureBox picYours;
        private ModTether.Forms.ThemedCheckBox chkPatch;
        private System.Windows.Forms.Label lblNow;
        private System.Windows.Forms.PictureBox picNow;
        private ModTether.Forms.ThemedComboBox cboView;
        private System.Windows.Forms.Button btnFront;
        private System.Windows.Forms.Button btnBehind;
        private System.Windows.Forms.Button btnPieces;
        private System.Windows.Forms.Button btnTextures;
        private System.Windows.Forms.Label lblNoColour;
        private System.Windows.Forms.Label lblLook;
        private System.Windows.Forms.Label lblBlastDamage;
        private System.Windows.Forms.TextBox txtBlastDamage;
        private System.Windows.Forms.Label lblBlastDamageWas;
        private System.Windows.Forms.Label lblBlastFull;
        private System.Windows.Forms.TextBox txtBlastFull;
        private System.Windows.Forms.Label lblBlastFullWas;
        private System.Windows.Forms.Label lblBlastReach;
        private System.Windows.Forms.TextBox txtBlastReach;
        private System.Windows.Forms.Label lblBlastReachWas;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.Button btnMake;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
