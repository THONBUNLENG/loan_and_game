using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameHubPro.Database;
using GameHubPro.Helpers;
using GameHubPro.Models;

namespace GameHubPro.Forms
{
    // OOP: WPMCalculator
    public class WPMCalculator
    {
        private DateTime _startTime;
        private bool _started = false;

        public void Start() { _startTime = DateTime.Now; _started = true; }

        public double GetWPM(int wordsTyped)
        {
            if (!_started) return 0;
            double minutes = (DateTime.Now - _startTime).TotalMinutes;
            return minutes > 0 ? wordsTyped / minutes : 0;
        }

        public double GetAccuracy(int correct, int total)
        {
            return total > 0 ? (double)correct / total * 100 : 100;
        }
    }

    public class GameTypingSpeed : UserControl
    {
        private string _targetText = "";
        private int _duration = 60; // seconds
        private System.Windows.Forms.Timer _timer = null!;
        private int _timeLeft;
        private WPMCalculator _wpmCalc = new();
        private bool _started = false;
        private int _errorCount = 0;

        private RichTextBox _rtbDisplay = null!;
        private TextBox _txtInput = null!;
        private Label _lblWpm = null!, _lblAcc = null!, _lblTimer = null!, _lblErrors = null!;
        private Panel _setupPanel = null!, _gamePanel = null!, _resultsPanel = null!;

        public GameTypingSpeed()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.PrimaryBg;
            BuildSetupUI();
        }

        private void BuildSetupUI()
        {
            Controls.Clear();
            _setupPanel = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.PrimaryBg };

            var lblTitle = new Label
            {
                Text = "⌨ Typing Speed Blitz",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var lblDur = new Label
            {
                Text = "Select Duration:",
                Font = new Font("Segoe UI", 12f),
                ForeColor = UIHelper.TextSecondary,
                AutoSize = true,
                Location = new Point(20, 75)
            };

            int[] durations = { 30, 60, 120 };
            string[] durLabels = { "30 Seconds", "1 Minute", "2 Minutes" };
            Color[] colors = { UIHelper.SuccessColor, UIHelper.WarningColor, UIHelper.HighlightColor };

            int bx = 20;
            for (int i = 0; i < durations.Length; i++)
            {
                int dur = durations[i];
                var btn = new Button
                {
                    Text = durLabels[i],
                    Bounds = new Rectangle(bx, 110, 180, 55),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = UIHelper.CardBg,
                    ForeColor = colors[i],
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = colors[i];
                btn.Click += (s, e) => { _duration = dur; StartGame(); };
                _setupPanel.Controls.Add(btn);
                bx += 195;
            }

            // Recent scores
            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT TOP 5 WPM, Accuracy, Duration, DatePlayed FROM TypingScores WHERE UserID=@u ORDER BY DatePlayed DESC",
                    DatabaseHelper.Param("@u", User.CurrentUser!.UserID));

                if (dt.Rows.Count > 0)
                {
                    var lblHist = new Label
                    {
                        Text = "Recent Sessions:",
                        Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                        ForeColor = UIHelper.TextPrimary,
                        Bounds = new Rectangle(20, 195, 300, 25)
                    };
                    _setupPanel.Controls.Add(lblHist);

                    int hy = 225;
                    foreach (DataRow r in dt.Rows)
                    {
                        var rl = new Label
                        {
                            Text = $"WPM: {r["WPM"]:F1}  |  Accuracy: {r["Accuracy"]:F1}%  |  {Convert.ToDateTime(r["DatePlayed"]):MMM dd}",
                            Font = new Font("Segoe UI", 9.5f),
                            ForeColor = UIHelper.TextSecondary,
                            Bounds = new Rectangle(20, hy, 500, 22)
                        };
                        _setupPanel.Controls.Add(rl);
                        hy += 25;
                    }
                }
            }
            catch { }

