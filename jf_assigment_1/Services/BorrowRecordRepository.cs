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

        public BorrowRecord GetActiveBorrowRecord(AppUser user, Book book)
        {
            BorrowRecord? foundBorrowRecord = dbContext.BorrowRecords
                .FirstOrDefault(br => br.UserId == user.Id
                                   && br.ISBN == book.ISBN
                                   && br.ReturnDate == null);
            return foundBorrowRecord ?? throw new Exception("No active borrow record found.");
        }

        public List<BorrowRecord> GetBorrowRecordsByUser(AppUser user)
        {
            List<BorrowRecord> foundBorrowRecords = dbContext.BorrowRecords.Where
                (br => br.UserId == user.Id && br.ReturnDate == null).ToList();

            return foundBorrowRecords ?? throw new Exception("No active borrow record found.");
        }        

        public void ReturnBook(BorrowRecord borrowRecord)
        {
            BorrowRecord? foundRecord = dbContext.BorrowRecords
                .FirstOrDefault(br => br.UserId == borrowRecord.UserId
                                   && br.ISBN == borrowRecord.ISBN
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
