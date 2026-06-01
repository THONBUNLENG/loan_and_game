using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameHubPro.Helpers;

namespace GameHubPro.Forms
{
    // ===============================
    // ROUND MANAGER (Game Logic)
    // ===============================
    public class RoundManager
    {
        private readonly Random _rng = new Random();
        public int CurrentRound { get; private set; } = 0;
        public int TotalRounds { get; }

        public string CurrentWord { get; private set; } = "";
        public Color CurrentTextColor { get; private set; }
        public string CorrectAnswer { get; private set; } = "";

        private static readonly (Color color, string name)[] Colors =
        {
            (Color.Red,    "RED"),
            (Color.Blue,   "BLUE"),
            (Color.Green,  "GREEN"),
            (Color.Yellow, "YELLOW"),
            (Color.Purple, "PURPLE"),
        };

        public RoundManager(int rounds = 10)
        {
            TotalRounds = rounds;
        }

        public bool HasMoreRounds => CurrentRound < TotalRounds;

        public void SetNextRound()
        {
            CurrentRound++;

            int wordIndex = _rng.Next(Colors.Length);
            int colorIndex;

            // Ensure text color is different from word
            do
            {
                colorIndex = _rng.Next(Colors.Length);
            }
            while (colorIndex == wordIndex);

            CurrentWord = Colors[wordIndex].name;
            CurrentTextColor = Colors[colorIndex].color;
            CorrectAnswer = Colors[wordIndex].name;
        }

        public List<string> GetOptions()
        {
            return Colors.Select(c => c.name).ToList();
        }
    }

    // ===============================
    // SCORE TRACKER
    // ===============================
    public class StroopScoreTracker
    {
        public int Score { get; private set; }
        public int Correct { get; private set; }
        public int Wrong { get; private set; }

        public void AddCorrect()
        {
            Correct++;
            Score += 10;
        }

        public void AddWrong()
        {
            Wrong++;
            Score -= 5;
        }
    }

    // ===============================
    // MAIN GAME CONTROL
    // ===============================
    public class GameColorReaction : UserControl
    {
        private RoundManager _round = null!;
        private StroopScoreTracker _tracker = null!;

        private enum GamePhase
        {
            Idle,
            ShowingQuestion,
            RoundOver,
            GameOver
        }

        private GamePhase _phase = GamePhase.Idle;

        private Panel _colorPanel = null!;
        private Label _lblBigText = null!;
        private Label _lblSub = null!;
        private Label _lblRound = null!;
        private Label _lblScore = null!;
        private Label _lblResult = null!;
        private List<Button> _answerButtons = new();

        public GameColorReaction()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.PrimaryBg;
            BuildSetupUI();
        }

        // ===============================
        // SETUP SCREEN
        // ===============================
        private void BuildSetupUI()
        {
            Controls.Clear();

            var lblTitle = new Label
            {
                Text = "🎨 Stroop Color Challenge",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 30)
            };

            var lblRules = new Label
            {
                Text = "Choose the MEANING of the word, not the text color.\n\n To play this game please click ",
                Font = new Font("Segoe UI", 12f),
                ForeColor = UIHelper.TextSecondary,
                Bounds = new Rectangle(20, 90, 500, 120)
            };

            var btnStart = new Button
            {
                Text = "▶ Start Game",
                Bounds = new Rectangle(20, 240, 200, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.HighlightColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += (s, e) => StartGame();

            Controls.AddRange(new Control[] { lblTitle, lblRules, btnStart });
        }

        // ===============================
        // START GAME
        // ===============================
        private void StartGame()
        {
            _round = new RoundManager(10);
            _tracker = new StroopScoreTracker();
            _phase = GamePhase.ShowingQuestion;

            BuildGameUI();
            ShowQuestion();
        }

        // ===============================
        // BUILD GAME UI
        // ===============================
        private void BuildGameUI()
        {
            Controls.Clear();

            _lblRound = new Label
            {
                Text = "Round 1 / 10",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Location = new Point(20, 15),
                AutoSize = true
            };

            _lblScore = new Label
            {
                Text = "Score: 0",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                Location = new Point(150, 15),
                AutoSize = true
            };

            _colorPanel = new Panel
            {
                Size = new Size(500, 250),
                Location = new Point((Width / 2) - 250, 60),
                BackColor = UIHelper.CardBg,
                Anchor = AnchorStyles.Top
            };

            _lblBigText = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 60f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblSub = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = UIHelper.TextSecondary
            };

            _colorPanel.Controls.Add(_lblBigText);
            _colorPanel.Controls.Add(_lblSub);

            _lblResult = new Label
            {
                Location = new Point((Width / 2) - 250, 320),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            };

            Controls.AddRange(new Control[]
            {
                _lblRound,
                _lblScore,
                _colorPanel,
                _lblResult
            });
        }

        // ===============================
        // SHOW QUESTION
        // ===============================
        private void ShowQuestion()
        {
            _round.SetNextRound();

            _lblRound.Text = $"Round {_round.CurrentRound} / {_round.TotalRounds}";
            _lblBigText.Text = _round.CurrentWord;
            _lblBigText.ForeColor = _round.CurrentTextColor;
            _lblSub.Text = "Choose the WORD meaning!";
            _lblResult.Text = "";

            GenerateAnswerButtons();
        }

        // ===============================
        // GENERATE ANSWERS
        // ===============================
        private void GenerateAnswerButtons()
        {
            foreach (var btn in _answerButtons)
                Controls.Remove(btn);

            _answerButtons.Clear();

            var options = _round.GetOptions();
            int startX = (Width / 2) - 270;
            int y = 380;

            for (int i = 0; i < options.Count; i++)
            {
                var btn = new Button
                {
                    Text = options[i],
                    Size = new Size(100, 40),
                    Location = new Point(startX + (i * 110), y),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = UIHelper.CardBg,
                    ForeColor = UIHelper.TextPrimary,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };

                btn.FlatAppearance.BorderColor = UIHelper.BorderColor;
                btn.Click += (s, e) => CheckAnswer(btn.Text);

                _answerButtons.Add(btn);
                Controls.Add(btn);
            }
        }

        // ===============================
        // CHECK ANSWER
        // ===============================
        private void CheckAnswer(string selected)
        {
            if (_phase != GamePhase.ShowingQuestion)
                return;

            if (selected == _round.CorrectAnswer)
            {
                _tracker.AddCorrect();
                _lblResult.ForeColor = UIHelper.SuccessColor;
                _lblResult.Text = "✅ Correct!";
            }
            else
            {
                _tracker.AddWrong();
                _lblResult.ForeColor = UIHelper.DangerColor;
                _lblResult.Text = $"❌ Wrong! Correct was {_round.CorrectAnswer}";
            }

            _lblScore.Text = $"Score: {_tracker.Score}";
            _phase = GamePhase.RoundOver;

            var timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();

                if (_round.HasMoreRounds)
                {
                    _phase = GamePhase.ShowingQuestion;
                    ShowQuestion();
                }
                else
                {
                    EndGame();
                }
            };
            timer.Start();
        }

        // ===============================
        // END GAME
        // ===============================
        private void EndGame()
        {
            _phase = GamePhase.GameOver;

            MessageBox.Show(
                $"Game Over!\n\n" +
                $"Correct : {_tracker.Correct}\n" +
                $"Wrong   : {_tracker.Wrong}\n" +
                $"Score   : {_tracker.Score}",
                "Results",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            BuildSetupUI();
        }
    }
}