using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface IBudgetDao
    {
        Budget GetBudgetByTeamAndMonth(int teamId, DateTime budgetMonth);
        List<Budget> GetAllBudgets();
        int AddBudget(Budget budget);
        bool AlertExists(int budgetId, decimal thresholdPct);
        List<Alert> GetAllAlerts();
    }
}
