using System.Text.RegularExpressions;
using EmployeeManagement.Data;
using EmployeeManagement.Helpers;
using EmployeeManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services;

public class LocationService : ILocationService
{
    private readonly ApplicationDbContext _db;

    public LocationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<CityLookupDto>> GetCitiesByPincodeAsync(string? pincode)
    {
        if (string.IsNullOrWhiteSpace(pincode) || !Regex.IsMatch(pincode, ValidationPatterns.Pincode))
            return new List<CityLookupDto>();

        return await _db.Pincodes
            .AsNoTracking()
            .Where(p => p.Code == pincode)
            .Select(p => new CityLookupDto
            {
                Id = p.City.Id,
                Name = p.City.Name,
                State = p.City.State.Name,
                Country = p.City.State.Country.Name
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    // Server-side check so nobody can post a city that does not belong to the pincode
    public Task<bool> IsCityValidForPincodeAsync(string pincode, int cityId)
    {
        return _db.Pincodes.AnyAsync(p => p.Code == pincode && p.CityId == cityId);
    }
}
