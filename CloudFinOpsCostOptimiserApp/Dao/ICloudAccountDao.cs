using System.Collections.Generic;
using CloudFinOpsCostOptimiserApp.Entity;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface ICloudAccountDao
    {
        CloudAccount GetCloudAccountById(int accountId);
        CloudAccount GetCloudAccountByName(string accountName);
        List<CloudAccount> GetAllCloudAccounts();
        int AddCloudAccount(CloudAccount account);
    }
}
