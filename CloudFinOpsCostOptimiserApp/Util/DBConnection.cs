using System.Data;
using Microsoft.Data.SqlClient;


namespace CloudFinOpsCostOptimiserApp.Util
{
    public static class DBConnection
    {
        private static SqlConnection? connection;

        // Creates the connection object only. It does not open it.
        public static SqlConnection GetConnection()
        {
            connection ??= new SqlConnection(PropertyUtil.GetPropertyString());
            return connection;
        }

        public static void CloseConnection()
        {
            if (connection != null && connection.State != ConnectionState.Closed)
            {
                connection.Close();
            }
        }
    }
}
