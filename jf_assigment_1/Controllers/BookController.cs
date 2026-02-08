using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class BookController(IBookRepository bookRepository, IBorrowRecordRepository borrowRecordRepository, IUserRepository userRepository, IUserSession sessionManager) : Controller
    {


        public IActionResult Browse()
        {
            this.CheckValidSession();
            return View(bookRepository.GetAvailableBooks());
        }


        public IActionResult MyBooks()
        {
            string? email = this.CheckValidSession();
            User user = userRepository.GetUserByEmail(email);
            List<BorrowRecord> borrowRecord = borrowRecordRepository.GetBorrowRecordsByUser(user);
            return View(borrowRecord);
        }

        public string? CheckValidSession()
        {
            string? email = sessionManager.GetSessionKeyValue("email");
            if (email == null)
            {
                sessionManager.ClearSession();
                Redirect("/Account/Login");
            }

            return email;
        }
    }
}
