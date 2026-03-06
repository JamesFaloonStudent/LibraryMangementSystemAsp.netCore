using jf_assigment_1.Models.Exceptions;
using jf_assigment_1.Database;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
namespace jf_assigment_1.Services
{
    public class UserRepository(LibraryMangementDbContext dbContext) : IUserRepository
    {
        public List<User> Users { get; set; } = [];
                        
        public void AddUser(User user)
        {
            try
            {
                ValidateUserSignUp(user);
            } 
            catch (MissingFieldException ex)
            {
                throw new MissingFieldException($"{ex.Message}");
            }
            catch (EmailException ex)
            {
                throw new EmailException($"{ex.Message}");
            }
            catch(PhoneException ex)
            {
                throw new PhoneException($"{ex.Message}");
            }
            dbContext.Users.Add(user);
            dbContext.SaveChanges();
        }

        public User UserSignIn(string email, string password)
        {
            User? user = dbContext.Users.FirstOrDefault(user => user.Password == password && user.Email == email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid Credentials");
            }
            return user;

        }

        public User GetUserById(int id)
        {
            User? user = dbContext.Users.FirstOrDefault(u => u.UserId == id);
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


            if (user.FirstName == null || user.LastName == null || user.Email == null || user.PhoneNumber == null || user.Password == null || user.ConfirmPassword == null)
            {
                throw new MissingFieldException("All fields are required");
            }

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
            User? user = dbContext.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
        }
    }
}



