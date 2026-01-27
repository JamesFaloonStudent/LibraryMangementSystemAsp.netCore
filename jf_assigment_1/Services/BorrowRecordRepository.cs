using jf_assigment_1.Models;
using System.Linq;
namespace jf_assigment_1.Services
{
    public class BorrowRecordRepository : IBorrowRecordRepository
    {
        public List<BorrowRecord> BorrowRecords { get; set; }

        public BorrowRecordRepository() 
        { 
            BorrowRecords = new List<BorrowRecord>();
        }

        public void AddBorrowRecord(BorrowRecord borrowRecord)
        {
            BorrowRecords.Add(borrowRecord);
        }

        public BorrowRecord GetActiveBorrowRecord(User user, Book book)
        {
            BorrowRecord? foundBorrowRecord = BorrowRecords
                .FirstOrDefault(br => br.User.UserId == user.UserId 
                                   && br.Book.ISBN == book.ISBN 
                                   && br.ReturnDate == null);
            return foundBorrowRecord ?? throw new Exception("No active borrow record found.");
        }

        public List<BorrowRecord> GetBorrowRecordsByUser(User user)
        {
            List<BorrowRecord> foundBorrowRecords = BorrowRecords.FindAll
                (br => br.User.UserId == user.UserId && br.ReturnDate == null);

            return foundBorrowRecords ?? throw new Exception("No active borrow record found.");
        }        

        public void ReturnBook(BorrowRecord borrowRecord)
        {
            BorrowRecord? foundRecord = BorrowRecords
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
