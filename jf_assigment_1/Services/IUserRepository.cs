namespace jf_assigment_1.Services
{
    public interface IUserRepository
    {
        public List<User> Users { get; set; }

        public void InitializeUsersList();

        public void AddUser(User user);

        public User GetUserById(int id);

        public User GetUserByEmail(string email);

        public User UserSignIn(string email, string password);

        public void ValidateUserSignUp(User user);


    }
}
