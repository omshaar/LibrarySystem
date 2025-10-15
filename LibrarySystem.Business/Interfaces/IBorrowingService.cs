using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySystem.Business.DTOs;

namespace LibrarySystem.Business.Interfaces
{
    public interface IBorrowingService
    {
        Task<IEnumerable<BorrowingDto>> GetAllBorrowingsAsync();
        Task<BorrowingDto> GetBorrowingByIdAsync(int id);
        Task<BorrowingDto> BorrowBookAsync(int bookId, int userId);
        Task<bool> ReturnBookAsync(int borrowingId);
        Task<IEnumerable<BorrowingDto>> GetBorrowingsByUserIdAsync(int userId);
    }
}