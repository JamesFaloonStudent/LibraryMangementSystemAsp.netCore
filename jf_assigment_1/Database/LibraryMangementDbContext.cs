using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace jf_assigment_1.Database
{
    public class LibraryMangementDbContext(DbContextOptions<LibraryMangementDbContext> dbContextOptions) : IdentityDbContext<AppUser, IdentityRole<int>, int>(dbContextOptions)
    {

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Patron> Patrons { get; set; }

        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Notification> Notifications { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            builder.Entity<AppUser>()
                .HasDiscriminator<string>("UserType")
                .HasValue<AppUser>("AppUser")
                .HasValue<Employee>("Employee")
                .HasValue<Patron>("Patron");
       }

    }
}
