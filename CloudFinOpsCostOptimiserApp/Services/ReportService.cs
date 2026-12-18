using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportDao _reportDao;

        public ReportService() : this(new ReportDao()) { }

        public ReportService(IReportDao reportDao)
        {
            _reportDao = reportDao ?? throw new ArgumentNullException(nameof(reportDao));
        }

        public List<TeamCostSummary> GetMonthToDateCostPerTeam(DateTime reportDate)
        {
            DateTime monthStart = new DateTime(reportDate.Year, reportDate.Month, 1);
            return _reportDao.GetMonthToDateCostPerTeam(monthStart, reportDate.Date);
        }

        public List<ResourceCostSummary> GetTopExpensiveResources(int top)
        {
            if (top <= 0) throw new ArgumentOutOfRangeException(nameof(top), "Number of results must be greater than zero.");
            return _reportDao.GetTopExpensiveResources(top);
        }

        public SavingsSummary GetSavingsSummary() => _reportDao.GetSavingsSummary();
    }
}

