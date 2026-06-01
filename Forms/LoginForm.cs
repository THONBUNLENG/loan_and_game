using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Button btnRegister = null!;
        private CheckBox chkRemember = null!;
        private Button btnShowHide = null!;
        private Label lblStatus = null!;
        private Panel loginCard = null!;
        private int _failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint, true);

            Text = "Game & Loan - Login";
            Size = new Size(1000, 660);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = UIHelper.PrimaryBg;

            // Left panel - branding
            var leftPanel = new Panel
            {
                Bounds = new Rectangle(0, 0, 420, 660),
                BackColor = UIHelper.SecondaryBg
            };
            leftPanel.Paint += (s, e) =>
            {
                UIHelper.DrawGradientBackground(e.Graphics, leftPanel.ClientRectangle,
                    UIHelper.PrimaryBg, UIHelper.AccentColor);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var font1 = new Font("Segoe UI", 32f, FontStyle.Bold);
                using var font2 = new Font("Segoe UI", 12f);
                using var brush1 = new SolidBrush(UIHelper.HighlightColor);
                using var brush2 = new SolidBrush(UIHelper.TextPrimary);
                using var brush3 = new SolidBrush(UIHelper.TextSecondary);

                var emojiSize = TextRenderer.MeasureText("🎮", new Font("Segoe UI", 60f));
                int ex = (leftPanel.Width - emojiSize.Width) / 2;
                TextRenderer.DrawText(e.Graphics, "🎮", new Font("Segoe UI", 60f), new Point(ex, 150), UIHelper.HighlightColor);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
                e.Graphics.DrawString("Game & Loan", font1, brush2, new RectangleF(0, 270, leftPanel.Width, 60), sf);
                e.Graphics.DrawString("Play. Compete. Manage.", font2, brush3, 95, 330);

                string[] features = { "✓ 5 Exciting Games", "✓ Loan Management", "✓ Global Leaderboard", "✓ Track Your Progress" };
                int fy = 390;
                using var ff = new Font("Segoe UI", 10.5f);
                foreach (var f in features)
                {
                    e.Graphics.DrawString(f, ff, brush2, 80, fy);
                    fy += 32;
                }
            };

            // Right panel - login form
            loginCard = new Panel
            {
                Bounds = new Rectangle(470, 130, 440, 420),
                BackColor = UIHelper.CardBg
            };

            var lblTitle = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(30, 30, 380, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblSub = new Label
            {
                Text = "Sign in to your account",
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(30, 72, 380, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblUser = new Label
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(30, 115, 150, 20)
            };

            var userBox = new Panel
            {
                Bounds = new Rectangle(30, 138, 380, 42),
                BackColor = UIHelper.AccentColor
            };
            txtUsername = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11f),
                ForeColor = UIHelper.TextPrimary,
                BackColor = UIHelper.AccentColor,
                Bounds = new Rectangle(10, 10, 360, 24),
                PlaceholderText = "Enter your username"
            };
            userBox.Controls.Add(txtUsername);

            var lblPass = new Label
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(30, 192, 150, 20)
            };

            var passBox = new Panel
            {
                Bounds = new Rectangle(30, 215, 380, 42),
                BackColor = UIHelper.AccentColor
            };
            txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11f),
                ForeColor = UIHelper.TextPrimary,
                BackColor = UIHelper.AccentColor,
                Bounds = new Rectangle(10, 10, 320, 24),
                PasswordChar = '●',
                PlaceholderText = "Enter your password"
            };
            btnShowHide = new Button
            {
                Text = "👁",
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.TextSecondary,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Bounds = new Rectangle(338, 8, 32, 28),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnShowHide.FlatAppearance.BorderSize = 0;
            btnShowHide.Click += (s, e) =>
            {
                txtPassword.PasswordChar = txtPassword.PasswordChar == '●' ? '\0' : '●';
            };
            passBox.Controls.AddRange(new Control[] { txtPassword, btnShowHide });

            chkRemember = new CheckBox
            {
                Text = "Remember Me",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(30, 272, 150, 24),
                FlatStyle = FlatStyle.Flat
            };

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.DangerColor,
                Bounds = new Rectangle(30, 300, 380, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnLogin = new Button
            {
                Text = "SIGN IN",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = UIHelper.HighlightColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Bounds = new Rectangle(30, 325, 380, 46),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(200, 50, 80);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = UIHelper.HighlightColor;

            var lblNewUser = new Label
            {
                Text = "Don't have an account?",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(80, 382, 170, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold | FontStyle.Underline),
                ForeColor = UIHelper.HighlightColor,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Bounds = new Rectangle(248, 382, 80, 24),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            loginCard.Controls.AddRange(new Control[]
            {
                lblTitle, lblSub, lblUser, userBox, lblPass, passBox,
                chkRemember, lblStatus, btnLogin, lblNewUser, btnRegister
            });

            // Footer
            var lblFooter = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(420, 630, 560, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.AddRange(new Control[] { leftPanel, loginCard, lblFooter });

            txtUsername.KeyPress += (s, e) => { if (e.KeyChar == '\r') BtnLogin_Click(s, e); };
            txtPassword.KeyPress += (s, e) => { if (e.KeyChar == '\r') BtnLogin_Click(s, e); };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Please enter username and password.";
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Signing in...";

            var (success, message, user) = AuthService.Instance.Login(txtUsername.Text.Trim(), txtPassword.Text);

            if (success)
            {
                lblStatus.ForeColor = UIHelper.SuccessColor;
                lblStatus.Text = "Login successful!";
                var dashboard = new MainDashboard();
                dashboard.Show();
                Hide();
            }
            else
            {
                _failedAttempts++;
                lblStatus.ForeColor = UIHelper.DangerColor;
                lblStatus.Text = message;
                btnLogin.Enabled = true;
                btnLogin.Text = "SIGN IN";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            using var regForm = new RegisterForm();
            if (regForm.ShowDialog() == DialogResult.OK)
            {
                lblStatus.ForeColor = UIHelper.SuccessColor;
                lblStatus.Text = "Registration successful! Please log in.";
                txtUsername.Text = regForm.RegisteredUsername;
                txtPassword.Focus();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw rounded card shadow effect
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        }
    }

    public class RegisterForm : Form
    {
        public string RegisteredUsername { get; private set; } = "";
        private TextBox txtUser = null!, txtEmail = null!, txtPass = null!, txtConfirm = null!;
        private Label lblStatus = null!;

        public RegisterForm()
        {
            Text = "Game & Loan";
            Size = new Size(420, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = UIHelper.CardBg;
            ForeColor = UIHelper.TextPrimary;

            var lblTitle = new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 20, 370, 40)
            };

            string[] labels = { "USERNAME", "EMAIL", "PASSWORD", "CONFIRM PASSWORD" };
            int y = 75;
            var inputs = new TextBox[4];

            for (int i = 0; i < 4; i++)
            {
                var lbl = new Label
                {
                    Text = labels[i],
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    ForeColor = UIHelper.TextSecondary,
                    Bounds = new Rectangle(20, y, 200, 20)
                };
                var box = new Panel { Bounds = new Rectangle(20, y + 22, 370, 38), BackColor = UIHelper.AccentColor };
                var tb = new TextBox
                {
                    BorderStyle = BorderStyle.None,
                    Font = new Font("Segoe UI", 10.5f),
                    ForeColor = UIHelper.TextPrimary,
                    BackColor = UIHelper.AccentColor,
                    Bounds = new Rectangle(10, 8, 350, 24)
                };
                if (i >= 2) tb.PasswordChar = '●';
                box.Controls.Add(tb);
                inputs[i] = tb;
                Controls.AddRange(new Control[] { lbl, box });
                y += 72;
            }

            txtUser = inputs[0]; txtEmail = inputs[1];
            txtPass = inputs[2]; txtConfirm = inputs[3];
            txtUser.PlaceholderText = "Choose a username";
            txtEmail.PlaceholderText = "your@email.com";
            txtPass.PlaceholderText = "Password (min 6 chars)";
            txtConfirm.PlaceholderText = "Confirm password";

            lblStatus = new Label
            {
                Bounds = new Rectangle(20, y, 370, 22),
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.DangerColor
            };

            var btnCreate = new Button
            {
                Text = "CREATE ACCOUNT",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = UIHelper.HighlightColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Bounds = new Rectangle(20, y + 28, 370, 44),
                Cursor = Cursors.Hand
            };
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Click += (s, e) => DoRegister();

            Controls.AddRange(new Control[] { lblTitle, lblStatus, btnCreate });
        }

        private void DoRegister()
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                lblStatus.Text = "All fields are required."; return;
            }
            if (txtPass.Text != txtConfirm.Text)
            {
                lblStatus.Text = "Passwords do not match."; return;
            }
            if (txtPass.Text.Length < 6)
            {
                lblStatus.Text = "Password must be at least 6 characters."; return;
            }

            var (success, message) = AuthService.Instance.Register(txtUser.Text.Trim(), txtPass.Text, txtEmail.Text.Trim());
            if (success)
            {
                RegisteredUsername = txtUser.Text.Trim();
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblStatus.ForeColor = UIHelper.DangerColor;
                lblStatus.Text = message;
            }
        }
    }
}
