using System;

namespace GameHubPro.Models
{
    public class Borrower
    {
        public int BorrowerID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string NationalID { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        public override string ToString() => FullName;
    }
}
