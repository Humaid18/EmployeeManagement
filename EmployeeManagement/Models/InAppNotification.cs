using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

// What the user sees in the bell / Notifications page.
public class InAppNotification
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
}
