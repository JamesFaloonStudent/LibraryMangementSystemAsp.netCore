using jf_assigment_1.Database;
using jf_assigment_1.Models;
using Microsoft.EntityFrameworkCore;

namespace jf_assigment_1.Services;

public class NotificationService(LibraryMangementDbContext dbContext, ILoanRepository loans) : INotificationService
{
    public async Task GenerateNotifications()
    {
        IEnumerable<Loan> overdueLoans = await loans.GetAll().ContinueWith(t => t.Result.Where(l => l.ReturnDate == default && l.ExpectedReturnDate < DateTime.Now));
        foreach (Loan loan in overdueLoans)
        {

            Notification notification = new Notification
            {
                UserId = loan.UserId,
                EquipmentId = loan.EquipmentId,

                Message = $"Your loan for equipment {loan.EquipmentId} is overdue. Please return it as soon as possible.",
                CreatedAt = DateTime.Now,
                DueDate = loan.ExpectedReturnDate
            };
            await dbContext.Notifications.AddAsync(notification);
        }
        await dbContext.SaveChangesAsync();
    }
        
       


    public async Task<IEnumerable<Notification>> GetOverdueNotifications()
    {
        return await dbContext.Notifications.Where(n => !n.IsRead && n.CreatedAt < n.DueDate).ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetUserNotifications(int userId)
    {
        return await dbContext.Notifications.Where(n => n.UserId == userId && n.IsRead == false).ToListAsync();
    }

    public async Task MarkAsRead(int notificationId)
    {
        Notification? notification = await dbContext.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId) ?? throw new Exception("Notification not found");

        notification.IsRead = true;
        await dbContext.SaveChangesAsync();
    }
}
