using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Models;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    // OOP: HintSystem class
    public class HintSystem
    {
        private int _hintsUsed = 0;
        private const int HintCost = 20;

        public bool TryUseHint(out string hint, Word word, int currentScore)
        {
            if (currentScore < HintCost) { hint = ""; return false; }
            _hintsUsed++;
            hint = word.Hint;
            return true;
        }

        public int HintPenalty => _hintsUsed * HintCost;
    }

    public class GameWordScramble : UserControl
    {
        private List<Word> _words = new();
        private int _wordIndex = 0;
        private int _score = 0;
        private int _wordsSolved = 0;
        private string _difficulty = "Easy";
        private System.Windows.Forms.Timer _timer = null!;
        private int _timeLeft = 60;
        private HintSystem _hintSystem = new();

        private Label _lblScrambled = null!, _lblScore = null!, _lblTimer = null!;
        private Label _lblHint = null!, _lblProgress = null!, _lblFeedback = null!;
        private TextBox _txtAnswer = null!;
        private Button _btnSubmit = null!, _btnHint = null!, _btnSkip = null!;
        private Panel _setupPanel = null!;
        private Panel _gamePanel = null!;

        public GameWordScramble()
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
                Text = "🔤 Word Scramble",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var lblDiff = new Label
            {
                Text = "Select Difficulty:",
                Font = new Font("Segoe UI", 12f),
                ForeColor = UIHelper.TextSecondary,
                AutoSize = true,
                Location = new Point(20, 70)
            };

            string[] diffs = { "Easy (4-5 letters)", "Medium (6-7 letters)", "Hard (8-10 letters)" };
            string[] diffKeys = { "Easy", "Medium", "Hard" };
            Color[] colors = { UIHelper.SuccessColor, UIHelper.WarningColor, UIHelper.HighlightColor };

            int bx = 20;
            for (int i = 0; i < diffs.Length; i++)
            {
                string dk = diffKeys[i];
                var btn = new Button
                {
                    Text = diffs[i],
                    Bounds = new Rectangle(bx, 105, 200, 55),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = UIHelper.CardBg,
                    ForeColor = colors[i],
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = colors[i];
                btn.Click += (s, e) => { _difficulty = dk; StartGame(); };
                _setupPanel.Controls.Add(btn);
                bx += 215;
            }

            _setupPanel.Controls.AddRange(new Control[] { lblTitle, lblDiff });
            Controls.Add(_setupPanel);
        }

        private void StartGame()
        {
            _words = WordScrambleService.Instance.GetWords(_difficulty, 10);
            if (_words.Count == 0) { MessageBox.Show("No words found."); return; }
            _wordIndex = 0; _score = 0; _wordsSolved = 0;
            _hintSystem = new HintSystem();
            BuildGameUI();
            ShowWord();
        }

        private void BuildGameUI()
        {
            Controls.Clear();

            _gamePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UIHelper.PrimaryBg
            };

            Controls.Add(_gamePanel);

            // =========================
            // TOP BAR
            // =========================
            _lblScore = new Label
            {
                Text = "Score: 0",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = UIHelper.SuccessColor,
                Location = new Point(20, 15),
                AutoSize = true
            };

            _lblTimer = new Label
            {
                Text = "⏱ 60s",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = UIHelper.HighlightColor,
                AutoSize = true
            };

            _lblProgress = new Label
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.TextSecondary,
                AutoSize = true
            };

            _gamePanel.Controls.AddRange(new Control[]
            {
        _lblScore, _lblTimer, _lblProgress
            });

            // =========================
            // CENTER CONTAINER PANEL
            // =========================
            Panel centerPanel = new Panel
            {
                Size = new Size(550, 380),
                BackColor = Color.Transparent
            };

            _gamePanel.Controls.Add(centerPanel);

            // Method to keep it centered
            void CenterPanel()
            {
                centerPanel.Left = (_gamePanel.Width - centerPanel.Width) / 2;
                centerPanel.Top = (_gamePanel.Height - centerPanel.Height) / 2;
                _lblTimer.Left = (_gamePanel.Width - _lblTimer.Width) / 2;
                _lblProgress.Left = _gamePanel.Width - _lblProgress.Width - 20;
                _lblProgress.Top = 18;
                _lblTimer.Top = 18;
            }

            _gamePanel.Resize += (s, e) => CenterPanel();

            // =========================
            // SCRAMBLED CARD
            // =========================
            var card = new Panel
            {
                Size = new Size(500, 120),
                Location = new Point(25, 0),
                BackColor = UIHelper.CardBg
            };

            _lblScrambled = new Label
            {
                Font = new Font("Consolas", 28f, FontStyle.Bold),
                ForeColor = UIHelper.HighlightColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(_lblScrambled);

            // =========================
            // HINT LABEL
            // =========================
            _lblHint = new Label
            {
                Font = new Font("Segoe UI", 10.5f, FontStyle.Italic),
                ForeColor = UIHelper.WarningColor,
                AutoSize = false,
                Width = 500,
                Height = 25,
                Location = new Point(25, 130),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // =========================
            // INPUT PANEL
            // =========================
            var inputPanel = new Panel
            {
                Size = new Size(400, 50),
                Location = new Point(75, 165),
                BackColor = UIHelper.AccentColor
            };

            _txtAnswer = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 14f),
                ForeColor = UIHelper.TextPrimary,
                BackColor = UIHelper.AccentColor,
                Bounds = new Rectangle(10, 12, 380, 28),
                PlaceholderText = "Type your answer...",
                CharacterCasing = CharacterCasing.Upper
            };

            _txtAnswer.KeyPress += (s, e) =>
            {
                if (e.KeyChar == '\r') CheckAnswer();
            };

            inputPanel.Controls.Add(_txtAnswer);

            // =========================
            // FEEDBACK
            // =========================
            _lblFeedback = new Label
            {
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Width = 500,
                Height = 30,
                Location = new Point(25, 225),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // =========================
            // BUTTONS ROW
            // =========================
            _btnSubmit = new Button
            {
                Text = "✓ Submit",
                Size = new Size(120, 40),
                Location = new Point(75, 270),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.SuccessColor,
                ForeColor = Color.White
            };
            _btnSubmit.FlatAppearance.BorderSize = 0;
            _btnSubmit.Click += (s, e) => CheckAnswer();

            _btnHint = new Button
            {
                Text = "💡 Hint (-20)",
                Size = new Size(130, 40),
                Location = new Point(205, 270),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.WarningColor,
                ForeColor = Color.White
            };
            _btnHint.FlatAppearance.BorderSize = 0;
            _btnHint.Click += (s, e) => UseHint();

            _btnSkip = new Button
            {
                Text = "⏭ Skip (-25)",
                Size = new Size(130, 40),
                Location = new Point(345, 270),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.DangerColor,
                ForeColor = Color.White
            };
            _btnSkip.FlatAppearance.BorderSize = 0;
            _btnSkip.Click += (s, e) => SkipWord();

            centerPanel.Controls.AddRange(new Control[]
            {
        card,
        _lblHint,
        inputPanel,
        _lblFeedback,
        _btnSubmit,
        _btnHint,
        _btnSkip
            });

            CenterPanel();

            // =========================
            // TIMER
            // =========================
            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (s, e) =>
            {
                _timeLeft--;
                _lblTimer.Text = $"⏱ {_timeLeft}s";
                if (_timeLeft <= 0)
                {
                    _timer.Stop();
                    GameOver();
                }
            };
        }

        private void ShowWord()
        {
            if (_wordIndex >= _words.Count) { _timer.Stop(); GameOver(); return; }
            _timeLeft = 60;
            var word = _words[_wordIndex];
            _lblScrambled.Text = word.ScrambledWord;
            _lblHint.Text = "";
            _lblFeedback.Text = "";
            _lblProgress.Text = $"Word {_wordIndex + 1} / {_words.Count}";
            _txtAnswer.Clear();
            _txtAnswer.Focus();
            _timer.Start();
        }

        private void CheckAnswer()
        {
            var word = _words[_wordIndex];
            if (_txtAnswer.Text.Trim().ToUpper() == word.OriginalWord.ToUpper())
            {
                int timeBonus = _timeLeft * 2;
                _score += 50 + timeBonus;
                _wordsSolved++;
                _lblFeedback.ForeColor = UIHelper.SuccessColor;
                _lblFeedback.Text = $"✓ Correct! +{50 + timeBonus} pts";
                _lblScore.Text = $"Score: {_score}";
                _timer.Stop();
                var next = new System.Windows.Forms.Timer { Interval = 1000 };
                next.Tick += (s, e) => { _wordIndex++; ShowWord(); next.Stop(); next.Dispose(); };
                next.Start();
            }
            else
            {
                _lblFeedback.ForeColor = UIHelper.DangerColor;
                _lblFeedback.Text = "✗ Wrong! Try again.";
                _txtAnswer.Clear();
                _txtAnswer.Focus();
            }
        }

        private void UseHint()
        {
            if (_hintSystem.TryUseHint(out string hint, _words[_wordIndex], _score))
            {
                _score = Math.Max(0, _score - 20);
                _lblScore.Text = $"Score: {_score}";
                _lblHint.Text = $"Hint: {hint}";
            }
            else
            {
                MessageBox.Show("Not enough points for a hint!", "Hint", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SkipWord()
        {
            _timer.Stop();
            _score = Math.Max(0, _score - 25);
            _lblScore.Text = $"Score: {_score}";
            _wordIndex++;
            ShowWord();
        }

        private void GameOver()
        {
            _score = Math.Max(0, _score - _hintSystem.HintPenalty);
            try { WordScrambleService.Instance.SaveScore(User.CurrentUser!.UserID, _score, _wordsSolved, _difficulty); }
            catch { }

            var result = MessageBox.Show(
                $"Game Over!\n\nDifficulty: {_difficulty}\nWords Solved: {_wordsSolved}/{_words.Count}\nFinal Score: {_score}\n\nPlay again?",
                "Word Scramble Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes) BuildSetupUI();
        }
    }
}
