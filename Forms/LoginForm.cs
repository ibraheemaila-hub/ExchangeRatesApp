using System;
using System.Drawing;
using System.Windows.Forms;

namespace ExchangeRatesApp.Forms
{
    public partial class LoginForm : Form
    {
        private const string ExpectedUsername = "Admin";
        private const string ExpectedPassword = "123";

        public bool IsAuthenticated { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            IsAuthenticated = false;
            this.AcceptButton = btnLogin;

            ApplyTheme();

            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;
        }

        private void ApplyTheme()
        {
            Color accentPrimary = Color.FromArgb(15, 118, 110);   // أخضر زمردي بدل الأزرق
            Color accentHover = Color.FromArgb(17, 94, 89);       // درجة أغمق عند التمرير
            Color headingColor = Color.FromArgb(30, 41, 59);
            Color slateText = Color.FromArgb(71, 85, 105);
            Color softBg = Color.FromArgb(246, 248, 252);
            Color inputBg = Color.White;

            this.BackColor = softBg;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            if (Controls.Find("pnlCard", true).Length > 0 && Controls.Find("pnlCard", true)[0] is Panel card)
            {
                card.BackColor = Color.White;
            }

            if (Controls.Find("lblTitle", true).Length > 0 && Controls.Find("lblTitle", true)[0] is Label title)
            {
                title.ForeColor = headingColor;
                title.Font = new Font("Tahoma", 16, FontStyle.Bold);
            }

            if (Controls.Find("lblUsername", true).Length > 0 && Controls.Find("lblUsername", true)[0] is Label lblUser)
            {
                lblUser.ForeColor = slateText;
                lblUser.Font = new Font("Tahoma", 10, FontStyle.Regular);
            }

            if (Controls.Find("lblPassword", true).Length > 0 && Controls.Find("lblPassword", true)[0] is Label lblPass)
            {
                lblPass.ForeColor = slateText;
                lblPass.Font = new Font("Tahoma", 10, FontStyle.Regular);
            }

            txtUsername.BackColor = inputBg;
            txtUsername.ForeColor = headingColor;
            txtUsername.Font = new Font("Tahoma", 10, FontStyle.Regular);

            txtPassword.BackColor = inputBg;
            txtPassword.ForeColor = headingColor;
            txtPassword.Font = new Font("Tahoma", 10, FontStyle.Regular);
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Text = "تسجيل الدخول";
            btnLogin.BackColor = accentPrimary;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Tahoma", 9.5f, FontStyle.Bold);
            btnLogin.TextAlign = ContentAlignment.MiddleCenter;
            btnLogin.AutoSize = false;
            btnLogin.Cursor = Cursors.Hand;

            btnLogin.MouseEnter -= BtnLogin_MouseEnter;
            btnLogin.MouseLeave -= BtnLogin_MouseLeave;
            btnLogin.MouseEnter += BtnLogin_MouseEnter;
            btnLogin.MouseLeave += BtnLogin_MouseLeave;
        }

        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(17, 94, 89);
        }

        private void BtnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(15, 118, 110);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.Equals(username, ExpectedUsername, StringComparison.OrdinalIgnoreCase) &&
                password == ExpectedPassword)
            {
                IsAuthenticated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                IsAuthenticated = false;
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "فشل تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}