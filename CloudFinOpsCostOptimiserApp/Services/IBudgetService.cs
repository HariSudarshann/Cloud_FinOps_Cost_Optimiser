using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface IBudgetService
    {
        // Raised after an alert has been saved to the database.
        event EventHandler<BudgetAlertEventArgs> BudgetThresholdCrossed;

        int DefineBudget(int teamId, DateTime budgetMonth, decimal amount);       // FR4
        Budget GetBudgetForTeamAndMonth(int teamId, DateTime anyDateInMonth);     // null when no budget exists
        List<Budget> GetAllBudgets();
        BudgetStatus GetBudgetStatus(int teamId, DateTime asOfDate);              // FR4
        Alert CreateAlertIfThresholdCrossed(Budget budget, decimal monthToDate);  // BR3, null when no alert is due
        void RaiseBudgetThresholdCrossed(string teamName, Budget budget, Alert alert, decimal monthToDate);
        BudgetStatus BuildStatus(string teamName, Budget budget, decimal monthToDate, DateTime asOfDate, bool alertRaised);
        bool AlertExists(int budgetId);   // true when the 80% alert is already saved for this budget
        List<Alert> GetAllAlerts();
    }
}
