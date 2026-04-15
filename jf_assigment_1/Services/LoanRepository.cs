using jf_assigment_1.Database;
using Microsoft.EntityFrameworkCore;

namespace jf_assigment_1.Services;

public class LoanRepository(LibraryMangementDbContext dbContext) : ILoanRepository
{
    public async Task CheckoutDevice(int equipmentId, int userId)
    {
        try
        {

            Equipment equipment = await dbContext.Equipment.FindAsync(equipmentId) ?? throw new Exception("Equipment not found");

            AppUser? user = await dbContext.Users.FindAsync(userId) ?? throw new Exception("User not found");
          

            Loan loan = new Loan
            {
                UserId = userId,
                EquipmentId = equipmentId,
                CheckoutDate = DateTime.Now,
                ExpectedReturnDate = DateTime.Now.AddDays(14) // Assuming a 2-week loan period
            };

            equipment.IsAvailable = false;

            await dbContext.Loans.AddAsync(loan);
            await dbContext.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            throw new Exception("Error checking out device: " + ex.Message);

        }
           


    }

    public async Task<IEnumerable<Loan>> GetAll()
    {
        return await dbContext.Loans.ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetLoggedInUserLoans(int userId)
    {
        return await dbContext.Loans.Where(l => l.UserId == userId && l.ReturnDate == default).ToListAsync();
    }

    public async Task ReturnDevice(int id, int userId)
    {
        Loan? loan = await dbContext.Loans.FindAsync(id) ?? throw new Exception("Loan not found");
        Equipment equipment = await dbContext.Equipment.FindAsync(loan.EquipmentId) ?? throw new Exception("Equipment not found");
        AppUser? user = await dbContext.Users.FindAsync(userId) ?? throw new Exception("User not found");

        if (user == null || user.Id != loan.UserId)
        {
            throw new Exception("Invalid User");
        }

        equipment.IsAvailable = true;

        loan.ReturnDate = DateTime.Now;






        loan.ReturnDate = DateTime.Now;
        await dbContext.SaveChangesAsync();


        
        
    }
}
