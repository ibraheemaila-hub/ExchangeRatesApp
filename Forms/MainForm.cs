using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ExchangeRatesApp.Services;

namespace ExchangeRatesApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly JsonRateService _rateService = new JsonRateService();
        private readonly CurrencyService _currencyService = new CurrencyService();
        private bool _sidebarExpanded = true;
        private const int ExpandedWidth = 220, CollapsedWidth = 65;

        private static readonly Color SidebarBg = Color.FromArgb(17, 94, 89), ActiveBg = Color.FromArgb(15, 118, 110),
            HoverBg = Color.FromArgb(20, 134, 125), ContentBg = Color.FromArgb(246, 248, 252),
            HeadingFg = Color.FromArgb(30, 41, 59), SubtitleFg = Color.FromArgb(71, 85, 105);

        private Button _activeBtn;
        public bool LogoutRequested { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            btnToggleMenu.Click -= btnToggleMenu_Click;
            btnToggleMenu.Click += btnToggleMenu_Click;

            ApplyRtlLayout();
            ApplyTheme();

            var errors = _rateService.LoadDefaultRatesFolderWithReport(out _, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"));
            if (errors.Count > 0)
                MessageBox.Show(string.Join(Environment.NewLine, errors), "تنبيه تحميل ملفات الأسعار", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            SetActiveButton(btnHome);
            ShowWelcomeView();
        }

        private void ApplyTheme()
        {
            BackColor = pnlContent.BackColor = ContentBg;
            pnlSidebar.BackColor = SidebarBg;

            foreach (Button btn in new[] { btnToggleMenu, btnHome, btnRates, btnConverter, btnFavorites, btnHistory, btnLogout })
            {
                btn.BackColor = SidebarBg;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = HoverBg;
                btn.Font = new Font("Tahoma", 10, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.Padding = Padding.Empty;
                btn.UseCompatibleTextRendering = true;
            }
        }

        private void SetActiveButton(Button btn)
        {
            if (_activeBtn != null) _activeBtn.BackColor = SidebarBg;
            _activeBtn = btn;
            if (_activeBtn != null) _activeBtn.BackColor = ActiveBg;
        }

        private void ApplyRtlLayout()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;

            if (pnlContent != null && pnlSidebar != null)
            {
                pnlSidebar.SuspendLayout();
                pnlContent.Dock = DockStyle.Fill;
                pnlContent.RightToLeft = RightToLeft.Yes;

                pnlSidebar.Dock = DockStyle.Right;
                pnlSidebar.AutoSize = false;
                pnlSidebar.MinimumSize = new Size(CollapsedWidth, 0);
                pnlSidebar.Width = _sidebarExpanded ? ExpandedWidth : CollapsedWidth;
                pnlSidebar.RightToLeft = RightToLeft.Yes;

                Controls.SetChildIndex(pnlContent, 0);
                Controls.SetChildIndex(pnlSidebar, 1);
                pnlSidebar.ResumeLayout(true);
            }
            SetSidebarLabelsVisible(_sidebarExpanded);
        }

        private void ShowWelcomeView()
        {
            ClearContentPanel();
            var welcome = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40), RightToLeft = RightToLeft.Yes, BackColor = ContentBg };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, RightToLeft = RightToLeft.Yes };

            flow.Controls.Add(new Label { Text = "نظام تحويل العملات", Font = new Font("Tahoma", 12, FontStyle.Bold), ForeColor = ActiveBg, AutoSize = true, RightToLeft = RightToLeft.Yes, Margin = new Padding(0, 10, 0, 6) });
            flow.Controls.Add(new Label { Text = "مرحباً بك في نظام تحويل العملات", Font = new Font("Tahoma", 18, FontStyle.Bold), ForeColor = HeadingFg, AutoSize = true, RightToLeft = RightToLeft.Yes, Margin = new Padding(0, 0, 0, 12) });
            flow.Controls.Add(new Label { Text = "إدارة أسعار الصرف وتحويل العملات وحفظ المفضلة وتحليل الأسعار تاريخياً.\nاختر إحدى الوظائف من القائمة الجانبية.", Font = new Font("Tahoma", 11), ForeColor = SubtitleFg, AutoSize = true, RightToLeft = RightToLeft.Yes });

            welcome.Controls.Add(flow);
            pnlContent.Controls.Add(welcome);
            pnlContent.PerformLayout();
        }

        private void ClearContentPanel()
        {
            for (int i = pnlContent.Controls.Count - 1; i >= 0; i--)
            {
                var ctrl = pnlContent.Controls[i];
                pnlContent.Controls.RemoveAt(i);
                ctrl.Dispose();
            }
        }

        public void OpenChildForm(Form childForm)
        {
            if (childForm == null) return;
            ClearContentPanel();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.RightToLeft = RightToLeft.Yes;
            childForm.RightToLeftLayout = false;

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
            pnlContent.PerformLayout();
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            _sidebarExpanded = !_sidebarExpanded;
            pnlSidebar.SuspendLayout();
            pnlSidebar.Width = _sidebarExpanded ? ExpandedWidth : CollapsedWidth;
            SetSidebarLabelsVisible(_sidebarExpanded);
            pnlSidebar.ResumeLayout(true);
            pnlSidebar.PerformLayout();
            pnlSidebar.Refresh();
        }

        private void SetSidebarLabelsVisible(bool expanded)
        {
            int padX = expanded ? 12 : 8;
            int width = Math.Max(40, pnlSidebar.ClientSize.Width - (padX * 2));
            Button[] nav = { btnHome, btnRates, btnConverter, btnFavorites, btnHistory, btnLogout };
            string[] full = { "⌂  الرئـيســيـة", "¤  أسعار العملات", "⇄  تحويل العملات", "★  المفـــــضـــلـــة", "↗  التحليل التاريخي", "↪  تسجيل الخروج" };
            string[] shortTxt = { "⌂", "¤", "⇄", "★", "↗", "↪" };

            btnToggleMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnToggleMenu.SetBounds(padX, btnToggleMenu.Top, width, btnToggleMenu.Height);
            btnToggleMenu.Text = expanded ? "☰  القائمة" : "☰";

            for (int i = 0; i < nav.Length; i++)
            {
                nav[i].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                nav[i].SetBounds(padX, nav[i].Top, width, nav[i].Height);
                nav[i].Text = expanded ? full[i] : shortTxt[i];
                nav[i].Visible = true;
            }
        }

        private void btnHome_Click(object sender, EventArgs e) { SetActiveButton(btnHome); ShowWelcomeView(); }
        private void btnRates_Click(object sender, EventArgs e) { SetActiveButton(btnRates); OpenChildForm(new RatesForm(_rateService)); }
        private void btnConverter_Click(object sender, EventArgs e) { SetActiveButton(btnConverter); OpenChildForm(new ConverterForm(_rateService, _currencyService)); }
        private void btnHistory_Click(object sender, EventArgs e) { SetActiveButton(btnHistory); OpenChildForm(new HistoryForm(_rateService, _currencyService)); }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnFavorites);
            OpenChildForm(new FavoritesForm(_rateService, _currencyService, (fromCode, toCode) =>
            {
                var converter = new ConverterForm(_rateService, _currencyService);
                converter.ApplyFavoritePair(fromCode, toCode);
                SetActiveButton(btnConverter);
                OpenChildForm(converter);
            }));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _currencyService.ClearFavorites();
            LogoutRequested = true;
            Close();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
    }
}