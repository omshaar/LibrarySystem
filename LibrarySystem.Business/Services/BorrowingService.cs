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
    public class BorrowingService : IBorrowingService
    {
        private readonly IBorrowingRepository _borrowingRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public BorrowingService(
            IBorrowingRepository borrowingRepository,
            IBookRepository bookRepository,
            IUserRepository userRepository,
            IMapper mapper)
        {
            _borrowingRepository = borrowingRepository ?? throw new ArgumentNullException(nameof(borrowingRepository));
            _bookRepository = bookRepository ?? throw new ArgumentNullException(nameof(bookRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<BorrowingDto>> GetAllBorrowingsAsync()
        {
            var borrowings = await _borrowingRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BorrowingDto>>(borrowings);
        }

        public async Task<BorrowingDto> GetBorrowingByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid borrowing ID", nameof(id));

            var borrowing = await _borrowingRepository.GetByIdAsync(id);
            return _mapper.Map<BorrowingDto>(borrowing);
        }

        public async Task<BorrowingDto> BorrowBookAsync(int bookId, int userId)
        {
            if (bookId <= 0)
                throw new ArgumentException("Invalid book ID", nameof(bookId));

            if (userId <= 0)
                throw new ArgumentException("Invalid user ID", nameof(userId));

            // Check if book exists and is available
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
                throw new InvalidOperationException("Book not found");

            if (!await _bookRepository.IsBookAvailableAsync(bookId))
                throw new InvalidOperationException("Book is not available for borrowing");

            // Check if user exists
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            // Check if user already has this book borrowed
            var existingBorrowing = await _borrowingRepository.GetActiveBorrowingAsync(bookId, userId);
            if (existingBorrowing != null)
                throw new InvalidOperationException("You have already borrowed this book");

            // Create new borrowing
            var borrowing = new Borrowing
            {
                BookId = bookId,
                UserId = userId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14), // 2 weeks borrowing period
                Status = "Borrowed"
            };

            // Decrease available copies first
            if (!await _bookRepository.UpdateBookAvailabilityAsync(bookId, true))
                throw new InvalidOperationException("Failed to update book availability");

            // Add borrowing record
            borrowing.BorrowingId = await _borrowingRepository.AddAsync(borrowing);

            // Map to DTO
            var result = _mapper.Map<BorrowingDto>(borrowing);
            result.Book = _mapper.Map<BookDto>(book);
            result.User = _mapper.Map<UserDto>(user);
            
            return result;
        }

        public async Task<bool> ReturnBookAsync(int borrowingId)
        {
            if (borrowingId <= 0)
                throw new ArgumentException("Invalid borrowing ID", nameof(borrowingId));

            // Get the borrowing
            var borrowing = await _borrowingRepository.GetByIdAsync(borrowingId);
            if (borrowing == null)
                throw new InvalidOperationException("Borrowing record not found");

            if (borrowing.Status == "Returned")
                throw new InvalidOperationException("This book has already been returned");

            // Update the borrowing record and book availability
            var result = await _borrowingRepository.ReturnBookAsync(borrowingId);
            return result;
        }

        public async Task<IEnumerable<BorrowingDto>> GetBorrowingsByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID", nameof(userId));

            var borrowings = await _borrowingRepository.GetBorrowingsByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<BorrowingDto>>(borrowings);
        }
    }
}