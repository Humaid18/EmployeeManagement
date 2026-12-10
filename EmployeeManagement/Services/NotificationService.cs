using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Services.Notifications;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services;

// STRATEGY "context": it does not know about Email or InApp.
// DI gives it every registered INotificationChannel and it loops over them.
public class NotificationService : INotificationService
{
    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IEnumerable<INotificationChannel> channels,
        ApplicationDbContext db,
        ILogger<NotificationService> logger)
    {
        _channels = channels;
        _db = db;
        _logger = logger;
    }

    public async Task NotifyAsync(NotificationEventType eventType, int employeeId, string employeeName, string employeeEmail)
    {
        try
        {
            var (subject, body) = BuildText(eventType, employeeName);

            var message = new NotificationMessage
            {
                EventType = eventType,
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                RecipientEmail = employeeEmail,
                Subject = subject,
                Body = body
            };

            foreach (var channel in _channels)
            {
                var log = new NotificationLog
                {
                    EmployeeId = employeeId,
                    EventType = eventType,
                    Channel = channel.ChannelName,
                    Message = body,
                    CreatedAt = DateTime.UtcNow
                };

                // One channel failing must not stop the others
                try
                {
                    await channel.SendAsync(message);
                    log.Status = NotificationStatus.Sent;
                }
                catch (Exception ex)
                {
                    log.Status = NotificationStatus.Failed;
                    log.ErrorMessage = Truncate(ex.Message, 500);
                    _logger.LogError(ex, "{Channel} notification failed for {Event} (employee {EmployeeId})",
                        channel.ChannelName, eventType, employeeId);
                }

                await SaveLogAsync(log);
            }
        }
        catch (Exception ex)
        {
            // Last safety net - the caller has already saved the employee
            _logger.LogError(ex, "Notification processing failed for {Event} (employee {EmployeeId})", eventType, employeeId);
        }
    }

    public async Task<int> GetUnreadCountAsync()
    {
        try
        {
            return await _db.InAppNotifications.CountAsync(n => !n.IsRead);
        }
        catch (Exception ex)
        {
            // Called from the layout on every page, so it must never throw
            _logger.LogError(ex, "Could not read unread notification count");
            return 0;
        }
    }

    public Task<List<InAppNotification>> GetInAppNotificationsAsync(int take) =>
        _db.InAppNotifications.AsNoTracking()
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .ToListAsync();

    public Task<List<NotificationLog>> GetLogsAsync(int take) =>
        _db.NotificationLogs.AsNoTracking()
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .ToListAsync();

    public async Task MarkAllAsReadAsync()
    {
        await _db.InAppNotifications
            .Where(n => !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }

    private async Task SaveLogAsync(NotificationLog log)
    {
        try
        {
            _db.NotificationLogs.Add(log);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _db.Entry(log).State = EntityState.Detached;
            _logger.LogError(ex, "Could not save notification log for {Channel}", log.Channel);
        }
    }

    private static (string Subject, string Body) BuildText(NotificationEventType eventType, string name) => eventType switch
    {
        NotificationEventType.EmployeeCreated => ($"Employee created: {name}", $"Employee {name} was created successfully."),
        NotificationEventType.EmployeeUpdated => ($"Employee updated: {name}", $"Details of employee {name} were updated."),
        NotificationEventType.EmployeeDeleted => ($"Employee deleted: {name}", $"Employee {name} was deleted."),
        _ => ("Employee notification", $"An event occurred for employee {name}.")
    };

    private static string Truncate(string text, int max) => text.Length <= max ? text : text[..max];
}
