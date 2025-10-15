using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using LibrarySystem.Data.Interfaces;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Data.Repositories
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BorrowingRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Borrowing>> GetAllAsync()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"
                    SELECT b.*, u.*, bk.*
                    FROM Borrowings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN Books bk ON b.BookId = bk.BookId";
                
                return await connection.QueryAsync<Borrowing, User, Book, Borrowing>(
                    sql,
                    (borrowing, user, book) =>
                    {
                        borrowing.User = user;
                        borrowing.Book = book;
                        return borrowing;
                    },
                    splitOn: "UserId,BookId");
            }
        }

        public async Task<Borrowing> GetByIdAsync(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"
                    SELECT b.*, u.*, bk.*
                    FROM Borrowings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN Books bk ON b.BookId = bk.BookId
                    WHERE b.BorrowingId = @Id";
                
                var result = await connection.QueryAsync<Borrowing, User, Book, Borrowing>(
                    sql,
                    (borrowing, user, book) =>
                    {
                        borrowing.User = user;
                        borrowing.Book = book;
                        return borrowing;
                    },
                    new { Id = id },
                    splitOn: "UserId,BookId");
                
                return result.FirstOrDefault();
            }
        }

        public async Task<int> AddAsync(Borrowing entity)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"INSERT INTO Borrowings 
                           (BookId, UserId, BorrowDate, DueDate, ReturnDate, Status)
                           VALUES 
                           (@BookId, @UserId, @BorrowDate, @DueDate, @ReturnDate, @Status);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
                
                return await connection.ExecuteScalarAsync<int>(sql, entity);
            }
        }

        public async Task<bool> UpdateAsync(Borrowing entity)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"UPDATE Borrowings 
                           SET BookId = @BookId, 
                               UserId = @UserId, 
                               BorrowDate = @BorrowDate, 
                               DueDate = @DueDate, 
                               ReturnDate = @ReturnDate, 
                               Status = @Status
                           WHERE BorrowingId = @BorrowingId";
                
                var rowsAffected = await connection.ExecuteAsync(sql, entity);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Borrowings WHERE BorrowingId = @Id";
                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<Borrowing>> GetBorrowingsByUserIdAsync(int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"
                    SELECT b.*, u.*, bk.*
                    FROM Borrowings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN Books bk ON b.BookId = bk.BookId
                    WHERE b.UserId = @UserId
                    ORDER BY b.BorrowDate DESC";
                
                return await connection.QueryAsync<Borrowing, User, Book, Borrowing>(
                    sql,
                    (borrowing, user, book) =>
                    {
                        borrowing.User = user;
                        borrowing.Book = book;
                        return borrowing;
                    },
                    new { UserId = userId },
                    splitOn: "UserId,BookId");
            }
        }

        public async Task<Borrowing> GetActiveBorrowingAsync(int bookId, int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var sql = @"
                    SELECT TOP 1 b.*, u.*, bk.*
                    FROM Borrowings b
                    INNER JOIN Users u ON b.UserId = u.UserId
                    INNER JOIN Books bk ON b.BookId = bk.BookId
                    WHERE b.BookId = @BookId 
                    AND b.UserId = @UserId 
                    AND b.Status = 'Borrowed'";
                
                var result = await connection.QueryAsync<Borrowing, User, Book, Borrowing>(
                    sql,
                    (borrowing, user, book) =>
                    {
                        borrowing.User = user;
                        borrowing.Book = book;
                        return borrowing;
                    },
                    new { BookId = bookId, UserId = userId },
                    splitOn: "UserId,BookId");
                
                return result.FirstOrDefault();
            }
        }

        public async Task<bool> ReturnBookAsync(int borrowingId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Update the borrowing record
                        var updateBorrowingSql = @"
                            UPDATE Borrowings 
                            SET ReturnDate = @ReturnDate, 
                                Status = 'Returned' 
                            WHERE BorrowingId = @BorrowingId";
                        
                        var rowsAffected = await connection.ExecuteAsync(
                            updateBorrowingSql,
                            new { ReturnDate = DateTime.Now, BorrowingId = borrowingId },
                            transaction);
                        
                        if (rowsAffected == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // Update book availability
                        var updateBookSql = @"
                            UPDATE Books 
                            SET AvailableCopies = AvailableCopies + 1 
                            WHERE BookId = (
                                SELECT BookId FROM Borrowings WHERE BorrowingId = @BorrowingId
                            )";
                        
                        await connection.ExecuteAsync(
                            updateBookSql,
                            new { BorrowingId = borrowingId },
                            transaction);
                        
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}