using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GameHubPro.Helpers;
using GameHubPro.Models;
using GameHubPro.Services;

namespace GameHubPro.Forms
{
    public class QuizScoreCalculator
    {
        private int _score;
        private int _streak;
        public int Score => _score;
        public int Streak => _streak;

        public int AddCorrect(int basePoints = 100)
        {
            _streak++;
            int bonus = _streak > 2 ? (int)(_streak * 0.5 * basePoints) : 0;
            int earned = basePoints + bonus;
            _score += earned;
            return earned;
        }

        public void AddWrong() => _streak = 0;
    }

    public class GameKnowledgeQuiz : UserControl
    {
        private List<Question> _questions = new();
        private int _currentQ = 0;
        private QuizScoreCalculator _scoreCalc = new();
        private System.Windows.Forms.Timer? _questionTimer;
        private System.Windows.Forms.Timer? _nextTimer;
        private int _timeLeft = 15;
        private string _selectedCategory = "All";
        private bool _showingResults = false;

        private Panel _categoryPanel = null!;
        private Panel _quizPanel = null!;
        private Label _lblQuestion = null!, _lblScore = null!, _lblStreak = null!;
        private Label _lblTimer = null!, _lblQNum = null!;
        private Button[] _answerBtns = null!;
        private ProgressBar _timerBar = null!;
        private ProgressBar _progressBar = null!;

        public GameKnowledgeQuiz()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.PrimaryBg;
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BuildCategoryScreen();
        }

        private void KillAllTimers()
        {
            if (_questionTimer != null)
            {
                _questionTimer.Stop();
                _questionTimer.Dispose();
                _questionTimer = null;
            }
            if (_nextTimer != null)
            {
                _nextTimer.Stop();
                _nextTimer.Dispose();
                _nextTimer = null;
            }
        }

        private void AdvanceAfterDelay()
        {
            if (_nextTimer != null)
            {
                _nextTimer.Stop();
                _nextTimer.Dispose();
                _nextTimer = null;
            }

            _nextTimer = new System.Windows.Forms.Timer { Interval = 1200 };
            _nextTimer.Tick += (s, e) =>
            {
                _nextTimer?.Stop();
                _nextTimer?.Dispose();
                _nextTimer = null;

                if (_showingResults || IsDisposed) return;

                _currentQ++;

                if (_currentQ >= _questions.Count)
                {
                    _showingResults = true;
                    KillAllTimers();
                    ShowResults();
                }
                else
                {
                    ShowQuestion();
                }
            };
            _nextTimer.Start();
        }

        private void BuildCategoryScreen()
        {
            KillAllTimers();
            _showingResults = false;
            Controls.Clear();

            _categoryPanel = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.PrimaryBg };

            var lblTitle = new Label
            {
                Text = "❓ Knowledge Quiz",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(30, 20)
            };

            var lblSub = new Label
            {
                Text = "Select a category to begin:",
                Font = new Font("Segoe UI", 12f),
                ForeColor = UIHelper.TextSecondary,
                AutoSize = true,
                Location = new Point(30, 65)
            };

            var categories = QuizService.Instance.GetCategories();
            Color[] catColors =
            {
                UIHelper.HighlightColor, UIHelper.SuccessColor, UIHelper.WarningColor,
                Color.FromArgb(52, 152, 219), Color.FromArgb(155, 89, 182), Color.FromArgb(26, 188, 156)
            };

