using EmployeeManagement.Models;

namespace EmployeeManagement.Services.Notifications;

// The data every channel receives
public class NotificationMessage
{
    public NotificationEventType EventType { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
