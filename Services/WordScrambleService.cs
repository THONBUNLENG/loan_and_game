using System;
using System.Collections.Generic;
using System.Data;
using GameHubPro.Database;
using GameHubPro.Models;

namespace GameHubPro.Services
{
    public class WordScrambleService
    {
        private static WordScrambleService? _instance;
        public static WordScrambleService Instance => _instance ??= new WordScrambleService();

        public List<Word> GetWords(string difficulty, int count = 10)
        {
            string sql = difficulty == "All"
                ? "SELECT TOP (@n) * FROM Words ORDER BY NEWID()"
                : "SELECT TOP (@n) * FROM Words WHERE Difficulty = @d ORDER BY NEWID()";

            var dt = difficulty == "All"
                ? DatabaseHelper.ExecuteQuery(sql, DatabaseHelper.Param("@n", count))
                : DatabaseHelper.ExecuteQuery(sql, DatabaseHelper.Param("@n", count), DatabaseHelper.Param("@d", difficulty));

            var list = new List<Word>();
            foreach (DataRow r in dt.Rows)
                list.Add(new Word
                {
                    WordID = Convert.ToInt32(r["WordID"]),
                    OriginalWord = r["Word"].ToString()!,
                    ScrambledWord = r["ScrambledWord"].ToString()!,
                    Hint = r["Hint"].ToString()!,
                    Difficulty = r["Difficulty"].ToString()!,
                    Category = r["Category"].ToString()!
                });
            return list;
        }

        public void SaveScore(int userID, int score, int wordsSolved, string difficulty)
        {
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO WordScrambleScores (UserID,Score,WordsSolved,Difficulty) VALUES (@u,@s,@w,@d)",
                DatabaseHelper.Param("@u", userID),
                DatabaseHelper.Param("@s", score),
                DatabaseHelper.Param("@w", wordsSolved),
                DatabaseHelper.Param("@d", difficulty));
        }

        public static string ScrambleWord(string word)
        {
            var rng = new Random();
            var chars = word.ToCharArray();
            int attempts = 0;
            do
            {
                for (int i = chars.Length - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (chars[i], chars[j]) = (chars[j], chars[i]);
                }
                attempts++;
            } while (new string(chars) == word && attempts < 10);
            return new string(chars);
        }
    }
}
