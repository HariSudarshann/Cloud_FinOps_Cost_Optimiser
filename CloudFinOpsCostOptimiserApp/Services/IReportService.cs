using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface IReportService
    {
        List<TeamCostSummary> GetMonthToDateCostPerTeam(DateTime reportDate);   // R1
        List<ResourceCostSummary> GetTopExpensiveResources(int top);            // R2
        SavingsSummary GetSavingsSummary();
    }
}
