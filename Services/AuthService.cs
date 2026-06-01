using System;
using System.Data;
using System.Data.SqlClient;
using GameHubPro.Database;
using GameHubPro.Helpers;
using GameHubPro.Models;

namespace GameHubPro.Services
{
    public class AuthService
    {
        private static AuthService? _instance;
        public static AuthService Instance => _instance ??= new AuthService();

        private AuthService() { }

        public (bool success, string message, User? user) Login(string username, string password)
        {
            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Username = @u",
                    DatabaseHelper.Param("@u", username));

                if (dt.Rows.Count == 0)
                    return (false, "Invalid username or password.", null);

                var row = dt.Rows[0];
                bool isLocked = Convert.ToBoolean(row["IsLocked"]);
                int failedAttempts = Convert.ToInt32(row["FailedAttempts"]);

                if (isLocked)
                    return (false, "Account is locked. Contact administrator.", null);

                string storedHash = row["PasswordHash"].ToString()!;
                if (!SecurityHelper.VerifyPassword(password, storedHash))
                {
                    int newAttempts = failedAttempts + 1;
                    bool lockNow = newAttempts >= 5;
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Users SET FailedAttempts = @a, IsLocked = @l WHERE Username = @u",
                        DatabaseHelper.Param("@a", newAttempts),
                        DatabaseHelper.Param("@l", lockNow),
                        DatabaseHelper.Param("@u", username));

                    string msg = lockNow
                        ? "Too many failed attempts. Account is now locked."
                        : $"Invalid password. {5 - newAttempts} attempt(s) remaining.";
                    return (false, msg, null);
                }

                // Reset failed attempts and update last login
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Users SET FailedAttempts = 0, IsLocked = 0, LastLogin = GETDATE() WHERE Username = @u",
                    DatabaseHelper.Param("@u", username));

                var user = new User
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Role = row["Role"].ToString()!,
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                    LastLogin = row["LastLogin"] == DBNull.Value ? null : Convert.ToDateTime(row["LastLogin"])
                };

                User.CurrentUser = user;
                return (true, "Login successful.", user);
            }
            catch (Exception ex)
            {
                return (false, $"Database error: {ex.Message}", null);
            }
        }

        public (bool success, string message) Register(string username, string password, string email)
        {
            try
            {
                // Check existing
                var check = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Username = @u OR Email = @e",
                    DatabaseHelper.Param("@u", username),
                    DatabaseHelper.Param("@e", email));

                if (Convert.ToInt32(check) > 0)
                    return (false, "Username or email already exists.");

                string hash = SecurityHelper.HashPassword(password);
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Users (Username, PasswordHash, Email) VALUES (@u, @p, @e)",
                    DatabaseHelper.Param("@u", username),
                    DatabaseHelper.Param("@p", hash),
                    DatabaseHelper.Param("@e", email));

                return (true, "Registration successful! You can now log in.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public void Logout()
        {
            User.CurrentUser = null;
        }
    }
}
