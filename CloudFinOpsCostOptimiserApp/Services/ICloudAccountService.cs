using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface ICloudAccountService
    {
        CloudAccount GetCloudAccountById(int accountId);     // throws RecordNotFoundException when missing
        List<CloudAccount> GetAllCloudAccounts();
        int RegisterCloudAccount(CloudAccount account);      // throws DuplicateEntityException on a repeated name
    }
}
