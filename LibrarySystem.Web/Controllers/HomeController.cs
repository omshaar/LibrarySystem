// Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Business.Interfaces;

namespace LibrarySystem.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IUserService _userService;
        private readonly IBorrowingService _borrowingService;

        public HomeController(
            IBookService bookService,
            IUserService userService,
            IBorrowingService borrowingService)
        {
            _bookService = bookService;
            _userService = userService;
            _borrowingService = borrowingService;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();
            var users = await _userService.GetAllUsersAsync();
            var borrowings = await _borrowingService.GetAllBorrowingsAsync();

            ViewBag.TotalBooks = books.Count();
            ViewBag.TotalUsers = users.Count();
            ViewBag.TotalBorrowings = borrowings.Count(b => b.Status == "Borrowed");
            ViewBag.OverdueBorrowings = borrowings.Count(b => b.IsOverdue);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}