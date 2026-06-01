using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GameHubPro.Database;
using GameHubPro.Helpers;
using GameHubPro.Models;

namespace GameHubPro.Forms
{
    // OOP: Card class
    public class MemoryCard
    {
        public int ID { get; set; }
        public string Symbol { get; set; } = "";
        public int PairID { get; set; }
        public bool IsFlipped { get; set; }
        public bool IsMatched { get; set; }
        public Button? Button { get; set; }
    }

    // OOP: GameBoard class  
    public class MemoryGameBoard
    {
        public List<MemoryCard> Cards { get; private set; }
        public int GridCols { get; private set; }
        public int GridRows { get; private set; }

        private static readonly string[] Symbols = {
            "🍎","🍌","🍇","🍓","🍒","🍕","🎸","🎺",
            "🚗","✈️","🚀","🎭","🎯","🎲","🎪","🎨",
            "🦁","🐯","🦊","🐼","🦋","🐬","🦄","🐉",
            "⭐","🌈","🌙","☀️","🔥","💎","🎁","🎃"
        };

        public MemoryGameBoard(string difficulty)
        {
            (GridCols, GridRows) = difficulty switch
            {
                "Hard" => (6, 5),
                "Medium" => (5, 4),
                _ => (4, 4)
            };

            int totalCards = GridCols * GridRows;
            int pairs = totalCards / 2;
            var symbols = Symbols.Take(pairs).ToList();
            var allCards = new List<MemoryCard>();

            for (int i = 0; i < pairs; i++)
            {
                allCards.Add(new MemoryCard { ID = i * 2, Symbol = symbols[i], PairID = i });
                allCards.Add(new MemoryCard { ID = i * 2 + 1, Symbol = symbols[i], PairID = i });
            }

            var rng = new Random();
            Cards = allCards.OrderBy(_ => rng.Next()).ToList();
        }

        public bool AllMatched => Cards.All(c => c.IsMatched);
    }

    // OOP: Game Engine class
    public class MemoryGameEngine
    {
        private MemoryCard? _first, _second;
        private bool _waiting = false;
        public int Moves { get; private set; }
        public int Matches { get; private set; }

        public event Action? OnMatch;
        public event Action? OnMismatch;
        public event Action? OnWin;

        public void Flip(MemoryCard card, MemoryGameBoard board)
        {
            if (_waiting || card.IsFlipped || card.IsMatched) return;
            card.IsFlipped = true;
            card.Button!.Text = card.Symbol;
            card.Button.BackColor = UIHelper.AccentColor;

            if (_first == null) { _first = card; return; }

            _second = card;
            Moves++;

            if (_first.PairID == _second.PairID)
            {
                _first.IsMatched = _second.IsMatched = true;

                _first.Button!.BackColor = Color.FromArgb(39, 174, 96);
                _first.Button.ForeColor = Color.White;

                _second.Button!.BackColor = Color.FromArgb(39, 174, 96);
                _second.Button.ForeColor = Color.White;
                _first = _second = null;
                Matches++;
                OnMatch?.Invoke();
                if (board.AllMatched) OnWin?.Invoke();
            }
            else
            {
                _waiting = true;
                OnMismatch?.Invoke();
                var f = _first; var s = _second;
                var t = new System.Windows.Forms.Timer { Interval = 900 };
                t.Tick += (_, __) =>
                {
                    f.IsFlipped = s.IsFlipped = false;
                    f.Button!.Text = "?"; f.Button.BackColor = UIHelper.SidebarBg;
                    s.Button!.Text = "?"; s.Button.BackColor = UIHelper.SidebarBg;
                    _first = _second = null;
                    _waiting = false;
                    t.Stop(); t.Dispose();
                };
                t.Start();
            }
        }

        public int CalculateScore(int timeTaken)
        {
            return Math.Max(0, (Matches * 100) - (Moves * 5) - (timeTaken / 2));
        }
    }

    public class GameMemoryMatrix : UserControl
    {
        private MemoryGameBoard? _board;
        private MemoryGameEngine _engine = new();
        private System.Windows.Forms.Timer _gameTimer = new() { Interval = 1000 };
        private int _elapsed;
        private string _difficulty = "Easy";

        private Panel _gamePanel = null!;
        private Panel _statsPanel = null!;
        private Label _lblMoves = null!, _lblTimer = null!, _lblMatches = null!;

        public GameMemoryMatrix()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.PrimaryBg;
            _gameTimer.Tick += (s, e) =>
            {
                _elapsed++;
                _lblTimer.Text = $"⏱ {_elapsed / 60:00}:{_elapsed % 60:00}";
            };
            BuildUI();
        }

