using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

public class EmployeeExperience
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    [Required, StringLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Designation { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [StringLength(1000)]
    public string JobDescription { get; set; } = string.Empty;
}
