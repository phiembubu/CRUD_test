
namespace Demo_API.Data;

using Microsoft.Data.SqlClient;
public class DbHelper
    {
        public readonly string _connectionString;

        public DbHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }

