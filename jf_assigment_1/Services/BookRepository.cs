
using jf_assigment_1.Database;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace jf_assigment_1.Services;

public class BookRepository(LibraryMangementDbContext dbContext) : IBookRepository
{
    public List<Book> Books { get; set; } = [];
    
    // Reference for RAWSQL query 
    public void BorrowBook(string ISBN)
    {
        Book? foundBook = dbContext.Books.First(b => b.ISBN == ISBN);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        if (foundBook.AvailableCopies <= 0)
        {
            throw new Exception("No available copies to borrow");
        }
        foundBook.AvailableCopies--;
        dbContext.SaveChanges();


    }

    public Book GetBookByISBN(string isbn)
    {
        Book? foundBook = dbContext.Books.First(b => b.ISBN == isbn);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        return foundBook;
    }

    public Book GetBookByName(string name)
    {
        Book? foundBook = dbContext.Books.First(b => b.Title == name);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        return foundBook;

    }

  

    public void ReturnBook(Book book)
    {
        Book? foundBook = dbContext.Books.First(b => b.ISBN == book.ISBN);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        foundBook.AvailableCopies++;    
        dbContext.SaveChanges();
    }

    public List<Book>? GetAvailableBooks()
    {
        return dbContext.Books.Where(b => b.AvailableCopies > 0).ToList();
    }

    public List<Book>? GetBooksByGenre(string genre)
    {
        return dbContext.Books.Where(b => b.Genre.ToLower().Equals(genre.ToLower())).ToList();
    }

    public List<Book>? GetBooksByAuthor(string author)
    {
        return dbContext.Books.Where(b => b.Author.ToLower().Equals(author.ToLower())).ToList();
    }
}
