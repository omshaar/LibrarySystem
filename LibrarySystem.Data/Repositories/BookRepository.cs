using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using LibrarySystem.Data.Interfaces;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Data.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BookRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryAsync<Book>("SELECT * FROM Books");
            }
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Book>(
                    "SELECT * FROM Books WHERE BookId = @Id", 
                    new { Id = id });
            }
        }

        public async Task<int> AddAsync(Book entity)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"INSERT INTO Books 
                           (ISBN, Title, Author, PublicationYear, Publisher, Category, AvailableCopies, TotalCopies)
                           VALUES 
                           (@ISBN, @Title, @Author, @PublicationYear, @Publisher, @Category, @AvailableCopies, @TotalCopies);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
                
                return await connection.ExecuteScalarAsync<int>(sql, entity);
            }
        }

        public async Task<bool> UpdateAsync(Book entity)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"UPDATE Books 
                           SET ISBN = @ISBN, 
                               Title = @Title, 
                               Author = @Author, 
                               PublicationYear = @PublicationYear, 
                               Publisher = @Publisher, 
                               Category = @Category, 
                               AvailableCopies = @AvailableCopies, 
                               TotalCopies = @TotalCopies
                           WHERE BookId = @BookId";
                
                var rowsAffected = await connection.ExecuteAsync(sql, entity);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Books WHERE BookId = @Id";
                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var searchPattern = $"%{searchTerm}%";
                
                var sql = @"
                    SELECT * FROM Books 
                    WHERE Title LIKE @SearchPattern 
                       OR Author LIKE @SearchPattern 
                       OR ISBN LIKE @SearchPattern";
                
                return await connection.QueryAsync<Book>(sql, new { SearchPattern = searchPattern });
            }
        }

        public async Task<bool> IsBookAvailableAsync(int bookId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT AvailableCopies FROM Books WHERE BookId = @BookId";
                var availableCopies = await connection.ExecuteScalarAsync<int?>(sql, new { BookId = bookId });
                return availableCopies > 0;
            }
        }

        public async Task<bool> UpdateBookAvailabilityAsync(int bookId, bool isBorrowing)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var operation = isBorrowing ? "-1" : "+1";
                var sql = $@"
                    UPDATE Books 
                    SET AvailableCopies = AvailableCopies {operation} 
                    WHERE BookId = @BookId 
                    AND (@Operation = -1 AND AvailableCopies > 0 OR @Operation = 1)";
                
                var rowsAffected = await connection.ExecuteAsync(
                    sql, 
                    new { 
                        BookId = bookId, 
                        Operation = isBorrowing ? -1 : 1 
                    });
                
                return rowsAffected > 0;
            }
        }
    }
}