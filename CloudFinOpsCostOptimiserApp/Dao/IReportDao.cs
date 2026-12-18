using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface IReportDao
    {
        List<TeamCostSummary> GetMonthToDateCostPerTeam(DateTime monthStart, DateTime asOfDate);
        decimal GetMonthToDateCostForTeam(string teamName, DateTime monthStart, DateTime asOfDate);
        List<ResourceCostSummary> GetTopExpensiveResources(int top);
        SavingsSummary GetSavingsSummary();

    }
}
