using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    // Reads from vw_resource_daily_cost, the view created in script 03, which allocates
    // each cost to a team or to 'Unallocated' (BR2).
    public class ReportDao : IReportDao
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public ReportDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        // R1
        public List<TeamCostSummary> GetMonthToDateCostPerTeam(DateTime monthStart, DateTime asOfDate) =>
            db.Query("SELECT team_name, SUM(cost_amount) FROM dbo.vw_resource_daily_cost " +
                     "WHERE record_date BETWEEN @Start AND @AsOf " +
                     "GROUP BY team_name ORDER BY SUM(cost_amount) DESC",
                     r => new TeamCostSummary { TeamName = r.GetString(0), MonthToDateCost = r.GetDecimal(1) },
                     new SqlParameter("@Start", monthStart.Date),
                     new SqlParameter("@AsOf", asOfDate.Date));

        // Used by the budget calculation.
        public decimal GetMonthToDateCostForTeam(string teamName, DateTime monthStart, DateTime asOfDate) =>
            Convert.ToDecimal(db.ExecuteScalar(
                "SELECT ISNULL(SUM(cost_amount), 0) FROM dbo.vw_resource_daily_cost " +
                "WHERE team_name = @Team AND record_date BETWEEN @Start AND @AsOf",
                new SqlParameter("@Team", teamName),
                new SqlParameter("@Start", monthStart.Date),
                new SqlParameter("@AsOf", asOfDate.Date)));

        // R2
        public List<ResourceCostSummary> GetTopExpensiveResources(int top) =>
            db.Query("SELECT TOP (@Top) resource_name, account_name, team_name, " +
                     "SUM(cost_amount), AVG(avg_utilisation_pct) " +
                     "FROM dbo.vw_resource_daily_cost " +
                     "GROUP BY resource_name, account_name, team_name " +
                     "ORDER BY SUM(cost_amount) DESC",
                     r => new ResourceCostSummary
                     {
                         ResourceName = r.GetString(0),
                         AccountName = r.GetString(1),
                         TeamName = r.GetString(2),
                         TotalCost = r.GetDecimal(3),
                         AvgUtilisationPct = r.GetDecimal(4)
                     },
                     new SqlParameter("@Top", top)).ToList();

        // R3
        public SavingsSummary GetSavingsSummary() =>
            db.Query("SELECT " +
                     "ISNULL(SUM(CASE WHEN status <> 'Rejected' THEN estimated_saving END), 0), " +
                     "ISNULL(SUM(CASE WHEN status = 'Applied' THEN realised_saving END), 0) " +
                     "FROM recommendation",
                     r => new SavingsSummary { SavingsIdentified = r.GetDecimal(0), SavingsRealised = r.GetDecimal(1) })
                .FirstOrDefault();
    }
}
