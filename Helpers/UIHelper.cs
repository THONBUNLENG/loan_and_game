using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GameHubPro.Helpers
{
    public static class UIHelper
    {
        // Color Palette
        public static readonly Color PrimaryBg = Color.FromArgb(26, 26, 46);
        public static readonly Color SecondaryBg = Color.FromArgb(22, 33, 62);
        public static readonly Color AccentColor = Color.FromArgb(15, 52, 96);
        public static readonly Color HighlightColor = Color.FromArgb(233, 69, 96);
        public static readonly Color TextPrimary = Color.FromArgb(240, 240, 240);
        public static readonly Color TextSecondary = Color.FromArgb(160, 160, 180);
        public static readonly Color SuccessColor = Color.FromArgb(39, 174, 96);
        public static readonly Color DangerColor = Color.FromArgb(231, 76, 60);
        public static readonly Color WarningColor = Color.FromArgb(243, 156, 18);
        public static readonly Color CardBg = Color.FromArgb(30, 35, 60);
        public static readonly Color SidebarBg = Color.FromArgb(15, 20, 40);
        public static readonly Color BorderColor = Color.FromArgb(50, 60, 90);

        // Fonts
        public static Font TitleFont => new Font("Segoe UI", 18f, FontStyle.Bold);
        public static Font HeaderFont => new Font("Segoe UI", 13f, FontStyle.Bold);
        public static Font NormalFont => new Font("Segoe UI", 10f, FontStyle.Regular);
        public static Font SmallFont => new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static Font MonoFont => new Font("Consolas", 11f, FontStyle.Regular);

        public static void ApplyDarkTheme(Control control)
        {
            control.BackColor = PrimaryBg;
            control.ForeColor = TextPrimary;
        }

        public static void StyleButton(Button btn, Color? bgColor = null, Color? fgColor = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bgColor ?? HighlightColor;
            btn.ForeColor = fgColor ?? Color.White;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static void StyleTextBox(TextBox tb)
        {
            tb.BackColor = AccentColor;
            tb.ForeColor = TextPrimary;
            tb.BorderStyle = BorderStyle.None;
            tb.Font = new Font("Segoe UI", 10f);
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = SecondaryBg;
            dgv.ForeColor = TextPrimary;
            dgv.GridColor = BorderColor;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = AccentColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = SecondaryBg;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = HighlightColor;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(25, 30, 55);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawGradientBackground(Graphics g, Rectangle bounds, Color c1, Color c2)
        {
            using var brush = new LinearGradientBrush(bounds, c1, c2, LinearGradientMode.Vertical);
            g.FillRectangle(brush, bounds);
        }

        public static Panel CreateCard(string title, string value, Color accentColor, string icon = "")
        {
            var card = new Panel
            {
                Size = new Size(200, 100),
                BackColor = CardBg,
                Padding = new Padding(15)
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 18f),
                ForeColor = accentColor,
                Location = new Point(10, 10),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Location = new Point(10, 35),
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = SmallFont,
                ForeColor = TextSecondary,
                Location = new Point(10, 70),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { lblIcon, lblValue, lblTitle });
            return card;
        }
    }
}
