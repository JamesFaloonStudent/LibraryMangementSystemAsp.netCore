namespace jf_assigment_1.Services;

/*
 * Repository for the following models; 
 * Book 
 * User 
 * BorrowRecord
 * 
 * 
 * 
 */



public interface IBookRepository
{
    public List<Book> Books { get; set; }

    public void InitializeBooks();

    // Allow user to borrow a book 
    public void BorrowBook(Book book);

    public void ReturnBook(Book book);

    public Book GetBookByISBN(string isbn);

    

    public List<Book>? GetAvailableBooks();

    public List<Book>? GetBooksByGenre(string genre);

    public List<Book>? GetBooksByAuthor(string author);

    public Book GetBookByName(string name);

    

}
