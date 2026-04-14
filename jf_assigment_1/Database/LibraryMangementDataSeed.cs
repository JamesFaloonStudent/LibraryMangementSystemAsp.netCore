using jf_assigment_1.Models;
using jf_assigment_1.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace jf_assigment_1.Database;

public class LibraryMangementDataSeed
{
    public static void PopulateData(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LibraryMangementDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        context.Database.Migrate();

        SeedBooks(context);
        SeedRoles(roleManager).GetAwaiter().GetResult();
        SeedDefaultAdmin(userManager, configuration).GetAwaiter().GetResult();
        SeedEquipmentAndLoans(context, userManager, configuration).GetAwaiter().GetResult();

        context.SaveChanges();
    }

    private static void SeedBooks(LibraryMangementDbContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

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
            });
    }

    private static async Task SeedRoles(RoleManager<IdentityRole<int>> roleManager)
    {
        if (!await roleManager.RoleExistsAsync(AppRoles.Employee))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(AppRoles.Employee));
        }

        if (!await roleManager.RoleExistsAsync(AppRoles.ITAdmin))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(AppRoles.ITAdmin));
        }
    }

    private static async Task SeedDefaultAdmin(UserManager<User> userManager, IConfiguration configuration)
    {
        string email = configuration["IdentitySeed:AdminEmail"] ?? "itadmin@library.local";
        string password = configuration["IdentitySeed:AdminPassword"] ?? "Admin#12345";
        string firstName = configuration["IdentitySeed:AdminFirstName"] ?? "IT";
        string lastName = configuration["IdentitySeed:AdminLastName"] ?? "Admin";
        string phone = configuration["IdentitySeed:AdminPhoneNumber"] ?? "111-111-1111";

        User? existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser == null)
        {
            User adminUser = new User
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phone,
                EmailConfirmed = true
            };

            IdentityResult createResult = await userManager.CreateAsync(adminUser, password);
            if (!createResult.Succeeded)
            {
                string errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Unable to seed default ITAdmin user: {errors}");
            }

            existingUser = adminUser;
        }
        else
        {
            existingUser.UserName = email;
            existingUser.Email = email;
            existingUser.FirstName = firstName;
            existingUser.LastName = lastName;
            existingUser.PhoneNumber = phone;
            existingUser.EmailConfirmed = true;

            IdentityResult profileUpdateResult = await userManager.UpdateAsync(existingUser);
            if (!profileUpdateResult.Succeeded)
            {
                string errors = string.Join("; ", profileUpdateResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Unable to update default ITAdmin profile: {errors}");
            }
        }

        bool passwordMatches = await userManager.CheckPasswordAsync(existingUser, password);
        if (!passwordMatches)
        {
            string resetToken = await userManager.GeneratePasswordResetTokenAsync(existingUser);
            IdentityResult passwordResetResult = await userManager.ResetPasswordAsync(existingUser, resetToken, password);
            if (!passwordResetResult.Succeeded)
            {
                string errors = string.Join("; ", passwordResetResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Unable to reconcile default ITAdmin password: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(existingUser, AppRoles.ITAdmin))
        {
            IdentityResult roleResult = await userManager.AddToRoleAsync(existingUser, AppRoles.ITAdmin);
            if (!roleResult.Succeeded)
            {
                string errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Unable to assign ITAdmin role: {errors}");
            }
        }
    }

    private static async Task SeedEquipmentAndLoans(LibraryMangementDbContext context, UserManager<User> userManager, IConfiguration configuration)
    {
        if (context.Equipment.Any())
        {
            return;
        }

        string adminEmail = configuration["IdentitySeed:AdminEmail"] ?? "itadmin@library.local";
        User? adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            throw new InvalidOperationException("Unable to find seeded admin user for equipment seeding");
        }

        var equipment = new List<Equipment>
        {
            new Equipment
            {
                AssetTag = "ASSET-001",
                DeviceName = "Dell Latitude 5000 Laptop",
                IsAvailable = false
            },
            new Equipment
            {
                AssetTag = "ASSET-002",
                DeviceName = "Dell Monitor 27-inch",
                IsAvailable = true
            },
            new Equipment
            {
                AssetTag = "ASSET-003",
                DeviceName = "Mechanical Keyboard RGB",
                IsAvailable = true
            },
            new Equipment
            {
                AssetTag = "ASSET-004",
                DeviceName = "Wireless Mouse",
                IsAvailable = true
            },
            new Equipment
            {
                AssetTag = "ASSET-005",
                DeviceName = "USB-C Docking Station",
                IsAvailable = true
            },
            new Equipment
            {
                AssetTag = "ASSET-006",
                DeviceName = "Webcam 1080p",
                IsAvailable = true
            }
        };

        context.Equipment.AddRange(equipment);
        await context.SaveChangesAsync();

        var overdueLoan = new Loan
        {
            UserId = adminUser.Id,
            EquipmentId = equipment[0].Id,
            CheckoutDate = DateTime.UtcNow.AddDays(-30),
            ExpectedReturnDate = DateTime.UtcNow.AddDays(-7),
            ReturnDate = DateTime.MinValue
        };

        context.Loans.Add(overdueLoan);
        await context.SaveChangesAsync();
    }
}
