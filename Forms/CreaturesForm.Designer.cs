namespace ModTether.Forms
{
    partial class CreaturesForm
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
            this.listCreatures = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colLevel = new System.Windows.Forms.ColumnHeader();
            this.colHealth = new System.Windows.Forms.ColumnHeader();
            this.colDamage = new System.Windows.Forms.ColumnHeader();
            this.colProtection = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.colFrom = new System.Windows.Forms.ColumnHeader();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.lblCreature = new System.Windows.Forms.Label();
            this.lblInside = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNameWas = new System.Windows.Forms.Label();
            this.lblHealth = new System.Windows.Forms.Label();
            this.txtHealth = new System.Windows.Forms.TextBox();
            this.lblHealthWas = new System.Windows.Forms.Label();
            this.lblDamage = new System.Windows.Forms.Label();
            this.txtDamage = new System.Windows.Forms.TextBox();
            this.lblDamageWas = new System.Windows.Forms.Label();
            this.lblResistance = new System.Windows.Forms.Label();
            this.txtResistance = new System.Windows.Forms.TextBox();
            this.lblResistanceWas = new System.Windows.Forms.Label();
            this.lblEnergy = new System.Windows.Forms.Label();
            this.txtEnergy = new System.Windows.Forms.TextBox();
            this.lblEnergyWas = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.txtLevel = new System.Windows.Forms.TextBox();
            this.lblLevelWas = new System.Windows.Forms.Label();
            this.lblProblem = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnColour = new System.Windows.Forms.Button();
            this.btnMake = new System.Windows.Forms.Button();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.cboKind = new System.Windows.Forms.ComboBox();
            this.cboShow = new System.Windows.Forms.ComboBox();
            this.btnGuide = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.pnlEdit.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // listCreatures
            // 
            this.listCreatures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCreatures.Size = new System.Drawing.Size(560, 440);
            this.listCreatures.TabIndex = 2;
            this.listCreatures.FullRowSelect = true;
            this.listCreatures.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listCreatures.HideSelection = false;
            this.listCreatures.MultiSelect = false;
            this.listCreatures.OwnerDraw = true;
            this.listCreatures.ShowItemToolTips = true;
            this.listCreatures.UseCompatibleStateImageBehavior = false;
            this.listCreatures.View = System.Windows.Forms.View.Details;
            this.listCreatures.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listCreatures_DrawColumnHeader);
            this.listCreatures.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listCreatures_DrawSubItem);
            this.listCreatures.SelectedIndexChanged += new System.EventHandler(this.listCreatures_SelectedIndexChanged);
            this.listCreatures.Resize += new System.EventHandler(this.listCreatures_Resize);
            this.listCreatures.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colLevel,
            this.colHealth,
            this.colDamage,
            this.colProtection,
            this.colKind,
            this.colFrom});
            this.listCreatures.Name = "listCreatures";
            // 
            // colName
            // 
            this.colName.Text = "Creature";
            this.colName.Width = 210;
            // 
            // colLevel
            // 
            this.colLevel.Text = "Level";
            this.colLevel.Width = 60;
            // 
            // colHealth
            // 
            this.colHealth.Text = "Health";
            this.colHealth.Width = 65;
            // 
            // colDamage
            // 
            this.colDamage.Text = "Damage";
            this.colDamage.Width = 65;
            // 
            // colProtection
            // 
            this.colProtection.Text = "Protection";
            this.colProtection.Width = 85;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 95;
            // 
            // colFrom
            // 
            this.colFrom.Text = "From";
            this.colFrom.Width = 140;
            // 
            // pnlEdit
            // 
            this.pnlEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEdit.Size = new System.Drawing.Size(380, 514);
            this.pnlEdit.TabIndex = 3;
            this.pnlEdit.AutoScroll = true;
            this.pnlEdit.Controls.Add(this.lblCreature);
            this.pnlEdit.Controls.Add(this.lblInside);
            this.pnlEdit.Controls.Add(this.lblName);
            this.pnlEdit.Controls.Add(this.txtName);
            this.pnlEdit.Controls.Add(this.lblNameWas);
            this.pnlEdit.Controls.Add(this.lblHealth);
            this.pnlEdit.Controls.Add(this.txtHealth);
            this.pnlEdit.Controls.Add(this.lblHealthWas);
            this.pnlEdit.Controls.Add(this.lblDamage);
            this.pnlEdit.Controls.Add(this.txtDamage);
            this.pnlEdit.Controls.Add(this.lblDamageWas);
            this.pnlEdit.Controls.Add(this.lblResistance);
            this.pnlEdit.Controls.Add(this.txtResistance);
            this.pnlEdit.Controls.Add(this.lblResistanceWas);
            this.pnlEdit.Controls.Add(this.lblEnergy);
            this.pnlEdit.Controls.Add(this.txtEnergy);
            this.pnlEdit.Controls.Add(this.lblEnergyWas);
            this.pnlEdit.Controls.Add(this.lblLevel);
            this.pnlEdit.Controls.Add(this.txtLevel);
            this.pnlEdit.Controls.Add(this.lblLevelWas);
            this.pnlEdit.Controls.Add(this.lblProblem);
            this.pnlEdit.Controls.Add(this.btnSave);
            this.pnlEdit.Controls.Add(this.btnUndo);
            this.pnlEdit.Controls.Add(this.btnColour);
            this.pnlEdit.Controls.Add(this.btnMake);
            this.pnlEdit.Controls.Add(this.lblNote);
            this.pnlEdit.Name = "pnlEdit";
            // 
            // lblCreature
            // 
            this.lblCreature.Location = new System.Drawing.Point(12, 8);
            this.lblCreature.Size = new System.Drawing.Size(336, 26);
            this.lblCreature.TabIndex = 0;
            this.lblCreature.Text = "";
            this.lblCreature.UseMnemonic = false;
            this.lblCreature.AutoEllipsis = true;
            this.lblCreature.Name = "lblCreature";
            // 
            // lblInside
            // 
            this.lblInside.Location = new System.Drawing.Point(12, 34);
            this.lblInside.Size = new System.Drawing.Size(336, 20);
            this.lblInside.TabIndex = 0;
            this.lblInside.Text = "";
            this.lblInside.UseMnemonic = false;
            this.lblInside.AutoEllipsis = true;
            this.lblInside.Name = "lblInside";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(12, 67);
            this.lblName.Size = new System.Drawing.Size(86, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name";
            this.lblName.UseMnemonic = false;
            this.lblName.AutoEllipsis = true;
            this.lblName.Name = "lblName";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(100, 64);
            this.txtName.Size = new System.Drawing.Size(248, 23);
            this.txtName.TabIndex = 10;
            this.txtName.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtName, "What the player sees over its health bar.");
            this.txtName.Name = "txtName";
            // 
            // lblNameWas
            // 
            this.lblNameWas.Location = new System.Drawing.Point(100, 88);
            this.lblNameWas.Size = new System.Drawing.Size(248, 20);
            this.lblNameWas.TabIndex = 0;
            this.lblNameWas.Text = "";
            this.lblNameWas.UseMnemonic = false;
            this.lblNameWas.AutoEllipsis = true;
            this.lblNameWas.Name = "lblNameWas";
            // 
            // lblHealth
            // 
            this.lblHealth.Location = new System.Drawing.Point(12, 115);
            this.lblHealth.Size = new System.Drawing.Size(136, 20);
            this.lblHealth.TabIndex = 0;
            this.lblHealth.Text = "Health";
            this.lblHealth.UseMnemonic = false;
            this.lblHealth.AutoEllipsis = true;
            this.lblHealth.Name = "lblHealth";
            // 
            // txtHealth
            // 
            this.txtHealth.Location = new System.Drawing.Point(150, 112);
            this.txtHealth.Size = new System.Drawing.Size(78, 23);
            this.txtHealth.TabIndex = 11;
            this.txtHealth.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtHealth, "How much damage it can take before it dies. A Radroach has 3, a Deathclaw 510. The difficulty and its level change this a bit more in the game.");
            this.txtHealth.Name = "txtHealth";
            // 
            // lblHealthWas
            // 
            this.lblHealthWas.Location = new System.Drawing.Point(234, 115);
            this.lblHealthWas.Size = new System.Drawing.Size(114, 20);
            this.lblHealthWas.TabIndex = 0;
            this.lblHealthWas.Text = "";
            this.lblHealthWas.UseMnemonic = false;
            this.lblHealthWas.AutoEllipsis = true;
            this.lblHealthWas.Name = "lblHealthWas";
            // 
            // lblDamage
            // 
            this.lblDamage.Location = new System.Drawing.Point(12, 145);
            this.lblDamage.Size = new System.Drawing.Size(136, 20);
            this.lblDamage.TabIndex = 0;
            this.lblDamage.Text = "Melee damage";
            this.lblDamage.UseMnemonic = false;
            this.lblDamage.AutoEllipsis = true;
            this.lblDamage.Name = "lblDamage";
            // 
            // txtDamage
            // 
            this.txtDamage.Location = new System.Drawing.Point(150, 142);
            this.txtDamage.Size = new System.Drawing.Size(78, 23);
            this.txtDamage.TabIndex = 12;
            this.txtDamage.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtDamage, "What each hit with its claws, teeth or fists does. A Radroach does 2, a Deathclaw 60. What it shoots or spits is a weapon of its own, and stays as it is.");
            this.txtDamage.Name = "txtDamage";
            // 
            // lblDamageWas
            // 
            this.lblDamageWas.Location = new System.Drawing.Point(234, 145);
            this.lblDamageWas.Size = new System.Drawing.Size(114, 20);
            this.lblDamageWas.TabIndex = 0;
            this.lblDamageWas.Text = "";
            this.lblDamageWas.UseMnemonic = false;
            this.lblDamageWas.AutoEllipsis = true;
            this.lblDamageWas.Name = "lblDamageWas";
            // 
            // lblResistance
            // 
            this.lblResistance.Location = new System.Drawing.Point(12, 175);
            this.lblResistance.Size = new System.Drawing.Size(136, 20);
            this.lblResistance.TabIndex = 0;
            this.lblResistance.Text = "Damage protection";
            this.lblResistance.UseMnemonic = false;
            this.lblResistance.AutoEllipsis = true;
            this.lblResistance.Name = "lblResistance";
            // 
            // txtResistance
            // 
            this.txtResistance.Location = new System.Drawing.Point(150, 172);
            this.txtResistance.Size = new System.Drawing.Size(78, 23);
            this.txtResistance.TabIndex = 13;
            this.txtResistance.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtResistance, "How well it is protected against bullets and blows. A Deathclaw has 100. With 0, every bullet does all of its damage.");
            this.txtResistance.Name = "txtResistance";
            // 
            // lblResistanceWas
            // 
            this.lblResistanceWas.Location = new System.Drawing.Point(234, 175);
            this.lblResistanceWas.Size = new System.Drawing.Size(114, 20);
            this.lblResistanceWas.TabIndex = 0;
            this.lblResistanceWas.Text = "";
            this.lblResistanceWas.UseMnemonic = false;
            this.lblResistanceWas.AutoEllipsis = true;
            this.lblResistanceWas.Name = "lblResistanceWas";
            // 
            // lblEnergy
            // 
            this.lblEnergy.Location = new System.Drawing.Point(12, 205);
            this.lblEnergy.Size = new System.Drawing.Size(136, 20);
            this.lblEnergy.TabIndex = 0;
            this.lblEnergy.Text = "Energy protection";
            this.lblEnergy.UseMnemonic = false;
            this.lblEnergy.AutoEllipsis = true;
            this.lblEnergy.Name = "lblEnergy";
            // 
            // txtEnergy
            // 
            this.txtEnergy.Location = new System.Drawing.Point(150, 202);
            this.txtEnergy.Size = new System.Drawing.Size(78, 23);
            this.txtEnergy.TabIndex = 14;
            this.txtEnergy.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtEnergy, "How well it is protected against lasers and other energy weapons. A Deathclaw has 250.");
            this.txtEnergy.Name = "txtEnergy";
            // 
            // lblEnergyWas
            // 
            this.lblEnergyWas.Location = new System.Drawing.Point(234, 205);
            this.lblEnergyWas.Size = new System.Drawing.Size(114, 20);
            this.lblEnergyWas.TabIndex = 0;
            this.lblEnergyWas.Text = "";
            this.lblEnergyWas.UseMnemonic = false;
            this.lblEnergyWas.AutoEllipsis = true;
            this.lblEnergyWas.Name = "lblEnergyWas";
            // 
            // lblLevel
            // 
            this.lblLevel.Location = new System.Drawing.Point(12, 235);
            this.lblLevel.Size = new System.Drawing.Size(136, 20);
            this.lblLevel.TabIndex = 0;
            this.lblLevel.Text = "Level";
            this.lblLevel.UseMnemonic = false;
            this.lblLevel.AutoEllipsis = true;
            this.lblLevel.Name = "lblLevel";
            // 
            // txtLevel
            // 
            this.txtLevel.Location = new System.Drawing.Point(150, 232);
            this.txtLevel.Size = new System.Drawing.Size(78, 23);
            this.txtLevel.TabIndex = 15;
            this.txtLevel.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtLevel, "A higher level is a tougher fight, and gives more experience. For some it goes up along with yours, and this is then the lowest it can be.");
            this.txtLevel.Name = "txtLevel";
            // 
            // lblLevelWas
            // 
            this.lblLevelWas.Location = new System.Drawing.Point(234, 235);
            this.lblLevelWas.Size = new System.Drawing.Size(114, 20);
            this.lblLevelWas.TabIndex = 0;
            this.lblLevelWas.Text = "";
            this.lblLevelWas.UseMnemonic = false;
            this.lblLevelWas.AutoEllipsis = true;
            this.lblLevelWas.Name = "lblLevelWas";
            // 
            // lblProblem
            // 
            this.lblProblem.Location = new System.Drawing.Point(12, 264);
            this.lblProblem.Size = new System.Drawing.Size(336, 34);
            this.lblProblem.TabIndex = 0;
            this.lblProblem.Text = "";
            this.lblProblem.UseMnemonic = false;
            this.lblProblem.AutoEllipsis = true;
            this.lblProblem.Name = "lblProblem";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 300);
            this.btnSave.Size = new System.Drawing.Size(160, 32);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Save this change";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.toolTip.SetToolTip(this.btnSave, "Puts the change in your project. Nothing in the game changes until you put the project in the game.");
            this.btnSave.Name = "btnSave";
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(180, 300);
            this.btnUndo.Size = new System.Drawing.Size(168, 32);
            this.btnUndo.TabIndex = 21;
            this.btnUndo.Text = "Put it back as it was";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.toolTip.SetToolTip(this.btnUndo, "Takes your changes to this one out of the project, its colours too. Your changes to others stay.");
            this.btnUndo.Name = "btnUndo";
            // 
            // btnColour
            // 
            this.btnColour.Location = new System.Drawing.Point(12, 338);
            this.btnColour.Size = new System.Drawing.Size(336, 32);
            this.btnColour.TabIndex = 22;
            this.btnColour.Text = "Change its colours...";
            this.btnColour.UseVisualStyleBackColor = true;
            this.btnColour.Click += new System.EventHandler(this.btnColour_Click);
            this.toolTip.SetToolTip(this.btnColour, "Opens a page that shows it in 3D, where you can paint all of it, or only parts.");
            this.btnColour.Name = "btnColour";
            // 
            // btnMake
            // 
            this.btnMake.Location = new System.Drawing.Point(12, 376);
            this.btnMake.Size = new System.Drawing.Size(336, 32);
            this.btnMake.TabIndex = 23;
            this.btnMake.Text = "Make my own version";
            this.btnMake.UseVisualStyleBackColor = true;
            this.btnMake.Click += new System.EventHandler(this.btnMake_Click);
            this.toolTip.SetToolTip(this.btnMake, "Adds a new creature to your project, with what is in the boxes now. The one it is copied from stays as it is.");
            this.btnMake.Name = "btnMake";
            // 
            // lblNote
            // 
            this.lblNote.Location = new System.Drawing.Point(12, 418);
            this.lblNote.Size = new System.Drawing.Size(336, 134);
            this.lblNote.TabIndex = 0;
            this.lblNote.Text = "";
            this.lblNote.MaximumSize = new System.Drawing.Size(336, 0);
            this.lblNote.AutoSize = true;
            this.lblNote.UseMnemonic = false;
            this.lblNote.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblNote.Name = "lblNote";
            // 
            // lblOff
            // 
            this.lblOff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOff.Size = new System.Drawing.Size(1160, 42);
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
            this.lblHelp.Size = new System.Drawing.Size(1160, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.AutoEllipsis = true;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(1160, 46);
            this.pnlBottom.TabIndex = 4;
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblStatus.Location = new System.Drawing.Point(12, 10);
            this.lblStatus.Size = new System.Drawing.Size(1024, 22);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.Location = new System.Drawing.Point(1048, 4);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(1160, 50);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8, 9, 8, 4);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.lblFind);
            this.pnlTop.Controls.Add(this.txtFind);
            this.pnlTop.Controls.Add(this.cboKind);
            this.pnlTop.Controls.Add(this.cboShow);
            this.pnlTop.Controls.Add(this.btnGuide);
            this.pnlTop.Name = "pnlTop";
            // 
            // lblFind
            // 
            this.lblFind.Margin = new System.Windows.Forms.Padding(4, 8, 6, 0);
            this.lblFind.TabIndex = 0;
            this.lblFind.Text = "Find";
            this.lblFind.AutoSize = true;
            this.lblFind.Name = "lblFind";
            // 
            // txtFind
            // 
            this.txtFind.Margin = new System.Windows.Forms.Padding(0, 4, 10, 4);
            this.txtFind.Size = new System.Drawing.Size(200, 23);
            this.txtFind.TabIndex = 1;
            this.txtFind.TextChanged += new System.EventHandler(this.filter_Changed);
            this.toolTip.SetToolTip(this.txtFind, "Type part of a name, such as deathclaw or roach.");
            this.txtFind.Name = "txtFind";
            // 
            // cboKind
            // 
            this.cboKind.Margin = new System.Windows.Forms.Padding(0, 4, 10, 4);
            this.cboKind.Size = new System.Drawing.Size(170, 23);
            this.cboKind.TabIndex = 2;
            this.cboKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKind.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            this.toolTip.SetToolTip(this.cboKind, "Lists only creatures of one kind.");
            this.cboKind.Name = "cboKind";
            // 
            // cboShow
            // 
            this.cboShow.Margin = new System.Windows.Forms.Padding(0, 4, 10, 4);
            this.cboShow.Size = new System.Drawing.Size(230, 23);
            this.cboShow.TabIndex = 3;
            this.cboShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShow.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            this.toolTip.SetToolTip(this.cboShow, "Chooses which ones are listed. Everything has some too that players do not normally meet, such as those left from testing the game.");
            this.cboShow.Name = "cboShow";
            // 
            // btnGuide
            // 
            this.btnGuide.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnGuide.Size = new System.Drawing.Size(120, 32);
            this.btnGuide.TabIndex = 4;
            this.btnGuide.Text = "How it works...";
            this.btnGuide.UseVisualStyleBackColor = true;
            this.btnGuide.Click += new System.EventHandler(this.btnGuide_Click);
            this.toolTip.SetToolTip(this.btnGuide, "Explains this in plain words: what each number does, and how to see your creature in the game.");
            this.btnGuide.Name = "btnGuide";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1160, 66);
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
            this.lblTitle.Size = new System.Drawing.Size(1136, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Creatures";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.Location = new System.Drawing.Point(14, 38);
            this.lblAbout.Size = new System.Drawing.Size(1134, 22);
            this.lblAbout.TabIndex = 1;
            this.lblAbout.Text = "";
            this.lblAbout.AutoEllipsis = true;
            this.lblAbout.UseMnemonic = false;
            this.lblAbout.Name = "lblAbout";
            // 
            // CreaturesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1160, 800);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 640);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Workshop";
            this.Controls.Add(this.listCreatures);
            this.Controls.Add(this.pnlEdit);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Name = "CreaturesForm";
            this.pnlEdit.ResumeLayout(false);
            this.pnlEdit.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ListView listCreatures;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colLevel;
        private System.Windows.Forms.ColumnHeader colHealth;
        private System.Windows.Forms.ColumnHeader colDamage;
        private System.Windows.Forms.ColumnHeader colProtection;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblCreature;
        private System.Windows.Forms.Label lblInside;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNameWas;
        private System.Windows.Forms.Label lblHealth;
        private System.Windows.Forms.TextBox txtHealth;
        private System.Windows.Forms.Label lblHealthWas;
        private System.Windows.Forms.Label lblDamage;
        private System.Windows.Forms.TextBox txtDamage;
        private System.Windows.Forms.Label lblDamageWas;
        private System.Windows.Forms.Label lblResistance;
        private System.Windows.Forms.TextBox txtResistance;
        private System.Windows.Forms.Label lblResistanceWas;
        private System.Windows.Forms.Label lblEnergy;
        private System.Windows.Forms.TextBox txtEnergy;
        private System.Windows.Forms.Label lblEnergyWas;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.TextBox txtLevel;
        private System.Windows.Forms.Label lblLevelWas;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnColour;
        private System.Windows.Forms.Button btnMake;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.ComboBox cboKind;
        private System.Windows.Forms.ComboBox cboShow;
        private System.Windows.Forms.Button btnGuide;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAbout;
    }
}
