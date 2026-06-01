using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GameHubPro.Helpers;

namespace GameHubPro.Controls
{
    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 12;
        private Color _borderColor = UIHelper.BorderColor;
        private bool _showBorder = true;
        private Color _shadowColor = Color.FromArgb(40, 0, 0, 0);

        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public bool ShowBorder
        {
            get => _showBorder;
            set { _showBorder = value; Invalidate(); }
        }

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using var path = UIHelper.CreateRoundedPath(rect, _cornerRadius);
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillPath(brush, path);

            if (_showBorder)
            {
                using var pen = new Pen(_borderColor, 1f);
                e.Graphics.DrawPath(pen, path);
            }

            base.OnPaint(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }
    }

    public class StatCardControl : RoundedPanel
    {
        private string _title = "";
        private string _value = "0";
        private string _icon = "★";
        private Color _accentColor = UIHelper.HighlightColor;

        public string Title { get => _title; set { _title = value; Invalidate(); } }
        public string Value { get => _value; set { _value = value; Invalidate(); } }
        public string Icon { get => _icon; set { _icon = value; Invalidate(); } }
        public Color AccentColor { get => _accentColor; set { _accentColor = value; Invalidate(); } }

        public StatCardControl()
        {
            BackColor = UIHelper.CardBg;
            Size = new Size(210, 110);
            CornerRadius = 12;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Accent bar on left
            using var accentBrush = new SolidBrush(_accentColor);
            g.FillRectangle(accentBrush, new Rectangle(0, 0, 4, Height));

            // Icon
            using var iconFont = new Font("Segoe UI", 20f);
            TextRenderer.DrawText(g, _icon, iconFont, new Point(15, 12), _accentColor);

            // Value
            using var valFont = new Font("Segoe UI", 22f, FontStyle.Bold);
            using var textBrush = new SolidBrush(UIHelper.TextPrimary);
            g.DrawString(_value, valFont, textBrush, new PointF(15, 48));

            // Title
            using var titleFont = new Font("Segoe UI", 9f);
            using var titleBrush = new SolidBrush(UIHelper.TextSecondary);
            g.DrawString(_title, titleFont, titleBrush, new PointF(15, 88));
        }
    }
}
