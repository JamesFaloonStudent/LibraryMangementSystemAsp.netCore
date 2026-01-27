using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class BookController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
