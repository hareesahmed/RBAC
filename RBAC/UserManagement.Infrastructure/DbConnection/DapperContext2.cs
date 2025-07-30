using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.DbConnection
{
    public class DapperContext2
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DapperContext2(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("PostgresConnection2");
        }

        public IDbConnection CreateConnection()
            => new NpgsqlConnection(_connectionString);
        public async Task<NpgsqlConnection> GetOpenConnectionAsync()
        {
            var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }
    }
}
