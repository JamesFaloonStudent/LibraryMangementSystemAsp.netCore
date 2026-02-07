using jf_assigment_1.Services;
using jf_assigment_1.Models;
namespace Tests;

public class RepositoryTests
{
    private readonly IUserRepository _userRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowRecordRepository _borrowRecordRepository;


    public RepositoryTests()
    {
        _userRepository = new UserRepository();
        _bookRepository = new BookRepository();
        _borrowRecordRepository = new BorrowRecordRepository();
        _userRepository.InitializeUsersList();
        _bookRepository.InitializeBooks();
    }


    [Fact]
    public void TestUserSignUp()
    {
        User newUser = new User()
        {
            UserId = 2,
            FirstName = "John",
            LastName = "Doe",
            Password = "password",
            Email = "JohnDoe@bell.net"
        };

        _userRepository.ValidateUserSignUp(newUser);
        Assert.Contains(newUser, _userRepository.Users);

    }
}
   
