using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using LibrarySystem.Data.Interfaces;

namespace LibrarySystem.Data
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("LibrarySystemDB");
        }

        public IDbConnection CreateConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}