            int cx = 30, cy = 110;
            for (int i = 0; i < categories.Count; i++)
            {
                string cat = categories[i];
                var color = catColors[i % catColors.Length];

                var card = new Panel
                {
                    Bounds = new Rectangle(cx, cy, 180, 80),
                    BackColor = UIHelper.CardBg,
                    Cursor = Cursors.Hand
                };
                var catLbl = new Label
                {
                    Text = cat,
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = color,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(catLbl);
                card.Click += (s, e) => { _selectedCategory = cat; StartQuiz(); };
                catLbl.Click += (s, e) => { _selectedCategory = cat; StartQuiz(); };
                card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(40, 45, 70);
                card.MouseLeave += (s, e) => card.BackColor = UIHelper.CardBg;

                _categoryPanel.Controls.Add(card);
                cx += 200;
                int panelWidth = Width > 200 ? Width : 900;
                if (cx + 180 > panelWidth - 30) { cx = 30; cy += 100; }
            }

            _categoryPanel.Controls.AddRange(new Control[] { lblTitle, lblSub });
            Controls.Add(_categoryPanel);
        }

        private void StartQuiz()
        {
            _questions = QuizService.Instance.GetQuestions(_selectedCategory, 10);
            if (_questions.Count == 0)
            {
                MessageBox.Show("No questions found for this category.");
                return;
            }

            KillAllTimers();
            _currentQ = 0;
            _showingResults = false;
            _scoreCalc = new QuizScoreCalculator();
            BuildQuizUI();
            ShowQuestion();
        }

        private void BuildQuizUI()
        {
            KillAllTimers();
            Controls.Clear();

            _quizPanel = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.PrimaryBg };

