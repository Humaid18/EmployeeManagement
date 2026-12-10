using EmployeeManagement.Models;
using EmployeeManagement.ViewModels;

namespace EmployeeManagement.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeListItemViewModel>> GetEmployeesAsync(string? search, int? departmentId, int page, int pageSize);
    Task<Employee?> GetDetailsAsync(int id);
    Task<EmployeeFormViewModel?> GetForEditAsync(int id);
    Task<string?> GetPhotoFileNameAsync(int id);
    Task<List<Department>> GetDepartmentsAsync();
    Task<bool> IsEmailTakenAsync(string email, int? excludeEmployeeId);

    Task<int> CreateAsync(EmployeeFormViewModel model);
    Task<bool> UpdateAsync(EmployeeFormViewModel model);
    Task<bool> DeleteAsync(int id);
}
