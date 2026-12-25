using AcademicResources.Domain.Exceptions;

namespace AcademicResources.Services.Storage;

public interface IFileStorageService
{
    string Save(IFormFile file);
    Stream Open(string storedFileName);
    void Delete(string? storedFileName);
}

public class LocalFileStorageService : IFileStorageService
{
    private const long MaxBytes = 10 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".zip" };

    private readonly string _root;

    public LocalFileStorageService(string root)
    {
        _root = root;
        Directory.CreateDirectory(root);
    }

    public string Save(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(ext))
            throw new BusinessRuleException($"ფაილის ტიპი „{ext}“ დაშვებული არ არის.");
        if (file.Length > MaxBytes)
            throw new BusinessRuleException("ფაილის ზომა არ უნდა აღემატებოდეს 10 მბ-ს.");

        var stored = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        using var fs = File.Create(Path.Combine(_root, stored));
        file.CopyTo(fs);
        return stored;
    }

    public Stream Open(string storedFileName)
    {
        var path = Path.Combine(_root, Path.GetFileName(storedFileName)); // GetFileName იცავს path traversal-ისგან
        if (!File.Exists(path)) throw new NotFoundException("ფაილი სერვერზე ვერ მოიძებნა.");
        return File.OpenRead(path);
    }

    public void Delete(string? storedFileName)
    {
        if (string.IsNullOrEmpty(storedFileName)) return;
        var path = Path.Combine(_root, Path.GetFileName(storedFileName));
        if (File.Exists(path)) File.Delete(path);
    }
}
