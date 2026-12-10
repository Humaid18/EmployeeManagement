using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services.Notifications;

// "Delivering" an in-app notification = saving a row the UI shows in the notification list.
public class InAppNotificationChannel : INotificationChannel
{
    private readonly ApplicationDbContext _db;

    public InAppNotificationChannel(ApplicationDbContext db)
    {
        _db = db;
    }

    public string ChannelName => "InApp";

    public async Task SendAsync(NotificationMessage message)
    {
        var notification = new InAppNotification
        {
            Title = message.Subject,
            Message = message.Body,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.InAppNotifications.Add(notification);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            // Stop the failed row from being retried when the log entry is saved
            _db.Entry(notification).State = EntityState.Detached;
            throw;
        }
    }
}
