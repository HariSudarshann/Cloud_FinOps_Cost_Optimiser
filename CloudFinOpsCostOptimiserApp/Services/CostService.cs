using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public class CostService : ICostService
    {
        private readonly ICostDao _costDao;
        private readonly IReportDao _reportDao;
        private readonly IResourceService _resourceService;
        private readonly ITeamService _teamService;
        private readonly IBudgetService _budgetService;

        // The budget service must be shared with the caller, so that event subscribers see the events.
        public CostService(IBudgetService budgetService)
            : this(new CostDao(), new ReportDao(), new ResourceService(), new TeamService(), budgetService) { }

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
                _costDao.SaveCostRecord(record, null);
                return new BudgetStatus { TeamName = team.TeamName };
            }

            decimal monthToDateAfter = _reportDao.GetMonthToDateCostForTeam(team.TeamName, monthStart, recordDate.Date)
                                       + costAmount;

            // 1. Decide whether an alert is due (no side effects).
            Alert alert = _budgetService.CreateAlertIfThresholdCrossed(budget, monthToDateAfter);

            // 2. Save the cost and the alert in one transaction. If this throws, no event is raised.
            _costDao.SaveCostRecord(record, alert);

            // 3. Only after the commit, announce the alert (unchanged).
            _budgetService.RaiseBudgetThresholdCrossed(team.TeamName, budget, alert, monthToDateAfter);

            // 4. Status for the screen: the 80% alert exists for the month, whether it was just created or earlier.
            bool alertExists = alert != null || _budgetService.AlertExists(budget.BudgetId);

            return _budgetService.BuildStatus(team.TeamName, budget, monthToDateAfter, recordDate.Date, alertExists);
        }
    }
}