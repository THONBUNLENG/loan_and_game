using System;

namespace GameHubPro.Models
{
    public class GameScore
    {
        public int Rank { get; set; }
        public string Username { get; set; } = "";
        public int Score { get; set; }
        public string GameType { get; set; } = "";
        public DateTime DatePlayed { get; set; }
    }
}
