using System.Linq;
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
         


            Users.Add(user);
        }

        public User UserSignIn(string email, string password)
        {
            User? user = Users.FirstOrDefault(user => user.Password == password && user.Email == email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invlaid Crecdentials");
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

        public void UnqiueEmail(string email) 
        {
            User? user = Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                throw new Exception("Email is already in use");
                
            }
        }

        bool IUserRepository.ValidateUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}
