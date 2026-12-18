using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public class CostService : ICostService
    {
        private readonly ICostDao _costDao;
        private readonly IReportDao _reportDao;
        private readonly IResourceService _resourceService;
        private readonly ITeamService _teamService;
        private readonly IBudgetService _budgetService;

        public CostService()
            : this(new CostDao(), new ReportDao(), new ResourceService(), new TeamService(), new BudgetService()) { }

        public CostService(ICostDao costDao, IReportDao reportDao, IResourceService resourceService,
                           ITeamService teamService, IBudgetService budgetService)
        {
            _costDao = costDao ?? throw new ArgumentNullException(nameof(costDao));
            _reportDao = reportDao ?? throw new ArgumentNullException(nameof(reportDao));
            _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));
            _teamService = teamService ?? throw new ArgumentNullException(nameof(teamService));
            _budgetService = budgetService ?? throw new ArgumentNullException(nameof(budgetService));
        }

        public BudgetStatus AddCostRecord(int resourceId, DateTime recordDate, decimal costAmount, decimal avgUtilisationPct)
        {
            Resource resource = _resourceService.GetResourceById(resourceId);

            // BR1: one cost record per resource per day.
            if (_costDao.CostRecordExists(resourceId, recordDate.Date))
                throw new DuplicateCostRecordException(resourceId, recordDate);

            var record = new DailyCostRecord(0, resource.ResourceId, recordDate.Date, costAmount, avgUtilisationPct);

            // BR2: an untagged resource is saved under Unallocated, and no team budget applies.
            int? teamId = _resourceService.GetTeamIdForResource(resource.ResourceId);
            if (teamId == null)
            {
                _costDao.SaveCostRecord(record, null);
                return new BudgetStatus { TeamName = "Unallocated" };
            }

            Team team = _teamService.GetTeamById(teamId.Value);
            DateTime monthStart = new DateTime(recordDate.Year, recordDate.Month, 1);

            Budget budget = _budgetService.GetBudgetForTeamAndMonth(teamId.Value, monthStart);
            if (budget == null)
            {
                // No budget to check against, so the cost is saved without an alert.
                _costDao.SaveCostRecord(record, null);
                return new BudgetStatus { TeamName = team.TeamName };
            }

            decimal monthToDateAfter = _reportDao.GetMonthToDateCostForTeam(team.TeamName, monthStart, recordDate.Date)
                                       + costAmount;

            // BR3 is checked inside BudgetService. The alert is saved in the same transaction as the cost.
            Alert alert = _budgetService.CreateAlertIfThresholdCrossed(budget, monthToDateAfter);

            _costDao.SaveCostRecord(record, alert);

            return _budgetService.BuildStatus(team.TeamName, budget, monthToDateAfter, recordDate.Date, alert != null);
        }
    }
}
