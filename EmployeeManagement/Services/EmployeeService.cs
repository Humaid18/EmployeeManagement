using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services;

public class EmployeeService : IEmployeeService
{
    private static readonly int[] AllowedPageSizes = { 10, 20, 50 };

    private readonly ApplicationDbContext _db;
    private readonly IPhotoService _photoService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        ApplicationDbContext db,
        IPhotoService photoService,
        INotificationService notificationService,
        ILogger<EmployeeService> logger)
    {
        _db = db;
        _photoService = photoService;
        _notificationService = notificationService;
        _logger = logger;
    }

    // ---------------- Read ----------------

    public async Task<PagedResult<EmployeeListItemViewModel>> GetEmployeesAsync(string? search, int? departmentId, int page, int pageSize)
    {
        if (!AllowedPageSizes.Contains(pageSize))
            pageSize = 10;

        var query = _db.Employees.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(e => e.Name.Contains(search));   // partial match (SQL LIKE '%text%')
        }

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId.Value);

        var totalCount = await query.CountAsync();

        // If the page is out of range (e.g. after deleting the last item on the last page), go to the last page
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (page > totalPages) page = totalPages;
        if (page < 1) page = 1;

        // Only one page of rows is loaded from the database
        var items = await query
            .OrderBy(e => e.Name).ThenBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeListItemViewModel
            {
                Id = e.Id,
                PhotoPath = e.PhotoPath,
                Name = e.Name,
                Email = e.Email,
                DepartmentName = e.Department.Name,
                CityName = e.City.Name,
                StateName = e.City.State.Name
            })
            .ToListAsync();

        return new PagedResult<EmployeeListItemViewModel>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public Task<Employee?> GetDetailsAsync(int id)
    {
        return _db.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.City).ThenInclude(c => c.State).ThenInclude(s => s.Country)
            .Include(e => e.Experiences)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<EmployeeFormViewModel?> GetForEditAsync(int id)
    {
        var employee = await _db.Employees
            .AsNoTracking()
            .Include(e => e.Experiences)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return null;

        return new EmployeeFormViewModel
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            DepartmentId = employee.DepartmentId,
            Pincode = employee.Pincode,
            CityId = employee.CityId,
            ExistingPhotoPath = employee.PhotoPath,
            Experiences = employee.Experiences
                .OrderBy(x => x.StartDate)
                .Select(x => new ExperienceViewModel
                {
                    Id = x.Id,
                    CompanyName = x.CompanyName,
                    Designation = x.Designation,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    JobDescription = x.JobDescription
                })
                .ToList()
        };
    }

    public Task<string?> GetPhotoFileNameAsync(int id)
    {
        return _db.Employees
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => e.PhotoPath)
            .FirstOrDefaultAsync();
    }

    public Task<List<Department>> GetDepartmentsAsync()
    {
        return _db.Departments.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
    }

    public Task<bool> IsEmailTakenAsync(string email, int? excludeEmployeeId)
    {
        email = email.Trim().ToLower();

        return _db.Employees.AnyAsync(e =>
            e.Email.ToLower() == email &&
            (excludeEmployeeId == null || e.Id != excludeEmployeeId.Value));
    }

    // ---------------- Create ----------------

    public async Task<int> CreateAsync(EmployeeFormViewModel model)
    {
        string? photoFileName = null;
        if (model.Photo != null && model.Photo.Length > 0)
            photoFileName = await _photoService.SaveAsync(model.Photo);

        var employee = new Employee
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim().ToLower(),
            DepartmentId = model.DepartmentId!.Value,
            Pincode = model.Pincode.Trim(),
            CityId = model.CityId!.Value,
            PhotoPath = photoFileName,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var experience in model.Experiences)
            employee.Experiences.Add(ToEntity(experience));

        try
        {
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();   // employee + experiences saved in one transaction
        }
        catch
        {
            _photoService.Delete(photoFileName);   // do not leave an orphan file behind
            throw;
        }

        // The employee is already saved. NotifyAsync never throws, so a failed
        // notification cannot undo (or fail) the save above.
        await _notificationService.NotifyAsync(NotificationEventType.EmployeeCreated, employee.Id, employee.Name, employee.Email);

        return employee.Id;
    }

    // ---------------- Update ----------------

    public async Task<bool> UpdateAsync(EmployeeFormViewModel model)
    {
        var employee = await _db.Employees
            .Include(e => e.Experiences)
            .FirstOrDefaultAsync(e => e.Id == model.Id);

        if (employee == null)
            return false;

        var oldPhoto = employee.PhotoPath;
        string? newPhoto = null;

        if (model.Photo != null && model.Photo.Length > 0)
        {
            newPhoto = await _photoService.SaveAsync(model.Photo);
            employee.PhotoPath = newPhoto;
        }

        employee.Name = model.Name.Trim();
        employee.Email = model.Email.Trim().ToLower();
        employee.DepartmentId = model.DepartmentId!.Value;
        employee.Pincode = model.Pincode.Trim();
        employee.CityId = model.CityId!.Value;
        employee.UpdatedAt = DateTime.UtcNow;

        SyncExperiences(employee, model.Experiences);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            _photoService.Delete(newPhoto);
            throw;
        }

        if (newPhoto != null)
            _photoService.Delete(oldPhoto);   // replaced photo is no longer needed

        await _notificationService.NotifyAsync(NotificationEventType.EmployeeUpdated, employee.Id, employee.Name, employee.Email);

        return true;
    }

    // Experiences: removed rows are deleted, rows with an Id are updated, rows without an Id are added.
    private void SyncExperiences(Employee employee, List<ExperienceViewModel> posted)
    {
        var postedIds = posted.Where(x => x.Id > 0).Select(x => x.Id).ToList();

        var toRemove = employee.Experiences.Where(x => !postedIds.Contains(x.Id)).ToList();
        _db.EmployeeExperiences.RemoveRange(toRemove);

        foreach (var item in posted)
        {
            if (item.Id > 0)
            {
                // Look only inside this employee's own experiences (ignores tampered ids)
                var existing = employee.Experiences.FirstOrDefault(x => x.Id == item.Id);
                if (existing == null)
                    continue;

                existing.CompanyName = item.CompanyName.Trim();
                existing.Designation = item.Designation.Trim();
                existing.StartDate = item.StartDate!.Value;
                existing.EndDate = item.EndDate!.Value;
                existing.JobDescription = item.JobDescription.Trim();
            }
            else
            {
                employee.Experiences.Add(ToEntity(item));
            }
        }
    }

    // ---------------- Delete ----------------

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
            return false;

        // Keep what we need for the notification before the row is gone
        var name = employee.Name;
        var email = employee.Email;
        var photo = employee.PhotoPath;

        _db.Employees.Remove(employee);   // experiences are removed by the cascade delete
        await _db.SaveChangesAsync();

        _photoService.Delete(photo);

        await _notificationService.NotifyAsync(NotificationEventType.EmployeeDeleted, id, name, email);

        return true;
    }

    private static EmployeeExperience ToEntity(ExperienceViewModel model) => new()
    {
        CompanyName = model.CompanyName.Trim(),
        Designation = model.Designation.Trim(),
        StartDate = model.StartDate!.Value,
        EndDate = model.EndDate!.Value,
        JobDescription = model.JobDescription.Trim()
    };
}
