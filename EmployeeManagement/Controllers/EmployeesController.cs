using EmployeeManagement.Services;
using EmployeeManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers;

public class EmployeesController : Controller
{
    private const int MaxRequestSize = 10 * 1024 * 1024; // 10 MB for the whole form (photo itself is limited to 2 MB)

    private readonly IEmployeeService _employeeService;
    private readonly ILocationService _locationService;
    private readonly IPhotoService _photoService;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(
        IEmployeeService employeeService,
        ILocationService locationService,
        IPhotoService photoService,
        ILogger<EmployeesController> logger)
    {
        _employeeService = employeeService;
        _locationService = locationService;
        _photoService = photoService;
        _logger = logger;
    }

    // GET
    public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1, int pageSize = 10)
    {
        var result = await _employeeService.GetEmployeesAsync(search, departmentId, page, pageSize);
        var departments = await _employeeService.GetDepartmentsAsync();

        var model = new EmployeeListViewModel
        {
            Employees = result.Items,
            Search = search,
            DepartmentId = departmentId,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages,
            Departments = new SelectList(departments, "Id", "Name", departmentId)
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var employee = await _employeeService.GetDetailsAsync(id);
        if (employee == null)
            return NotFound();

        return View(employee);
    }

    // Create

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new EmployeeFormViewModel();
        await PrepareFormAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(MaxRequestSize)]
    public async Task<IActionResult> Create(EmployeeFormViewModel model)
    {
        await ValidateFormAsync(model);

        if (!ModelState.IsValid)
        {
            await PrepareFormAsync(model);
            return View(model);
        }

        try
        {
            var id = await _employeeService.CreateAsync(model);
            TempData["Success"] = "Employee created successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (DbUpdateException ex)
        {
            // e.g. two people saved the same email at the same moment (unique index)
            _logger.LogError(ex, "Database error while creating employee");
            ModelState.AddModelError(string.Empty, "The employee could not be saved. The email may already be registered. Please try again.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while creating employee");
            ModelState.AddModelError(string.Empty, "Something went wrong while saving the employee. Please try again.");
        }

        await PrepareFormAsync(model);
        return View(model);
    }

    //Edit

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _employeeService.GetForEditAsync(id);
        if (model == null)
            return NotFound();

        await PrepareFormAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(MaxRequestSize)]
    public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        await ValidateFormAsync(model);

        if (!ModelState.IsValid)
        {
            await PrepareFormAsync(model);
            return View(model);
        }

        try
        {
            var updated = await _employeeService.UpdateAsync(model);
            if (!updated)
                return NotFound();

            TempData["Success"] = "Employee updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while updating employee {Id}", id);
            ModelState.AddModelError(string.Empty, "The employee could not be updated. The email may already be registered. Please try again.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while updating employee {Id}", id);
            ModelState.AddModelError(string.Empty, "Something went wrong while updating the employee. Please try again.");
        }

        await PrepareFormAsync(model);
        return View(model);
    }

    // ---------------- Delete ----------------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _employeeService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            TempData["Success"] = "Employee deleted successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting employee {Id}", id);
            TempData["Error"] = "The employee could not be deleted. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ---------------- Helpers ----------------

    // Server-side rules that need the database or the uploaded file
    private async Task ValidateFormAsync(EmployeeFormViewModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.Email) &&
            await _employeeService.IsEmailTakenAsync(model.Email, model.Id == 0 ? null : model.Id))
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already registered.");
        }

        if (model.Photo != null)
        {
            var photoError = _photoService.Validate(model.Photo);
            if (photoError != null)
                ModelState.AddModelError(nameof(model.Photo), photoError);
        }

        if (model.CityId.HasValue && !string.IsNullOrWhiteSpace(model.Pincode) &&
            !await _locationService.IsCityValidForPincodeAsync(model.Pincode.Trim(), model.CityId.Value))
        {
            ModelState.AddModelError(nameof(model.CityId), "The selected city does not belong to this pincode.");
        }
    }

    // Loads dropdown data every time the form is shown (first load and after a failed post)
    private async Task PrepareFormAsync(EmployeeFormViewModel model)
    {
        var departments = await _employeeService.GetDepartmentsAsync();
        model.Departments = new SelectList(departments, "Id", "Name", model.DepartmentId);

        var pincode = model.Pincode?.Trim();
        if (!string.IsNullOrEmpty(pincode))
        {
            model.Cities = await _locationService.GetCitiesByPincodeAsync(pincode);

            var selectedCity = model.Cities.FirstOrDefault(c => c.Id == model.CityId);
            model.StateName = selectedCity?.State;
            model.CountryName = selectedCity?.Country;
        }

        // The photo name always comes from the database, never from the posted form
        if (model.Id != 0)
            model.ExistingPhotoPath = await _employeeService.GetPhotoFileNameAsync(model.Id);
    }
}
