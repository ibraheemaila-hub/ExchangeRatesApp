using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ExchangeRatesApp.Services;

namespace ExchangeRatesApp.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly CurrencyService _currencyService;
        private readonly Action<string, string> _onUsePair;

        private static readonly Color Bg = Color.FromArgb(246, 248, 252), Teal = Color.FromArgb(15, 118, 110),
            TealDark = Color.FromArgb(17, 94, 89), Hover = Color.FromArgb(20, 134, 125), Danger = Color.FromArgb(185, 28, 28),
            DangerHover = Color.FromArgb(153, 27, 27), Dark = Color.FromArgb(30, 41, 59), Muted = Color.FromArgb(71, 85, 105),
            SelBg = Color.FromArgb(204, 251, 241);

        public FavoritesForm(JsonRateService rateService, CurrencyService currencyService, Action<string, string> onUsePair = null)
        {
            InitializeComponent();
            _currencyService = currencyService ?? new CurrencyService();
            _onUsePair = onUsePair;

            SetupUi();
            BindGrid();
        }

        private void SetupUi()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            BackColor = Bg;

            lblTitle.Text = "التحويلات المفضلة";
            lblTitle.Font = new Font("Tahoma", 15F, FontStyle.Bold);
            lblTitle.ForeColor = TealDark;
            lblTitle.AutoSize = true;

            StyleBtn(btnUsePair, "استخدام الزوج", Teal, Hover, UseSelectedPair);
            StyleBtn(btnDeleteSelected, "حذف المحدد", Danger, DangerHover, DeleteSelectedPair);

            dgvFavorites.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFavorites.ReadOnly = true;
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.BackgroundColor = Color.White;
            dgvFavorites.BorderStyle = BorderStyle.FixedSingle;
            dgvFavorites.GridColor = Color.FromArgb(226, 232, 240);
            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.ColumnHeadersHeight = 36;
            dgvFavorites.RowTemplate.Height = 32;
            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = TealDark;
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dgvFavorites.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvFavorites.DefaultCellStyle.BackColor = Color.White;
            dgvFavorites.DefaultCellStyle.ForeColor = Dark;
            dgvFavorites.DefaultCellStyle.Font = new Font("Tahoma", 10F);
            dgvFavorites.DefaultCellStyle.SelectionBackColor = SelBg;
            dgvFavorites.DefaultCellStyle.SelectionForeColor = Dark;
            dgvFavorites.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvFavorites.CellDoubleClick -= dgvFavorites_CellDoubleClick;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;

            lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            lblHint.Font = new Font("Tahoma", 9.5F);
            lblHint.ForeColor = Muted;
            lblHint.AutoSize = true;

            Resize += (s, e) => LayoutRight();
            LayoutRight();
        }

        private void LayoutRight()
        {
            int m = 40, r = Math.Max(m + 380, ClientSize.Width - m), w = 180, h = 36, g = 15;
            lblTitle.Location = new Point(r - lblTitle.PreferredWidth, 22);
            btnUsePair.SetBounds(r - w, 62, w, h);
            btnDeleteSelected.SetBounds(r - w * 2 - g, 62, w, h);
            dgvFavorites.SetBounds(m, 118, Math.Max(300, ClientSize.Width - m * 2), Math.Max(140, ClientSize.Height - 175));
            lblHint.Location = new Point(r - lblHint.PreferredWidth, dgvFavorites.Bottom + 14);
        }

        private void StyleBtn(Button b, string text, Color bg, Color hover, Action act)
        {
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.BackColor = bg;
            b.ForeColor = Color.White;
            b.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Click += (s, e) => act();
        }

        private void BindGrid()
        {
            var t = new DataTable();
            t.Columns.Add("FromCurrency", typeof(string));
            t.Columns.Add("ToCurrency", typeof(string));

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in _currencyService.GetFavorites())
            {
                string f = (p.FromCurrency ?? "").Trim().ToUpperInvariant(), to = (p.ToCurrency ?? "").Trim().ToUpperInvariant();
                if (!string.IsNullOrEmpty(f) && !string.IsNullOrEmpty(to) && seen.Add(f + "->" + to)) t.Rows.Add(f, to);
            }

            dgvFavorites.DataSource = t;
            if (dgvFavorites.Columns.Count == 2)
            {
                dgvFavorites.Columns[0].HeaderText = "من عملة";
                dgvFavorites.Columns[1].HeaderText = "إلى عملة";
                dgvFavorites.Columns[0].SortMode = dgvFavorites.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void UseSelectedPair()
        {
            var r = dgvFavorites.CurrentRow;
            if (r != null) _onUsePair?.Invoke(r.Cells[0].Value?.ToString(), r.Cells[1].Value?.ToString());
        }

        private void DeleteSelectedPair()
        {
            var r = dgvFavorites.CurrentRow;
            if (r != null && _currencyService.RemoveFavorite(r.Cells[0].Value?.ToString(), r.Cells[1].Value?.ToString())) BindGrid();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvFavorites.Rows[e.RowIndex];
            _onUsePair?.Invoke(r.Cells[0].Value?.ToString(), r.Cells[1].Value?.ToString());
        }
    }
}