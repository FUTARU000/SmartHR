using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Services;

/// <summary>
/// Business Intelligence: indicators are calculated live from the database
/// (HrStatsService). "Enregistrer un instantané" saves today's numbers in the
/// DashboardBI table so they can be compared over time. No manual entry.
/// </summary>
public class DashboardsBIController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IHrStatsService _stats;

    public DashboardsBIController(ApplicationDbContext context, IHrStatsService stats)
    {
        _context = context;
        _stats = stats;
    }

    // GET: DashboardsBI
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Instantanes"] = await _context.DashboardsBI
            .AsNoTracking()
            .OrderByDescending(d => d.DateCalcul)
            .Take(24)
            .ToListAsync(cancellationToken);

        return View(await _stats.CalculerAsync(cancellationToken));
    }

    // POST: DashboardsBI/Instantane
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Instantane(string? commentaire, CancellationToken cancellationToken)
    {
        var s = await _stats.CalculerAsync(cancellationToken);

        _context.DashboardsBI.Add(new DashboardBI
        {
            DateCalcul = s.CalculeLe,
            NombreEmployes = s.NombreEmployes,
            NombreDepartements = s.NombreDepartements,
            NombreCandidatures = s.NombreCandidatures,
            NombreRecrutements = s.NombreRecrutements,
            NombreAbsences = s.NombreAbsences,
            NombreConges = s.NombreConges,
            TauxAbsence = s.TauxAbsence,
            SalaireMoyen = s.SalaireMoyen,
            Commentaire = string.IsNullOrWhiteSpace(commentaire) ? null : commentaire.Trim()[..Math.Min(commentaire.Trim().Length, 1000)]
        });
        await _context.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = "Instantané enregistré.";
        return RedirectToAction(nameof(Index));
    }

    // GET: DashboardsBI/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dashboardbi = await _context.DashboardsBI.FirstOrDefaultAsync(m => m.IdDashboard == id);
        if (dashboardbi == null)
        {
            return NotFound();
        }

        return View(dashboardbi);
    }

    // Old links to Create go to the live page.
    public IActionResult Create() => RedirectToAction(nameof(Index));

    // GET: DashboardsBI/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dashboardbi = await _context.DashboardsBI.FirstOrDefaultAsync(m => m.IdDashboard == id);
        if (dashboardbi == null)
        {
            return NotFound();
        }

        return View(dashboardbi);
    }

    // POST: DashboardsBI/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var dashboardbi = await _context.DashboardsBI.FindAsync(id);
        if (dashboardbi != null)
        {
            _context.DashboardsBI.Remove(dashboardbi);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
