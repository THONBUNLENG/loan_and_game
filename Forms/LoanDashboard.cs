using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Models;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    public class LoanDashboard : UserControl
    {
        private DataGridView _dgvLoans = null!;
        private ComboBox _cboFilter = null!;
        private TextBox _txtSearch = null!;
        private Panel _statsPanel = null!;
        private DataTable _currentData = new DataTable();

        private Label _lblTotalVal = null!;
        private Label _lblActiveVal = null!;
        private Label _lblPendingVal = null!;
        private Label _lblCollectVal = null!;
        private Label _lblValueVal = null!;

        public LoanDashboard()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.PrimaryBg;
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BuildUI();
            LoadLoans();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "💰 Loan Management",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 5)
            };

            // ── Tool Row ───────────────────────────────────────────────────────
            var toolRow = new Panel { Bounds = new Rectangle(0, 45, 1100, 45), BackColor = Color.Transparent };

            _txtSearch = new TextBox
            {
                PlaceholderText = "🔍  Search borrower...",
                Bounds = new Rectangle(0, 5, 200, 34),
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f)
            };
            _txtSearch.TextChanged += (s, e) => FilterData();

            _cboFilter = new ComboBox
            {
                Bounds = new Rectangle(210, 5, 130, 34),
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextPrimary,
                Font = new Font("Segoe UI", 10f),
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cboFilter.Items.AddRange(new object[] { "All", "Pending", "Approved", "Active", "Paid", "Defaulted" });
            _cboFilter.SelectedIndex = 0;
            _cboFilter.SelectedIndexChanged += (s, e) => LoadLoans();

            var btnAdd = CreateBtn("+ New Loan", UIHelper.SuccessColor, 355);
            var btnBorrower = CreateBtn("👤 Borrowers", UIHelper.AccentColor, 485);
            var btnExport = CreateBtn("📥 Export CSV", UIHelper.WarningColor, 615);
            var btnAnalytics = CreateBtn("📊 Analytics", Color.FromArgb(52, 152, 219), 745);
            var btnRefresh = CreateBtn("↺ Refresh", UIHelper.CardBg, 875);

            btnAdd.Click += (s, e) => { using var f = new AddLoanForm(); if (f.ShowDialog() == DialogResult.OK) LoadLoans(); };
            btnBorrower.Click += (s, e) => { using var f = new BorrowerForm(); f.ShowDialog(); LoadLoans(); };
            btnExport.Click += (s, e) => ExportHelper.ExportToCSV(_currentData, "loans.csv");
            btnAnalytics.Click += (s, e) => ShowAnalyticsWindow();
            btnRefresh.Click += (s, e) => LoadLoans();

            toolRow.Controls.AddRange(new Control[] { _txtSearch, _cboFilter, btnAdd, btnBorrower, btnExport, btnAnalytics, btnRefresh });

            // ── Stat Cards ─────────────────────────────────────────────────────
            _statsPanel = new Panel { Bounds = new Rectangle(0, 98, 1100, 88), BackColor = Color.Transparent };
            BuildStatCards();

            // ── DataGrid ───────────────────────────────────────────────────────
            _dgvLoans = new DataGridView();
            UIHelper.StyleDataGridView(_dgvLoans);
            _dgvLoans.Bounds = new Rectangle(0, 194, Width - 10, Height - 203);
            _dgvLoans.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _dgvLoans.DoubleClick += (s, e) => OpenSelectedLoan();

            // Right-click context menu
            var ctx = new ContextMenuStrip { BackColor = UIHelper.CardBg, ForeColor = UIHelper.TextPrimary };
            ctx.Items.Add("✏  View / Edit Details", null, (s, e) => OpenSelectedLoan());
            ctx.Items.Add("✓  Approve Loan", null, (s, e) => QuickApprove());
            ctx.Items.Add("⚠  Mark as Defaulted", null, (s, e) => QuickDefault());
            ctx.Items.Add(new ToolStripSeparator());
            ctx.Items.Add("🗑  Delete Loan", null, (s, e) => DeleteSelectedLoan());
            _dgvLoans.ContextMenuStrip = ctx;

            Controls.AddRange(new Control[] { lblTitle, toolRow, _statsPanel, _dgvLoans });
        }

        // ── Stat Cards ──────────────────────────────────────────────────────────
        private void BuildStatCards()
        {
            _statsPanel.Controls.Clear();
            _lblTotalVal = AddStatCard(0, "Total Loans", UIHelper.HighlightColor);
            _lblActiveVal = AddStatCard(205, "Active", UIHelper.SuccessColor);
            _lblPendingVal = AddStatCard(410, "Pending", UIHelper.WarningColor);
            _lblCollectVal = AddStatCard(615, "Collected", Color.FromArgb(52, 152, 219));
            _lblValueVal = AddStatCard(820, "Portfolio Value", Color.FromArgb(155, 89, 182));
        }

        private Label AddStatCard(int x, string title, Color accent)
        {
            Color c = accent;
            var card = new Panel { Bounds = new Rectangle(x, 0, 195, 80), BackColor = UIHelper.CardBg };
            card.Paint += (s, e) =>
            {
                using var ab = new SolidBrush(c);
                e.Graphics.FillRectangle(ab, 0, 0, 4, card.Height);
                using var pen = new Pen(UIHelper.BorderColor, 1);
                e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 2, card.Height - 2);
            };
            var lbl = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = accent,
                Bounds = new Rectangle(14, 8, 170, 34),
                BackColor = Color.Transparent
            };
            card.Controls.Add(lbl);
            card.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(14, 46, 170, 22),
                BackColor = Color.Transparent
            });
            _statsPanel.Controls.Add(card);
            return lbl;
        }

        private Button CreateBtn(string text, Color bg, int x) => new Button
        {
            Text = text,
            Bounds = new Rectangle(x, 5, 120, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 }
        };

        // ── Load & Color Grid ───────────────────────────────────────────────────
        private void LoadLoans()
        {
            string filter = _cboFilter.SelectedItem?.ToString() ?? "All";
            _currentData = LoanService.Instance.GetLoansTable(filter);
            _dgvLoans.DataSource = _currentData;

            foreach (DataGridViewRow row in _dgvLoans.Rows)
            {
                string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                switch (status)
                {
                    case "Defaulted":
                        row.DefaultCellStyle.BackColor = Color.FromArgb(80, 20, 20);
                        row.DefaultCellStyle.ForeColor = UIHelper.DangerColor;
                        break;
                    case "Paid":
                        row.DefaultCellStyle.ForeColor = UIHelper.TextSecondary;
                        break;
                    case "Pending":
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(241, 196, 15);
                        break;
                    case "Active":
                        row.DefaultCellStyle.ForeColor = UIHelper.SuccessColor;
                        break;
                    case "Approved":
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(52, 152, 219);
                        break;
                }

                // Highlight high outstanding balance rows
                if (row.Cells["Outstanding"]?.Value != null &&
                    Convert.ToDecimal(row.Cells["Outstanding"].Value) > 10000)
                {
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            }

            UpdateStatCards();
        }

        private void UpdateStatCards()
        {
            try
            {
                var stats = LoanService.Instance.GetLoanSummaryStats();
                if (stats.Rows.Count > 0)
                {
                    var r = stats.Rows[0];
                    if (_lblTotalVal != null) _lblTotalVal.Text = r["TotalLoans"].ToString()!;
                    if (_lblActiveVal != null) _lblActiveVal.Text = r["ActiveLoans"].ToString()!;
                    if (_lblPendingVal != null) _lblPendingVal.Text = r["PendingLoans"].ToString()!;
                    if (_lblCollectVal != null) _lblCollectVal.Text = $"${Convert.ToDecimal(r["TotalCollected"]):N0}";
                    if (_lblValueVal != null) _lblValueVal.Text = $"${Convert.ToDecimal(r["TotalLoanValue"]):N0}";
                }
            }
            catch { }
        }

        private void FilterData()
        {
            string search = _txtSearch.Text.ToLower();
            if (_dgvLoans.DataSource is not DataTable dt) return;
            dt.DefaultView.RowFilter = string.IsNullOrWhiteSpace(search)
                ? ""
                : $"Borrower LIKE '%{search}%'";
        }

        private void OpenSelectedLoan()
        {
            if (_dgvLoans.SelectedRows.Count == 0) return;
            var row = _dgvLoans.SelectedRows[0];
            int loanID = Convert.ToInt32(row.Cells["LoanID"].Value);
            decimal outstanding = Convert.ToDecimal(row.Cells["Outstanding"].Value);
            decimal loanAmount = Convert.ToDecimal(row.Cells["LoanAmount"].Value);
            decimal interestRate = Convert.ToDecimal(row.Cells["InterestRate"].Value);
            int termMonths = Convert.ToInt32(row.Cells["TermMonths"].Value);
            string borrower = row.Cells["Borrower"].Value?.ToString() ?? "";
            string status = row.Cells["Status"].Value?.ToString() ?? "";
            using var dlg = new LoanDetailForm(loanID, outstanding, loanAmount, interestRate, termMonths, borrower, status);
            if (dlg.ShowDialog() == DialogResult.OK) LoadLoans();
        }

        private void QuickApprove()
        {
            if (_dgvLoans.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(_dgvLoans.SelectedRows[0].Cells["LoanID"].Value);
            if (MessageBox.Show("Approve and activate this loan?", "Confirm Approval",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoanService.Instance.UpdateLoanStatus(id, LoanStatus.Active, User.CurrentUser?.Username ?? "admin");
                LoadLoans();
            }
        }

        private void QuickDefault()
        {
            if (_dgvLoans.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(_dgvLoans.SelectedRows[0].Cells["LoanID"].Value);
            if (MessageBox.Show("Mark this loan as Defaulted?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                LoanService.Instance.UpdateLoanStatus(id, LoanStatus.Defaulted, User.CurrentUser?.Username ?? "admin");
                LoadLoans();
            }
        }

        private void DeleteSelectedLoan()
        {
            if (_dgvLoans.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(_dgvLoans.SelectedRows[0].Cells["LoanID"].Value);
            string borrower = _dgvLoans.SelectedRows[0].Cells["Borrower"].Value?.ToString() ?? $"#{id}";
            if (MessageBox.Show($"Permanently delete loan for \"{borrower}\"?\nThis cannot be undone.",
                    "Delete Loan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { LoanService.Instance.DeleteLoan(id); LoadLoans(); }
                catch (Exception ex) { MessageBox.Show($"Could not delete: {ex.Message}", "Error"); }
            }
        }

        // ── Analytics — pure GDI+ donut + bar, zero NuGet ──────────────────────
        private void ShowAnalyticsWindow()
        {
            var win = new Form
            {
                Text = "📊 Loan Analytics",
                Size = new Size(580, 480),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextPrimary,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            string[] statuses = { "Pending", "Approved", "Active", "Paid", "Defaulted" };
            Color[] colors = {
                UIHelper.WarningColor,
                Color.FromArgb(52, 152, 219),
                UIHelper.SuccessColor,
                Color.FromArgb(39, 174, 96),
                UIHelper.DangerColor
            };
            int[] counts = new int[statuses.Length];
            int total = 0;
            for (int i = 0; i < statuses.Length; i++)
            {
                try { counts[i] = LoanService.Instance.GetLoansTable(statuses[i]).Rows.Count; } catch { }
                total += counts[i];
            }

            // Summary stats
            decimal totalValue = 0, totalCollected = 0;
            try
            {
                var st = LoanService.Instance.GetLoanSummaryStats();
                if (st.Rows.Count > 0)
                {
                    totalValue = Convert.ToDecimal(st.Rows[0]["TotalLoanValue"]);
                    totalCollected = Convert.ToDecimal(st.Rows[0]["TotalCollected"]);
                }
            }
            catch { }

            var lblHeader = new Label
            {
                Text = "Loan Portfolio Analytics",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 12, 520, 30),
                BackColor = Color.Transparent
            };

            // Donut chart panel
            var chartPanel = new Panel { Bounds = new Rectangle(20, 50, 250, 250), BackColor = Color.Transparent };
            chartPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (total == 0)
                {
                    using var nb = new SolidBrush(UIHelper.TextSecondary);
                    g.DrawString("No loan data", new Font("Segoe UI", 11f), nb, 60, 110);
                    return;
                }
                float angle = -90f;
                for (int i = 0; i < statuses.Length; i++)
                {
                    if (counts[i] == 0) continue;
                    float sweep = 360f * counts[i] / total;
                    using var b = new SolidBrush(colors[i]);
                    g.FillPie(b, 5, 5, 240, 240, angle, sweep);
                    angle += sweep;
                }
                // Donut hole
                using var hb = new SolidBrush(UIHelper.CardBg);
                g.FillEllipse(hb, 60, 60, 130, 130);
                // Center text
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var tf = new Font("Segoe UI", 16f, FontStyle.Bold);
                using var tb = new SolidBrush(UIHelper.TextPrimary);
                g.DrawString(total.ToString(), tf, tb, new RectangleF(60, 60, 130, 70), sf);
                using var tf2 = new Font("Segoe UI", 8f);
                using var tb2 = new SolidBrush(UIHelper.TextSecondary);
                g.DrawString("Total Loans", tf2, tb2, new RectangleF(60, 115, 130, 50), sf);
            };

            // Legend panel
            var legendPanel = new Panel { Bounds = new Rectangle(280, 55, 270, 240), BackColor = Color.Transparent };
            legendPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int ly = 0;
                for (int i = 0; i < statuses.Length; i++)
                {
                    using var cb = new SolidBrush(colors[i]);
                    g.FillRectangle(cb, 0, ly + 4, 14, 14);
                    float pct = total > 0 ? counts[i] * 100f / total : 0;
                    using var tb = new SolidBrush(UIHelper.TextPrimary);
                    using var lf = new Font("Segoe UI", 10f);
                    g.DrawString($"{statuses[i]}: {counts[i]}  ({pct:N0}%)", lf, tb, 22, ly);
                    ly += 36;
                }
            };

            // Summary value cards
            var summaryPanel = new Panel { Bounds = new Rectangle(20, 310, 530, 70), BackColor = Color.Transparent };
            summaryPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Portfolio Value card
                using var b1 = new SolidBrush(UIHelper.CardBg);
                g.FillRectangle(b1, 0, 0, 160, 60);
                using var ab1 = new SolidBrush(Color.FromArgb(155, 89, 182));
                g.FillRectangle(ab1, 0, 0, 4, 60);
                using var tf = new Font("Segoe UI", 13f, FontStyle.Bold);
                using var tb = new SolidBrush(Color.FromArgb(155, 89, 182));
                g.DrawString($"${totalValue:N0}", tf, tb, 12, 8);
                using var sf = new Font("Segoe UI", 8f);
                using var sb = new SolidBrush(UIHelper.TextSecondary);
                g.DrawString("Portfolio Value", sf, sb, 12, 36);

                // Collected card
                using var b2 = new SolidBrush(UIHelper.CardBg);
                g.FillRectangle(b2, 180, 0, 160, 60);
                using var ab2 = new SolidBrush(UIHelper.SuccessColor);
                g.FillRectangle(ab2, 180, 0, 4, 60);
                using var tf2 = new Font("Segoe UI", 13f, FontStyle.Bold);
                using var tb2 = new SolidBrush(UIHelper.SuccessColor);
                g.DrawString($"${totalCollected:N0}", tf2, tb2, 192, 8);
                using var sf2 = new Font("Segoe UI", 8f);
                using var sb2 = new SolidBrush(UIHelper.TextSecondary);
                g.DrawString("Total Collected", sf2, sb2, 192, 36);

                // Recovery rate card
                decimal rate = totalValue > 0 ? totalCollected / totalValue * 100 : 0;
                using var b3 = new SolidBrush(UIHelper.CardBg);
                g.FillRectangle(b3, 360, 0, 160, 60);
                using var ab3 = new SolidBrush(UIHelper.HighlightColor);
                g.FillRectangle(ab3, 360, 0, 4, 60);
                using var tf3 = new Font("Segoe UI", 13f, FontStyle.Bold);
                using var tb3 = new SolidBrush(UIHelper.HighlightColor);
                g.DrawString($"{rate:N1}%", tf3, tb3, 372, 8);
                using var sf3 = new Font("Segoe UI", 8f);
                using var sb3 = new SolidBrush(UIHelper.TextSecondary);
                g.DrawString("Recovery Rate", sf3, sb3, 372, 36);
            };

            // Stacked progress bar
            var barPanel = new Panel { Bounds = new Rectangle(20, 390, 530, 40), BackColor = Color.Transparent };
            barPanel.Paint += (s, e) =>
            {
                if (total == 0) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int bx = 0;
                for (int i = 0; i < statuses.Length; i++)
                {
                    if (counts[i] == 0) continue;
                    int segW = (int)(530 * counts[i] / (float)total);
                    using var b = new SolidBrush(colors[i]);
                    g.FillRectangle(b, bx, 0, segW, 22);
                    if (segW > 30)
                    {
                        using var wb = new SolidBrush(Color.White);
                        using var wf = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                        g.DrawString(counts[i].ToString(), wf, wb, bx + 4, 5);
                    }
                    bx += segW;
                }
                using var lb = new SolidBrush(UIHelper.TextSecondary);
                using var lf = new Font("Segoe UI", 8f);
                g.DrawString("Status distribution", lf, lb, 0, 28);
            };

            win.Controls.AddRange(new Control[] { lblHeader, chartPanel, legendPanel, summaryPanel, barPanel });
            win.ShowDialog(this);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_dgvLoans != null)
                _dgvLoans.Size = new Size(Width - 10, Height - 203);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  Loan Detail Form — full upgrade
    // ═══════════════════════════════════════════════════════════════════════════
    public class LoanDetailForm : Form
    {
        private readonly int _loanID;
        private readonly decimal _outstanding;
        private readonly decimal _loanAmount;
        private readonly decimal _interestRate;
        private readonly int _termMonths;
        private readonly string _borrower;
        private readonly string _status;

        public LoanDetailForm(int loanID, decimal outstanding, decimal loanAmount,
            decimal interestRate, int termMonths, string borrower, string status)
        {
            _loanID = loanID;
            _outstanding = outstanding;
            _loanAmount = loanAmount;
            _interestRate = interestRate;
            _termMonths = termMonths;
            _borrower = borrower;
            _status = status;

            Text = $"Loan #{loanID} — {borrower}";
            Size = new Size(660, 600);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UIHelper.CardBg;
            ForeColor = UIHelper.TextPrimary;
            BuildUI();
        }

        private void BuildUI()
        {
            // ── Gradient header ────────────────────────────────────────────────
            var headerPanel = new Panel { Bounds = new Rectangle(0, 0, 660, 76), BackColor = UIHelper.AccentColor };
            headerPanel.Paint += (s, e) =>
                UIHelper.DrawGradientBackground(e.Graphics, headerPanel.ClientRectangle,
                    UIHelper.AccentColor, UIHelper.PrimaryBg);

            Color statusColor = _status switch
            {
                "Active" => UIHelper.SuccessColor,
                "Approved" => Color.FromArgb(52, 152, 219),
                "Defaulted" => UIHelper.DangerColor,
                "Paid" => Color.FromArgb(39, 174, 96),
                _ => UIHelper.WarningColor
            };

            var lblTitle = new Label
            {
                Text = $"Loan #{_loanID}  —  {_borrower}",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(16, 8, 500, 30),
                BackColor = Color.Transparent
            };
            var lblStatusBadge = new Label
            {
                Text = $"● {_status}",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = statusColor,
                Bounds = new Rectangle(16, 42, 200, 22),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.AddRange(new Control[] { lblTitle, lblStatusBadge });

            // ── Loan info cards row ────────────────────────────────────────────
            decimal totalPayable = _loanAmount * (1 + _interestRate / 100m);
            decimal monthlyEst = _termMonths > 0 ? totalPayable / _termMonths : 0;
            decimal progress = totalPayable > 0
                ? Math.Min(100, (_loanAmount - _outstanding) / totalPayable * 100)
                : 0;

            var infoPanel = new Panel { Bounds = new Rectangle(10, 84, 630, 80), BackColor = Color.Transparent };
            infoPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                DrawInfoCard(g, 0, "Loan Amount", $"${_loanAmount:N2}", UIHelper.TextPrimary);
                DrawInfoCard(g, 130, "Interest Rate", $"{_interestRate:N1}%", UIHelper.WarningColor);
                DrawInfoCard(g, 260, "Total Payable", $"${totalPayable:N2}", UIHelper.HighlightColor);
                DrawInfoCard(g, 390, "Outstanding", $"${_outstanding:N2}", _outstanding > 0 ? UIHelper.DangerColor : UIHelper.SuccessColor);
                DrawInfoCard(g, 520, "Est. Monthly", $"${monthlyEst:N2}", Color.FromArgb(52, 152, 219));
            };

            // ── Repayment progress bar ─────────────────────────────────────────
            var progressPanel = new Panel { Bounds = new Rectangle(10, 172, 630, 42), BackColor = Color.Transparent };
            progressPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var bgb = new SolidBrush(UIHelper.PrimaryBg);
                g.FillRectangle(bgb, 0, 16, 630, 14);
                int fillW = (int)(630 * progress / 100);
                if (fillW > 0)
                {
                    using var fb = new SolidBrush(UIHelper.SuccessColor);
                    g.FillRectangle(fb, 0, 16, fillW, 14);
                }
                using var tb = new SolidBrush(UIHelper.TextSecondary);
                using var tf = new Font("Segoe UI", 8f);
                g.DrawString($"Repayment Progress: {progress:N1}%", tf, tb, 0, 0);
            };

            // ── Payment history ────────────────────────────────────────────────
            var lblPayments = new Label
            {
                Text = "Payment History",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(10, 222, 300, 25)
            };
            var dgv = new DataGridView { Bounds = new Rectangle(10, 250, 630, 160) };
            UIHelper.StyleDataGridView(dgv);
            try { dgv.DataSource = LoanService.Instance.GetPayments(_loanID); } catch { }

            // ── Record payment section ─────────────────────────────────────────
            var lblRecord = new Label
            {
                Text = "Record New Payment",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(10, 420, 300, 25)
            };

            var amtBox = CreateField("Amount ($)", 10, 448, 180);
            var noteBox = CreateField("Notes", 200, 448, 360);
            var txtAmt = (TextBox)((Panel)amtBox.Controls[1]).Controls[0];
            var txtNotes = (TextBox)((Panel)noteBox.Controls[1]).Controls[0];

            var btnRecord = new Button
            {
                Text = "✓ Record Payment",
                Bounds = new Rectangle(10, 504, 170, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.SuccessColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRecord.FlatAppearance.BorderSize = 0;
            btnRecord.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtAmt.Text, out decimal amt) || amt <= 0)
                { MessageBox.Show("Enter a valid payment amount.", "Validation"); return; }

                if (amt > _outstanding)
                { MessageBox.Show($"Payment ${amt:N2} exceeds outstanding balance ${_outstanding:N2}.", "Overpayment"); return; }

                if (MessageBox.Show($"Confirm recording payment of ${amt:N2}?", "Confirm Payment",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                LoanService.Instance.AddPayment(new Payment
                {
                    LoanID = _loanID,
                    AmountPaid = amt,
                    PaymentDate = DateTime.Today,
                    RemainingBalance = Math.Max(0, _outstanding - amt),
                    Notes = txtNotes.Text
                });

                if (_outstanding - amt <= 0)
                {
                    LoanService.Instance.UpdateLoanStatus(_loanID, LoanStatus.Paid,
                        User.CurrentUser?.Username ?? "system");
                    MessageBox.Show("🎉 Loan fully settled! Status updated to Paid.", "Loan Cleared",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    decimal remaining = _outstanding - amt;
                    MessageBox.Show($"Payment recorded!\nRemaining balance: ${remaining:N2}", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            // ── Action buttons ─────────────────────────────────────────────────
            var btnApprove = new Button
            {
                Text = "✓ Approve",
                Bounds = new Rectangle(190, 504, 120, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.SuccessColor,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += (s, e) =>
            {
                if (MessageBox.Show("Approve and activate this loan?", "Confirm Approval",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    LoanService.Instance.UpdateLoanStatus(_loanID, LoanStatus.Active,
                        User.CurrentUser?.Username ?? "admin");
                    MessageBox.Show("Loan approved and activated!", "Approved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            var btnDefault = new Button
            {
                Text = "⚠ Default",
                Bounds = new Rectangle(320, 504, 120, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.DangerColor,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDefault.FlatAppearance.BorderSize = 0;
            btnDefault.Click += (s, e) =>
            {
                if (MessageBox.Show("Mark as Defaulted? This cannot be easily undone.",
                        "Confirm Default", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    LoanService.Instance.UpdateLoanStatus(_loanID, LoanStatus.Defaulted,
                        User.CurrentUser?.Username ?? "admin");
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            var btnClose = new Button
            {
                Text = "Close",
                Bounds = new Rectangle(520, 504, 120, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextSecondary,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatAppearance.BorderColor = UIHelper.BorderColor;
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                headerPanel, infoPanel, progressPanel,
                lblPayments, dgv,
                lblRecord, amtBox, noteBox, btnRecord,
                btnApprove, btnDefault, btnClose
            });
        }

        private void DrawInfoCard(Graphics g, int x, string label, string value, Color valueColor)
        {
            using var bgb = new SolidBrush(UIHelper.PrimaryBg);
            g.FillRectangle(bgb, x, 0, 120, 72);
            using var vf = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var vb = new SolidBrush(valueColor);
            g.DrawString(value, vf, vb, x + 6, 8);
            using var lf = new Font("Segoe UI", 8f);
            using var lb = new SolidBrush(UIHelper.TextSecondary);
            g.DrawString(label, lf, lb, x + 6, 42);
        }

        private Panel CreateField(string label, int x, int y, int w)
        {
            var p = new Panel { Bounds = new Rectangle(x, y, w, 48), BackColor = Color.Transparent };
            p.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(0, 0, w, 18),
                BackColor = Color.Transparent
            });
            var box = new Panel { Bounds = new Rectangle(0, 20, w, 28), BackColor = UIHelper.AccentColor };
            box.Controls.Add(new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = UIHelper.TextPrimary,
                BackColor = UIHelper.AccentColor,
                Bounds = new Rectangle(6, 4, w - 12, 20)
            });
            p.Controls.Add(box);
            return p;
        }
    }
}