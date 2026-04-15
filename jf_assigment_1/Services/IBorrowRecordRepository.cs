namespace jf_assigment_1.Services
{
    public interface IBorrowRecordRepository
    {   
        public void AddBorrowRecord(BorrowRecord borrowRecord);
        public List<BorrowRecord> GetBorrowRecordsByUser(AppUser user);
        public BorrowRecord GetActiveBorrowRecord(AppUser user, Book book);
        public void ReturnBook(BorrowRecord borrowRecord);
    }
}
