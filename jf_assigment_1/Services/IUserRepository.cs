namespace jf_assigment_1.Services;

public interface IUserRepository
{
    public List<AppUser> GetAllUsers();
    public AppUser GetUserById(int id);
    public AppUser GetUserByEmail(string email);
}
