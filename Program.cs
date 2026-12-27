using System;
using System.Windows.Forms;
using ExchangeRatesApp.Forms;

namespace ExchangeRatesApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                bool authenticated = false;

                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                    {
                        authenticated = true;
                    }
                }

                if (!authenticated)
                    break;

                MainForm mainForm = new MainForm();
                Application.Run(mainForm);

                if (!mainForm.LogoutRequested)
                    break;
            }
        }
    }
}