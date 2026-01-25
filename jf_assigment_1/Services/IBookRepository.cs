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



public interface IRepository
{
    public List<Book> books { get; set; }

    // Allow user to borrow a book 
    public void BorrowBook(Book book);

}
