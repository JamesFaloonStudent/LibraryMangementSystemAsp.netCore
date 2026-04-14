using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace jf_assigment_1.Database
{
    public class LibraryMangementDbContext(DbContextOptions<LibraryMangementDbContext> dbContextOptions) : IdentityDbContext<User, IdentityRole<int>, int>(dbContextOptions)
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Notification> Notifications { get; set; }

    }
}
