using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ExchangeRatesApp.Models;
using ExchangeRatesApp.Services;

namespace ExchangeRatesApp.Forms
{
    public partial class ConverterForm : Form
    {
        private readonly JsonRateService _rateService;
        private readonly CurrencyService _currencyService;
        private DailyRates _rates;
        private bool _updating;

        private static readonly Color Bg = Color.FromArgb(246, 248, 252);
        private static readonly Color Teal = Color.FromArgb(15, 118, 110);
        private static readonly Color TealDark = Color.FromArgb(17, 94, 89);
        private static readonly Color Hover = Color.FromArgb(20, 134, 125);
        private static readonly Color Dark = Color.FromArgb(30, 41, 59);
        private static readonly Color Muted = Color.FromArgb(71, 85, 105);

        private Label _title;
        private Label _dateLbl;
        private TextBox _result;
        private Label _capFrom;
        private Label _capAmount;
        private Label _capTo;
        private Label _capResult;

        public ConverterForm(JsonRateService rateService, CurrencyService currencyService)
        {
            InitializeComponent();
            _rateService = rateService ?? new JsonRateService();
            _currencyService = currencyService ?? new CurrencyService();

            SetupUi();
            if (_rateService.Archive.Count == 0)
            {
                int loaded;
                _rateService.LoadDefaultRatesFolderWithReport(
                    out loaded,
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"));
            }

            LoadLatestAndCurrencies();

            cmbFrom.SelectedIndexChanged += (s, e) => { if (!_updating) Calculate(); };
            cmbTo.SelectedIndexChanged += (s, e) => { if (!_updating) Calculate(); };
            btnConvert.Click += (s, e) => Calculate(true);
            btnSwap.Click += btnSwap_Click;
            btnAddFavorite.Click += btnAddFavorite_Click;
            Resize += (s, e) => LayoutControls();

            Calculate();
        }

        public void ApplyFavoritePair(string fromCode, string toCode)
        {
            if (_rateService.Archive.Count > 0)
                LoadLatestAndCurrencies();

            _updating = true;
            string from = (fromCode ?? string.Empty).Trim().ToUpperInvariant();
            string to = (toCode ?? string.Empty).Trim().ToUpperInvariant();
            if (cmbFrom.Items.Contains(from)) cmbFrom.SelectedItem = from;
            if (cmbTo.Items.Contains(to)) cmbTo.SelectedItem = to;
            _updating = false;
            Calculate();
        }

        private void SetupUi()
        {
            BackColor = Bg;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            lblResult.Visible = false;
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;

            Font capFont = new Font("Tahoma", 10F, FontStyle.Bold);
            Font inFont = new Font("Tahoma", 10.5F);

            _title = new Label
            {
                Text = "تحويل العملات",
                Font = new Font("Tahoma", 17F, FontStyle.Bold),
                ForeColor = TealDark,
                AutoSize = true
            };

            _dateLbl = new Label
            {
                Text = "أحدث تاريخ للأسعار: غير متوفر",
                Font = new Font("Tahoma", 9.5F),
                ForeColor = Muted,
                AutoSize = true
            };

            _result = new TextBox
            {
                Font = new Font("Tahoma", 10.5F, FontStyle.Bold),
                ReadOnly = true,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Dark,
                TextAlign = HorizontalAlignment.Right,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.No
            };

            _capFrom = MakeCaption("من عملة", capFont);
            _capAmount = MakeCaption("المبلغ", capFont);
            _capTo = MakeCaption("إلى عملة", capFont);
            _capResult = MakeCaption("المبلغ بعد التحويل", capFont);

            cmbFrom.Font = inFont;
            cmbTo.Font = inFont;
            txtAmount.Font = inFont;
            cmbFrom.BackColor = Color.White;
            cmbTo.BackColor = Color.White;
            cmbFrom.ForeColor = Dark;
            cmbTo.ForeColor = Dark;
            txtAmount.TextAlign = HorizontalAlignment.Right;
            txtAmount.BorderStyle = BorderStyle.FixedSingle;

            StyleBtn(btnSwap, "تبديل العملات", Teal, Hover);
            StyleBtn(btnAddFavorite, "إضافة للمفضلة", TealDark, Teal);
            StyleBtn(btnConvert, "تحويل", Teal, Hover);

            lblRateInfo.AutoSize = false;
            lblRateInfo.RightToLeft = RightToLeft.No;
            lblRateInfo.TextAlign = ContentAlignment.MiddleCenter;
            lblRateInfo.Font = new Font("Tahoma", 10.5F, FontStyle.Bold);
            lblRateInfo.ForeColor = Muted;

            Controls.Add(_title);
            Controls.Add(_dateLbl);
            Controls.Add(_result);
            Controls.Add(_capFrom);
            Controls.Add(_capAmount);
            Controls.Add(_capTo);
            Controls.Add(_capResult);

            LayoutControls();
        }

        private Label MakeCaption(string text, Font font)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = Dark,
                AutoSize = true
            };
        }

