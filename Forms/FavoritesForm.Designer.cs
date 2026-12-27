namespace ExchangeRatesApp.Forms
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnUsePair = new System.Windows.Forms.Button();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(100, 23);
            this.lblTitle.TabIndex = 4;
            // 
            // btnUsePair
            // 
            this.btnUsePair.Location = new System.Drawing.Point(0, 0);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new System.Drawing.Size(75, 23);
            this.btnUsePair.TabIndex = 3;
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Location = new System.Drawing.Point(0, 0);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteSelected.TabIndex = 2;
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.Location = new System.Drawing.Point(225, 84);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.Size = new System.Drawing.Size(240, 150);
            this.dgvFavorites.TabIndex = 1;
            // 
            // lblHint
            // 
            this.lblHint.Location = new System.Drawing.Point(0, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(100, 23);
            this.lblHint.TabIndex = 0;
            // 
            // FavoritesForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.lblTitle);
            this.Name = "FavoritesForm";
            this.Text = "التحويلات المفضلة";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblTitle, lblHint;
        private System.Windows.Forms.Button btnUsePair, btnDeleteSelected;
        private System.Windows.Forms.DataGridView dgvFavorites;
    }
}