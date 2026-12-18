using CloudFinOpsCostOptimiserApp.Entity;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface ICostService
    {
        BudgetStatus AddCostRecord(int resourceId, DateTime recordDate, decimal costAmount, decimal avgUtilisationPct); // FR2, FR4

    }
}
