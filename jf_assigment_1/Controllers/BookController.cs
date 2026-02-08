using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class BookController(IBookRepository bookRepository, IBorrowRecordRepository borrowRecordRepository, IUserRepository userRepository, IUserSession sessionManager) : Controller
    {


        public IActionResult Browse()
        {
            this.CheckValidSession();
            ViewBag.SearchType = "";
            return View(bookRepository.GetAvailableBooks());
        }


        public IActionResult MyBooks()
        {
            string? email = this.CheckValidSession();
            User user = userRepository.GetUserByEmail(email);
            List<BorrowRecord> borrowRecord = borrowRecordRepository.GetBorrowRecordsByUser(user);
            return View(borrowRecord);
        }


        [HttpPost]
        public IActionResult Borrow(string isbn)
        {
           
            string? email = this.CheckValidSession();
            User user = userRepository.GetUserByEmail(email);
            Book book = bookRepository.GetBookByISBN(isbn);
            Console.WriteLine($"User {user.Email} is borrowing book {book.Title} with {isbn}");
            BorrowRecord borrowRecord = new BorrowRecord
                {
                    User = user,
                    Book = book,
                    BorrowDate = DateTime.Now
                };
            borrowRecordRepository.AddBorrowRecord(borrowRecord);
            book.AvailableCopies--;
            ViewBag.Message = $"You have successfully borrowed '{book.Title}'";
            ViewBag.DueDate = borrowRecord.DueDate.ToShortDateString();
            return View("ResultsPage");
        }


        [HttpPost]
        public IActionResult Genre(string genre)
        {
            this.CheckValidSession();
            ViewBag.SearchType = "Genre";
            return View("Browse", bookRepository.GetBooksByGenre(genre));
        }


        [HttpPost]
        public IActionResult Author(string author)
        {
            this.CheckValidSession();
            ViewBag.SearchType = "Author";
            return View("Browse", bookRepository.GetBooksByAuthor(author));
        }


        [HttpPost]
        public IActionResult Return(string isbn)
        {
            string? email = this.CheckValidSession();
            User user = userRepository.GetUserByEmail(email);
            Book book = bookRepository.GetBookByISBN(isbn);
            Console.WriteLine($"User {user.Email} is returning book {book.Title} with {isbn}");
            BorrowRecord borrowRecord = borrowRecordRepository.GetActiveBorrowRecord(user, book);
            borrowRecordRepository.ReturnBook(borrowRecord);
            book.AvailableCopies++;
            ViewBag.Message = $"You have successfully returned '{book.Title}'";
            return View("ResultsPage");
        }

        public string CheckValidSession()
        {
            string? email = sessionManager.GetSessionKeyValue("email");
            if (email != null)
            {
                return email;
                
            }

            sessionManager.ClearSession();
            Redirect("/Account/Login");
            return "";

        }
    }
}
