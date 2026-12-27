using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ExchangeRatesApp.Models;
using ExchangeRatesApp.Services;

namespace ExchangeRatesApp.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly JsonRateService _rateService;
        private readonly CurrencyService _currencyService;

        private readonly List<(DateTime Date, decimal Rate)> _points = new List<(DateTime, decimal)>();
        private string _statusMessage = "لا توجد بيانات للعرض.";
        private bool _isPopulating;

        private static readonly Color Bg = Color.FromArgb(246, 248, 252);
        private static readonly Color Teal = Color.FromArgb(15, 118, 110);
        private static readonly Color TealDark = Color.FromArgb(17, 94, 89);
        private static readonly Color Hover = Color.FromArgb(20, 134, 125);
        private static readonly Color Dark = Color.FromArgb(30, 41, 59);
        private static readonly Color Muted = Color.FromArgb(71, 85, 105);

        public HistoryForm(JsonRateService rateService, CurrencyService currencyService)
        {
            InitializeComponent();
            _rateService = rateService ?? new JsonRateService();
            _currencyService = currencyService ?? new CurrencyService();

            SetupUi();
            LoadArchiveIfNeeded();
            PopulateFilters();
            PlotHistory(false);
        }

        private void SetupUi()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            BackColor = Bg;

            lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            lblTitle.Font = new Font("Tahoma", 15F, FontStyle.Bold);
            lblTitle.ForeColor = TealDark;
            lblTitle.AutoSize = true;

            StyleLabel(lblFromDate, "من تاريخ");
            StyleLabel(lblToDate, "إلى تاريخ");
            StyleLabel(lblCurrency, "العملة");

            StyleCombo(cmbFromDate);
            StyleCombo(cmbToDate);
            StyleCombo(cmbCurrency);

            btnPlot.Text = "عرض الرسم";
            btnPlot.FlatStyle = FlatStyle.Flat;
            btnPlot.FlatAppearance.BorderSize = 0;
            btnPlot.FlatAppearance.MouseOverBackColor = Hover;
            btnPlot.BackColor = Teal;
            btnPlot.ForeColor = Color.White;
            btnPlot.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnPlot.Cursor = Cursors.Hand;
            btnPlot.Click += (s, e) => PlotHistory(true);

            pnlChart.BackColor = Color.White;
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Paint -= PnlChart_Paint;
            pnlChart.Paint += PnlChart_Paint;
            pnlChart.Resize += (s, e) => pnlChart.Invalidate();

            lblSummary.Text = "عدد الأيام: 0  |  أدنى: -  |  أعلى: -  |  المتوسط: -";
            lblSummary.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblSummary.ForeColor = Dark;
            lblSummary.AutoSize = true;

            Resize += (s, e) => LayoutControls();
            LayoutControls();
        }

        private void StyleLabel(Label l, string text)
        {
            l.Text = text;
            l.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            l.ForeColor = Dark;
            l.AutoSize = true;
        }

        private void StyleCombo(ComboBox c)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Font = new Font("Tahoma", 9.5F);
            c.BackColor = Color.White;
            c.ForeColor = Dark;
        }

        private void LayoutControls()
        {
            int m = 36, r = Math.Max(m + 520, ClientSize.Width - m);
            lblTitle.Location = new Point(r - lblTitle.PreferredWidth, 16);

            int comboW = 145, comboH = 28, lblGap = 10, colGap = 28;
            int dateLblW = 75, curLblW = 55;

            int cFromX = r - dateLblW - lblGap - comboW;
            lblFromDate.Location = new Point(r - lblFromDate.PreferredWidth, 62);
            cmbFromDate.SetBounds(cFromX, 58, comboW, comboH);

            int cToX = cFromX;
            lblToDate.Location = new Point(r - lblToDate.PreferredWidth, 102);
            cmbToDate.SetBounds(cToX, 98, comboW, comboH);

            int curComboX = cFromX - colGap - curLblW - lblGap - comboW;
            lblCurrency.Location = new Point(cFromX - colGap - lblCurrency.PreferredWidth, 62);
            cmbCurrency.SetBounds(curComboX, 58, comboW, comboH);

            btnPlot.SetBounds(curComboX, 98, comboW, 34);

            int top = 148, chartH = Math.Max(180, ClientSize.Height - top - 52);
            pnlChart.SetBounds(m, top, Math.Max(300, ClientSize.Width - m * 2), chartH);
            lblSummary.Location = new Point(r - lblSummary.PreferredWidth, pnlChart.Bottom + 12);
        }

        private void LoadArchiveIfNeeded()
        {
            if (_rateService.Archive.Count == 0)
            {
                int loaded;
                _rateService.LoadDefaultRatesFolderWithReport(
                    out loaded,
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"));
            }
        }

        private void PopulateFilters()
        {
            _isPopulating = true;
            cmbFromDate.Items.Clear();
            cmbToDate.Items.Clear();
            cmbCurrency.Items.Clear();

            var dates = _rateService.Archive.Keys.OrderBy(d => d).ToList();
            foreach (DateTime d in dates)
            {
                string label = d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                cmbFromDate.Items.Add(label);
                cmbToDate.Items.Add(label);
            }

            var currencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DailyRates daily in _rateService.Archive.Values)
                foreach (string code in daily.Rates.Keys)
                    if (!string.Equals(code, "USD", StringComparison.OrdinalIgnoreCase))
                        currencies.Add(code.ToUpperInvariant());

            foreach (string code in currencies.OrderBy(c => c))
                cmbCurrency.Items.Add(code);

            if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedItem = cmbCurrency.Items.Contains("ILS") ? "ILS" : cmbCurrency.Items[0];

            if (dates.Count > 0)
            {
                string fromStr = "01-12-2026", toStr = "05-12-2026";
                cmbFromDate.SelectedIndex = cmbFromDate.Items.Contains(fromStr) ? cmbFromDate.Items.IndexOf(fromStr) : 0;
                cmbToDate.SelectedIndex = cmbToDate.Items.Contains(toStr) ? cmbToDate.Items.IndexOf(toStr) : dates.Count - 1;
            }

            _isPopulating = false;
        }

        private void PlotHistory(bool showMessageIfEmpty)
        {
            _points.Clear();
            if (_isPopulating) return;

            if (cmbCurrency.SelectedItem == null || cmbFromDate.SelectedItem == null || cmbToDate.SelectedItem == null)
            {
                SetEmpty("لا توجد بيانات للعرض في هذه الفترة.", false);
                return;
            }

            if (!DateTime.TryParseExact(cmbFromDate.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fromDate) ||
                !DateTime.TryParseExact(cmbToDate.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime toDate))
                return;

            if (fromDate.Date > toDate.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أقدم من أو مساوياً لتاريخ النهاية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = cmbCurrency.SelectedItem.ToString();
            foreach (var kvp in _rateService.Archive
                .Where(k => k.Key.Date >= fromDate.Date && k.Key.Date <= toDate.Date)
                .OrderBy(k => k.Key.Date))
            {
                if (kvp.Value.Rates.TryGetValue(code, out decimal rate) && rate > 0m)
                    _points.Add((kvp.Key.Date, rate));
            }

            if (_points.Count == 0)
            {
                SetEmpty($"لا توجد بيانات للعملة {code} في الفترة المحددة.", showMessageIfEmpty);
                return;
            }

            decimal min = _points.Min(p => p.Rate), max = _points.Max(p => p.Rate), avg = _points.Average(p => p.Rate);
            _statusMessage = string.Empty;
            lblSummary.Text = $"عدد الأيام: {_points.Count}  |  أدنى: {min:0.0000}  |  أعلى: {max:0.0000}  |  المتوسط: {avg:0.0000}";
            LayoutControls();
            pnlChart.Invalidate();
        }

        private void SetEmpty(string msg, bool showPopup)
        {
            _statusMessage = msg;
            lblSummary.Text = msg;
            LayoutControls();
            pnlChart.Invalidate();
            if (showPopup)
                MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_points.Count == 0)
            {
                using (var b = new SolidBrush(Muted))
                using (var f = new Font("Tahoma", 10.5F, FontStyle.Bold))
                    g.DrawString(_statusMessage, f, b, pnlChart.ClientRectangle,
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                return;
            }

            int lPad = 64, rPad = 24, tPad = 28, bPad = 36;
            int w = Math.Max(10, pnlChart.Width - lPad - rPad), h = Math.Max(10, pnlChart.Height - tPad - bPad);

            decimal minV = _points.Min(p => p.Rate), maxV = _points.Max(p => p.Rate);
            decimal range = maxV - minV;
            if (range == 0m) range = 0.01m;

            decimal yMin = minV - range * 0.15m, yMax = maxV + range * 0.15m, span = yMax - yMin;
            CultureInfo inv = CultureInfo.InvariantCulture;

            using (var gridPen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            using (var axisPen = new Pen(Color.FromArgb(148, 163, 184), 1.2f))
            using (var brush = new SolidBrush(Muted))
            using (var font = new Font("Tahoma", 8.5F))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float frac = i / 4f, y = tPad + h - frac * h;
                    g.DrawLine(gridPen, lPad, y, lPad + w, y);
                    g.DrawString((yMin + (decimal)frac * span).ToString("0.00", inv), font, brush, 8, y - 7);
                }

                g.DrawLine(axisPen, lPad, tPad + h, lPad + w, tPad + h);

                PointF[] pts = new PointF[_points.Count];
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                for (int i = 0; i < _points.Count; i++)
                {
                    float x = _points.Count == 1 ? lPad + w / 2f : lPad + i * (w / (float)(_points.Count - 1));
                    float y = tPad + h - (float)((_points[i].Rate - yMin) / span) * h;
                    pts[i] = new PointF(x, y);
                    g.DrawString(_points[i].Date.ToString("dd-MM", inv), font, brush, x, tPad + h + 8, sf);
                    g.DrawString(_points[i].Rate.ToString("0.0000", inv), font, brush, x, y - 20f, sf);
                }

                if (pts.Length > 1)
                    using (var lp = new Pen(Teal, 2.5f)) g.DrawLines(lp, pts);

                using (var db = new SolidBrush(Teal))
                using (var bp = new Pen(Color.White, 1.5f))
                    foreach (PointF pt in pts)
                    {
                        var rect = new RectangleF(pt.X - 4.5f, pt.Y - 4.5f, 9f, 9f);
                        g.FillEllipse(db, rect);
                        g.DrawEllipse(bp, rect);
                    }
            }
        }
    }
}