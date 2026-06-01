using System;
using System.Data;
using GameHubPro.Database;

namespace GameHubPro.Services
{
    public class LeaderboardService
    {
        private static LeaderboardService? _instance;
        public static LeaderboardService Instance => _instance ??= new LeaderboardService();

        public DataTable GetLeaderboard(string gameType = "All", int topN = 50)
        {
            string sql;
            if (gameType == "All")
            {
                sql = @"SELECT TOP (@n) RANK() OVER (ORDER BY Score DESC) AS [Rank],
                    Username, Score, GameType, DatePlayed
                    FROM vw_Leaderboard ORDER BY Score DESC";
                return DatabaseHelper.ExecuteQuery(sql, DatabaseHelper.Param("@n", topN));
            }
            else
            {
                sql = @"SELECT TOP (@n) RANK() OVER (ORDER BY Score DESC) AS [Rank],
                    Username, Score, GameType, DatePlayed
                    FROM vw_Leaderboard WHERE GameType = @g ORDER BY Score DESC";
                return DatabaseHelper.ExecuteQuery(sql,
                    DatabaseHelper.Param("@n", topN),
                    DatabaseHelper.Param("@g", gameType));
            }
        }

        public int GetUserRank(int userID, string gameType)
        {
            try
            {
                var result = DatabaseHelper.ExecuteScalar(@"
                    SELECT UserRank FROM (
                        SELECT UserID, RANK() OVER (ORDER BY MAX(Score) DESC) AS UserRank
                        FROM (
                            SELECT UserID, Score FROM QuizScores
                            UNION ALL SELECT UserID, Score FROM MemoryScores
                            UNION ALL SELECT UserID, Score FROM WordScrambleScores
                            UNION ALL SELECT UserID, CAST(WPM AS INT) FROM TypingScores
                            UNION ALL SELECT UserID, Score FROM ReactionScores
                        ) s GROUP BY UserID
                    ) ranked WHERE UserID = @uid",
                    DatabaseHelper.Param("@uid", userID));
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch { return 0; }
        }

        public DataTable GetUserStats(int userID)
        {
            return DatabaseHelper.ExecuteStoredProcedure("sp_GetUserStats",
                DatabaseHelper.Param("@UserID", userID));
        }
    }
}
