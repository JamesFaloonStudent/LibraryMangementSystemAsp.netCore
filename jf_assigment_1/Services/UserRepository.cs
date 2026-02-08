using jf_assigment_1.Models.Exceptions;
using System.Linq;
using System.Text.RegularExpressions;
namespace jf_assigment_1.Services
{
    public class UserRepository : IUserRepository
    {
        public List<User> Users { get; set; } = [];
        

        public UserRepository() 
        {
            InitializeUsersList();
        }

        public void InitializeUsersList()
        {
            Users = new List<User>()
            {
                new User
                {
                    UserId = 1,
                    FirstName = "James",
                    LastName = "Faloon",
                    Email = "james.faloon@bell.net",
                    PhoneNumber = "123-456-7890",
                    Password = "password"
                }
            };
        }

        
        public void ValidateUser(User user)
        {
            if (string.IsNullOrEmpty(user.FirstName) || string.IsNullOrEmpty(user.LastName) || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
            {
                throw new Exception("All fields are required");
            }
        }


        public void AddUser(User user)
        {
            try
            {
                ValidateUserSignUp(user);
            } 
            catch (EmailException ex)
            {
                throw new EmailException($"{ex.Message}");
            }
            catch(PhoneException ex)
            {
                throw new PhoneException($"{ex.Message}");
            }        
            Users.Add(user);
        }

        public User UserSignIn(string email, string password)
        {
            User? user = Users.FirstOrDefault(user => user.Password == password && user.Email == email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid Credentials");
            }
            return user;

        }

        public User GetUserById(int id)
        {
            User? user = Users.FirstOrDefault(u => u.UserId == id);
            if (user == null)
            {
                throw new Exception("User not not found");
            }
            return user;
        }

        /*
         * Validate user sign up information
         * emails must be unique 
         */
        public void ValidateUserSignUp(User user)
        {
            Regex phoneNumberRegex = new Regex("\\d{3}-\\d{3}-\\d{4}");
            User? userWithSameEmail = Users.FirstOrDefault(u => u.Email == user.Email);

            if (userWithSameEmail != null)
            {
                throw new EmailException("Email is already in use");
            }


            if (string.IsNullOrWhiteSpace(user.PhoneNumber) || !phoneNumberRegex.IsMatch(user.PhoneNumber))
            {
                throw new PhoneException("Invalid Phone Number (format must be 999-999-9999)");
            }



        }

        public User GetUserByEmail(string email)
        {
            User? user = Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
        }
    }
}



