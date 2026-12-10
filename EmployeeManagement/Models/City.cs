using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

public class City
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int StateId { get; set; }
    public State State { get; set; } = null!;

    public ICollection<PincodeMaster> Pincodes { get; set; } = new List<PincodeMaster>();
}
