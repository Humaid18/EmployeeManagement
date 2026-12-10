namespace EmployeeManagement.Services;

public class PhotoService : IPhotoService
{
    private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    private readonly string _uploadFolder;
    private readonly ILogger<PhotoService> _logger;

    public PhotoService(IWebHostEnvironment environment, ILogger<PhotoService> logger)
    {
        _uploadFolder = Path.Combine(environment.WebRootPath, "uploads", "employees");
        _logger = logger;
    }

    public string? Validate(IFormFile file)
    {
        if (file.Length == 0)
            return "The selected file is empty.";

        if (file.Length > MaxFileSize)
            return "Photo size must not exceed 2 MB.";

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return "Only JPG, JPEG and PNG files are allowed.";

        // The extension can be faked, so also check the first bytes of the file
        if (!HasValidSignature(file, extension))
            return "The file is not a valid JPG or PNG image.";

        return null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        Directory.CreateDirectory(_uploadFolder);

        // Never use the client's file name: generate our own (prevents overwrites and path tricks)
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_uploadFolder, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return fileName;
    }

    public void Delete(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return;

        try
        {
            // GetFileName strips any folder part, so only files inside the upload folder can be deleted
            var fullPath = Path.Combine(_uploadFolder, Path.GetFileName(fileName));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            // A leftover file is not worth failing the request
            _logger.LogWarning(ex, "Could not delete photo {FileName}", fileName);
        }
    }

    private static bool HasValidSignature(IFormFile file, string extension)
    {
        var header = new byte[8];
        using var stream = file.OpenReadStream();
        var read = stream.Read(header, 0, header.Length);

        if (extension == ".png")
        {
            // 89 50 4E 47 0D 0A 1A 0A
            return read == 8
                && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        }

        // JPG / JPEG: FF D8 FF
        return read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
    }
}
