using System;

namespace GameHubPro.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsLocked { get; set; }
        public int FailedAttempts { get; set; }
        public string Role { get; set; } = "User";

        // Session tracking
        public static User? CurrentUser { get; set; }
    }
}
