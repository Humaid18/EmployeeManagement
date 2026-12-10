namespace EmployeeManagement.Models;

public enum NotificationEventType
{
    EmployeeCreated,
    EmployeeUpdated,
    EmployeeDeleted
}

public enum NotificationStatus
{
    Sent,
    Failed
}
