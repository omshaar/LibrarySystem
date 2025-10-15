using System;

namespace LibrarySystem.Business.DTOs
{
    public class BorrowingDto
    {
        public int BorrowingId { get; set; }
        public int BookId { get; set; }
        public int UserId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
        public BookDto Book { get; set; }
        public UserDto User { get; set; }
        public bool IsOverdue => Status == "Borrowed" && DateTime.Now > DueDate;
    }
}