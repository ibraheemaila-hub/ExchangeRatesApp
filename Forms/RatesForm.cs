using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ExchangeRatesApp.Models;
using ExchangeRatesApp.Services;

namespace ExchangeRatesApp.Forms
{
    public partial class RatesForm : Form
    {
        private readonly JsonRateService _rates;
        private readonly Label _title = new Label { Text = "أسعار العملات اليومية", Font = new Font("Tahoma", 14F, FontStyle.Bold), ForeColor = TealDark, AutoSize = true, RightToLeft = RightToLeft.Yes };
        private bool _updating;

        private static readonly Color TealDark = Color.FromArgb(17, 94, 89), TealBtn = Color.FromArgb(15, 118, 110), TealHover = Color.FromArgb(20, 134, 125), Bg = Color.FromArgb(246, 248, 252), Dark = Color.FromArgb(30, 41, 59), Muted = Color.FromArgb(71, 85, 105);
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["USD"] = "دولار أمريكي",
            ["ILS"] = "شيكل",
            ["JOD"] = "دينار أردني",
            ["EGP"] = "جنيه مصري",
            ["SAR"] = "ريال سعودي",
            ["AED"] = "درهم إماراتي",
            ["BHD"] = "دينار بحريني",
            ["KWD"] = "دينار كويتي",
            ["OMR"] = "ريال عماني",
            ["QAR"] = "ريال قطري",
            ["TRY"] = "ليرة تركية",
            ["EUR"] = "يورو",
            ["GBP"] = "جنيه إسترليني"
        };

        public RatesForm(JsonRateService rateService)
        {
            InitializeComponent();
            _rates = rateService ?? new JsonRateService();
            Controls.Add(_title);
            SetupUi();

            if (_rates.Archive.Count == 0)
                _rates.LoadDefaultRatesFolderWithReport(out _, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"));

            btnImportJson.Click += ImportJson;
            cmbDates.SelectedIndexChanged += (s, e) => { if (!_updating) BindRates(); };
            Resize += (s, e) => LayoutUi();

            RefreshDates();
        }

        private void SetupUi()
        {
            BackColor = Bg;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;

            btnImportJson.Text = "استيراد JSON";
            btnImportJson.Size = new Size(165, 34);
            btnImportJson.BackColor = TealBtn;
            btnImportJson.ForeColor = Color.White;
            btnImportJson.FlatStyle = FlatStyle.Flat;
            btnImportJson.FlatAppearance.BorderSize = 0;
            btnImportJson.FlatAppearance.MouseOverBackColor = TealHover;
            btnImportJson.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnImportJson.Cursor = Cursors.Hand;

            cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDates.Size = new Size(175, 28);
            cmbDates.BackColor = Color.White;
            cmbDates.ForeColor = Dark;
            cmbDates.Font = new Font("Tahoma", 9.5F);

            lblDataDate.AutoSize = true;
            lblDataDate.ForeColor = Muted;
            lblDataDate.Font = new Font("Tahoma", 10F, FontStyle.Bold);

            dgvRates.SetBounds(24, 102, Math.Max(300, ClientSize.Width - 48), 345);
            dgvRates.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRates.ReadOnly = true;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.RowHeadersVisible = false;
            dgvRates.BorderStyle = BorderStyle.FixedSingle;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.EnableHeadersVisualStyles = false;
            dgvRates.BackgroundColor = Color.White;
            dgvRates.GridColor = Color.FromArgb(203, 213, 225);
            dgvRates.Font = new Font("Tahoma", 9.5F);
            dgvRates.ColumnHeadersHeight = 32;
            dgvRates.RowTemplate.Height = 28;
            dgvRates.ColumnHeadersDefaultCellStyle.BackColor = TealDark;
            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRates.ColumnHeadersDefaultCellStyle.SelectionBackColor = TealDark;
            dgvRates.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvRates.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            dgvRates.DefaultCellStyle.BackColor = Color.White;
            dgvRates.DefaultCellStyle.ForeColor = Dark;
            dgvRates.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dgvRates.DefaultCellStyle.SelectionForeColor = Dark;
            dgvRates.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            lblCurrencyCount.AutoSize = true;
            lblCurrencyCount.ForeColor = Muted;
            lblCurrencyCount.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblCurrencyCount.Location = new Point(24, 458);
        }

        private void LayoutUi()
        {
            int right = ClientSize.Width - 24;
            _title.Location = new Point(Math.Max(24, right - _title.Width), 14);
            btnImportJson.Location = new Point(24, 54);
            cmbDates.Location = new Point(Math.Max(btnImportJson.Right + 24, right - cmbDates.Width - 75), 57);
            lblDataDate.Location = new Point(cmbDates.Right + 10, 61);
            dgvRates.Width = Math.Max(300, ClientSize.Width - 48);
        }

        private void ImportJson(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*", Multiselect = true, Title = "استيراد ملفات أسعار الصرف (JSON)" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                int ok = 0;
                var errs = new List<string>();
                foreach (var f in dlg.FileNames) { try { _rates.LoadJsonFile(f); ok++; } catch (Exception ex) { errs.Add($"{Path.GetFileName(f)}: {ex.Message}"); } }
                RefreshDates();
                var msg = $"تم استيراد {ok} ملف بنجاح." + (errs.Count > 0 ? $"\n\nأخطاء:\n{string.Join("\n", errs)}" : "");
                MessageBox.Show(msg, "نتيجة الاستيراد", MessageBoxButtons.OK, errs.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
        }

        private void RefreshDates()
        {
            _updating = true;
            cmbDates.Items.Clear();
            foreach (var dt in _rates.Archive.Keys.OrderBy(d => d)) cmbDates.Items.Add(dt.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            if (cmbDates.Items.Count > 0) cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            _updating = false;
            BindRates();
        }

        private void BindRates()
        {
            var table = new DataTable();
            table.Columns.Add("Currency", typeof(string));
            table.Columns.Add("RatePerUsd", typeof(string));

            var text = cmbDates.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(text) &&
                DateTime.TryParseExact(text, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) &&
                _rates.Archive.TryGetValue(dt.Date, out DailyRates daily))
            {
                foreach (var kvp in daily.Rates.OrderBy(k => k.Key))
                {
                    string label = Names.TryGetValue(kvp.Key, out var ar) ? $"{kvp.Key} - {ar}" : kvp.Key;
                    table.Rows.Add(label, kvp.Value.ToString("0.0000", CultureInfo.InvariantCulture));
                }

                dgvRates.DataSource = table;
                if (dgvRates.Columns.Count == 2)
                {
                    dgvRates.Columns["Currency"].HeaderText = "العملة";
                    dgvRates.Columns["RatePerUsd"].HeaderText = "لكل دولار";
                }
                dgvRates.Height = Math.Min(dgvRates.ColumnHeadersHeight + (daily.Rates.Count * dgvRates.RowTemplate.Height) + 4, 360);
                lblCurrencyCount.Top = dgvRates.Bottom + 10;
                lblCurrencyCount.Text = $"عدد العملات: {daily.Rates.Count}";
            }
            else
            {
                dgvRates.DataSource = table;
                lblCurrencyCount.Text = "عدد العملات: 0";
            }

            lblDataDate.Text = "التاريخ";
            LayoutUi();
        }
    }
}