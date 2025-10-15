// Controllers/BorrowingsController.cs
using System;
using System.Threading.Tasks;
using LibrarySystem.Business.DTOs;
using LibrarySystem.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers
{
    public class BorrowingsController : Controller
    {
        private readonly IBorrowingService _borrowingService;
        private readonly IBookService _bookService;
        private readonly IUserService _userService;

        public BorrowingsController(
            IBorrowingService borrowingService,
            IBookService bookService,
            IUserService userService)
        {
            _borrowingService = borrowingService ?? throw new ArgumentNullException(nameof(borrowingService));
            _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        // GET: Borrowings
        public async Task<IActionResult> Index()
        {
            var borrowings = await _borrowingService.GetAllBorrowingsAsync();
            return View(borrowings);
        }

        // GET: Borrowings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _borrowingService.GetBorrowingByIdAsync(id.Value);
            if (borrowing == null)
            {
                return NotFound();
            }

            return View(borrowing);
        }

        // GET: Borrowings/Return/5
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _borrowingService.GetBorrowingByIdAsync(id.Value);
            if (borrowing == null)
            {
                return NotFound();
            }

            if (borrowing.Status == "Returned")
            {
                TempData["InfoMessage"] = "This book has already been returned.";
                return RedirectToAction(nameof(Index));
            }

            return View(borrowing);
        }

        // POST: Borrowings/Return/5
        [HttpPost, ActionName("Return")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnConfirmed(int id)
        {
            try
            {
                var success = await _borrowingService.ReturnBookAsync(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "Book returned successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to return the book. Please try again.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Borrowings/UserBorrowings/5
        public async Task<IActionResult> UserBorrowings(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userService.GetUserByIdAsync(id.Value);
            if (user == null)
            {
                return NotFound();
            }

            var borrowings = await _borrowingService.GetBorrowingsByUserIdAsync(id.Value);
            ViewBag.UserName = user.FullName;
            return View(borrowings);
        }
    }
}