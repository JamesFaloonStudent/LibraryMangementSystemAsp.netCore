using Microsoft.EntityFrameworkCore;
using jf_assigment_1.Models;
namespace jf_assigment_1.Database
{
    public class LibraryMangementDataSeed
    {
        public static void PopulateData(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryMangementDbContext>();

            context.Database.Migrate();
            Console.WriteLine(context.Books.Any());
            if(!context.Books.Any())
            {
                Console.WriteLine("Seeding initial data...");
                context.Books.AddRange(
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

                );
            }


            context.SaveChanges();
        }
    }
}
