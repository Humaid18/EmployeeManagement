using EmployeeManagement.ViewModels;

namespace EmployeeManagement.Services;

public interface ILocationService
{
    Task<List<CityLookupDto>> GetCitiesByPincodeAsync(string? pincode);
    Task<bool> IsCityValidForPincodeAsync(string pincode, int cityId);
}
