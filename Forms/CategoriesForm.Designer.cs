namespace ModTether.Forms
{
    partial class CategoriesForm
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
            this.lblHelp = new System.Windows.Forms.Label();
            this.cardsCategories = new ModTether.Forms.CategoryCards();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHelp
            // 
            this.lblHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblHelp.Location = new System.Drawing.Point(12, 10);
            this.lblHelp.Size = new System.Drawing.Size(616, 36);
            this.lblHelp.TabIndex = 0;
            this.lblHelp.Text = "Drag a category by its left edge to change the order. Drop it onto the middle of another one to make it a sub-category.";
            this.lblHelp.Name = "lblHelp";
            // 
            // cardsCategories
            // 
            this.cardsCategories.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cardsCategories.Location = new System.Drawing.Point(12, 50);
            this.cardsCategories.Size = new System.Drawing.Size(616, 560);
            this.cardsCategories.TabIndex = 1;
            this.cardsCategories.Name = "cardsCategories";
            this.cardsCategories.RenameClicked += new System.EventHandler<ModTether.Forms.CategoryEventArgs>(this.cardsCategories_RenameClicked);
            this.cardsCategories.AddClicked += new System.EventHandler<ModTether.Forms.CategoryEventArgs>(this.cardsCategories_AddClicked);
            this.cardsCategories.DeleteClicked += new System.EventHandler<ModTether.Forms.CategoryEventArgs>(this.cardsCategories_DeleteClicked);
            this.cardsCategories.Dropped += new System.EventHandler<ModTether.Forms.CategoryDropEventArgs>(this.cardsCategories_Dropped);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnAdd.Location = new System.Drawing.Point(12, 622);
            this.btnAdd.Size = new System.Drawing.Size(120, 32);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "New category...";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnReset.Location = new System.Drawing.Point(138, 622);
            this.btnReset.Size = new System.Drawing.Size(140, 32);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset to default...";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Name = "btnReset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(528, 622);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            // 
            // CategoriesForm
            // 
            this.CancelButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 666);
            this.Controls.Add(this.cardsCategories);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(480, 400);
            this.Name = "CategoriesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Categories";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHelp;
        private ModTether.Forms.CategoryCards cardsCategories;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnClose;
    }
}
