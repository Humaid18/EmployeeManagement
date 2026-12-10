namespace EmployeeManagement.ViewModels;

// Returned as JSON by the pincode lookup (camelCase: id, name, state, country)
public class CityLookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
