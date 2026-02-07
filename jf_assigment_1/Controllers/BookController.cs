using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class BookController(IBookRepository bookRepository) : Controller
    {


        public IActionResult Browse()
        {
            return View(bookRepository.Books);
        }


        public IActionResult MyBooks()
        {
            return View();
        }
    }
}
