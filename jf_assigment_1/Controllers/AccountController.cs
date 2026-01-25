using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
