using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Exceptions
{
    public class BudgetNotDefinedException : FinOpsException
    {
        public BudgetNotDefinedException(int teamId, DateTime budgetMonth)
           : base($"No budget is defined for team {teamId} in {budgetMonth:MMMM yyyy}.") { }
    }
}
