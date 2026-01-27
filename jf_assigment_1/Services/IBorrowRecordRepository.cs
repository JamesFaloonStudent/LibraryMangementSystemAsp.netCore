namespace jf_assigment_1.Services
{
    public interface IBorrowRecordRepository
    {
        public List<BorrowRecord> BorrowRecords { get; set; }
        public void AddBorrowRecord(BorrowRecord borrowRecord);
        public List<BorrowRecord> GetBorrowRecordsByUser(User user);
        public BorrowRecord GetActiveBorrowRecord(User user, Book book);
        public void ReturnBook(BorrowRecord borrowRecord);
    }
}
