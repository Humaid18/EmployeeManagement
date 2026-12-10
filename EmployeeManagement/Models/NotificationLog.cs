using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

// One row per (event, channel) delivery attempt.
// EmployeeId has no foreign key on purpose: the log must survive when the employee is deleted.
public class NotificationLog
{
    public int Id { get; set; }

    public int? EmployeeId { get; set; }

    public NotificationEventType EventType { get; set; }

    [Required, StringLength(50)]
    public string Channel { get; set; } = string.Empty;

    public NotificationStatus Status { get; set; }

    [StringLength(500)]
    public string Message { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; }
}
