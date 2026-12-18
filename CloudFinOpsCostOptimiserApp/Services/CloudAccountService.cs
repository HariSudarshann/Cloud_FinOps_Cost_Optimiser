using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;


namespace CloudFinOpsCostOptimiserApp.Services
{
    public class CloudAccountService : ICloudAccountService
    {
        private readonly ICloudAccountDao _cloudAccountDao;

        public CloudAccountService() : this(new CloudAccountDao()) { }

        public CloudAccountService(ICloudAccountDao cloudAccountDao)
        {
            _cloudAccountDao = cloudAccountDao ?? throw new ArgumentNullException(nameof(cloudAccountDao));
        }

        public CloudAccount GetCloudAccountById(int accountId) =>
            _cloudAccountDao.GetCloudAccountById(accountId)
            ?? throw new RecordNotFoundException("Cloud account", accountId);

        public List<CloudAccount> GetAllCloudAccounts() => _cloudAccountDao.GetAllCloudAccounts();

        public int RegisterCloudAccount(CloudAccount account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));

            if (_cloudAccountDao.GetCloudAccountByName(account.AccountName) != null)
                throw new DuplicateEntityException($"A cloud account named '{account.AccountName}' already exists.");

            return _cloudAccountDao.AddCloudAccount(account);
        }
    }
}
