using Microsoft.Extensions.Configuration;

namespace CloudFinOpsCostOptimiserApp.Util
{
    public static class PropertyUtil
    {
        // Reads appsettings.json once, the first time it is used.
        private static readonly IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        // Returns the connection string stored under "ConnectionStrings:FinOpsDb".
        public static string GetPropertyString()
        {
            string connectionString = configuration.GetConnectionString("FinOpsDb");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'FinOpsDb' is missing in appsettings.json.");

            return connectionString;
        }
    }
}
