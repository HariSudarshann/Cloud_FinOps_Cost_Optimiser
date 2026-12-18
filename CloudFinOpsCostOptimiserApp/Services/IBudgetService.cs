using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface IBudgetService
    {
        int DefineBudget(int teamId, DateTime budgetMonth, decimal amount);       // FR4, throws DuplicateEntityException
        Budget GetBudgetForTeamAndMonth(int teamId, DateTime anyDateInMonth);     // returns null when no budget exists
        List<Budget> GetAllBudgets();
        BudgetStatus GetBudgetStatus(int teamId, DateTime asOfDate);              // FR4, throws BudgetNotDefinedException
        Alert CreateAlertIfThresholdCrossed(Budget budget, decimal monthToDate);  // BR3, returns null when no alert is due
        BudgetStatus BuildStatus(string teamName, Budget budget, decimal monthToDate, DateTime asOfDate, bool alertRaised);
        List<Alert> GetAllAlerts();
    }
}
