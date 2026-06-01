using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Models;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    public class LeaderboardForm : UserControl
    {
        private DataGridView _dgv = null!;
        private ComboBox _cboGame = null!;
        private Label _lblYourRank = null!;

        public LeaderboardForm()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.PrimaryBg;
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BuildUI();
            LoadLeaderboard();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "🏆 Global Leaderboard",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 5)
            };

            var toolRow = new Panel { Bounds = new Rectangle(0, 50, 800, 44), BackColor = Color.Transparent };

            var lblFilter = new Label
            {
                Text = "Game:",
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(0, 10, 55, 24),
                BackColor = Color.Transparent
            };

            _cboGame = new ComboBox
            {
                Bounds = new Rectangle(60, 8, 160, 30),
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextPrimary,
                Font = new Font("Segoe UI", 10f),
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cboGame.Items.AddRange(new object[] { "All", "Quiz", "Memory Matrix", "Word Scramble", "Typing Speed", "Color Reaction" });
            _cboGame.SelectedIndex = 0;
            _cboGame.SelectedIndexChanged += (s, e) => LoadLeaderboard();

            var btnRefresh = new Button
            {
                Text = "↺ Refresh",
                Bounds = new Rectangle(235, 8, 100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadLeaderboard();

            _lblYourRank = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UIHelper.HighlightColor,
                Bounds = new Rectangle(350, 10, 350, 26),
                BackColor = Color.Transparent
            };

            toolRow.Controls.AddRange(new Control[] { lblFilter, _cboGame, btnRefresh, _lblYourRank });

            // Grid
            _dgv = new DataGridView
            {
                Bounds = new Rectangle(0, 102, Width - 10, Height - 110),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            UIHelper.StyleDataGridView(_dgv);

            Controls.AddRange(new Control[] { lblTitle, toolRow, _dgv });
        }

        private void LoadLeaderboard()
        {
            string game = _cboGame.SelectedItem?.ToString() ?? "All";
            var dt = LeaderboardService.Instance.GetLeaderboard(game, 50);

            // Custom grid to show medals
            _dgv.DataSource = dt;

            // Color top 3 rows
            for (int i = 0; i < Math.Min(3, _dgv.Rows.Count); i++)
            {
                Color medalColor = i switch
                {
                    0 => Color.FromArgb(255, 215, 0),   // Gold
                    1 => Color.FromArgb(192, 192, 192), // Silver
                    2 => Color.FromArgb(205, 127, 50),  // Bronze
                    _ => UIHelper.TextPrimary
                };
                _dgv.Rows[i].DefaultCellStyle.ForeColor = medalColor;
                _dgv.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            }

            // Highlight current user
            string currentUser = User.CurrentUser?.Username ?? "";
            foreach (DataGridViewRow row in _dgv.Rows)
            {
                if (row.Cells["Username"]?.Value?.ToString() == currentUser)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(40, 233, 69, 96);
                    break;
                }
            }

            // Your rank
            int rank = LeaderboardService.Instance.GetUserRank(User.CurrentUser?.UserID ?? 0, game);
            _lblYourRank.Text = rank > 0 ? $"Your Rank: #{rank}" : "Your Rank: Unranked";
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_dgv != null) _dgv.Size = new Size(Width - 10, Height - 110);
        }
    }
}
