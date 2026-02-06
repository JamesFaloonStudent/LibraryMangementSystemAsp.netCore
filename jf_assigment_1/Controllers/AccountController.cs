using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;
using jf_assigment_1.Models;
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
                return Redirect("/Account/Dashboard");

            }
            catch (UnauthorizedAccessException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                Console.WriteLine(ex.Message);
                return View();

            }
            
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(User user)
        {
            
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
