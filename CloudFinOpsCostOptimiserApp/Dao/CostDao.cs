using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class CostDao : ICostDao
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public CostDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public bool CostRecordExists(int resourceId, DateTime recordDate) =>
            Convert.ToInt32(db.ExecuteScalar(
                "SELECT COUNT(1) FROM daily_cost_record WHERE resource_id = @ResourceId AND record_date = @RecordDate",
                new SqlParameter("@ResourceId", resourceId),
                new SqlParameter("@RecordDate", recordDate.Date))) > 0;

        public void SaveCostRecord(DailyCostRecord record, Alert alert)
        {
            db.BeginTransaction();
            try
            {
                db.Execute(
                    "INSERT INTO daily_cost_record (resource_id, record_date, cost_amount, avg_utilisation_pct) " +
                    "VALUES (@ResourceId, @RecordDate, @Cost, @Util)",
                    new SqlParameter("@ResourceId", record.ResourceId),
                    new SqlParameter("@RecordDate", record.RecordDate),
                    new SqlParameter("@Cost", record.CostAmount),
                    new SqlParameter("@Util", record.AvgUtilisationPct));

                if (alert != null)
                {
                    db.Execute(
                        "INSERT INTO alert (budget_id, threshold_pct, consumed_pct) VALUES (@BudgetId, @Threshold, @Consumed)",
                        new SqlParameter("@BudgetId", alert.BudgetId),
                        new SqlParameter("@Threshold", alert.ThresholdPct),
                        new SqlParameter("@Consumed", alert.ConsumedPct));
                }

                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }
    }
}
