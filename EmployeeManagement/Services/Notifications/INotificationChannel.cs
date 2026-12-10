namespace EmployeeManagement.Services.Notifications;

// STRATEGY interface: each delivery method (email, in-app, SMS...) implements this.
// SendAsync should throw if delivery fails - NotificationService records the failure.
public interface INotificationChannel
{
    string ChannelName { get; }
    Task SendAsync(NotificationMessage message);
}
