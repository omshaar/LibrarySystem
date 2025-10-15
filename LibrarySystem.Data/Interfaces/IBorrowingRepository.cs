using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Data.Interfaces
{
    public interface IBorrowingRepository : IRepository<Borrowing>
    {
        Task<IEnumerable<Borrowing>> GetBorrowingsByUserIdAsync(int userId);
        Task<Borrowing> GetActiveBorrowingAsync(int bookId, int userId);
        Task<bool> ReturnBookAsync(int borrowingId);
    }
}