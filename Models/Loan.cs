using System;

namespace GameHubPro.Models
{
    public enum LoanStatus { Pending, Approved, Active, Paid, Defaulted }

    public class Loan
    {
        public int LoanID { get; set; }
        public int BorrowerID { get; set; }
        public string BorrowerName { get; set; } = "";
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public DateTime StartDate { get; set; }
        public LoanStatus Status { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal OutstandingBalance { get; set; }
    }
}
