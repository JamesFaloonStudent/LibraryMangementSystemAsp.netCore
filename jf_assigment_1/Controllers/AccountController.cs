using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Controllers
{
    public class AccountController : Controller
    {
        private IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            try
            {
                var user = _userRepository.UserSignIn(email, password);
                return RedirectToAction("Dashboard", "Account");

            }
            catch (UnauthorizedAccessException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View();

            }
            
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
