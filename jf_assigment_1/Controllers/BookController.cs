using System.Security.Claims;
using jf_assigment_1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    [Authorize]
    public class BookController(IBookRepository bookRepository, IBorrowRecordRepository borrowRecordRepository, IUserRepository userRepository) : Controller
    {


        public IActionResult Browse()
        {
            ViewBag.SearchType = "";
            return View(bookRepository.GetAvailableBooks());
        }


        public IActionResult MyBooks()
        {
            string? email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
            {
                return RedirectToAction("Login", "Account");
            }

            AppUser user = userRepository.GetUserByEmail(email);
            List<BorrowRecord> borrowRecord = borrowRecordRepository.GetBorrowRecordsByUser(user);

            foreach (BorrowRecord record in borrowRecord)
            {
                record.Book = bookRepository.GetBookByISBN(record.ISBN);
            }
            
            return View(borrowRecord);
        }


        [HttpPost]
        public IActionResult Borrow(string isbn)
        {
            string? email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
            {
                return RedirectToAction("Login", "Account");
            }

            AppUser user = userRepository.GetUserByEmail(email);
            Book book = bookRepository.GetBookByISBN(isbn);
            Console.WriteLine($"User {user.Email} is borrowing book {book.Title} with {isbn}");
            BorrowRecord borrowRecord = new BorrowRecord
                {
                    User = user,
                    UserId = user.Id,
                    Book = book,
                    ISBN = book.ISBN,
                    BorrowDate = DateTime.Now
                };
            borrowRecordRepository.AddBorrowRecord(borrowRecord);
            bookRepository.BorrowBook(isbn);
            ViewBag.Message = $"You have successfully borrowed '{book.Title}'";
            ViewBag.DueDate = borrowRecord.DueDate.ToShortDateString();
            return View("ResultsPage");
        }


        [HttpPost]
        public IActionResult Genre(string genre)
        {
            ViewBag.SearchType = "Genre";
            return View("Browse", bookRepository.GetBooksByGenre(genre));
        }


        [HttpPost]
        public IActionResult Author(string author)
        {
            ViewBag.SearchType = "Author";
            return View("Browse", bookRepository.GetBooksByAuthor(author));
        }


        [HttpPost]
        public IActionResult Return(string isbn)
        {
            string? email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
            {
                return RedirectToAction("Login", "Account");
            }

            AppUser user = userRepository.GetUserByEmail(email);
            Book book = bookRepository.GetBookByISBN(isbn);
            Console.WriteLine($"User {user.Email} is returning book {book.Title} with {isbn}");
            BorrowRecord borrowRecord = borrowRecordRepository.GetActiveBorrowRecord(user, book);
            borrowRecordRepository.ReturnBook(borrowRecord);
            bookRepository.ReturnBook(book);
            ViewBag.Message = $"You have successfully returned '{book.Title}'";
            return View("ResultsPage");
        }
    }
}
