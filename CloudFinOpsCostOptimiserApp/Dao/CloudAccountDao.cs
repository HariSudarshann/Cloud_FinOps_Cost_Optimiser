using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class CloudAccountDao : ICloudAccountDao
    {
        private const string Columns = "account_id, account_name, provider, created_at";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public CloudAccountDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public CloudAccount GetCloudAccountById(int accountId) =>
            db.Query($"SELECT {Columns} FROM cloud_account WHERE account_id = @AccountId",
                     MapAccount, new SqlParameter("@AccountId", accountId)).FirstOrDefault();

        public CloudAccount GetCloudAccountByName(string accountName) =>
            db.Query($"SELECT {Columns} FROM cloud_account WHERE account_name = @Name",
                     MapAccount, new SqlParameter("@Name", accountName)).FirstOrDefault();

        public List<CloudAccount> GetAllCloudAccounts() =>
            db.Query($"SELECT {Columns} FROM cloud_account ORDER BY account_name", MapAccount);

        public int AddCloudAccount(CloudAccount account) =>
            Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO cloud_account (account_name, provider) VALUES (@Name, @Provider); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@Name", account.AccountName),
                new SqlParameter("@Provider", account.Provider)));

        private static CloudAccount MapAccount(SqlDataReader r) =>
            new CloudAccount(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDateTime(3));
    }
}
