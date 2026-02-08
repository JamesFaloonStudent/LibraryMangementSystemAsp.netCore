
using System.Linq;
namespace jf_assigment_1.Services;

public class BookRepository : IBookRepository
{
    public List<Book> Books { get; set; } = [];
    
    public BookRepository() 
    {
        InitializeBooks();
    }

    public void InitializeBooks()
    {
        Books = new List<Book>()
        {
            new Book
            {
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Genre = "Fiction",
                ISBN = "9780743273565",
                TotalCopies = 5,
                AvailableCopies = 5
            },
            new Book
            {
                Title = "To Kill a Mockingbird",
                Author = "Harper Lee",
                Genre = "Fiction",
                ISBN = "9780061120084",
                TotalCopies = 3,
                AvailableCopies = 3
            },
             new Book
            {
                Title = "1984",
                Author = "George Orwell",
                Genre = "Dystopian",
                ISBN = "9780451524935",
                TotalCopies = 4,
                AvailableCopies = 4
            },
              new Book
            {
                Title = "Pride and Prejudice",
                Author = "Jane Austen",
                Genre = "Romance",
                ISBN = "9780141439518",
                TotalCopies = 2,
                AvailableCopies = 2
            },
               new Book
            {
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Genre = "Fantasy",
                ISBN = "9780547928227",
                TotalCopies = 6,
                AvailableCopies = 1
            }
        };
       
    }

    public void BorrowBook(Book book)
    {
        if (book.AvailableCopies > 0)
        {
            book.AvailableCopies--;
        }
        else
        {
            throw new InvalidOperationException("No copies available to borrow.");
        }
    }

    public Book GetBookByISBN(string isbn)
    {
        Book? foundBook = Books.First(b => b.ISBN == isbn);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        return foundBook;
    }

    public Book GetBookByName(string name)
    {
        Book? foundBook = Books.First(b => b.Title == name);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        return foundBook;

    }

  

    public void ReturnBook(Book book)
    {
        Book? foundBook = Books.First(b => b.ISBN == book.ISBN);
        if (foundBook == null)
        {
            throw new Exception("Book not found");
        }
        foundBook.AvailableCopies++;
    }

    public List<Book>? GetAvailableBooks()
    {
        return Books.Where(b => b.AvailableCopies > 0).ToList();
    }

    public List<Book>? GetBooksByGenre(string genre)
    {
        return Books.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Book>? GetBooksByAuthor(string author)
    {
        return Books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
