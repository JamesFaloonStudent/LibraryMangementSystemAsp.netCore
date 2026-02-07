namespace jf_assigment_1.Services
{
    public interface IUserRepository
    {
        public List<User> Users { get; set; }

        public void InitializeUsersList();

        public void AddUser(User user);

        public User GetUserById(int id);

        public User UserSignIn(string email, string password);


        public bool ValidateUser(User user);

        public void UnqiueEmail(string email);


    }
}
