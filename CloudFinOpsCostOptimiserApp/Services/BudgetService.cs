using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using CloudFinOpsCostOptimiserApp.Services;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public class BudgetService : IBudgetService
    {
        private const decimal AlertThresholdPct = 80m;

        private readonly IBudgetDao _budgetDao;
        private readonly IReportDao _reportDao;
        private readonly ITeamService _teamService;

        public event EventHandler<BudgetAlertEventArgs> BudgetThresholdCrossed;

        public BudgetService() : this(new BudgetDao(), new ReportDao(), new TeamService()) { }

        public BudgetService(IBudgetDao budgetDao, IReportDao reportDao, ITeamService teamService)
        {
            _budgetDao = budgetDao ?? throw new ArgumentNullException(nameof(budgetDao));
            _reportDao = reportDao ?? throw new ArgumentNullException(nameof(reportDao));
            _teamService = teamService ?? throw new ArgumentNullException(nameof(teamService));
        }

        // FR4: one budget per team per month. The date is normalised to the 1st of the month.
        public int DefineBudget(int teamId, DateTime budgetMonth, decimal amount)
        {
            _teamService.GetTeamById(teamId);

            DateTime monthStart = FirstOfMonth(budgetMonth);

            if (_budgetDao.GetBudgetByTeamAndMonth(teamId, monthStart) != null)
                throw new DuplicateEntityException($"A budget already exists for this team in {monthStart:MMMM yyyy}.");

            return _budgetDao.AddBudget(new Budget(0, teamId, monthStart, amount));
        }

        public Budget GetBudgetForTeamAndMonth(int teamId, DateTime anyDateInMonth) =>
            _budgetDao.GetBudgetByTeamAndMonth(teamId, FirstOfMonth(anyDateInMonth));

        public List<Budget> GetAllBudgets() => _budgetDao.GetAllBudgets();

        public BudgetStatus GetBudgetStatus(int teamId, DateTime asOfDate)
        {
            Team team = _teamService.GetTeamById(teamId);
            DateTime monthStart = FirstOfMonth(asOfDate);

            Budget budget = GetBudgetForTeamAndMonth(teamId, asOfDate)
                            ?? throw new BudgetNotDefinedException(teamId, monthStart);

            decimal monthToDate = _reportDao.GetMonthToDateCostForTeam(team.TeamName, monthStart, asOfDate.Date);
            bool alertRaised = _budgetDao.AlertExists(budget.BudgetId, AlertThresholdPct);

            return BuildStatus(team.TeamName, budget, monthToDate, asOfDate.Date, alertRaised);
        }

        // BR3: returns the alert to save with the cost record, or null when none is due.
        // This method does not save anything and does not raise the event.
        public Alert CreateAlertIfThresholdCrossed(Budget budget, decimal monthToDate)
        {
            if (budget == null) throw new ArgumentNullException(nameof(budget));

            decimal consumedPct = Math.Round(monthToDate / budget.Amount * 100m, 2);

            if (consumedPct < AlertThresholdPct) return null;
            if (_budgetDao.AlertExists(budget.BudgetId, AlertThresholdPct)) return null;

            return new Alert(0, budget.BudgetId, AlertThresholdPct, consumedPct, DateTime.Now);
        }

        public bool AlertExists(int budgetId) => _budgetDao.AlertExists(budgetId, AlertThresholdPct);

        // Called by CostService only after the cost and alert transaction has committed.
        public void RaiseBudgetThresholdCrossed(string teamName, Budget budget, Alert alert, decimal monthToDate)
        {
            if (budget == null) throw new ArgumentNullException(nameof(budget));
            if (alert == null) return;   // nothing to announce

            var args = new BudgetAlertEventArgs(
                teamName,
                budget.BudgetId,
                alert.ThresholdPct,
                alert.ConsumedPct,
                budget.Amount,
                monthToDate,
                alert.RaisedAt);

            OnBudgetThresholdCrossed(args);
        }

        // Copy the delegate to a local first, so a subscriber removed on another thread cannot cause a null reference.
        protected virtual void OnBudgetThresholdCrossed(BudgetAlertEventArgs e)
        {
            EventHandler<BudgetAlertEventArgs> handler = BudgetThresholdCrossed;
            handler?.Invoke(this, e);
        }

        // Calculation: budget consumed as a percentage, and a month-end forecast from the daily average.
        public BudgetStatus BuildStatus(string teamName, Budget budget, decimal monthToDate, DateTime asOfDate, bool alertRaised)
        {
            if (budget == null) throw new ArgumentNullException(nameof(budget));

            int daysInMonth = DateTime.DaysInMonth(asOfDate.Year, asOfDate.Month);
            decimal dailyAverage = monthToDate / asOfDate.Day;

            return new BudgetStatus
            {
                TeamName = teamName,
                BudgetAmount = budget.Amount,
                MonthToDateCost = monthToDate,
                ConsumedPct = Math.Round(monthToDate / budget.Amount * 100m, 2),
                ForecastMonthEnd = Math.Round(dailyAverage * daysInMonth, 2),
                AlertRaised = alertRaised
            };
        }

        public List<Alert> GetAllAlerts() => _budgetDao.GetAllAlerts();

        private static DateTime FirstOfMonth(DateTime date) => new DateTime(date.Year, date.Month, 1);
    }
}