using jf_assigment_1.Database;
using jf_assigment_1.Models;
using System.Linq;
namespace jf_assigment_1.Services
{
    public class BorrowRecordRepository(LibraryMangementDbContext dbContext) : IBorrowRecordRepository
    {

        public void AddBorrowRecord(BorrowRecord borrowRecord)
        {
            dbContext.BorrowRecords.Add(borrowRecord);
        }

        public BorrowRecord GetActiveBorrowRecord(User user, Book book)
        {
            BorrowRecord? foundBorrowRecord = dbContext.BorrowRecords
                .FirstOrDefault(br => br.User.UserId == user.UserId 
                                   && br.Book.ISBN == book.ISBN 
                                   && br.ReturnDate == null);
            return foundBorrowRecord ?? throw new Exception("No active borrow record found.");
        }

        public List<BorrowRecord> GetBorrowRecordsByUser(User user)
        {
            List<BorrowRecord> foundBorrowRecords = dbContext.BorrowRecords.Where
                (br => br.UserId == user.UserId && br.ReturnDate == null).ToList();

            return foundBorrowRecords ?? throw new Exception("No active borrow record found.");
        }        

        public void ReturnBook(BorrowRecord borrowRecord)
        {
            BorrowRecord? foundRecord = dbContext.BorrowRecords
                .FirstOrDefault(br => br.User.UserId == borrowRecord.User.UserId 
                                   && br.Book.ISBN == borrowRecord.Book.ISBN 
                                   && br.ReturnDate == null);

            if (foundRecord != null)
            {
                foundRecord.ReturnDate = DateTime.Now;
            } else
            {
                throw new Exception("No active borrow record found to return the book.");
            }
        }

        
    }
}
