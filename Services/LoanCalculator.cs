using System;
using System.Collections.Generic;
using GameHubPro.Models;

namespace GameHubPro.Services
{
    public class LoanCalculator
    {
        /// <summary>
        /// Calculates the monthly EMI (Equated Monthly Installment)
        /// EMI = P * r * (1+r)^n / ((1+r)^n - 1)
        /// </summary>
        public static decimal CalculateEMI(decimal principal, decimal annualRate, int termMonths)
        {
            if (annualRate == 0)
                return principal / termMonths;

            double r = (double)(annualRate / 100) / 12;
            double emi = (double)principal * r * Math.Pow(1 + r, termMonths)
                         / (Math.Pow(1 + r, termMonths) - 1);
            return Math.Round((decimal)emi, 2);
        }

        public static decimal CalculateTotalPayable(decimal principal, decimal annualRate, int termMonths)
        {
            return CalculateEMI(principal, annualRate, termMonths) * termMonths;
        }

        public static decimal CalculateTotalInterest(decimal principal, decimal annualRate, int termMonths)
        {
            return CalculateTotalPayable(principal, annualRate, termMonths) - principal;
        }

        public static List<AmortizationEntry> GenerateAmortizationSchedule(
            decimal principal, decimal annualRate, int termMonths, DateTime startDate)
        {
            var schedule = new List<AmortizationEntry>();
            double r = (double)(annualRate / 100) / 12;
            decimal emi = CalculateEMI(principal, annualRate, termMonths);
            decimal balance = principal;

            for (int month = 1; month <= termMonths; month++)
            {
                decimal interest = Math.Round(balance * (decimal)r, 2);
                decimal principalPart = emi - interest;
                balance -= principalPart;
                if (balance < 0) balance = 0;

                schedule.Add(new AmortizationEntry
                {
                    Month = month,
                    Payment = emi,
                    Interest = interest,
                    Principal = principalPart,
                    Balance = balance
                });
            }

            return schedule;
        }

        public static bool IsOverdue(Loan loan, decimal totalPaid)
        {
            if (loan.Status != LoanStatus.Active) return false;
            decimal emi = CalculateEMI(loan.LoanAmount, loan.InterestRate, loan.TermMonths);
            int monthsElapsed = (int)((DateTime.Today - loan.StartDate).TotalDays / 30.44);
            decimal expectedPaid = emi * Math.Min(monthsElapsed, loan.TermMonths);
            return totalPaid < expectedPaid - 1;
        }
    }
}
