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

    // Allow user to borrow a book 
    public void BorrowBook(Book book);

    public void ReturnBook(Book book);

    public void GetBookById(int id);

    public void GetBookByName(string name);

    

}
