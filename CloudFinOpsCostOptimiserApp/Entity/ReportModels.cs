using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Entity
{
   
        // R1: month-to-date cost per team
        public class TeamCostSummary
        {
            public string TeamName { get; set; }
            public decimal MonthToDateCost { get; set; }
        }

        // R2: most expensive resources
        public class ResourceCostSummary
        {
            public string ResourceName { get; set; }
            public string AccountName { get; set; }
            public string TeamName { get; set; }
            public decimal TotalCost { get; set; }
            public decimal AvgUtilisationPct { get; set; }
        }

        // R3: savings identified versus realised
        public class SavingsSummary
        {
            public decimal SavingsIdentified { get; set; }
            public decimal SavingsRealised { get; set; }
        }

        // FR4 / calculation: budget consumed and month-end forecast
        public class BudgetStatus
        {
            public string TeamName { get; set; }
            public decimal BudgetAmount { get; set; }
            public decimal MonthToDateCost { get; set; }
            public decimal ConsumedPct { get; set; }
            public decimal ForecastMonthEnd { get; set; }
            public bool AlertRaised { get; set; }
        }
    }