            _lblQNum = new Label
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(10, 10, 300, 24)
            };
            _lblScore = new Label
            {
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UIHelper.SuccessColor,
                Bounds = new Rectangle(Width / 2, 10, 200, 24),
                Anchor = AnchorStyles.Top
            };
            _lblStreak = new Label
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.WarningColor,
                Bounds = new Rectangle(Width - 200, 10, 190, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            _progressBar = new ProgressBar
            {
                Bounds = new Rectangle(10, 42, Width - 20, 8),
                Minimum = 0,
                Maximum = _questions.Count,
                Value = 0,
                Style = ProgressBarStyle.Continuous,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _timerBar = new ProgressBar
            {
                Bounds = new Rectangle(10, 58, Width - 20, 6),
                Minimum = 0,
                Maximum = 15,
                Value = 15,
                ForeColor = UIHelper.HighlightColor,
                Style = ProgressBarStyle.Continuous,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _lblTimer = new Label
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.HighlightColor,
                Bounds = new Rectangle(10, 70, 60, 20),
                Text = "15s"
            };

            _lblQuestion = new Label
            {
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Bounds = new Rectangle(20, 100, Width - 40, 120),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _answerBtns = new Button[4];
            string[] letters = { "A", "B", "C", "D" };
            int ay = 235;
            for (int i = 0; i < 4; i++)
            {
                char letter = letters[i][0];
                var btn = new Button
                {
                    Bounds = new Rectangle(20, ay, Width - 60, 52),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = UIHelper.CardBg,
                    ForeColor = UIHelper.TextPrimary,
                    Font = new Font("Segoe UI", 11f),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                btn.FlatAppearance.BorderColor = UIHelper.BorderColor;
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += (s, e) => AnswerSelected(letter, btn);
                btn.MouseEnter += (s, e) =>
                {
                    if (btn.Enabled) btn.BackColor = UIHelper.AccentColor;
                };
                btn.MouseLeave += (s, e) =>
                {
                    if (btn.Enabled &&
                        btn.BackColor != UIHelper.SuccessColor &&
                        btn.BackColor != UIHelper.DangerColor)
                        btn.BackColor = UIHelper.CardBg;
                };
                _answerBtns[i] = btn;
                _quizPanel.Controls.Add(btn);
                ay += 62;
            }

            var btnBack = new Button
            {
                Text = "◀ Back to Categories",
                Font = new Font("Segoe UI", 9f),
                ForeColor = UIHelper.TextSecondary,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                AutoSize = true,
                Location = new Point(20, 510),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) =>
            {
                _showingResults = true;
                KillAllTimers();
                BuildCategoryScreen();
            };

            _quizPanel.Controls.AddRange(new Control[]
            {
                _lblQNum, _lblScore, _lblStreak,
                _progressBar, _timerBar, _lblTimer,
                _lblQuestion, btnBack
            });
            Controls.Add(_quizPanel);

            _questionTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _questionTimer.Tick += (s, e) =>
            {
                if (_showingResults) { KillAllTimers(); return; }
                _timeLeft--;
                if (_timerBar != null && !_timerBar.IsDisposed)
                    _timerBar.Value = Math.Max(0, _timeLeft);
                if (_lblTimer != null && !_lblTimer.IsDisposed)
                    _lblTimer.Text = $"{_timeLeft}s";
                if (_timeLeft <= 0)
                {
                    _questionTimer?.Stop();
                    TimeOut();
                }
            };
        }

        private void ShowQuestion()
        {
            if (_showingResults || IsDisposed) return;

            var q = _questions[_currentQ];
            _timeLeft = 15;
            _timerBar.Maximum = 15;
            _timerBar.Value = 15;
            _lblQNum.Text = $"Question {_currentQ + 1} of {_questions.Count}  |  {_selectedCategory}";
            _lblScore.Text = $"Score: {_scoreCalc.Score}";
            _lblStreak.Text = _scoreCalc.Streak > 1 ? $"🔥 Streak: {_scoreCalc.Streak}" : "";
            _progressBar.Value = _currentQ;
            _lblQuestion.Text = q.QuestionText;

            string[] opts = { q.OptionA, q.OptionB, q.OptionC, q.OptionD };
            string[] letters = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
            {
                _answerBtns[i].Text = $"  {letters[i]}.  {opts[i]}";
                _answerBtns[i].BackColor = UIHelper.CardBg;
                _answerBtns[i].ForeColor = UIHelper.TextPrimary;
                _answerBtns[i].Enabled = true;
            }

            _questionTimer!.Start();
        }

        private void AnswerSelected(char selected, Button clickedBtn)
        {
            if (_showingResults || IsDisposed) return;

            foreach (var b in _answerBtns) b.Enabled = false;
            _questionTimer?.Stop();

            var q = _questions[_currentQ];

            if (selected == q.CorrectAnswer)
            {
                clickedBtn.BackColor = UIHelper.SuccessColor;
                clickedBtn.ForeColor = Color.White;
                _scoreCalc.AddCorrect();
            }
            else
            {
                clickedBtn.BackColor = UIHelper.DangerColor;
                clickedBtn.ForeColor = Color.White;
                _scoreCalc.AddWrong();
                string[] letters = { "A", "B", "C", "D" };
                for (int i = 0; i < 4; i++)
                    if (letters[i][0] == q.CorrectAnswer)
                        _answerBtns[i].BackColor = UIHelper.SuccessColor;
            }

            AdvanceAfterDelay();
        }

        private void TimeOut()
        {
            if (_showingResults || IsDisposed) return;

            foreach (var b in _answerBtns) b.Enabled = false;

            var q = _questions[_currentQ];
            string[] letters = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
                if (letters[i][0] == q.CorrectAnswer)
                    _answerBtns[i].BackColor = Color.FromArgb(52, 152, 219);

            _scoreCalc.AddWrong();
            AdvanceAfterDelay();
        }

        private void ShowResults()
        {
            _showingResults = true;
            KillAllTimers();

            int maxScore = _questions.Count * 100;
            string grade = QuizService.GetGrade(_scoreCalc.Score, maxScore);

            try
            {
                QuizService.Instance.SaveScore(
                    User.CurrentUser!.UserID,
                    _scoreCalc.Score,
                    _selectedCategory,
                    _questions.Count,
                    (int)((double)_scoreCalc.Score / 100));
            }
            catch { }

            MessageBox.Show(
                $"Quiz Complete!\n\n" +
                $"Category: {_selectedCategory}\n" +
                $"Score: {_scoreCalc.Score} / {maxScore}\n" +
                $"Grade: {grade}\n" +
                $"Best Streak: {_scoreCalc.Streak}",
                "Results",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            BuildCategoryScreen();
        }
    }
}