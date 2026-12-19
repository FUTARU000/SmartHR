
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class ContratsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContratsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CONTRATS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Contrats.ToListAsync());
    }

    // GET: CONTRATS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contrat = await _context.Contrats
            .FirstOrDefaultAsync(m => m.IdContrat == id);
        if (contrat == null)
        {
            return NotFound();
        }

        return View(contrat);
    }

    // GET: CONTRATS/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: CONTRATS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdContrat,TypeContrat,DateDebut,DateFin,SalaireBase,Description,IdEmploye,IdStatut")] Contrat contrat)
    {
        if (ModelState.IsValid)
        {
            _context.Add(contrat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(contrat);
        return View(contrat);
    }

    // GET: CONTRATS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contrat = await _context.Contrats.FindAsync(id);
        if (contrat == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(contrat);
        return View(contrat);
    }

    // POST: CONTRATS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdContrat,TypeContrat,DateDebut,DateFin,SalaireBase,Description,IdEmploye,IdStatut")] Contrat contrat)
    {
        if (id != contrat.IdContrat)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(contrat);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContratExists(contrat.IdContrat))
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
        await LoadLookupsAsync(contrat);
        return View(contrat);
    }

    // GET: CONTRATS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contrat = await _context.Contrats
            .FirstOrDefaultAsync(m => m.IdContrat == id);
        if (contrat == null)
        {
            return NotFound();
        }

        return View(contrat);
    }

    // POST: CONTRATS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var contrat = await _context.Contrats.FindAsync(id);
        if (contrat != null)
        {
            _context.Contrats.Remove(contrat);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Contrat? contrat)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, contrat?.IdEmploye);
        ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Contrat", contrat?.IdStatut);
    }

    private bool ContratExists(int? id)
    {
        return _context.Contrats.Any(e => e.IdContrat == id);
    }
}