            _setupPanel.Controls.AddRange(new Control[] { lblTitle, lblDur });
            Controls.Add(_setupPanel);
        }

        private void StartGame()
        {
            // Get random text from DB
            try
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT TOP 1 Content FROM TypingTexts ORDER BY NEWID()");
                _targetText = dt.Rows.Count > 0 ? dt.Rows[0]["Content"].ToString()! : GetFallbackText();
            }
            catch { _targetText = GetFallbackText(); }

            _started = false;
            _errorCount = 0;
            _wpmCalc = new WPMCalculator();
            _timeLeft = _duration;
            BuildGameUI();
        }

        private string GetFallbackText() =>
            "The quick brown fox jumps over the lazy dog. Programming is the art of telling a computer what to do. " +
            "Practice makes perfect when it comes to improving your typing speed and accuracy.";

        private void BuildGameUI()
        {
            Controls.Clear();
            _gamePanel = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.PrimaryBg };

            // Stats row
            var statsRow = new Panel
            {
                Bounds = new Rectangle(0, 0, Width, 60),
                BackColor = UIHelper.SecondaryBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _lblWpm = CreateStatLbl("WPM: --", 20, UIHelper.HighlightColor);
            _lblAcc = CreateStatLbl("ACC: 100%", 180, UIHelper.SuccessColor);
            _lblErrors = CreateStatLbl("ERR: 0", 340, UIHelper.DangerColor);
            _lblTimer = CreateStatLbl($"⏱ {_timeLeft}s", 500, UIHelper.WarningColor);

            var btnReset = new Button
            {
                Text = "↺ Reset",
                Font = new Font("Segoe UI", 9.5f),
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextSecondary,
                FlatStyle = FlatStyle.Flat,
                Bounds = new Rectangle(Width - 100, 13, 85, 33),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += (s, e) => { _timer?.Stop(); BuildSetupUI(); };

            statsRow.Controls.AddRange(new Control[] { _lblWpm, _lblAcc, _lblErrors, _lblTimer, btnReset });

            // Text display
            _rtbDisplay = new RichTextBox
            {
                Bounds = new Rectangle(20, 75, Width - 40, 160),
                BackColor = UIHelper.CardBg,
                ForeColor = UIHelper.TextSecondary,
                Font = new Font("Consolas", 14f),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Text = _targetText,
                WordWrap = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ScrollBars = RichTextBoxScrollBars.None
            };

            // Input box
            var inputCard = new Panel
            {
                Bounds = new Rectangle(20, 248, Width - 40, 55),
                BackColor = UIHelper.AccentColor,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            _txtInput = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 13f),
                ForeColor = UIHelper.TextPrimary,
                BackColor = UIHelper.AccentColor,
                Bounds = new Rectangle(12, 12, inputCard.Width - 24, 30),
                PlaceholderText = "Start typing here...",
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            _txtInput.TextChanged += OnTextChanged;
            inputCard.Controls.Add(_txtInput);

            var lblHint = new Label
            {
                Text = "Start typing to begin the timer. Your progress is highlighted in real-time.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(20, 315, Width - 40, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _gamePanel.Controls.AddRange(new Control[] { statsRow, _rtbDisplay, inputCard, lblHint });
            Controls.Add(_gamePanel);
            _txtInput.Focus();

            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (s, e) =>
            {
                _timeLeft--;
                _lblTimer.Text = $"⏱ {_timeLeft}s";
                if (_started)
                {
                    int words = _txtInput.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                    _lblWpm.Text = $"WPM: {_wpmCalc.GetWPM(words):F0}";
                }
                if (_timeLeft <= 0) { _timer.Stop(); ShowResults(); }
            };
        }

        private Label CreateStatLbl(string text, int x, Color color) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = color,
            Bounds = new Rectangle(x, 15, 155, 30),
            BackColor = Color.Transparent
        };

        private void OnTextChanged(object? sender, EventArgs e)
        {
            if (!_started && _txtInput.Text.Length > 0)
            {
                _started = true;
                _wpmCalc.Start();
                _timer.Start();
            }

            string typed = _txtInput.Text;
            string target = _targetText;

            // Highlight RTB
            _rtbDisplay.SuspendLayout();
            _rtbDisplay.SelectAll();
            _rtbDisplay.SelectionColor = UIHelper.TextSecondary;

            int correct = 0, total = typed.Length;
            for (int i = 0; i < Math.Min(typed.Length, target.Length); i++)
            {
                _rtbDisplay.Select(i, 1);
                if (typed[i] == target[i])
                {
                    _rtbDisplay.SelectionColor = UIHelper.SuccessColor;
                    correct++;
                }
                else
                {
                    _rtbDisplay.SelectionColor = UIHelper.DangerColor;
                }
            }
            _rtbDisplay.ResumeLayout();

            _errorCount = total - correct;
            _lblErrors.Text = $"ERR: {_errorCount}";
            double acc = total > 0 ? (double)correct / total * 100 : 100;
            _lblAcc.Text = $"ACC: {acc:F0}%";

            if (typed.Length >= target.Length)
            {
                _timer.Stop();
                ShowResults();
            }
        }

        private void ShowResults()
        {
            _timer?.Stop();
            string typed = _txtInput?.Text ?? "";
            string target = _targetText;
            int correct = 0;
            for (int i = 0; i < Math.Min(typed.Length, target.Length); i++)
                if (typed[i] == target[i]) correct++;

            int words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            double wpm = _wpmCalc.GetWPM(words);
            double acc = typed.Length > 0 ? (double)correct / typed.Length * 100 : 0;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TypingScores (UserID,WPM,Accuracy,Duration,ErrorCount) VALUES (@u,@w,@a,@d,@e)",
                    DatabaseHelper.Param("@u", User.CurrentUser!.UserID),
                    DatabaseHelper.Param("@w", wpm),
                    DatabaseHelper.Param("@a", acc),
                    DatabaseHelper.Param("@d", _duration),
                    DatabaseHelper.Param("@e", _errorCount));
            }
            catch { }

            MessageBox.Show(
                $"Time's Up!\n\n" +
                $"WPM: {wpm:F1}\n" +
                $"Accuracy: {acc:F1}%\n" +
                $"Errors: {_errorCount}\n" +
                $"Duration: {_duration}s",
                "Results", MessageBoxButtons.OK, MessageBoxIcon.Information);

            BuildSetupUI();
        }
    }
}
