using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;
using jf_assigment_1.Models;
using jf_assigment_1.Models.Exceptions;
namespace jf_assigment_1.Controllers
{
    public class AccountController(IUserRepository _userRepository, IUserSession _sessionManger) : Controller
    {

        [HttpGet]
        public IActionResult Login()
        {
            string? email = _sessionManger.GetSessionKeyValue("email");
            if (email != null)
            {
                return Redirect("/");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            
            try
            {
                var user = _userRepository.UserSignIn(email, password);
                _sessionManger.SetSessionKey("email", email);
                return Redirect("/Account/Dashboard");

            }
            catch (UnauthorizedAccessException ex)
            {
                ModelState.AddModelError("Password", ex.Message);
                return View();

            }
            
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Results()
        {
            return View();
        }



        [HttpPost]
        public IActionResult SignUp(User user)
        {
            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid user data.";
                return View();
            }
            try
            {
                _userRepository.AddUser(user);
                ViewBag.Result = "User registered successfully!";
                return Redirect("/Account/Results");
            }
            catch (MissingFieldsException)
            {
                return View();
            }
            catch (EmailException ex)
            {
                ModelState.AddModelError("Email", ex.Message);
                return View();
            }
            catch (PhoneException ex)
            {
                ModelState.AddModelError("PhoneNumber", ex.Message);
                return View();
            }
            
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            string? email = _sessionManger.GetSessionKeyValue("email");
            if (email == null)
            {
                HttpContext.Session.Clear();
                return Redirect("/Account/Login");
            }
            try
            {
                ViewBag.Username = _userRepository.GetUserByEmail(email).FirstName;
            } catch (Exception)
            {
                HttpContext.Session.Clear();
                return Redirect("/Account/Login");
            }
            
            return View();
        }


        [HttpGet]
        public IActionResult Logout()
        {
            _sessionManger.ClearSession();
            return Redirect("/Account/Login");
        }
    }
}
