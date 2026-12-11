using System.Data;
using System.Data.Common;
using Npgsql;

namespace Payroll.Api.Data
{
    public class NpgsqlConnectionFactory:IDbConnectionFactory
    {
        private readonly string _connectionString;
        public NpgsqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string 'DefaultConnection' was not found.");
        }
        public DbConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
