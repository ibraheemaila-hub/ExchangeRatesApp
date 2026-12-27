namespace ExchangeRatesApp.Forms
{
    partial class HistoryForm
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
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.cmbFromDate = new System.Windows.Forms.ComboBox();
            this.lblToDate = new System.Windows.Forms.Label();
            this.cmbToDate = new System.Windows.Forms.ComboBox();
            this.btnPlot = new System.Windows.Forms.Button();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(100, 23);
            this.lblTitle.TabIndex = 9;

            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(100, 23);
            this.lblCurrency.TabIndex = 8;

            this.cmbCurrency.Location = new System.Drawing.Point(136, 49);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(121, 21);
            this.cmbCurrency.TabIndex = 7;

            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(100, 23);
            this.lblFromDate.TabIndex = 6;

            this.cmbFromDate.Location = new System.Drawing.Point(423, 76);
            this.cmbFromDate.Name = "cmbFromDate";
            this.cmbFromDate.Size = new System.Drawing.Size(121, 21);
            this.cmbFromDate.TabIndex = 5;

            this.lblToDate.Location = new System.Drawing.Point(280, 52);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(100, 23);
            this.lblToDate.TabIndex = 4;

            this.cmbToDate.Location = new System.Drawing.Point(423, 49);
            this.cmbToDate.Name = "cmbToDate";
            this.cmbToDate.Size = new System.Drawing.Size(121, 21);
            this.cmbToDate.TabIndex = 3;

            this.btnPlot.Location = new System.Drawing.Point(153, 88);
            this.btnPlot.Name = "btnPlot";
            this.btnPlot.Size = new System.Drawing.Size(75, 23);
            this.btnPlot.TabIndex = 2;

            this.pnlChart.Location = new System.Drawing.Point(136, 141);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(408, 151);
            this.pnlChart.TabIndex = 1;

            this.lblSummary.Location = new System.Drawing.Point(172, 9);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(100, 23);
            this.lblSummary.TabIndex = 0;

            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblSummary, this.pnlChart, this.btnPlot, this.cmbToDate, this.lblToDate,
                this.cmbFromDate, this.lblFromDate, this.cmbCurrency, this.lblCurrency, this.lblTitle
            });
            this.Name = "HistoryForm";
            this.Text = "التحليل التاريخي";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle, lblCurrency, lblFromDate, lblToDate, lblSummary;
        private System.Windows.Forms.ComboBox cmbCurrency, cmbFromDate, cmbToDate;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.Panel pnlChart;
    }
}