using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface ICostDao
    {
        bool CostRecordExists(int resourceId, DateTime recordDate);

        // Saves the cost record and, when given, the budget alert, in one transaction.
        void SaveCostRecord(DailyCostRecord record, Alert alert);
    }
}
