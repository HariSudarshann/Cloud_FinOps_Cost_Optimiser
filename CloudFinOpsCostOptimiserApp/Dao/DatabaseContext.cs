using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;


namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class DatabaseContext
    {
        private readonly SqlConnection _connection;
        private SqlTransaction _transaction;

        public DatabaseContext(SqlConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<T> Query<T>(string sql, Func<SqlDataReader, T> mapper, params SqlParameter[] parameters)
        {
            EnsureOpen();
            var results = new List<T>();

            using (SqlCommand command = CreateCommand(sql, parameters))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    results.Add(mapper(reader));
            }

            return results;
        }

        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            EnsureOpen();
            using (SqlCommand command = CreateCommand(sql, parameters))
            {
                return command.ExecuteScalar();
            }
        }

        public int Execute(string sql, params SqlParameter[] parameters)
        {
            EnsureOpen();
            using (SqlCommand command = CreateCommand(sql, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        public void BeginTransaction()
        {
            EnsureOpen();
            _transaction = _connection.BeginTransaction();
        }

        public void Commit()
        {
            if (_transaction == null) return;
            _transaction.Commit();
            EndTransaction();
        }

        public void Rollback()
        {
            if (_transaction == null) return;
            _transaction.Rollback();
            EndTransaction();
        }

        private void EndTransaction()
        {
            _transaction.Dispose();
            _transaction = null;
        }

        private void EnsureOpen()
        {
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
        }

        private SqlCommand CreateCommand(string sql, SqlParameter[] parameters)
        {
            var command = new SqlCommand(sql, _connection, _transaction);
            if (parameters != null && parameters.Length > 0)
                command.Parameters.AddRange(parameters);
            return command;
        }
    }
}
