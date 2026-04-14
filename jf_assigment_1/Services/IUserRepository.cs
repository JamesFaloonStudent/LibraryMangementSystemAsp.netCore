namespace jf_assigment_1.Services;

public interface IUserRepository
{
    public List<User> GetAllUsers();
    public User GetUserById(int id);
    public User GetUserByEmail(string email);
}
