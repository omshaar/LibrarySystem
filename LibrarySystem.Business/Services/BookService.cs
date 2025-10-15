using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LibrarySystem.Business.DTOs;
using LibrarySystem.Business.Interfaces;
using LibrarySystem.Data.Interfaces;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Business.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository ?? throw new ArgumentNullException(nameof(bookRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto> GetBookByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid book ID", nameof(id));

            var book = await _bookRepository.GetByIdAsync(id);
            return _mapper.Map<BookDto>(book);
        }

        public async Task<BookDto> AddBookAsync(BookDto bookDto)
        {
            if (bookDto == null)
                throw new ArgumentNullException(nameof(bookDto));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(bookDto.Title))
                throw new ArgumentException("Book title is required", nameof(bookDto.Title));

            if (string.IsNullOrWhiteSpace(bookDto.Author))
                throw new ArgumentException("Author is required", nameof(bookDto.Author));

            if (string.IsNullOrWhiteSpace(bookDto.ISBN))
                throw new ArgumentException("ISBN is required", nameof(bookDto.ISBN));

            // Map DTO to entity
            var book = _mapper.Map<Book>(bookDto);
            
            // Ensure available copies don't exceed total copies
            if (book.AvailableCopies > book.TotalCopies)
                book.AvailableCopies = book.TotalCopies;
            
            // Add the book
            book.BookId = await _bookRepository.AddAsync(book);
            
            return _mapper.Map<BookDto>(book);
        }

        public async Task<bool> UpdateBookAsync(BookDto bookDto)
        {
            if (bookDto == null)
                throw new ArgumentNullException(nameof(bookDto));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(bookDto.Title))
                throw new ArgumentException("Book title is required", nameof(bookDto.Title));

            if (string.IsNullOrWhiteSpace(bookDto.Author))
                throw new ArgumentException("Author is required", nameof(bookDto.Author));

            if (string.IsNullOrWhiteSpace(bookDto.ISBN))
                throw new ArgumentException("ISBN is required", nameof(bookDto.ISBN));

            // Get existing book
            var existingBook = await _bookRepository.GetByIdAsync(bookDto.BookId);
            if (existingBook == null)
                return false;

            // Update mutable fields on the existing entity
            existingBook.ISBN = bookDto.ISBN;
            existingBook.Title = bookDto.Title;
            existingBook.Author = bookDto.Author;
            existingBook.PublicationYear = bookDto.PublicationYear;
            existingBook.Publisher = bookDto.Publisher;
            existingBook.Category = bookDto.Category;
            existingBook.TotalCopies = bookDto.TotalCopies;
            existingBook.AvailableCopies = bookDto.AvailableCopies;

            // Clamp available copies to valid range
            if (existingBook.AvailableCopies > existingBook.TotalCopies)
                existingBook.AvailableCopies = existingBook.TotalCopies;
            if (existingBook.AvailableCopies < 0)
                existingBook.AvailableCopies = 0;

            // Persist update
            return await _bookRepository.UpdateAsync(existingBook);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid book ID", nameof(id));

            return await _bookRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllBooksAsync();

            var books = await _bookRepository.SearchBooksAsync(searchTerm.Trim());
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<bool> IsBookAvailableAsync(int bookId)
        {
            if (bookId <= 0)
                throw new ArgumentException("Invalid book ID", nameof(bookId));

            return await _bookRepository.IsBookAvailableAsync(bookId);
        }
    }
}