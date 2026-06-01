using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Models;

namespace GameHubPro.Controls
{
    public class SidebarControl : UserControl
    {
        private bool _isCollapsed = false;
        private int _selectedIndex = 0;

        public event Action<string>? MenuItemClicked;

        private readonly List<(string Icon, string Label, string Key)> _menuItems = new()
        {
            ("🏠", "Dashboard", "dashboard"),
            ("🧠", "Memory Matrix", "memory"),
            ("❓", "Knowledge Quiz", "quiz"),
            ("🔤", "Word Scramble", "scramble"),
            ("⌨", "Typing Speed", "typing"),
            ("🎨", "Color Reaction", "reaction"),
            ("💰", "Loan Manager", "loans"),
            ("🏆", "Leaderboard", "leaderboard"),
            ("⚙", "Settings", "settings"),
            ("🚪", "Logout", "logout")
        };

        private Panel _toggleBtn = null!;
        private Label _logoLabel = null!;
        private Label _userLabel = null!;
        private List<Panel> _menuPanels = new();

        public int SelectedIndex
        {
            get => _selectedIndex;
            set { _selectedIndex = value; HighlightSelected(); }
        }

        public SidebarControl()
        {
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint, true);
            BackColor = UIHelper.SidebarBg;
            Width = 220;
            Dock = DockStyle.Left;
            BuildUI();
        }

        private void BuildUI()
        {
            // Logo
            _logoLabel = new Label
            {
                Text = "🎮 Games / Loan",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = UIHelper.HighlightColor,
                Bounds = new Rectangle(10, 15, 200, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // User panel
            var userPanel = new Panel
            {
                Bounds = new Rectangle(5, 60, 210, 55),
                BackColor = UIHelper.AccentColor
            };
            _userLabel = new Label
            {
                Text = $"👤  {User.CurrentUser?.Username ?? "User"}",
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            userPanel.Controls.Add(_userLabel);

            // Separator
            var sep = new Panel { Bounds = new Rectangle(10, 120, 200, 1), BackColor = UIHelper.BorderColor };

            // Toggle button
            _toggleBtn = new Panel
            {
                Bounds = new Rectangle(0, Height - 45, Width, 40),
                BackColor = UIHelper.AccentColor,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            var toggleLbl = new Label
            {
                Text = "◀ Collapse",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _toggleBtn.Controls.Add(toggleLbl);
            _toggleBtn.Click += (s, e) => ToggleSidebar();
            toggleLbl.Click += (s, e) => ToggleSidebar();

            Controls.AddRange(new Control[] { _logoLabel, userPanel, sep, _toggleBtn });

            // Menu items
            int y = 130;
            for (int i = 0; i < _menuItems.Count; i++)
            {
                var item = _menuItems[i];
                int idx = i;

                var panel = new Panel
                {
                    Bounds = new Rectangle(0, y, Width, 42),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                    Tag = item.Key
                };

                var icon = new Label
                {
                    Text = item.Icon,
                    Font = new Font("Segoe UI", 14f),
                    ForeColor = UIHelper.TextSecondary,
                    Bounds = new Rectangle(15, 8, 30, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var lbl = new Label
                {
                    Text = item.Label,
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = UIHelper.TextSecondary,
                    Bounds = new Rectangle(50, 10, 160, 24),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                panel.Controls.AddRange(new Control[] { icon, lbl });
                panel.Click += (s, e) => { SelectedIndex = idx; MenuItemClicked?.Invoke(item.Key); };
                icon.Click += (s, e) => { SelectedIndex = idx; MenuItemClicked?.Invoke(item.Key); };
                lbl.Click += (s, e) => { SelectedIndex = idx; MenuItemClicked?.Invoke(item.Key); };

                panel.MouseEnter += (s, e) => { if (idx != _selectedIndex) panel.BackColor = UIHelper.AccentColor; };
                panel.MouseLeave += (s, e) => { if (idx != _selectedIndex) panel.BackColor = Color.Transparent; };

                _menuPanels.Add(panel);
                Controls.Add(panel);
                y += 42;
            }

            HighlightSelected();
        }

        private void HighlightSelected()
        {
            for (int i = 0; i < _menuPanels.Count; i++)
            {
                bool selected = i == _selectedIndex;
                _menuPanels[i].BackColor = selected ? UIHelper.HighlightColor : Color.Transparent;
                foreach (Control c in _menuPanels[i].Controls)
                    c.ForeColor = selected ? Color.White : UIHelper.TextSecondary;
            }
        }

        private void ToggleSidebar()
        {
            _isCollapsed = !_isCollapsed;
            int targetWidth = _isCollapsed ? 60 : 220;
            Width = targetWidth;
            _logoLabel.Text = _isCollapsed ? "🎮" : "🎮 GameHub Pro";

            var toggleLbl = (Label)_toggleBtn.Controls[0];
            toggleLbl.Text = _isCollapsed ? "▶" : "◀ Collapse";

            foreach (var panel in _menuPanels)
            {
                foreach (Control c in panel.Controls)
                {
                    if (c is Label lbl && lbl.Bounds.X > 40)
                        lbl.Visible = !_isCollapsed;
                }
            }

            _userLabel.Visible = !_isCollapsed;
        }

        public void UpdateUsername()
        {
            _userLabel.Text = $"👤  {User.CurrentUser?.Username ?? "User"}";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Right border
            using var pen = new Pen(UIHelper.BorderColor, 1);
            e.Graphics.DrawLine(pen, Width - 1, 0, Width - 1, Height);
        }
    }
}
