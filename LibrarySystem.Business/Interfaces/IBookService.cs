using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySystem.Business.DTOs;

namespace LibrarySystem.Business.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooksAsync();
        Task<BookDto> GetBookByIdAsync(int id);
        Task<BookDto> AddBookAsync(BookDto bookDto);
        Task<bool> UpdateBookAsync(BookDto bookDto);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm);
        Task<bool> IsBookAvailableAsync(int bookId);
    }
}
