namespace EmployeeManagement.Models;

// Bound from the "Email" section in appsettings.json
public class EmailSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = "noreply@company.com";
    public string FromName { get; set; } = "Employee Management";

    // Set to true to test what happens when a notification fails
    public bool SimulateFailure { get; set; }
}
