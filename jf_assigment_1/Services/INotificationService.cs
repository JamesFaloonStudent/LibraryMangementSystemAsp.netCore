namespace jf_assigment_1.Services;

public interface INotificationService
{
    public Task<IEnumerable<Notification>> GetOverdueNotifications();

    public Task<IEnumerable<Notification>> GetUserNotifications(int userId);
    public Task MarkAsRead(int notificationId);

    public Task GenerateNotifications();


}
