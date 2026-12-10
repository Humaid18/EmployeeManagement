using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models;

// One pincode can map to several cities, so this is a separate table (Code + CityId).
public class PincodeMaster
{
    public int Id { get; set; }

    [Required, StringLength(6)]
    public string Code { get; set; } = string.Empty;

    public int CityId { get; set; }
    public City City { get; set; } = null!;
}
