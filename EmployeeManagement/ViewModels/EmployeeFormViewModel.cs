using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.ViewModels;

// Used by both Create and Edit
public class EmployeeFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Employee name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    [RegularExpression(@"^[A-Za-z][A-Za-z .'-]*$", ErrorMessage = "Name can contain only letters, spaces, . ' and -")]
    [Display(Name = "Employee Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a department.")]
    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }

    [Required(ErrorMessage = "Pincode is required.")]
    [RegularExpression(ValidationPatterns.Pincode, ErrorMessage = "Pincode must be a valid 6-digit number.")]
    public string Pincode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a city.")]
    [Display(Name = "City")]
    public int? CityId { get; set; }

    // Display only - they are derived from the selected city and are not posted back
    public string? StateName { get; set; }
    public string? CountryName { get; set; }

    [Display(Name = "Photo")]
    public IFormFile? Photo { get; set; }

    // Display only (loaded from the database, never trusted from the form)
    public string? ExistingPhotoPath { get; set; }

    public List<ExperienceViewModel> Experiences { get; set; } = new();

    // Dropdown data
    [ValidateNever]
    public IEnumerable<SelectListItem> Departments { get; set; } = new List<SelectListItem>();

    [ValidateNever]
    public List<CityLookupDto> Cities { get; set; } = new();
}
