using Microsoft.EntityFrameworkCore;
namespace jf_assigment_1.Database
{
    public class LibraryMangementDbContext(DbContextOptions<LibraryMangementDbContext> dbContextOptions) :  DbContext(dbContextOptions)
    {
        public DbSet<Book> Books { get; set; }
            public DbSet<User> Users { get; set; }
            public DbSet<BorrowRecord> BorrowRecord { get; set; }

    }
}
