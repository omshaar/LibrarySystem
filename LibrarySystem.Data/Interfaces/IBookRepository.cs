using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Data.Interfaces
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
        Task<bool> IsBookAvailableAsync(int bookId);
        Task<bool> UpdateBookAvailabilityAsync(int bookId, bool isBorrowing);
    }
}