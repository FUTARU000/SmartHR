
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
    public async Task<IActionResult> Details(int? idstatut)
    {
        if (idstatut == null)
        {
            return NotFound();
        }

        var statut = await _context.Statuts
            .FirstOrDefaultAsync(m => m.IdStatut == idstatut);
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
        if (ModelState.IsValid)
        {
            _context.Add(statut);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(statut);
    }

    // GET: STATUTS/Edit/5
    public async Task<IActionResult> Edit(int? idstatut)
    {
        if (idstatut == null)
        {
            return NotFound();
        }

        var statut = await _context.Statuts.FindAsync(idstatut);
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
    public async Task<IActionResult> Edit(int? idstatut, [Bind("IdStatut,Libelle,Domaine,Description")] Statut statut)
    {
        if (idstatut != statut.IdStatut)
        {
            return NotFound();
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
    public async Task<IActionResult> Delete(int? idstatut)
    {
        if (idstatut == null)
        {
            return NotFound();
        }

        var statut = await _context.Statuts
            .FirstOrDefaultAsync(m => m.IdStatut == idstatut);
        if (statut == null)
        {
            return NotFound();
        }

        return View(statut);
    }

    // POST: STATUTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idstatut)
    {
        var statut = await _context.Statuts.FindAsync(idstatut);
        if (statut != null)
        {
            _context.Statuts.Remove(statut);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool StatutExists(int? idstatut)
    {
        return _context.Statuts.Any(e => e.IdStatut == idstatut);
    }
}
