using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class Alert
    {
        private int _alertId;
        private int _budgetId;
        private decimal _thresholdPct;
        private decimal _consumedPct;
        private DateTime _raisedAt;

        public Alert() { }

        public Alert(int alertId, int budgetId, decimal thresholdPct, decimal consumedPct, DateTime raisedAt)
        {
            AlertId = alertId;
            BudgetId = budgetId;
            ThresholdPct = thresholdPct;
            ConsumedPct = consumedPct;   // set after ThresholdPct, because the rule below depends on it
            RaisedAt = raisedAt;
        }

        public int AlertId
        {
            get => _alertId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Alert ID cannot be negative.");
                _alertId = value;
            }
        }

        public int BudgetId
        {
            get => _budgetId;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Budget ID must be greater than zero.");
                _budgetId = value;
            }
        }

        public decimal ThresholdPct
        {
            get => _thresholdPct;
            set
            {
                if (value <= 0 || value > 100) throw new ArgumentOutOfRangeException(nameof(value), "Threshold must be between 0 and 100 percent.");
                _thresholdPct = value;
            }
        }

        // Context rule: an alert only exists when consumption has reached its threshold.
        public decimal ConsumedPct
        {
            get => _consumedPct;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Consumed percentage cannot be negative.");
                if (value < _thresholdPct) throw new ArgumentOutOfRangeException(nameof(value), "Consumed percentage must reach the alert threshold.");
                _consumedPct = value;
            }
        }

        public DateTime RaisedAt
        {
            get => _raisedAt;
            set => _raisedAt = value;
        }
    }
}
