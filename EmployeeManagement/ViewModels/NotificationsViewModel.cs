using EmployeeManagement.Models;

namespace EmployeeManagement.ViewModels;

public class NotificationsViewModel
{
    public List<InAppNotification> InApp { get; set; } = new();
    public List<NotificationLog> Logs { get; set; } = new();
}