        private void BuildUI()
        {
            // Header controls
            var lblTitle = new Label
            {
                Text = "🧠 Memory Matrix",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = UIHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            var diffPanel = new Panel { Bounds = new Rectangle(0, 50, 800, 40), BackColor = Color.Transparent };
            string[] diffs = { "Easy (4×4)", "Medium (5×4)", "Hard (6×5)" };
            string[] diffKeys = { "Easy", "Medium", "Hard" };
            int dx = 0;
            for (int i = 0; i < diffs.Length; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = diffs[i],
                    Size = new Size(130, 34),
                    Location = new Point(dx, 0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = i == 0 ? UIHelper.HighlightColor : UIHelper.CardBg,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Tag = diffKeys[i]
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) =>
                {
                    _difficulty = btn.Tag!.ToString()!;
                    foreach (Control c in diffPanel.Controls)
                        c.BackColor = UIHelper.CardBg;
                    btn.BackColor = UIHelper.HighlightColor;
                    StartGame();
                };
                diffPanel.Controls.Add(btn);
                dx += 140;
            }

            // Stats row
            _statsPanel = new Panel { Bounds = new Rectangle(0, 100, 600, 50), BackColor = Color.Transparent };
            _lblMoves = CreateStatLabel("Moves: 0", 0);
            _lblTimer = CreateStatLabel("⏱ 00:00", 160);
            _lblMatches = CreateStatLabel("Matches: 0", 300);
            var btnNew = new Button
            {
                Text = "▶ New Game",
                Bounds = new Rectangle(440, 8, 120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = UIHelper.SuccessColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.Click += (s, e) => StartGame();
            _statsPanel.Controls.AddRange(new Control[] { _lblMoves, _lblTimer, _lblMatches, btnNew });

            // Game panel
            _gamePanel = new Panel
            {
                Location = new Point(0, 165),
                BackColor = UIHelper.PrimaryBg,
                Size = new Size(Width - 40, Height - 200),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.AddRange(new Control[] { lblTitle, diffPanel, _statsPanel, _gamePanel });
            //StartGame();
        }

        private Label CreateStatLabel(string text, int x) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = UIHelper.TextPrimary,
            Bounds = new Rectangle(x, 12, 150, 28),
            BackColor = Color.Transparent
        };

        private void StartGame()
        {
            _gameTimer.Stop();
            _elapsed = 0;
            _engine = new MemoryGameEngine();
            _engine.OnMatch += () =>
            {
                _lblMatches.Text = $"Matches: {_engine.Matches}";
                _lblMoves.Text = $"Moves: {_engine.Moves}";
            };
            _engine.OnMismatch += () => _lblMoves.Text = $"Moves: {_engine.Moves}";
            _engine.OnWin += OnGameWon;

            _board = new MemoryGameBoard(_difficulty);
            _lblTimer.Text = "⏱ 00:00";
            _lblMoves.Text = "Moves: 0";
            _lblMatches.Text = "Matches: 0";

            _gamePanel.Controls.Clear();
            int cardW = _difficulty == "Hard" ? 80 : 90;
            int cardH = _difficulty == "Hard" ? 80 : 90;
            int gapX = 10, gapY = 10;
            int totalW = _board.GridCols * cardW + (_board.GridCols - 1) * gapX;
            int totalH = _board.GridRows * cardH + (_board.GridRows - 1) * gapY;

            int panelWidth = _gamePanel.Width > 100 ? _gamePanel.Width : (Width - 40);
            int startX = Math.Max(0, (panelWidth - totalW) / 2);
            int startY = Math.Max(0, (_gamePanel.Height - totalH) / 2);

            for (int r = 0; r < _board.GridRows; r++)
            {
                for (int c = 0; c < _board.GridCols; c++)
                {
                    var card = _board.Cards[r * _board.GridCols + c];
                    var btn = new Button
                    {
                        Text = "?",
                        Font = new Font("Segoe UI", 18f),
                        ForeColor = UIHelper.TextSecondary,
                        BackColor = UIHelper.SidebarBg,
                        FlatStyle = FlatStyle.Flat,
                        Size = new Size(cardW, cardH),
                        Location = new Point(
                            startX + c * (cardW + gapX),
                            startY + r * (cardH + gapY)
                        ),
                        Cursor = Cursors.Hand,
                        Tag = card
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = UIHelper.BorderColor;
                    card.Button = btn;
                    var captured = card;
                    btn.Click += (s, e) =>
                    {
                        _engine.Flip(captured, _board);
                        //if (captured.IsMatched)
                        //{
                        //    btn.BackColor = Color.FromArgb(39, 174, 96);
                        //    btn.ForeColor = Color.White;
                        //}
                    };
                    _gamePanel.Controls.Add(btn);
                }
            }
            _gameTimer.Start();
        }

        private void OnGameWon()
        {
            _gameTimer.Stop();
            int score = _engine.CalculateScore(_elapsed);

            // Save score
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO MemoryScores (UserID,Score,Difficulty,Moves,TimeTaken) VALUES (@u,@s,@d,@m,@t)",
                    DatabaseHelper.Param("@u", User.CurrentUser!.UserID),
                    DatabaseHelper.Param("@s", score),
                    DatabaseHelper.Param("@d", _difficulty),
                    DatabaseHelper.Param("@m", _engine.Moves),
                    DatabaseHelper.Param("@t", _elapsed));
            }
            catch { }

            var result = MessageBox.Show(
                $"🎉 Congratulations! You matched all pairs!\n\n" +
                $"Difficulty: {_difficulty}\n" +
                $"Moves: {_engine.Moves}\n" +
                $"Time: {_elapsed / 60:00}:{_elapsed % 60:00}\n" +
                $"Score: {score}\n\n" +
                "Play again?",
                "You Won!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes) StartGame();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            _gamePanel.Size = new Size(Width - 40, Height - 200);
        }
    }
}
