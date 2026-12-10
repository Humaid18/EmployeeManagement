namespace EmployeeManagement.Services;

public interface IPhotoService
{
    // Returns an error message, or null when the file is valid
    string? Validate(IFormFile file);

    // Saves the file and returns the generated file name
    Task<string> SaveAsync(IFormFile file);

    void Delete(string? fileName);
}
