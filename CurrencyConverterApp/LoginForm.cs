using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class LoginForm : Form
    {
        private readonly CurrencyManager _currencyManager;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            _currencyManager = new CurrencyManager();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "تسجيل الدخول - Currency Converter Application";
            Size = new Size(440, 310);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 58, 108),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 65
            };

            Label lblUser = new Label
            {
                Text = "اسم المستخدم",
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(290, 90),
                Size = new Size(105, 26)
            };

            txtUsername = new TextBox
            {
                Text = "Admin",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(45, 88),
                Size = new Size(235, 30)
            };

            Label lblPass = new Label
            {
                Text = "كلمة المرور",
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(290, 140),
                Size = new Size(105, 26)
            };

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                UseSystemPasswordChar = true,
                Location = new Point(45, 138),
                Size = new Size(235, 30)
            };

            btnLogin = new Button
            {
                Text = "تسجيل الدخول",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(29, 112, 184),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(45, 198),
                Size = new Size(335, 42),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;

            Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "Admin" && password == "123")
            {
                Hide();
                using (MainForm mainForm = new MainForm(_currencyManager))
                {
                    mainForm.ShowDialog();
                }
                txtPassword.Clear();
                Show();
            }
            else
            {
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