namespace ExchangeRatesApp.Forms
{
    partial class RatesForm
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
            this.cmbDates = new System.Windows.Forms.ComboBox();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.lblDataDate = new System.Windows.Forms.Label();
            this.lblCurrencyCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbDates
            // 
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new System.Drawing.Point(238, 99);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.Size = new System.Drawing.Size(121, 21);
            this.cmbDates.TabIndex = 0;
            // 
            // btnImportJson
            // 
            this.btnImportJson.Location = new System.Drawing.Point(441, 99);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(105, 23);
            this.btnImportJson.TabIndex = 1;
            this.btnImportJson.Text = "استيراد JSON";
            this.btnImportJson.UseVisualStyleBackColor = true;
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates.Location = new System.Drawing.Point(146, 156);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.Size = new System.Drawing.Size(421, 150);
            this.dgvRates.TabIndex = 2;
            // 
            // lblDataDate
            // 
            this.lblDataDate.AutoSize = true;
            this.lblDataDate.Location = new System.Drawing.Point(154, 102);
            this.lblDataDate.Name = "lblDataDate";
            this.lblDataDate.Size = new System.Drawing.Size(63, 13);
            this.lblDataDate.TabIndex = 3;
            this.lblDataDate.Text = "تاريخ البيانات";
            // 
            // lblCurrencyCount
            // 
            this.lblCurrencyCount.AutoSize = true;
            this.lblCurrencyCount.Location = new System.Drawing.Point(125, 352);
            this.lblCurrencyCount.Name = "lblCurrencyCount";
            this.lblCurrencyCount.Size = new System.Drawing.Size(64, 13);
            this.lblCurrencyCount.TabIndex = 4;
            this.lblCurrencyCount.Text = "عدد العملات";
            // 
            // RatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblCurrencyCount);
            this.Controls.Add(this.lblDataDate);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.btnImportJson);
            this.Controls.Add(this.cmbDates);
            this.Name = "RatesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "أسعار العملات اليومية";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbDates;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.Label lblDataDate;
        private System.Windows.Forms.Label lblCurrencyCount;
    }
}