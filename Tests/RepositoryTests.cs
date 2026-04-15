using jf_assigment_1.Database;
using jf_assigment_1.Models;
using jf_assigment_1.Services;
using Microsoft.EntityFrameworkCore;

namespace Tests;

public class RepositoryTests : IDisposable
{
    private readonly LibraryMangementDbContext _dbContext;
    private readonly IUserRepository _userRepository;

    public RepositoryTests()
    {
        DbContextOptions<LibraryMangementDbContext> options = new DbContextOptionsBuilder<LibraryMangementDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new LibraryMangementDbContext(options);
        _userRepository = new UserRepository(_dbContext);
    }

    [Fact]
    public void GetUserByEmail_ReturnsExpectedUser()
    {
        AppUser newUser = new AppUser
        {
            UserName = "JohnDoe@bell.net",
            FirstName = "John",
            LastName = "Doe",
            PasswordHash = "hash",
            PhoneNumber = "123-456-7890",
            Email = "JohnDoe@bell.net"
        };
        _dbContext.Users.Add(newUser);
        _dbContext.SaveChanges();

        AppUser foundUser = _userRepository.GetUserByEmail("JohnDoe@bell.net");

        Assert.Equal(newUser.Email, foundUser.Email);
    }

    public void Dispose()
    {
        _dbContext.Dispose();

    }
}
   
