using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

public class Employee
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    [Required, StringLength(6)]
    public string Pincode { get; set; } = string.Empty;

    // State and Country are reached through City -> State -> Country
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    // Only the generated file name is stored, e.g. "3f2a...c1.jpg"
    [StringLength(100)]
    public string? PhotoPath { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<EmployeeExperience> Experiences { get; set; } = new List<EmployeeExperience>();
}
