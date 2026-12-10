using EmployeeManagement.Models;

namespace EmployeeManagement.Services;

public interface INotificationService
{
    // Never throws - a notification problem must not break the main operation
    Task NotifyAsync(NotificationEventType eventType, int employeeId, string employeeName, string employeeEmail);

    Task<int> GetUnreadCountAsync();
    Task<List<InAppNotification>> GetInAppNotificationsAsync(int take);
    Task<List<NotificationLog>> GetLogsAsync(int take);
    Task MarkAllAsReadAsync();
}
