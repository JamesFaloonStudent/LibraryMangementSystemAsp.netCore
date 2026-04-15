using jf_assigment_1.Database;

namespace jf_assigment_1.Services;

public class UserRepository(LibraryMangementDbContext dbContext) : IUserRepository
{
    public List<AppUser> GetAllUsers()
    {
        return dbContext.Users.ToList();
    }

    public AppUser GetUserById(int id)
    {
        AppUser? user = dbContext.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        return user;
    }

    public AppUser GetUserByEmail(string email)
    {
        AppUser? user = dbContext.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        return user;
    }
}
