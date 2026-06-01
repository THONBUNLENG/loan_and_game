using System;
using System.Collections.Generic;
using System.Data;
using GameHubPro.Database;
using GameHubPro.Models;

namespace GameHubPro.Services
{
    public class LoanService
    {
        private static LoanService? _instance;
        public static LoanService Instance => _instance ??= new LoanService();

        // Borrower CRUD
        public List<Borrower> GetAllBorrowers()
        {
            var list = new List<Borrower>();
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Borrowers ORDER BY FullName");
            foreach (DataRow r in dt.Rows)
                list.Add(MapBorrower(r));
            return list;
        }

        public void DeleteLoan(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Loans WHERE LoanID = @id",
                DatabaseHelper.Param("@id", id));
        }

        public int AddBorrower(Borrower b)
        {
            return DatabaseHelper.ExecuteInsertGetId(
                "INSERT INTO Borrowers (FullName, Email, Phone, Address, NationalID) VALUES (@n,@e,@p,@a,@id)",
                DatabaseHelper.Param("@n", b.FullName),
                DatabaseHelper.Param("@e", b.Email),
                DatabaseHelper.Param("@p", b.Phone),
                DatabaseHelper.Param("@a", b.Address),
                DatabaseHelper.Param("@id", b.NationalID));
        }

        public void UpdateBorrower(Borrower b)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Borrowers SET FullName=@n, Email=@e, Phone=@p, Address=@a, NationalID=@id WHERE BorrowerID=@bid",
                DatabaseHelper.Param("@n", b.FullName),
                DatabaseHelper.Param("@e", b.Email),
                DatabaseHelper.Param("@p", b.Phone),
                DatabaseHelper.Param("@a", b.Address),
                DatabaseHelper.Param("@id", b.NationalID),
                DatabaseHelper.Param("@bid", b.BorrowerID));
        }

        public void DeleteBorrower(int borrowerID)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Borrowers WHERE BorrowerID=@id",
                DatabaseHelper.Param("@id", borrowerID));
        }

        // Loan CRUD
        public DataTable GetLoansTable(string? statusFilter = null)
        {
            string sql = @"SELECT l.LoanID, b.FullName AS Borrower, b.Phone,
                l.LoanAmount, l.InterestRate, l.TermMonths, l.StartDate, l.Status,
                ISNULL((SELECT SUM(AmountPaid) FROM Payments WHERE LoanID = l.LoanID),0) AS TotalPaid,
                l.LoanAmount - ISNULL((SELECT SUM(AmountPaid) FROM Payments WHERE LoanID = l.LoanID),0) AS Outstanding
                FROM Loans l JOIN Borrowers b ON l.BorrowerID = b.BorrowerID";

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                sql += " WHERE l.Status = @s";

            sql += " ORDER BY l.CreatedAt DESC";

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                return DatabaseHelper.ExecuteQuery(sql, DatabaseHelper.Param("@s", statusFilter));

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public int AddLoan(Loan loan)
        {
            var id = DatabaseHelper.ExecuteInsertGetId(
                "INSERT INTO Loans (BorrowerID,LoanAmount,InterestRate,TermMonths,StartDate,Status,ApprovedBy,Notes) " +
                "VALUES (@bid,@amt,@rate,@term,@start,@status,@appby,@notes)",
                DatabaseHelper.Param("@bid", loan.BorrowerID),
                DatabaseHelper.Param("@amt", loan.LoanAmount),
                DatabaseHelper.Param("@rate", loan.InterestRate),
                DatabaseHelper.Param("@term", loan.TermMonths),
                DatabaseHelper.Param("@start", loan.StartDate),
                DatabaseHelper.Param("@status", loan.Status.ToString()),
                DatabaseHelper.Param("@appby", (object?)loan.ApprovedBy ?? DBNull.Value),
                DatabaseHelper.Param("@notes", (object?)loan.Notes ?? DBNull.Value));

            LogAudit(id, "Loan Created", Models.User.CurrentUser?.Username ?? "System");
            return id;
        }

        public void UpdateLoanStatus(int loanID, LoanStatus status, string changedBy)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Loans SET Status=@s WHERE LoanID=@id",
                DatabaseHelper.Param("@s", status.ToString()),
                DatabaseHelper.Param("@id", loanID));
            LogAudit(loanID, $"Status changed to {status}", changedBy);
        }

        public int AddPayment(Payment p)
        {
            return DatabaseHelper.ExecuteInsertGetId(
                "INSERT INTO Payments (LoanID,AmountPaid,PaymentDate,RemainingBalance,Notes) VALUES (@lid,@amt,@date,@rem,@notes)",
                DatabaseHelper.Param("@lid", p.LoanID),
                DatabaseHelper.Param("@amt", p.AmountPaid),
                DatabaseHelper.Param("@date", p.PaymentDate),
                DatabaseHelper.Param("@rem", p.RemainingBalance),
                DatabaseHelper.Param("@notes", (object?)p.Notes ?? DBNull.Value));
        }

        public DataTable GetPayments(int loanID)
        {
            return DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Payments WHERE LoanID=@id ORDER BY PaymentDate DESC",
                DatabaseHelper.Param("@id", loanID));
        }

        public DataTable GetLoanSummaryStats()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT 
                    COUNT(*) AS TotalLoans,
                    SUM(CASE WHEN Status='Active' THEN 1 ELSE 0 END) AS ActiveLoans,
                    SUM(CASE WHEN Status='Pending' THEN 1 ELSE 0 END) AS PendingLoans,
                    SUM(LoanAmount) AS TotalLoanValue,
                    ISNULL((SELECT SUM(AmountPaid) FROM Payments),0) AS TotalCollected
                FROM Loans");
        }

        private void LogAudit(int loanID, string action, string changedBy)
        {
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO LoanAudit (LoanID,Action,ChangedBy) VALUES (@l,@a,@c)",
                DatabaseHelper.Param("@l", loanID),
                DatabaseHelper.Param("@a", action),
                DatabaseHelper.Param("@c", changedBy));
        }

        private Borrower MapBorrower(DataRow r) => new Borrower
        {
            BorrowerID = Convert.ToInt32(r["BorrowerID"]),
            FullName = r["FullName"].ToString()!,
            Email = r["Email"]?.ToString() ?? "",
            Phone = r["Phone"].ToString()!,
            Address = r["Address"]?.ToString() ?? "",
            NationalID = r["NationalID"]?.ToString() ?? "",
            CreatedAt = Convert.ToDateTime(r["CreatedAt"])
        };
    }
}
