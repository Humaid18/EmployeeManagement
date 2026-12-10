using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

public class State
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public ICollection<City> Cities { get; set; } = new List<City>();
}
