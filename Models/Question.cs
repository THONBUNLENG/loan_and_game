using System;

namespace GameHubPro.Models
{
    public class Question
    {
        public int QuestionID { get; set; }
        public string QuestionText { get; set; } = "";
        public string OptionA { get; set; } = "";
        public string OptionB { get; set; } = "";
        public string OptionC { get; set; } = "";
        public string OptionD { get; set; } = "";
        public char CorrectAnswer { get; set; }
        public string Category { get; set; } = "";
        public string Difficulty { get; set; } = "Medium";

        public string GetOption(char letter) => letter switch
        {
            'A' => OptionA,
            'B' => OptionB,
            'C' => OptionC,
            'D' => OptionD,
            _ => ""
        };
    }
}
