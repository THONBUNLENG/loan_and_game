using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Models;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    public class AddLoanForm : Form
    {
        private ComboBox _cboBorrower = null!;
        private TextBox _txtAmount = null!, _txtRate = null!, _txtTerm = null!, _txtNotes = null!;
        private DateTimePicker _dtpStart = null!;
        private Label _lblEMI = null!, _lblTotal = null!, _lblInterest = null!;
        private List<Borrower> _borrowers = new();

        public AddLoanForm()
        {
            Text = "New Loan Application";
            Size = new Size(540, 540);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = UIHelper.CardBg;
            ForeColor = UIHelper.TextPrimary;
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "New Loan Application",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 15, 490, 35)
            };

            // Load borrowers
            _borrowers = LoanService.Instance.GetAllBorrowers();

            string[] fieldLabels = { "Borrower", "Loan Amount ($)", "Annual Interest Rate (%)", "Term (Months)", "Start Date" };
            int y = 60;

            var fields = CreateField("Borrower", y); y += 62;
            _cboBorrower = new ComboBox
            {
                Bounds = new Rectangle(20, y - 30, 490, 28),
                BackColor = UIHelper.AccentColor,
                ForeColor = UIHelper.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var b in _borrowers)
                _cboBorrower.Items.Add(b);
            if (_cboBorrower.Items.Count > 0) _cboBorrower.SelectedIndex = 0;

            var fAmt = CreateField("Loan Amount ($)", y); y += 62;
            _txtAmount = CreateTextBox(y - 30);
            _txtAmount.PlaceholderText = "e.g. 10000";
            _txtAmount.TextChanged += Recalculate;

            var fRate = CreateField("Annual Interest Rate (%)", y); y += 62;
            _txtRate = CreateTextBox(y - 30);
            _txtRate.PlaceholderText = "e.g. 5.5";
            _txtRate.TextChanged += Recalculate;

            var fTerm = CreateField("Term (Months)", y); y += 62;
            _txtTerm = CreateTextBox(y - 30);
            _txtTerm.PlaceholderText = "e.g. 24";
            _txtTerm.TextChanged += Recalculate;

            var fDate = CreateField("Start Date", y); y += 62;
            _dtpStart = new DateTimePicker
            {
                Bounds = new Rectangle(20, y - 30, 490, 28),
                Value = DateTime.Today,
                Font = new Font("Segoe UI", 10f),
                CalendarForeColor = UIHelper.TextPrimary,
                CalendarMonthBackground = UIHelper.CardBg
            };

            var fNotes = CreateField("Notes (optional)", y); y += 62;
            _txtNotes = CreateTextBox(y - 30);
            _txtNotes.PlaceholderText = "Any additional notes...";

            // Calculation preview
            var calcPanel = new Panel
            {
                Bounds = new Rectangle(20, y, 490, 70),
                BackColor = UIHelper.AccentColor
            };
            _lblEMI = new Label { Text = "Monthly EMI: --", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = UIHelper.SuccessColor, Bounds = new Rectangle(10, 8, 200, 22), BackColor = Color.Transparent };
            _lblTotal = new Label { Text = "Total Payable: --", Font = new Font("Segoe UI", 10f), ForeColor = UIHelper.TextPrimary, Bounds = new Rectangle(10, 30, 200, 22), BackColor = Color.Transparent };
            _lblInterest = new Label { Text = "Total Interest: --", Font = new Font("Segoe UI", 10f), ForeColor = UIHelper.WarningColor, Bounds = new Rectangle(240, 8, 200, 22), BackColor = Color.Transparent };
            calcPanel.Controls.AddRange(new Control[] { _lblEMI, _lblTotal, _lblInterest });

            y += 80;
            var btnSubmit = new Button
            {
                Text = "Submit Loan Application",
                Bounds = new Rectangle(20, y, 490, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.HighlightColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += SubmitLoan;

            Controls.AddRange(new Control[]
            {
                lblTitle, fields.lbl, _cboBorrower,
                fAmt.lbl, _txtAmount,
                fRate.lbl, _txtRate,
                fTerm.lbl, _txtTerm,
                fDate.lbl, _dtpStart,
                fNotes.lbl, _txtNotes,
                calcPanel, btnSubmit
            });

            Height = y + 90;
        }

        private (Label lbl, int y) CreateField(string name, int y)
        {
            var lbl = new Label
            {
                Text = name.ToUpper(),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(20, y, 300, 18)
            };
            return (lbl, y);
        }

        private TextBox CreateTextBox(int y) => new TextBox
        {
            Bounds = new Rectangle(20, y, 490, 28),
            BackColor = UIHelper.AccentColor,
            ForeColor = UIHelper.TextPrimary,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10.5f)
        };

        private void Recalculate(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(_txtAmount.Text, out decimal amt) ||
                !decimal.TryParse(_txtRate.Text, out decimal rate) ||
                !int.TryParse(_txtTerm.Text, out int term) || term <= 0) return;

            decimal emi = LoanCalculator.CalculateEMI(amt, rate, term);
            decimal total = LoanCalculator.CalculateTotalPayable(amt, rate, term);
            decimal interest = LoanCalculator.CalculateTotalInterest(amt, rate, term);

            _lblEMI.Text = $"Monthly EMI: ${emi:N2}";
            _lblTotal.Text = $"Total Payable: ${total:N2}";
            _lblInterest.Text = $"Total Interest: ${interest:N2}";
        }

        private void SubmitLoan(object? sender, EventArgs e)
        {
            if (_cboBorrower.SelectedItem == null || string.IsNullOrWhiteSpace(_txtAmount.Text) ||
                string.IsNullOrWhiteSpace(_txtRate.Text) || string.IsNullOrWhiteSpace(_txtTerm.Text))
            {
                MessageBox.Show("Please fill all required fields."); return;
            }

            if (!decimal.TryParse(_txtAmount.Text, out decimal amt) ||
                !decimal.TryParse(_txtRate.Text, out decimal rate) ||
                !int.TryParse(_txtTerm.Text, out int term))
            {
                MessageBox.Show("Please enter valid numeric values."); return;
            }

            var borrower = (Borrower)_cboBorrower.SelectedItem!;
            var loan = new Loan
            {
                BorrowerID = borrower.BorrowerID,
                LoanAmount = amt,
                InterestRate = rate,
                TermMonths = term,
                StartDate = _dtpStart.Value,
                Status = LoanStatus.Pending,
                Notes = _txtNotes.Text
            };

            LoanService.Instance.AddLoan(loan);
            MessageBox.Show("Loan application submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class BorrowerForm : Form
    {
        private DataGridView _dgv = null!;

        public BorrowerForm()
        {
            Text = "Borrower Management";
            Size = new Size(820, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UIHelper.CardBg;
            ForeColor = UIHelper.TextPrimary;
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "👤 Borrower Management",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 10, 600, 35)
            };

            var btnAdd = new Button
            {
                Text = "+ Add Borrower",
                Bounds = new Rectangle(650, 12, 140, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.SuccessColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) => AddBorrower();

            _dgv = new DataGridView { Bounds = new Rectangle(20, 55, 770, 450), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UIHelper.StyleDataGridView(_dgv);
            LoadBorrowers();

            Controls.AddRange(new Control[] { lblTitle, btnAdd, _dgv });
        }

        private void LoadBorrowers()
        {
            var borrowers = LoanService.Instance.GetAllBorrowers();
            var dt = new System.Data.DataTable();
            dt.Columns.AddRange(new System.Data.DataColumn[] {
                new("ID"), new("Full Name"), new("Phone"), new("Email"), new("National ID")
            });
            foreach (var b in borrowers)
                dt.Rows.Add(b.BorrowerID, b.FullName, b.Phone, b.Email, b.NationalID);
            _dgv.DataSource = dt;
        }

        private void AddBorrower()
        {
            using var form = new Form
            {
                Text = "Add Borrower",
                Size = new Size(420, 370),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextPrimary,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            string[] labels = { "Full Name", "Phone", "Email", "Address", "National ID" };
            var txts = new TextBox[5];
            int y = 20;

            for (int i = 0; i < labels.Length; i++)
            {
                var lbl = new Label { Text = labels[i], Font = new Font("Segoe UI", 9f), ForeColor = UIHelper.TextSecondary, Bounds = new Rectangle(20, y, 200, 20) };
                var tb = new TextBox { Bounds = new Rectangle(20, y + 22, 360, 28), BackColor = UIHelper.AccentColor, ForeColor = UIHelper.TextPrimary, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10.5f) };
                txts[i] = tb;
                form.Controls.AddRange(new Control[] { lbl, tb });
                y += 52;
            }

            var btnSave = new Button
            {
                Text = "Save Borrower",
                Bounds = new Rectangle(20, y + 5, 360, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.HighlightColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txts[0].Text) || string.IsNullOrWhiteSpace(txts[1].Text))
                {
                    MessageBox.Show("Name and Phone are required."); return;
                }
                LoanService.Instance.AddBorrower(new Borrower
                {
                    FullName = txts[0].Text, Phone = txts[1].Text, Email = txts[2].Text,
                    Address = txts[3].Text, NationalID = txts[4].Text
                });
                form.DialogResult = DialogResult.OK;
                form.Close();
            };
            form.Controls.Add(btnSave);
            form.Height = y + 85;

            if (form.ShowDialog() == DialogResult.OK) LoadBorrowers();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_dgv != null) _dgv.Size = new Size(Width - 50, Height - 115);
        }
    }
}
