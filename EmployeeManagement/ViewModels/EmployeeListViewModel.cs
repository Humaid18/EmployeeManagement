using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.ViewModels;

public class EmployeeListItemViewModel
{
    public int Id { get; set; }
    public string? PhotoPath { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string StateName { get; set; } = string.Empty;
}

public class EmployeeListViewModel
{
    public static readonly int[] PageSizes = { 10, 20, 50 };

    public List<EmployeeListItemViewModel> Employees { get; set; } = new();

    // Active filters (kept in the pager links)
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }

    public IEnumerable<SelectListItem> Departments { get; set; } = new List<SelectListItem>();

    public int FirstItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItem => Math.Min(Page * PageSize, TotalCount);
}
