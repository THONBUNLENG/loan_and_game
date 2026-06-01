using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GameHubPro.Controls;
using GameHubPro.Helpers;
using GameHubPro.Models;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    public class MainDashboard : Form
    {
        private SidebarControl sidebar = null!;
        private Panel contentArea = null!;
        private Label lblPageTitle = null!;
        private Label lblDateTime = null!;
        private System.Windows.Forms.Timer clockTimer = null!;

        public MainDashboard()
        {
            InitializeComponent();
            LoadDashboardHome();
        }

        private void InitializeComponent()
        {
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            Text = $"Games & Loan - {User.CurrentUser?.Username}";
            Size = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 650);
            BackColor = UIHelper.PrimaryBg;

            // Sidebar
            sidebar = new SidebarControl();
            sidebar.MenuItemClicked += OnMenuItemClicked;

            // Top header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = UIHelper.SecondaryBg
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd yyyy  |  HH:mm:ss"),
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            lblDateTime.Location = new Point(header.Width - lblDateTime.Width - 20, 22);
            lblDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            var userBtn = new Button
            {
                Text = $"👤 {User.CurrentUser?.Username}",
                Font = new Font("Segoe UI", 9f),
                BackColor = UIHelper.AccentColor,
                ForeColor = UIHelper.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            userBtn.FlatAppearance.BorderSize = 0;
            userBtn.Location = new Point(header.Width - 160, 13);
            userBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            var notifBtn = new Button
            {
                Text = "🔔",
                Font = new Font("Segoe UI", 14f),
                BackColor = Color.Transparent,
                ForeColor = UIHelper.TextSecondary,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            notifBtn.FlatAppearance.BorderSize = 0;
            notifBtn.Location = new Point(header.Width - 310, 10);
            notifBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Bottom border line on header
            header.Paint += (s, e) =>
            {
                using var pen = new Pen(UIHelper.BorderColor, 1);
                e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            header.Controls.AddRange(new Control[] { lblPageTitle, lblDateTime, userBtn, notifBtn });

            // Content area
            contentArea = new Panel
            {
                BackColor = UIHelper.PrimaryBg,
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoScroll = true
            };

            // Main layout
            var mainRight = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.PrimaryBg };
            mainRight.Controls.Add(contentArea);
            mainRight.Controls.Add(header);

            Controls.Add(mainRight);
            Controls.Add(sidebar);

            // Clock timer
            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
                lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd yyyy  |  HH:mm:ss");
            clockTimer.Start();

            FormClosed += (s, e) => { clockTimer.Stop(); Application.Exit(); };
        }

        private void OnMenuItemClicked(string key)
        {
            contentArea.Controls.Clear();
            contentArea.AutoScroll = false;

            switch (key)
            {
                case "dashboard":
                    lblPageTitle.Text = "Dashboard";
                    LoadDashboardHome();
                    break;
                case "memory":
                    lblPageTitle.Text = "Memory Matrix";
                    LoadGamePanel(new GameMemoryMatrix());
                    break;
                case "quiz":
                    lblPageTitle.Text = "Knowledge Quiz";
                    LoadGamePanel(new GameKnowledgeQuiz());
                    break;
                case "scramble":
                    lblPageTitle.Text = "Word Scramble";
                    LoadGamePanel(new GameWordScramble());
                    break;
                case "typing":
                    lblPageTitle.Text = "Typing Speed Blitz";
                    LoadGamePanel(new GameTypingSpeed());
                    break;
                case "reaction":
                    lblPageTitle.Text = "Color Reaction Challenge";
                    LoadGamePanel(new GameColorReaction());
                    break;
                case "loans":
                    lblPageTitle.Text = "Loan Manager";
                    LoadGamePanel(new LoanDashboard());
                    break;
                case "leaderboard":
                    lblPageTitle.Text = "Leaderboard";
                    LoadGamePanel(new LeaderboardForm());
                    break;
                case "settings":
                    lblPageTitle.Text = "Settings";
                    LoadSettingsPanel();
                    break;
                case "logout":
                    if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        AuthService.Instance.Logout();
                        clockTimer.Stop();
                        new LoginForm().Show();
                        Close();
                    }
                    else
                    {
                        sidebar.SelectedIndex = 0;
                    }
                    break;
            }
        }

        private void LoadGamePanel(Control control)
        {
            control.Dock = DockStyle.Fill;
            contentArea.Controls.Add(control);
        }

        private void LoadDashboardHome()
        {
            contentArea.AutoScroll = true;
            var user = User.CurrentUser;

            // Welcome card
            var welcomeCard = new RoundedPanel
            {
                Bounds = new Rectangle(0, 0, contentArea.Width - 40, 100),
                BackColor = UIHelper.AccentColor,
                CornerRadius = 12,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            welcomeCard.Paint += (s, e) =>
            {
                UIHelper.DrawGradientBackground(e.Graphics, welcomeCard.ClientRectangle,
                    UIHelper.AccentColor, UIHelper.HighlightColor);

                using var font1 = new Font("Segoe UI", 18f, FontStyle.Bold);
                using var font2 = new Font("Segoe UI", 11f);
                using var brush = new SolidBrush(Color.White);
                TextRenderer.DrawText(e.Graphics, $"Welcome back, {user?.Username}! 👋", font1, new Point(20, 20), Color.White);
                e.Graphics.DrawString($"Last login: {user?.LastLogin?.ToString("ddd, MMM dd yyyy") ?? "First time!"}", font2, brush, 20, 58);
            };

            // Stats row
            DataTable stats = new DataTable();
            try { stats = LeaderboardService.Instance.GetUserStats(user?.UserID ?? 0); } catch { }

            int gamesPlayed = 0, bestQuiz = 0, activeLoans = 0;
            if (stats.Rows.Count > 0)
            {
                var row = stats.Rows[0];
                gamesPlayed = Convert.ToInt32(row["TotalGamesPlayed"]);
                bestQuiz = Convert.ToInt32(row["BestQuizScore"]);
                activeLoans = Convert.ToInt32(row["ActiveLoans"]);
            }

            var card1 = new StatCardControl { Location = new Point(0, 120), Title = "Games Played", Value = gamesPlayed.ToString(), Icon = "🎮", AccentColor = UIHelper.HighlightColor };
            var card2 = new StatCardControl { Location = new Point(230, 120), Title = "Best Quiz Score", Value = bestQuiz.ToString(), Icon = "❓", AccentColor = UIHelper.SuccessColor };
            var card3 = new StatCardControl { Location = new Point(460, 120), Title = "Active Loans", Value = activeLoans.ToString(), Icon = "💰", AccentColor = UIHelper.WarningColor };
            var card4 = new StatCardControl { Location = new Point(690, 120), Title = "Your Rank", Value = "#--", Icon = "🏆", AccentColor = Color.FromArgb(155, 89, 182) };

            // Quick game cards
            var gamesLabel = new Label
            {
                Text = "Quick Play",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Location = new Point(0, 255),
                AutoSize = true
            };

            var games = new[]
            {
                ("🧠", "Memory Matrix", "Test your memory!", UIHelper.HighlightColor, "memory"),
                ("❓", "Knowledge Quiz", "Test your knowledge!", UIHelper.SuccessColor, "quiz"),
                ("🔤", "Word Scramble", "Unscramble words!", UIHelper.WarningColor, "scramble"),
                ("⌨", "Typing Speed", "How fast can you type?", Color.FromArgb(52,152,219), "typing"),
                ("🎨", "Color Reaction", "Test your reflexes!", Color.FromArgb(155,89,182), "reaction"),
            };

            int gx = 0;
            foreach (var (icon, name, desc, color, key) in games)
            {
                string k = key;
                var gc = new RoundedPanel
                {
                    Bounds = new Rectangle(gx, 285, 180, 140),
                    BackColor = UIHelper.CardBg,
                    CornerRadius = 10,
                    Cursor = Cursors.Hand
                };
                gc.Paint += (s, e) =>
                {
                    UIHelper.DrawGradientBackground(e.Graphics, gc.ClientRectangle, UIHelper.CardBg,
                        Color.FromArgb(color.R / 3, color.G / 3, color.B / 3));
                    using var b = new SolidBrush(color);
                    using var iconFont = new Font("Segoe UI", 28f);
                    TextRenderer.DrawText(e.Graphics, icon, iconFont, new Point(60, 12), color);
                    using var b2 = new SolidBrush(UIHelper.TextPrimary);
                    using var nf = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    e.Graphics.DrawString(name, nf, b2, 10, 70);
                    using var b3 = new SolidBrush(UIHelper.TextSecondary);
                    using var df = new Font("Segoe UI", 8f);
                    e.Graphics.DrawString(desc, df, b3, 10, 92);
                };
                gc.Click += (s, e) => { sidebar.SelectedIndex = Array.FindIndex(games, g => g.Item5 == k); OnMenuItemClicked(k); };

                contentArea.Controls.Add(gc);
                gx += 195;
            }

            contentArea.Controls.AddRange(new Control[]
            {
                welcomeCard, card1, card2, card3, card4, gamesLabel
            });
        }

        private void LoadSettingsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.PrimaryBg };

            var card = new RoundedPanel
            {
                Bounds = new Rectangle(0, 0, 500, 300),
                BackColor = UIHelper.CardBg,
                CornerRadius = 12
            };

            var lblTitle = new Label
            {
                Text = "Account Settings",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 20, 460, 35)
            };

            var lblUser = new Label
            {
                Text = $"Username: {User.CurrentUser?.Username}",
                Font = new Font("Segoe UI", 11f),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 70, 460, 28)
            };

            var lblEmail = new Label
            {
                Text = $"Email: {User.CurrentUser?.Email}",
                Font = new Font("Segoe UI", 11f),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 105, 460, 28)
            };

            var lblRole = new Label
            {
                Text = $"Role: {User.CurrentUser?.Role}",
                Font = new Font("Segoe UI", 11f),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 140, 460, 28)
            };

            var lblVersion = new Label
            {
                Text = "Group Assignment",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(20, 240, 460, 24)
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblUser, lblEmail, lblRole, lblVersion });
            panel.Controls.Add(card);
            contentArea.Controls.Add(panel);
        }
    }
}
