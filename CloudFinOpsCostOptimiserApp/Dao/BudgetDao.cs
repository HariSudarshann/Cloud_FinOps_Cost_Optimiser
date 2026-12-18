using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class BudgetDao : IBudgetDao
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public BudgetDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Budget GetBudgetByTeamAndMonth(int teamId, DateTime budgetMonth) =>
            db.Query("SELECT budget_id, team_id, budget_month, amount FROM budget " +
                     "WHERE team_id = @TeamId AND budget_month = @Month",
                     MapBudget,
                     new SqlParameter("@TeamId", teamId),
                     new SqlParameter("@Month", budgetMonth.Date)).FirstOrDefault();

        public List<Budget> GetAllBudgets() =>
            db.Query("SELECT budget_id, team_id, budget_month, amount FROM budget ORDER BY budget_month, team_id", MapBudget);

        public int AddBudget(Budget budget) =>
            Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO budget (team_id, budget_month, amount) VALUES (@TeamId, @Month, @Amount); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@TeamId", budget.TeamId),
                new SqlParameter("@Month", budget.BudgetMonth),
                new SqlParameter("@Amount", budget.Amount)));

        public bool AlertExists(int budgetId, decimal thresholdPct) =>
            Convert.ToInt32(db.ExecuteScalar(
                "SELECT COUNT(1) FROM alert WHERE budget_id = @BudgetId AND threshold_pct = @Threshold",
                new SqlParameter("@BudgetId", budgetId),
                new SqlParameter("@Threshold", thresholdPct))) > 0;

        public List<Alert> GetAllAlerts() =>
            db.Query("SELECT alert_id, budget_id, threshold_pct, consumed_pct, raised_at FROM alert ORDER BY raised_at DESC",
                     MapAlert);

        private static Budget MapBudget(SqlDataReader r) =>
            new Budget(r.GetInt32(0), r.GetInt32(1), r.GetDateTime(2), r.GetDecimal(3));

        private static Alert MapAlert(SqlDataReader r) =>
            new Alert(r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2), r.GetDecimal(3), r.GetDateTime(4));
    }
}
