using jf_assigment_1.Models;
using jf_assigment_1.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace jf_assigment_1.Database;

public class LibraryMangementDataSeed
{
    public static async Task PopulateData(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LibraryMangementDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        context.Database.Migrate();

        await SeedBooks(context);
        await SeedRoles(roleManager);
        await SeedDefaultAdmin(userManager, configuration);
        await SeedSampleUsers(userManager);
        await SeedEquipmentAndLoans(context, userManager, configuration);
        context.SaveChanges();
    }

    private static async Task SeedBooks(LibraryMangementDbContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

        await context.Books.AddRangeAsync(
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
        if (!await roleManager.RoleExistsAsync(AppRoles.Patron))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(AppRoles.Patron));
        }
    }

    private static async Task SeedDefaultAdmin(UserManager<AppUser> userManager, IConfiguration configuration)
    {
        string email = "itadmin@library.local";
        string password = "Admin#12345";
        string firstName = "IT";
        string lastName = "Admin";
        string phone = "111-111-1111";
        string department = "Information Technology";


        AppUser? existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser == null)
        {
            Employee adminUser = new Employee
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phone,
                EmailConfirmed = true,
                Department = department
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

            if (existingUser is Employee employee)
            {
                employee.Department = department;
            }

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

    private static async Task SeedSampleUsers(UserManager<AppUser> userManager)
    {
        var sampleUsers = new List<(string Email, string Password, string FirstName, string LastName, string Phone, string UserType, string? Department)>
        {
            ("employee@library.local", "Employee#12345", "John", "Employee", "222-222-2222", "Employee", "Library Services"),
            ("patron@library.local", "Patron#12345", "Jane", "Patron", "333-333-3333", "Patron", null)
        };

        foreach (var userInfo in sampleUsers)
        {
            AppUser? existing = await userManager.FindByEmailAsync(userInfo.Email);
            if (existing != null)
            {
                continue;
            }

            AppUser user = userInfo.UserType switch
            {
                "Employee" => new Employee
                {
                    UserName = userInfo.Email,
                    Email = userInfo.Email,
                    FirstName = userInfo.FirstName,
                    LastName = userInfo.LastName,
                    PhoneNumber = userInfo.Phone,
                    EmailConfirmed = true,
                    Department = userInfo.Department ?? string.Empty
                },
                "Patron" => new Patron
                {
                    UserName = userInfo.Email,
                    Email = userInfo.Email,
                    FirstName = userInfo.FirstName,
                    LastName = userInfo.LastName,
                    PhoneNumber = userInfo.Phone,
                    EmailConfirmed = true
                },
                _ => throw new InvalidOperationException($"Unknown user type: {userInfo.UserType}")
            };

            IdentityResult createResult = await userManager.CreateAsync(user, userInfo.Password);
            if (!createResult.Succeeded)
            {
                string errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Unable to seed sample {userInfo.UserType} user: {errors}");
            }

            string roleToAssign = userInfo.UserType switch
            {
                "Employee" => AppRoles.Employee,
                "Patron" => AppRoles.Patron,
                _ => throw new InvalidOperationException($"Unknown user type: {userInfo.UserType}")
            };

            IdentityResult roleResult = await userManager.AddToRoleAsync(user, roleToAssign);
            if (!roleResult.Succeeded)
            {
                string errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Unable to assign {roleToAssign} role to sample user: {errors}");
            }
        }
    }

    private static async Task SeedEquipmentAndLoans(LibraryMangementDbContext context, UserManager<AppUser> userManager, IConfiguration configuration)
    {
        if (context.Equipment.Any())
        {
            return;
        }

        string adminEmail = "itadmin@library.local";
        AppUser? adminUser = await userManager.FindByEmailAsync(adminEmail);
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
