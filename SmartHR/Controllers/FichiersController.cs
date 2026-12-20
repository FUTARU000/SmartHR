using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using SmartHR.Services;

namespace SmartHR.Controllers;

/// <summary>
/// Shows uploaded files (CVs, cover letters, justifications).
/// Protected by the login like every other page, so only signed-in
/// administrators can open them.
/// </summary>
public class FichiersController : Controller
{
    private readonly IFileStorageService _files;

    public FichiersController(IFileStorageService files)
    {
        _files = files;
    }

    // GET: /Fichiers/Voir?chemin=cv/3f2a...e1.pdf
    public IActionResult Voir(string chemin)
    {
        var path = _files.GetPhysicalPath(chemin);

        if (path == null || !System.IO.File.Exists(path))
            return NotFound();

        new FileExtensionContentTypeProvider().TryGetContentType(path, out var contentType);

        // Opens in the browser (PDF viewer / image) instead of downloading.
        return PhysicalFile(path, contentType ?? "application/octet-stream");
    }
}
