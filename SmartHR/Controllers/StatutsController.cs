
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class StatutsController : Controller
{
    private readonly ApplicationDbContext _context;

    public StatutsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: STATUTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Statuts.ToListAsync());
    }

    // GET: STATUTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var statut = await _context.Statuts
            .FirstOrDefaultAsync(m => m.IdStatut == id);
        if (statut == null)
        {
            return NotFound();
        }

        return View(statut);
    }

    // GET: STATUTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: STATUTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdStatut,Libelle,Domaine,Description")] Statut statut)
    {
        if (await _context.Statuts.AnyAsync(x =>
                x.Libelle == statut.Libelle &&
                x.Domaine == statut.Domaine &&
                x.IdStatut != statut.IdStatut))
        {
            ModelState.AddModelError(nameof(Statut.Libelle),
                "Ce statut existe déjà pour ce domaine.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(statut);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(statut);
    }

    // GET: STATUTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var statut = await _context.Statuts.FindAsync(id);
        if (statut == null)
        {
            return NotFound();
        }
        return View(statut);
    }

    // POST: STATUTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdStatut,Libelle,Domaine,Description")] Statut statut)
    {
        if (id != statut.IdStatut)
        {
            return NotFound();
        }

        if (await _context.Statuts.AnyAsync(x =>
                x.Libelle == statut.Libelle &&
                x.Domaine == statut.Domaine &&
                x.IdStatut != statut.IdStatut))
        {
            ModelState.AddModelError(nameof(Statut.Libelle),
                "Ce statut existe déjà pour ce domaine.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(statut);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatutExists(statut.IdStatut))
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
        return View(statut);
    }

    // GET: STATUTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var statut = await _context.Statuts
            .FirstOrDefaultAsync(m => m.IdStatut == id);
        if (statut == null)
        {
            return NotFound();
        }

        return View(statut);
    }

    // POST: STATUTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var statut = await _context.Statuts.FindAsync(id);
        if (statut != null)
        {
            _context.Statuts.Remove(statut);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool StatutExists(int? id)
    {
        return _context.Statuts.Any(e => e.IdStatut == id);
    }
}
