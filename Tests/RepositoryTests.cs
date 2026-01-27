using jf_assigment_1.Services;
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
}
   
