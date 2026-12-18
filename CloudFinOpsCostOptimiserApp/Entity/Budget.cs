using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
    public class Budget
    {
        private int _budgetId;
        private int _teamId;
        private DateTime _budgetMonth;
        private decimal _amount;

        public Budget() { }

        public Budget(int budgetId, int teamId, DateTime budgetMonth, decimal amount)
        {
            BudgetId = budgetId;
            TeamId = teamId;
            BudgetMonth = budgetMonth;
            Amount = amount;
        }

        public int BudgetId
        {
            get => _budgetId;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Budget ID cannot be negative.");
                _budgetId = value;
            }
        }

        public int TeamId
        {
            get => _teamId;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Team ID must be greater than zero.");
                _teamId = value;
            }
        }

        // Context rule: a budget always covers one whole month, so the day must be the 1st.
        public DateTime BudgetMonth
        {
            get => _budgetMonth;
            set
            {
                if (value.Day != 1) throw new ArgumentException("Budget month must be the first day of the month.", nameof(value));
                _budgetMonth = value.Date;
            }
        }

        public decimal Amount
        {
            get => _amount;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Budget amount must be greater than zero.");
                _amount = value;
            }
        }
    }
}
