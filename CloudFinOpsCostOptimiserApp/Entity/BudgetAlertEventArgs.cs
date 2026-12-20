using System;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    // Data sent with the BudgetThresholdCrossed event. Read-only, because it describes something that has already happened.
    public class BudgetAlertEventArgs : EventArgs
    {
        public BudgetAlertEventArgs(string teamName, int budgetId, decimal thresholdPct, decimal consumedPct,
                                    decimal budgetAmount, decimal monthToDate, DateTime raisedAt)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("Team name is required.", nameof(teamName));

            TeamName = teamName;
            BudgetId = budgetId;
            ThresholdPct = thresholdPct;
            ConsumedPct = consumedPct;
            BudgetAmount = budgetAmount;
            MonthToDate = monthToDate;
            RaisedAt = raisedAt;
        }

        public string TeamName { get; }
        public int BudgetId { get; }
        public decimal ThresholdPct { get; }
        public decimal ConsumedPct { get; }
        public decimal BudgetAmount { get; }
        public decimal MonthToDate { get; }
        public DateTime RaisedAt { get; }
    }
}