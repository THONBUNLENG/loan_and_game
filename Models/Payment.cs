using System;

namespace GameHubPro.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int LoanID { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal RemainingBalance { get; set; }
        public string? Notes { get; set; }
        public DateTime RecordedAt { get; set; }
    }

    public class AmortizationEntry
    {
        public int Month { get; set; }
        public decimal Payment { get; set; }
        public decimal Principal { get; set; }
        public decimal Interest { get; set; }
        public decimal Balance { get; set; }
    }
}
