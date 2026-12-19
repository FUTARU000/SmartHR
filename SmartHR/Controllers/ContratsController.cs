
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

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
    public async Task<IActionResult> Details(int? idcontrat)
    {
        if (idcontrat == null)
        {
            return NotFound();
        }

        var contrat = await _context.Contrats
            .FirstOrDefaultAsync(m => m.IdContrat == idcontrat);
        if (contrat == null)
        {
            return NotFound();
        }

        return View(contrat);
    }

    // GET: CONTRATS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONTRATS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdContrat,TypeContrat,DateDebut,DateFin,SalaireBase,Description,IdEmploye,IdStatut,Employe,Statut")] Contrat contrat)
    {
        if (ModelState.IsValid)
        {
            _context.Add(contrat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(contrat);
    }

    // GET: CONTRATS/Edit/5
    public async Task<IActionResult> Edit(int? idcontrat)
    {
        if (idcontrat == null)
        {
            return NotFound();
        }

        var contrat = await _context.Contrats.FindAsync(idcontrat);
        if (contrat == null)
        {
            return NotFound();
        }
        return View(contrat);
    }

    // POST: CONTRATS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idcontrat, [Bind("IdContrat,TypeContrat,DateDebut,DateFin,SalaireBase,Description,IdEmploye,IdStatut,Employe,Statut")] Contrat contrat)
    {
        if (idcontrat != contrat.IdContrat)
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
        return View(contrat);
    }

    // GET: CONTRATS/Delete/5
    public async Task<IActionResult> Delete(int? idcontrat)
    {
        if (idcontrat == null)
        {
            return NotFound();
        }

        var contrat = await _context.Contrats
            .FirstOrDefaultAsync(m => m.IdContrat == idcontrat);
        if (contrat == null)
        {
            return NotFound();
        }

        return View(contrat);
    }

    // POST: CONTRATS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idcontrat)
    {
        var contrat = await _context.Contrats.FindAsync(idcontrat);
        if (contrat != null)
        {
            _context.Contrats.Remove(contrat);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ContratExists(int? idcontrat)
    {
        return _context.Contrats.Any(e => e.IdContrat == idcontrat);
    }
}
