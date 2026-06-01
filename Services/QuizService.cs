using System;
using System.Collections.Generic;
using System.Data;
using GameHubPro.Database;
using GameHubPro.Models;

namespace GameHubPro.Services
{
    public class QuizService
    {
        private static QuizService? _instance;
        public static QuizService Instance => _instance ??= new QuizService();

        public List<Question> GetQuestions(string category, int count = 10)
        {
            string sql = category == "All"
                ? "SELECT TOP (@n) * FROM Questions ORDER BY NEWID()"
                : "SELECT TOP (@n) * FROM Questions WHERE Category = @cat ORDER BY NEWID()";

            var dt = category == "All"
                ? DatabaseHelper.ExecuteQuery(sql, DatabaseHelper.Param("@n", count))
                : DatabaseHelper.ExecuteQuery(sql, DatabaseHelper.Param("@n", count), DatabaseHelper.Param("@cat", category));

            var list = new List<Question>();
            foreach (DataRow r in dt.Rows)
                list.Add(MapQuestion(r));
            return list;
        }

        public List<string> GetCategories()
        {
            var list = new List<string> { "All" };
            var dt = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Category FROM Questions ORDER BY Category");
            foreach (DataRow r in dt.Rows)
                list.Add(r[0].ToString()!);
            return list;
        }

        public void SaveScore(int userID, int score, string category, int total, int correct)
        {
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO QuizScores (UserID,Score,Category,TotalQuestions,CorrectAnswers) VALUES (@u,@s,@c,@t,@cor)",
                DatabaseHelper.Param("@u", userID),
                DatabaseHelper.Param("@s", score),
                DatabaseHelper.Param("@c", category),
                DatabaseHelper.Param("@t", total),
                DatabaseHelper.Param("@cor", correct));
        }

        public static string GetGrade(int score, int maxScore)
        {
            double pct = (double)score / maxScore * 100;
            return pct >= 90 ? "A" : pct >= 80 ? "B" : pct >= 70 ? "C" : pct >= 60 ? "D" : "F";
        }

        private Question MapQuestion(DataRow r) => new Question
        {
            QuestionID = Convert.ToInt32(r["QuestionID"]),
            QuestionText = r["QuestionText"].ToString()!,
            OptionA = r["OptionA"].ToString()!,
            OptionB = r["OptionB"].ToString()!,
            OptionC = r["OptionC"].ToString()!,
            OptionD = r["OptionD"].ToString()!,
            CorrectAnswer = r["CorrectAnswer"].ToString()![0],
            Category = r["Category"].ToString()!,
            Difficulty = r["Difficulty"].ToString()!
        };
    }
}
