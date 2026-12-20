
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class ObjectifsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ObjectifsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: OBJECTIFS
    public async Task<IActionResult> Index()    
    {
        var objectifs = await _context.Objectifs
            .AsNoTracking()
            .Include(o => o.Employe)
            .Include(o => o.Statut)
            .OrderBy(o => o.DateFin)
            .ToListAsync();

        return View(objectifs);
    }

    // GET: OBJECTIFS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var objectif = await _context.Objectifs
            .AsNoTracking()
            .Include(o => o.Employe)
            .Include(o => o.Statut)
            .FirstOrDefaultAsync(m => m.IdObjectif == id);
        if (objectif == null)
        {
            return NotFound();
        }

        return View(objectif);
    }

    // GET: OBJECTIFS/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: OBJECTIFS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdObjectif,Titre,Description,DateDebut,DateFin,PourcentageProgression,IdEmploye,IdStatut")] Objectif objectif)
    {
        if (ModelState.IsValid)
        {
            _context.Add(objectif);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(objectif);
        return View(objectif);
    }

    // GET: OBJECTIFS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var objectif = await _context.Objectifs.FindAsync(id);
        if (objectif == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(objectif);
        return View(objectif);
    }

    // POST: OBJECTIFS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdObjectif,Titre,Description,DateDebut,DateFin,PourcentageProgression,IdEmploye,IdStatut")] Objectif objectif)
    {
        if (id != objectif.IdObjectif)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(objectif);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ObjectifExists(objectif.IdObjectif))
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
        await LoadLookupsAsync(objectif);
        return View(objectif);
    }

    // GET: OBJECTIFS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var objectif = await _context.Objectifs
            .AsNoTracking()
            .Include(o => o.Employe)
            .Include(o => o.Statut)
            .FirstOrDefaultAsync(m => m.IdObjectif == id);
        if (objectif == null)
        {
            return NotFound();
        }

        return View(objectif);
    }

    // POST: OBJECTIFS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var objectif = await _context.Objectifs.FindAsync(id);
        if (objectif != null)
        {
            _context.Objectifs.Remove(objectif);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Objectif? objectif)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, objectif?.IdEmploye);
        ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Objectif", objectif?.IdStatut);
    }

    private bool ObjectifExists(int? id)
    {
        return _context.Objectifs.Any(e => e.IdObjectif == id);
    }
}
