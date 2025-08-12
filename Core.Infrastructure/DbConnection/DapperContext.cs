using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.Infrastructure.DbConnection
{
    public class DapperContext
    {
        private readonly string _connectionString;
        public DapperContext(IConfiguration configuration)
        {
            var config = configuration;
            _connectionString = config.GetConnectionString("PostgresConnection")
                ?? throw new InvalidOperationException("Connection string 'PostgresConnection' not found.");
        }
        public IDbConnection CreateConnection()
            => new NpgsqlConnection(_connectionString);
    }
}
