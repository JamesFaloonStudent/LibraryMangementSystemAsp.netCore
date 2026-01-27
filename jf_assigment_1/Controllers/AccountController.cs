using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult SignUp()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
