using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

/// <summary>
/// CV analyses are produced by the AI (CvImportController) and checked by the
/// recruiter, so this module is read-only: list, details and delete.
/// </summary>
public class AnalysesCVController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnalysesCVController(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<AnalyseCV> WithCandidature() =>
        _context.AnalysesCV
            .AsNoTracking()
            .Include(a => a.Candidature!).ThenInclude(c => c.Candidat)
            .Include(a => a.Candidature!).ThenInclude(c => c.OffreEmploi);

    // GET: AnalysesCV
    public async Task<IActionResult> Index()
    {
        var analyses = await WithCandidature()
            .OrderByDescending(a => a.DateAnalyse)
            .ToListAsync();

        return View(analyses);
    }

    // GET: AnalysesCV/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var analysecv = await WithCandidature().FirstOrDefaultAsync(m => m.IdAnalyseCV == id);
        if (analysecv == null)
        {
            return NotFound();
        }

        return View(analysecv);
    }

    // GET: AnalysesCV/Create -> the AI import page
    public IActionResult Create()
    {
        return RedirectToAction("Index", "CvImport");
    }

    // GET: AnalysesCV/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var analysecv = await WithCandidature().FirstOrDefaultAsync(m => m.IdAnalyseCV == id);
        if (analysecv == null)
        {
            return NotFound();
        }

        return View(analysecv);
    }

    // POST: AnalysesCV/Delete/5
    // Deletes the analysis only; the candidature and the CV stay.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var analysecv = await _context.AnalysesCV.FindAsync(id);
        if (analysecv != null)
        {
            _context.AnalysesCV.Remove(analysecv);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
