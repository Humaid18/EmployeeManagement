using System.Text.RegularExpressions;
using EmployeeManagement.Helpers;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

// Small JSON endpoint used by the pincode box on the employee form
public class LocationController : Controller
{
    private readonly ILocationService _locationService;

    public LocationController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<IActionResult> ByPincode(string? pincode)
    {
        pincode = pincode?.Trim();

        if (string.IsNullOrEmpty(pincode) || !Regex.IsMatch(pincode, ValidationPatterns.Pincode))
            return Json(new { success = false, message = "Please enter a valid 6-digit pincode.", cities = Array.Empty<object>() });

        var cities = await _locationService.GetCitiesByPincodeAsync(pincode);

        if (cities.Count == 0)
            return Json(new { success = false, message = "No location details found for this pincode.", cities });

        return Json(new { success = true, message = "", cities });
    }
}
