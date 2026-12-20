using System.Text.RegularExpressions;

namespace SmartHR.Services;

public enum UploadKind
{
    Pdf,
    Image
}

/// <summary>
/// Saves uploaded files (CVs, cover letters, absence justifications).
/// Files are stored OUTSIDE the project folder (default:
/// %LOCALAPPDATA%\SmartHR\uploads, or "Uploads:Path" in appsettings.json):
///  - not in wwwroot, so they are not public (served by FichiersController
///    to logged-in users only);
///  - not in the project folder, because Visual Studio Hot Reload watches it
///    and stops the app whenever a new file appears there.
/// The database stores a short relative path like "cv/3f2a...e1.pdf".
/// </summary>
public interface IFileStorageService
{
    /// <summary>Returns an error message, or null if the file is valid.</summary>
    string? Validate(IFormFile file, UploadKind kind);

    /// <summary>Saves the file and returns the path to store in the database.</summary>
    Task<string> SaveAsync(IFormFile file, string folder);

    /// <summary>Full path on disk, or null if the stored path is not valid.</summary>
    string? GetPhysicalPath(string? storedPath);

    void Delete(string? storedPath);
}

public partial class FileStorageService : IFileStorageService
{
    public const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    // Only these sub-folders can be used.
    public static readonly string[] Folders = { "cv", "lettres", "absences" };

    private readonly string _root;

    // Old location (inside the project). Only read from, so files uploaded
    // before the move still open.
    private readonly string _legacyRoot;

    public FileStorageService(IWebHostEnvironment env, IConfiguration config)
    {
        var configured = config["Uploads:Path"];

        _root = !string.IsNullOrWhiteSpace(configured)
            ? Path.GetFullPath(configured)
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SmartHR", "uploads");

        _legacyRoot = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
    }

    public string? Validate(IFormFile file, UploadKind kind)
    {
        if (file.Length == 0)
            return "Le fichier est vide.";

        if (file.Length > MaxBytes)
            return "Le fichier ne doit pas dépasser 5 Mo.";

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        // Check the real file content, not only the name.
        var header = new byte[12];
        using (var stream = file.OpenReadStream())
        {
            stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        }

        if (kind == UploadKind.Pdf)
        {
            var isPdf = header[0] == '%' && header[1] == 'P' && header[2] == 'D' && header[3] == 'F';
            return ext == ".pdf" && isPdf ? null : "Seuls les fichiers PDF sont acceptés.";
        }

        var isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = header[0] == 0x89 && header[1] == 'P' && header[2] == 'N' && header[3] == 'G';
        var isWebp = header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                     && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';

        var ok = ((ext == ".jpg" || ext == ".jpeg") && isJpeg)
                 || (ext == ".png" && isPng)
                 || (ext == ".webp" && isWebp);

        return ok ? null : "Seules les images JPG, PNG ou WEBP sont acceptées.";
    }

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        if (!Folders.Contains(folder))
            throw new ArgumentException("Dossier non autorisé.", nameof(folder));

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext == ".jpeg")
            ext = ".jpg";

        // Random name: never trust the uploaded file name.
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var dir = Path.Combine(_root, folder);
        Directory.CreateDirectory(dir);

        await using (var output = File.Create(Path.Combine(dir, fileName)))
        {
            await file.CopyToAsync(output);
        }

        return $"{folder}/{fileName}";
    }

    public string? GetPhysicalPath(string? storedPath)
    {
        if (!IsStoredFile(storedPath))
            return null;

        var parts = storedPath!.Split('/');
        var path = Path.Combine(_root, parts[0], parts[1]);

        if (!File.Exists(path))
        {
            var legacy = Path.Combine(_legacyRoot, parts[0], parts[1]);
            if (File.Exists(legacy))
                return legacy;
        }

        return path;
    }

    public void Delete(string? storedPath)
    {
        var path = GetPhysicalPath(storedPath);
        if (path != null && File.Exists(path))
            File.Delete(path);
    }

    /// <summary>
    /// True for paths created by SaveAsync ("cv/&lt;32 hex&gt;.pdf").
    /// Older text values in the database return false.
    /// </summary>
    public static bool IsStoredFile(string? storedPath)
    {
        if (string.IsNullOrEmpty(storedPath))
            return false;

        var match = StoredPathRegex().Match(storedPath);
        return match.Success && Folders.Contains(match.Groups[1].Value);
    }

    [GeneratedRegex(@"^([a-z]+)/[0-9a-f]{32}\.(pdf|jpg|png|webp)$")]
    private static partial Regex StoredPathRegex();
}
