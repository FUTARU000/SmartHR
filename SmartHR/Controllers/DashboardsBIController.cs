
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class DashboardsBIController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardsBIController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DASHBOARDBIS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DashboardsBI.ToListAsync());
    }

    // GET: DASHBOARDBIS/Details/5
    public async Task<IActionResult> Details(int? iddashboard)
    {
        if (iddashboard == null)
        {
            return NotFound();
        }

        var dashboardbi = await _context.DashboardsBI
            .FirstOrDefaultAsync(m => m.IdDashboard == iddashboard);
        if (dashboardbi == null)
        {
            return NotFound();
        }

        return View(dashboardbi);
    }

    // GET: DASHBOARDBIS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DASHBOARDBIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdDashboard,DateCalcul,NombreEmployes,NombreDepartements,NombreCandidatures,NombreRecrutements,NombreAbsences,NombreConges,TauxAbsence,SalaireMoyen,Commentaire")] DashboardBI dashboardbi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dashboardbi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dashboardbi);
    }

    // GET: DASHBOARDBIS/Edit/5
    public async Task<IActionResult> Edit(int? iddashboard)
    {
        if (iddashboard == null)
        {
            return NotFound();
        }

        var dashboardbi = await _context.DashboardsBI.FindAsync(iddashboard);
        if (dashboardbi == null)
        {
            return NotFound();
        }
        return View(dashboardbi);
    }

    // POST: DASHBOARDBIS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? iddashboard, [Bind("IdDashboard,DateCalcul,NombreEmployes,NombreDepartements,NombreCandidatures,NombreRecrutements,NombreAbsences,NombreConges,TauxAbsence,SalaireMoyen,Commentaire")] DashboardBI dashboardbi)
    {
        if (iddashboard != dashboardbi.IdDashboard)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(dashboardbi);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DashboardBIExists(dashboardbi.IdDashboard))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(dashboardbi);
    }

    // GET: DASHBOARDBIS/Delete/5
    public async Task<IActionResult> Delete(int? iddashboard)
    {
        if (iddashboard == null)
        {
            return NotFound();
        }

        var dashboardbi = await _context.DashboardsBI
            .FirstOrDefaultAsync(m => m.IdDashboard == iddashboard);
        if (dashboardbi == null)
        {
            return NotFound();
        }

        return View(dashboardbi);
    }

    // POST: DASHBOARDBIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? iddashboard)
    {
        var dashboardbi = await _context.DashboardsBI.FindAsync(iddashboard);
        if (dashboardbi != null)
        {
            _context.DashboardsBI.Remove(dashboardbi);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DashboardBIExists(int? iddashboard)
    {
        return _context.DashboardsBI.Any(e => e.IdDashboard == iddashboard);
    }
}
