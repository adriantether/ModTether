namespace ModTether.Forms
{
    partial class EasyEditsForm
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
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.cboShow = new System.Windows.Forms.ComboBox();
            this.btnGuide = new System.Windows.Forms.Button();
            this.listItems = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colDamage = new System.Windows.Forms.ColumnHeader();
            this.colValue = new System.Windows.Forms.ColumnHeader();
            this.colWeight = new System.Windows.Forms.ColumnHeader();
            this.colFrom = new System.Windows.Forms.ColumnHeader();
            this.colKind = new System.Windows.Forms.ColumnHeader();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.lblItem = new System.Windows.Forms.Label();
            this.lblInside = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNameWas = new System.Windows.Forms.Label();
            this.lblDamage = new System.Windows.Forms.Label();
            this.txtDamage = new System.Windows.Forms.TextBox();
            this.lblDamageWas = new System.Windows.Forms.Label();
            this.lblExtra = new System.Windows.Forms.Label();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.lblExtraWas = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.lblValueWas = new System.Windows.Forms.Label();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.lblWeightWas = new System.Windows.Forms.Label();
            this.lblRadiation = new System.Windows.Forms.Label();
            this.txtRadiation = new System.Windows.Forms.TextBox();
            this.lblRadiationWas = new System.Windows.Forms.Label();
            this.lblBlastDamage = new System.Windows.Forms.Label();
            this.txtBlastDamage = new System.Windows.Forms.TextBox();
            this.lblBlastDamageWas = new System.Windows.Forms.Label();
            this.lblBlastFull = new System.Windows.Forms.Label();
            this.txtBlastFull = new System.Windows.Forms.TextBox();
            this.lblBlastFullWas = new System.Windows.Forms.Label();
            this.lblBlastReach = new System.Windows.Forms.Label();
            this.txtBlastReach = new System.Windows.Forms.TextBox();
            this.lblBlastReachWas = new System.Windows.Forms.Label();
            this.lblChance = new System.Windows.Forms.Label();
            this.cboChance = new System.Windows.Forms.ComboBox();
            this.btnChance = new System.Windows.Forms.Button();
            this.lblProblem = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnMake = new System.Windows.Forms.Button();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblOff = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlEdit.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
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
            this.lblTitle.Text = "Easy edits";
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
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(920, 50);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8, 9, 8, 4);
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.cboType);
            this.pnlTop.Controls.Add(this.lblFind);
            this.pnlTop.Controls.Add(this.txtFind);
            this.pnlTop.Controls.Add(this.cboShow);
            this.pnlTop.Controls.Add(this.btnGuide);
            this.pnlTop.Name = "pnlTop";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Items.AddRange(new object[] {
            "Weapons",
            "Armour and clothing"});
            this.cboType.Margin = new System.Windows.Forms.Padding(4, 4, 14, 4);
            this.cboType.Size = new System.Drawing.Size(170, 23);
            this.cboType.TabIndex = 0;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.cboType_SelectedIndexChanged);
            this.toolTip.SetToolTip(this.cboType, "Chooses what to change: weapons, or armour and clothing. What you did to the other ones stays.");
            this.cboType.Name = "cboType";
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
            this.toolTip.SetToolTip(this.txtFind, "Type part of a name, such as 10mm or leather.");
            this.txtFind.Name = "txtFind";
            // 
            // cboShow
            // 
            this.cboShow.Margin = new System.Windows.Forms.Padding(0, 4, 10, 4);
            this.cboShow.Size = new System.Drawing.Size(230, 23);
            this.cboShow.TabIndex = 2;
            this.cboShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShow.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            this.toolTip.SetToolTip(this.cboShow, "Chooses which ones are listed. Everything has some too that players don't normally get, such as those left from testing the game.");
            this.cboShow.Name = "cboShow";
            // 
            // btnGuide
            // 
            this.btnGuide.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnGuide.Size = new System.Drawing.Size(120, 32);
            this.btnGuide.TabIndex = 3;
            this.btnGuide.Text = "How it works...";
            this.btnGuide.UseVisualStyleBackColor = true;
            this.btnGuide.Click += new System.EventHandler(this.btnGuide_Click);
            this.toolTip.SetToolTip(this.btnGuide, "Explains this in plain words: what each number does, and why the game may show something else.");
            this.btnGuide.Name = "btnGuide";
            // 
            // listItems
            // 
            this.listItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listItems.Size = new System.Drawing.Size(560, 440);
            this.listItems.TabIndex = 2;
            this.listItems.FullRowSelect = true;
            this.listItems.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listItems.HideSelection = false;
            this.listItems.MultiSelect = false;
            this.listItems.OwnerDraw = true;
            this.listItems.ShowItemToolTips = true;
            this.listItems.UseCompatibleStateImageBehavior = false;
            this.listItems.View = System.Windows.Forms.View.Details;
            this.listItems.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listItems_DrawColumnHeader);
            this.listItems.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listItems_DrawSubItem);
            this.listItems.SelectedIndexChanged += new System.EventHandler(this.listItems_SelectedIndexChanged);
            this.listItems.Resize += new System.EventHandler(this.listItems_Resize);
            this.listItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colDamage,
            this.colValue,
            this.colWeight,
            this.colKind,
            this.colFrom});
            this.listItems.Name = "listItems";
            // 
            // colName
            // 
            this.colName.Text = "Weapon";
            this.colName.Width = 210;
            // 
            // colDamage
            // 
            this.colDamage.Text = "Damage";
            this.colDamage.Width = 130;
            // 
            // colValue
            // 
            this.colValue.Text = "Value";
            this.colValue.Width = 60;
            // 
            // colWeight
            // 
            this.colWeight.Text = "Weight";
            this.colWeight.Width = 60;
            // 
            // colKind
            // 
            this.colKind.Text = "Kind";
            this.colKind.Width = 90;
            // 
            // colFrom
            // 
            this.colFrom.Text = "From";
            this.colFrom.Width = 150;
            // 
            // pnlEdit
            // 
            this.pnlEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEdit.Size = new System.Drawing.Size(380, 514);
            this.pnlEdit.AutoScroll = true;
            this.pnlEdit.TabIndex = 3;
            this.pnlEdit.Controls.Add(this.lblItem);
            this.pnlEdit.Controls.Add(this.lblInside);
            this.pnlEdit.Controls.Add(this.lblName);
            this.pnlEdit.Controls.Add(this.txtName);
            this.pnlEdit.Controls.Add(this.lblNameWas);
            this.pnlEdit.Controls.Add(this.lblDamage);
            this.pnlEdit.Controls.Add(this.txtDamage);
            this.pnlEdit.Controls.Add(this.lblDamageWas);
            this.pnlEdit.Controls.Add(this.lblExtra);
            this.pnlEdit.Controls.Add(this.txtExtra);
            this.pnlEdit.Controls.Add(this.lblExtraWas);
            this.pnlEdit.Controls.Add(this.lblValue);
            this.pnlEdit.Controls.Add(this.txtValue);
            this.pnlEdit.Controls.Add(this.lblValueWas);
            this.pnlEdit.Controls.Add(this.lblWeight);
            this.pnlEdit.Controls.Add(this.txtWeight);
            this.pnlEdit.Controls.Add(this.lblWeightWas);
            this.pnlEdit.Controls.Add(this.lblRadiation);
            this.pnlEdit.Controls.Add(this.txtRadiation);
            this.pnlEdit.Controls.Add(this.lblRadiationWas);
            this.pnlEdit.Controls.Add(this.lblBlastDamage);
            this.pnlEdit.Controls.Add(this.txtBlastDamage);
            this.pnlEdit.Controls.Add(this.lblBlastDamageWas);
            this.pnlEdit.Controls.Add(this.lblBlastFull);
            this.pnlEdit.Controls.Add(this.txtBlastFull);
            this.pnlEdit.Controls.Add(this.lblBlastFullWas);
            this.pnlEdit.Controls.Add(this.lblBlastReach);
            this.pnlEdit.Controls.Add(this.txtBlastReach);
            this.pnlEdit.Controls.Add(this.lblBlastReachWas);
            this.pnlEdit.Controls.Add(this.lblChance);
            this.pnlEdit.Controls.Add(this.cboChance);
            this.pnlEdit.Controls.Add(this.btnChance);
            this.pnlEdit.Controls.Add(this.lblProblem);
            this.pnlEdit.Controls.Add(this.btnSave);
            this.pnlEdit.Controls.Add(this.btnUndo);
            this.pnlEdit.Controls.Add(this.btnMake);
            this.pnlEdit.Controls.Add(this.lblNote);
            this.pnlEdit.Name = "pnlEdit";
            // 
            // lblItem
            // 
            this.lblItem.Location = new System.Drawing.Point(12, 8);
            this.lblItem.Size = new System.Drawing.Size(336, 26);
            this.lblItem.TabIndex = 0;
            this.lblItem.Text = "";
            this.lblItem.UseMnemonic = false;
            this.lblItem.AutoEllipsis = true;
            this.lblItem.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblItem.Name = "lblItem";
            // 
            // lblInside
            // 
            this.lblInside.Location = new System.Drawing.Point(12, 34);
            this.lblInside.Size = new System.Drawing.Size(336, 20);
            this.lblInside.TabIndex = 0;
            this.lblInside.Text = "";
            this.lblInside.UseMnemonic = false;
            this.lblInside.AutoEllipsis = true;
            this.lblInside.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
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
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblName.Name = "lblName";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(100, 64);
            this.txtName.Size = new System.Drawing.Size(248, 23);
            this.txtName.TabIndex = 74;
            this.txtName.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtName, "What it's called. The game may add words to it for the parts that are on it, such as Automatic for a gun.");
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
            this.lblNameWas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblNameWas.Name = "lblNameWas";
            // 
            // lblDamage
            // 
            this.lblDamage.Location = new System.Drawing.Point(12, 115);
            this.lblDamage.Size = new System.Drawing.Size(136, 20);
            this.lblDamage.TabIndex = 0;
            this.lblDamage.Text = "Damage";
            this.lblDamage.UseMnemonic = false;
            this.lblDamage.AutoEllipsis = true;
            this.lblDamage.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblDamage.Name = "lblDamage";
            // 
            // txtDamage
            // 
            this.txtDamage.Location = new System.Drawing.Point(150, 112);
            this.txtDamage.Size = new System.Drawing.Size(78, 23);
            this.txtDamage.TabIndex = 126;
            this.txtDamage.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtDamage, "How much each hit does before perks and attachments. A higher number does more damage. Most pistols are about 20 and the Gauss Rifle is 110.");
            this.txtDamage.Name = "txtDamage";
            // 
            // lblDamageWas
            // 
            this.lblDamageWas.Location = new System.Drawing.Point(234, 115);
            this.lblDamageWas.Size = new System.Drawing.Size(114, 20);
            this.lblDamageWas.TabIndex = 0;
            this.lblDamageWas.Text = "";
            this.lblDamageWas.UseMnemonic = false;
            this.lblDamageWas.AutoEllipsis = true;
            this.lblDamageWas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblDamageWas.Name = "lblDamageWas";
            // 
            // lblExtra
            // 
            this.lblExtra.Location = new System.Drawing.Point(12, 145);
            this.lblExtra.Size = new System.Drawing.Size(136, 20);
            this.lblExtra.TabIndex = 0;
            this.lblExtra.Text = "Energy damage";
            this.lblExtra.UseMnemonic = false;
            this.lblExtra.AutoEllipsis = true;
            this.lblExtra.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblExtra.Name = "lblExtra";
            // 
            // txtExtra
            // 
            this.txtExtra.Location = new System.Drawing.Point(150, 142);
            this.txtExtra.Size = new System.Drawing.Size(78, 23);
            this.txtExtra.TabIndex = 160;
            this.txtExtra.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtExtra, "A second sort of damage, on top of the first. Laser weapons only have this one. Enemies resist each sort separately.");
            this.txtExtra.Name = "txtExtra";
            // 
            // lblExtraWas
            // 
            this.lblExtraWas.Location = new System.Drawing.Point(234, 145);
            this.lblExtraWas.Size = new System.Drawing.Size(114, 20);
            this.lblExtraWas.TabIndex = 0;
            this.lblExtraWas.Text = "";
            this.lblExtraWas.UseMnemonic = false;
            this.lblExtraWas.AutoEllipsis = true;
            this.lblExtraWas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblExtraWas.Name = "lblExtraWas";
            // 
            // lblValue
            // 
            this.lblValue.Location = new System.Drawing.Point(12, 175);
            this.lblValue.Size = new System.Drawing.Size(136, 20);
            this.lblValue.TabIndex = 0;
            this.lblValue.Text = "Value";
            this.lblValue.UseMnemonic = false;
            this.lblValue.AutoEllipsis = true;
            this.lblValue.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblValue.Name = "lblValue";
            // 
            // txtValue
            // 
            this.txtValue.Location = new System.Drawing.Point(150, 172);
            this.txtValue.Size = new System.Drawing.Size(78, 23);
            this.txtValue.TabIndex = 194;
            this.txtValue.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtValue, "What it's worth in caps. The parts on it add a bit more, and traders and your Charisma change the price.");
            this.txtValue.Name = "txtValue";
            // 
            // lblValueWas
            // 
            this.lblValueWas.Location = new System.Drawing.Point(234, 175);
            this.lblValueWas.Size = new System.Drawing.Size(114, 20);
            this.lblValueWas.TabIndex = 0;
            this.lblValueWas.Text = "";
            this.lblValueWas.UseMnemonic = false;
            this.lblValueWas.AutoEllipsis = true;
            this.lblValueWas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblValueWas.Name = "lblValueWas";
            // 
            // lblWeight
            // 
            this.lblWeight.Location = new System.Drawing.Point(12, 205);
            this.lblWeight.Size = new System.Drawing.Size(136, 20);
            this.lblWeight.TabIndex = 0;
            this.lblWeight.Text = "Weight";
            this.lblWeight.UseMnemonic = false;
            this.lblWeight.AutoEllipsis = true;
            this.lblWeight.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblWeight.Name = "lblWeight";
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(150, 202);
            this.txtWeight.Size = new System.Drawing.Size(78, 23);
            this.txtWeight.TabIndex = 228;
            this.txtWeight.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtWeight, "How much of your carry weight it takes up. The parts on it add a bit more. Part numbers such as 3.5 are fine.");
            this.txtWeight.Name = "txtWeight";
            // 
            // lblWeightWas
            // 
            this.lblWeightWas.Location = new System.Drawing.Point(234, 205);
            this.lblWeightWas.Size = new System.Drawing.Size(114, 20);
            this.lblWeightWas.TabIndex = 0;
            this.lblWeightWas.Text = "";
            this.lblWeightWas.UseMnemonic = false;
            this.lblWeightWas.AutoEllipsis = true;
            this.lblWeightWas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblWeightWas.Name = "lblWeightWas";
            // 
            // lblRadiation
            // 
            this.lblRadiation.Location = new System.Drawing.Point(12, 235);
            this.lblRadiation.Size = new System.Drawing.Size(136, 20);
            this.lblRadiation.TabIndex = 0;
            this.lblRadiation.Text = "Radiation protection";
            this.lblRadiation.UseMnemonic = false;
            this.lblRadiation.AutoEllipsis = true;
            this.lblRadiation.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblRadiation.Name = "lblRadiation";
            // 
            // txtRadiation
            // 
            this.txtRadiation.Location = new System.Drawing.Point(150, 232);
            this.txtRadiation.Size = new System.Drawing.Size(78, 23);
            this.txtRadiation.TabIndex = 170;
            this.txtRadiation.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtRadiation, "How well it keeps out radiation. Vault suits have 10, and most power armour has 150 to 300 a piece.");
            this.txtRadiation.Name = "txtRadiation";
            // 
            // lblRadiationWas
            // 
            this.lblRadiationWas.Location = new System.Drawing.Point(234, 235);
            this.lblRadiationWas.Size = new System.Drawing.Size(114, 20);
            this.lblRadiationWas.TabIndex = 0;
            this.lblRadiationWas.Text = "";
            this.lblRadiationWas.UseMnemonic = false;
            this.lblRadiationWas.AutoEllipsis = true;
            this.lblRadiationWas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblRadiationWas.Name = "lblRadiationWas";
            // 
            // lblBlastDamage
            // 
            this.lblBlastDamage.Location = new System.Drawing.Point(12, 235);
            this.lblBlastDamage.Size = new System.Drawing.Size(136, 20);
            this.lblBlastDamage.TabIndex = 0;
            this.lblBlastDamage.Text = "Explosion damage";
            this.lblBlastDamage.UseMnemonic = false;
            this.lblBlastDamage.AutoEllipsis = true;
            this.lblBlastDamage.Visible = false;
            this.lblBlastDamage.Name = "lblBlastDamage";
            // 
            // txtBlastDamage
            // 
            this.txtBlastDamage.Location = new System.Drawing.Point(150, 232);
            this.txtBlastDamage.Size = new System.Drawing.Size(78, 23);
            this.txtBlastDamage.TabIndex = 240;
            this.txtBlastDamage.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtBlastDamage, "How much the explosion does to everything close to it. A frag grenade has 150, and a Fat Man 450. Perks go on top.");
            this.txtBlastDamage.Visible = false;
            this.txtBlastDamage.Name = "txtBlastDamage";
            // 
            // lblBlastDamageWas
            // 
            this.lblBlastDamageWas.Location = new System.Drawing.Point(234, 235);
            this.lblBlastDamageWas.Size = new System.Drawing.Size(114, 20);
            this.lblBlastDamageWas.TabIndex = 0;
            this.lblBlastDamageWas.Text = "";
            this.lblBlastDamageWas.UseMnemonic = false;
            this.lblBlastDamageWas.AutoEllipsis = true;
            this.lblBlastDamageWas.Visible = false;
            this.lblBlastDamageWas.Name = "lblBlastDamageWas";
            // 
            // lblBlastFull
            // 
            this.lblBlastFull.Location = new System.Drawing.Point(12, 265);
            this.lblBlastFull.Size = new System.Drawing.Size(136, 20);
            this.lblBlastFull.TabIndex = 1;
            this.lblBlastFull.Text = "Full damage within";
            this.lblBlastFull.UseMnemonic = false;
            this.lblBlastFull.AutoEllipsis = true;
            this.lblBlastFull.Visible = false;
            this.lblBlastFull.Name = "lblBlastFull";
            // 
            // txtBlastFull
            // 
            this.txtBlastFull.Location = new System.Drawing.Point(150, 262);
            this.txtBlastFull.Size = new System.Drawing.Size(78, 23);
            this.txtBlastFull.TabIndex = 241;
            this.txtBlastFull.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtBlastFull, "In metres. Everything this close gets all of the explosion damage. Farther away it gets less and less.");
            this.txtBlastFull.Visible = false;
            this.txtBlastFull.Name = "txtBlastFull";
            // 
            // lblBlastFullWas
            // 
            this.lblBlastFullWas.Location = new System.Drawing.Point(234, 265);
            this.lblBlastFullWas.Size = new System.Drawing.Size(114, 20);
            this.lblBlastFullWas.TabIndex = 1;
            this.lblBlastFullWas.Text = "";
            this.lblBlastFullWas.UseMnemonic = false;
            this.lblBlastFullWas.AutoEllipsis = true;
            this.lblBlastFullWas.Visible = false;
            this.lblBlastFullWas.Name = "lblBlastFullWas";
            // 
            // lblBlastReach
            // 
            this.lblBlastReach.Location = new System.Drawing.Point(12, 295);
            this.lblBlastReach.Size = new System.Drawing.Size(136, 20);
            this.lblBlastReach.TabIndex = 2;
            this.lblBlastReach.Text = "Reaches";
            this.lblBlastReach.UseMnemonic = false;
            this.lblBlastReach.AutoEllipsis = true;
            this.lblBlastReach.Visible = false;
            this.lblBlastReach.Name = "lblBlastReach";
            // 
            // txtBlastReach
            // 
            this.txtBlastReach.Location = new System.Drawing.Point(150, 292);
            this.txtBlastReach.Size = new System.Drawing.Size(78, 23);
            this.txtBlastReach.TabIndex = 242;
            this.txtBlastReach.TextChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.txtBlastReach, "In metres. How far from the middle the explosion still does some damage. You can get hurt by it too, so be careful with a big one.");
            this.txtBlastReach.Visible = false;
            this.txtBlastReach.Name = "txtBlastReach";
            // 
            // lblBlastReachWas
            // 
            this.lblBlastReachWas.Location = new System.Drawing.Point(234, 295);
            this.lblBlastReachWas.Size = new System.Drawing.Size(114, 20);
            this.lblBlastReachWas.TabIndex = 2;
            this.lblBlastReachWas.Text = "";
            this.lblBlastReachWas.UseMnemonic = false;
            this.lblBlastReachWas.AutoEllipsis = true;
            this.lblBlastReachWas.Visible = false;
            this.lblBlastReachWas.Name = "lblBlastReachWas";
            // 
            // lblChance
            // 
            this.lblChance.Location = new System.Drawing.Point(12, 265);
            this.lblChance.Size = new System.Drawing.Size(136, 20);
            this.lblChance.TabIndex = 0;
            this.lblChance.Text = "Enemies and loot";
            this.lblChance.UseMnemonic = false;
            this.lblChance.AutoEllipsis = true;
            this.lblChance.Name = "lblChance";
            // 
            // cboChance
            // 
            this.cboChance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChance.Items.AddRange(new object[] {
            "Never, only you",
            "Rarely: 1 in 10",
            "Sometimes: 1 in 4",
            "Often: 1 in 2"});
            this.cboChance.Location = new System.Drawing.Point(150, 262);
            this.cboChance.Size = new System.Drawing.Size(128, 23);
            this.cboChance.TabIndex = 250;
            this.cboChance.SelectedIndexChanged += new System.EventHandler(this.value_Changed);
            this.toolTip.SetToolTip(this.cboChance, "How often enemies, shops and loot have yours in place of the original. It turns up in the same places, and from the same level.");
            this.cboChance.Name = "cboChance";
            // 
            // btnChance
            // 
            this.btnChance.Location = new System.Drawing.Point(284, 260);
            this.btnChance.Size = new System.Drawing.Size(64, 27);
            this.btnChance.TabIndex = 251;
            this.btnChance.Text = "Explain";
            this.btnChance.UseVisualStyleBackColor = true;
            this.btnChance.Click += new System.EventHandler(this.btnChance_Click);
            this.toolTip.SetToolTip(this.btnChance, "Explains in plain words who gets it, how often, and what to do if you can't find it.");
            this.btnChance.Name = "btnChance";
            // 
            // lblProblem
            // 
            this.lblProblem.Location = new System.Drawing.Point(12, 292);
            this.lblProblem.Size = new System.Drawing.Size(336, 34);
            this.lblProblem.TabIndex = 0;
            this.lblProblem.Text = "";
            this.lblProblem.UseMnemonic = false;
            this.lblProblem.AutoEllipsis = true;
            this.lblProblem.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblProblem.Name = "lblProblem";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 330);
            this.btnSave.Size = new System.Drawing.Size(160, 32);
            this.btnSave.TabIndex = 300;
            this.btnSave.Text = "Save this change";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.toolTip.SetToolTip(this.btnSave, "Puts the change in your project. Nothing in the game changes until you put the project in the game.");
            this.btnSave.Name = "btnSave";
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(180, 330);
            this.btnUndo.Size = new System.Drawing.Size(168, 32);
            this.btnUndo.TabIndex = 301;
            this.btnUndo.Text = "Put it back as it was";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.toolTip.SetToolTip(this.btnUndo, "Takes your changes to this weapon out of the project. Your changes to other weapons stay.");
            this.btnUndo.Name = "btnUndo";
            // 
            // btnMake
            // 
            this.btnMake.Location = new System.Drawing.Point(12, 368);
            this.btnMake.Size = new System.Drawing.Size(336, 32);
            this.btnMake.TabIndex = 302;
            this.btnMake.Text = "Make my own version...";
            this.btnMake.UseVisualStyleBackColor = true;
            this.btnMake.Click += new System.EventHandler(this.btnMake_Click);
            this.toolTip.SetToolTip(this.btnMake, "Opens a page to make a new one of your own, with your name and numbers. You can paint it piece by piece, in 3D. The one it starts from stays as it is. Enemies only get yours if you choose that afterwards.");
            this.btnMake.Name = "btnMake";
            // 
            // lblNote
            // 
            this.lblNote.Location = new System.Drawing.Point(12, 408);
            this.lblNote.Size = new System.Drawing.Size(336, 134);
            this.lblNote.MaximumSize = new System.Drawing.Size(336, 0);
            this.lblNote.AutoSize = true;
            this.lblNote.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblNote.TabIndex = 0;
            this.lblNote.Text = "";
            this.lblNote.UseMnemonic = false;
            this.lblNote.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.lblNote.Name = "lblNote";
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
            this.lblHelp.Size = new System.Drawing.Size(920, 44);
            this.lblHelp.TabIndex = 90;
            this.lblHelp.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHelp.AutoEllipsis = true;
            this.lblHelp.UseMnemonic = false;
            this.lblHelp.Name = "lblHelp";
            // 
            // EasyEditsForm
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
            this.Controls.Add(this.listItems);
            this.Controls.Add(this.pnlEdit);
            this.Controls.Add(this.lblOff);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Name = "EasyEditsForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlEdit.ResumeLayout(false);
            this.pnlEdit.PerformLayout();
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
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.ComboBox cboShow;
        private System.Windows.Forms.Button btnGuide;
        private System.Windows.Forms.ListView listItems;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colDamage;
        private System.Windows.Forms.ColumnHeader colValue;
        private System.Windows.Forms.ColumnHeader colWeight;
        private System.Windows.Forms.ColumnHeader colKind;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblItem;
        private System.Windows.Forms.Label lblInside;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNameWas;
        private System.Windows.Forms.Label lblDamage;
        private System.Windows.Forms.TextBox txtDamage;
        private System.Windows.Forms.Label lblDamageWas;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Label lblExtraWas;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Label lblValueWas;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Label lblWeightWas;
        private System.Windows.Forms.Label lblRadiation;
        private System.Windows.Forms.TextBox txtRadiation;
        private System.Windows.Forms.Label lblRadiationWas;
        private System.Windows.Forms.Label lblBlastDamage;
        private System.Windows.Forms.TextBox txtBlastDamage;
        private System.Windows.Forms.Label lblBlastDamageWas;
        private System.Windows.Forms.Label lblBlastFull;
        private System.Windows.Forms.TextBox txtBlastFull;
        private System.Windows.Forms.Label lblBlastFullWas;
        private System.Windows.Forms.Label lblBlastReach;
        private System.Windows.Forms.TextBox txtBlastReach;
        private System.Windows.Forms.Label lblBlastReachWas;
        private System.Windows.Forms.Label lblChance;
        private System.Windows.Forms.ComboBox cboChance;
        private System.Windows.Forms.Button btnChance;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnMake;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblOff;
        private System.Windows.Forms.Label lblHelp;
    }
}
