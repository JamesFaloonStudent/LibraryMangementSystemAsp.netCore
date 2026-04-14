using jf_assigment_1.Database;

namespace jf_assigment_1.Services;

public class UserRepository(LibraryMangementDbContext dbContext) : IUserRepository
{
    public List<User> GetAllUsers()
    {
        return dbContext.Users.ToList();
    }

    public User GetUserById(int id)
    {
        User? user = dbContext.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        return user;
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
