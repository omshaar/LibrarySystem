using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using LibrarySystem.Data.Interfaces;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryAsync<User>("SELECT * FROM Users");
            }
        }

        public async Task<User> GetByIdAsync(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<User>(
                    "SELECT * FROM Users WHERE UserId = @Id", 
                    new { Id = id });
            }
        }

        public async Task<int> AddAsync(User entity)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"INSERT INTO Users 
                           (FirstName, LastName, Email, Phone, RegistrationDate)
                           VALUES 
                           (@FirstName, @LastName, @Email, @Phone, @RegistrationDate);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
                
                return await connection.ExecuteScalarAsync<int>(sql, entity);
            }
        }

        public async Task<bool> UpdateAsync(User entity)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"UPDATE Users 
                           SET FirstName = @FirstName, 
                               LastName = @LastName, 
                               Email = @Email, 
                               Phone = @Phone
                           WHERE UserId = @UserId";
                
                var rowsAffected = await connection.ExecuteAsync(sql, entity);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Users WHERE UserId = @Id";
                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
                return rowsAffected > 0;
            }
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<User>(
                    "SELECT * FROM Users WHERE Email = @Email", 
                    new { Email = email });
            }
        }
    }
}