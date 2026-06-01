using System;

namespace GameHubPro.Models
{
    public class Word
    {
        public int WordID { get; set; }
        public string OriginalWord { get; set; } = "";
        public string ScrambledWord { get; set; } = "";
        public string Hint { get; set; } = "";
        public string Difficulty { get; set; } = "Medium";
        public string Category { get; set; } = "";
    }

    public class TypingText
    {
        public int TextID { get; set; }
        public string Content { get; set; } = "";
        public string Difficulty { get; set; } = "Medium";
        public int WordCount { get; set; }
    }
}
