using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.ViewModels;

public class ExperienceViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Company name is required.")]
    [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters.")]
    [Display(Name = "Company Name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Designation is required.")]
    [StringLength(100, ErrorMessage = "Designation cannot exceed 100 characters.")]
    public string Designation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Job description is required.")]
    [StringLength(1000, ErrorMessage = "Job description cannot exceed 1000 characters.")]
    [Display(Name = "Job Description")]
    public string JobDescription { get; set; } = string.Empty;

    // Date rules that need more than one field (server-side)
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue)
        {
            if (EndDate.Value.Date < StartDate.Value.Date)
                yield return new ValidationResult("End date cannot be earlier than start date.", new[] { nameof(EndDate) });

            if (StartDate.Value.Date > DateTime.Today)
                yield return new ValidationResult("Start date cannot be in the future.", new[] { nameof(StartDate) });

            if (EndDate.Value.Date > DateTime.Today)
                yield return new ValidationResult("End date cannot be in the future.", new[] { nameof(EndDate) });
        }
    }
}