        private void LayoutControls()
        {
            int w = 280, h = 32, gap = 16, labelW = 140;
            int cx = Math.Max(24, (ClientSize.Width - (w + gap + labelW)) / 2);
            int lx = cx + w + gap;

            _title.Location = new Point(cx + (w - _title.PreferredWidth) / 2, 24);
            _dateLbl.Location = new Point(cx + (w - _dateLbl.PreferredWidth) / 2, 58);

            cmbFrom.SetBounds(cx, 98, w, h);
            txtAmount.SetBounds(cx, 142, w, h);
            btnSwap.SetBounds(cx, 186, w, 34);
            cmbTo.SetBounds(cx, 232, w, h);
            _result.SetBounds(cx, 276, w, h);

            _capFrom.Location = new Point(lx, 103);
            _capAmount.Location = new Point(lx, 147);
            _capTo.Location = new Point(lx, 237);
            _capResult.Location = new Point(lx, 281);

            btnAddFavorite.SetBounds(cx + w - 155, 328, 155, 38);
            btnConvert.SetBounds(cx, 328, 115, 38);
            lblRateInfo.SetBounds(cx, 378, w, 28);
        }

        private void StyleBtn(Button b, string text, Color bg, Color hover)
        {
            b.Text = text;
            b.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.BackColor = bg;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
        }

        private void LoadLatestAndCurrencies()
        {
            _rates = _rateService.Archive.Count > 0
                ? (_currencyService.GetLatestDailyRates(_rateService.Archive) ?? _rateService.Archive[_rateService.Archive.Keys.Max()])
                : null;

            _updating = true;
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (_rates != null && _rates.Rates.Count > 0)
            {
                foreach (string c in _rates.Rates.Keys.OrderBy(k => k))
                {
                    cmbFrom.Items.Add(c);
                    cmbTo.Items.Add(c);
                }

                cmbFrom.SelectedItem = cmbFrom.Items.Contains("USD") ? "USD" : cmbFrom.Items[0];
                cmbTo.SelectedItem = cmbTo.Items.Contains("ILS") ? "ILS" : (cmbTo.Items.Count > 1 ? cmbTo.Items[1] : cmbTo.Items[0]);
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
                txtAmount.Text = "100";

            _updating = false;
        }

        private void Calculate(bool warn = false)
        {
            if (_rates == null || _rates.Rates.Count == 0)
            {
                _dateLbl.Text = "أحدث تاريخ للأسعار: غير متوفر";
                _result.Text = "غير متوفر";
                lblRateInfo.Text = string.Empty;
                LayoutControls();
                return;
            }

            _dateLbl.Text = string.Format("أحدث تاريخ للأسعار: {0:dd-MM-yyyy}", _rates.Date);
            LayoutControls();
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string raw = txtAmount.Text.Trim().Replace('٬', ',').Replace('٫', '.');
            if (string.IsNullOrEmpty(raw))
            {
                _result.Text = string.Empty;
                if (warn) MessageBox.Show("يرجى إدخال مبلغ صحيح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount;
            if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) &&
                !decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                _result.Text = "قيمة غير صالحة";
                if (warn) MessageBox.Show("يرجى إدخال قيمة رقمية صحيحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (amount < 0)
            {
                _result.Text = "قيمة سالبة";
                if (warn) MessageBox.Show("يرجى إدخال قيمة رقمية غير سالبة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal rFrom, rTo;
            if (!_rates.Rates.TryGetValue(from, out rFrom) || !_rates.Rates.TryGetValue(to, out rTo) || rFrom <= 0m)
            {
                MessageBox.Show("تعذر العثور على سعر الصرف للعملات المحددة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                CultureInfo inv = CultureInfo.InvariantCulture;
                decimal converted = _currencyService.ConvertAmount(amount, rFrom, rTo);
                decimal unitRate = _currencyService.GetUnitRate(rFrom, rTo);

                _result.Text = converted.ToString("0.0000", inv) + " " + to;
                lblRateInfo.Text = "1 " + from + " = " + unitRate.ToString("0.000000", inv) + " " + to;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في التحويل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            _updating = true;
            object tmp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = tmp;
            _updating = false;
            Calculate();
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (from.Equals(to, StringComparison.OrdinalIgnoreCase))
                MessageBox.Show("لا يمكن إضافة نفس العملة كزوج مفضلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (!_currencyService.AddFavorite(from, to))
                MessageBox.Show("زوج العملات (" + from + " → " + to + ") موجود مسبقاً في المفضلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("تمت إضافة (" + from + " → " + to + ") إلى المفضلة.", "تمت الإضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}