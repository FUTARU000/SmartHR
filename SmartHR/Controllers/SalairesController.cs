
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class SalairesController : Controller
{
    private readonly ApplicationDbContext _context;

    public SalairesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SALAIRES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Salaires.ToListAsync());
    }

    // GET: SALAIRES/Details/5
    public async Task<IActionResult> Details(int? idsalaire)
    {
        if (idsalaire == null)
        {
            return NotFound();
        }

        var salaire = await _context.Salaires
            .FirstOrDefaultAsync(m => m.IdSalaire == idsalaire);
        if (salaire == null)
        {
            return NotFound();
        }

        return View(salaire);
    }

    // GET: SALAIRES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SALAIRES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdSalaire,Mois,Annee,SalaireBrut,SalaireNet,Retenues,DatePaiement,Commentaire,IdEmploye,Employe")] Salaire salaire)
    {
        if (ModelState.IsValid)
        {
            _context.Add(salaire);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(salaire);
    }

    // GET: SALAIRES/Edit/5
    public async Task<IActionResult> Edit(int? idsalaire)
    {
        if (idsalaire == null)
        {
            return NotFound();
        }

        var salaire = await _context.Salaires.FindAsync(idsalaire);
        if (salaire == null)
        {
            return NotFound();
        }
        return View(salaire);
    }

    // POST: SALAIRES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idsalaire, [Bind("IdSalaire,Mois,Annee,SalaireBrut,SalaireNet,Retenues,DatePaiement,Commentaire,IdEmploye,Employe")] Salaire salaire)
    {
        if (idsalaire != salaire.IdSalaire)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(salaire);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalaireExists(salaire.IdSalaire))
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
        return View(salaire);
    }

    // GET: SALAIRES/Delete/5
    public async Task<IActionResult> Delete(int? idsalaire)
    {
        if (idsalaire == null)
        {
            return NotFound();
        }

        var salaire = await _context.Salaires
            .FirstOrDefaultAsync(m => m.IdSalaire == idsalaire);
        if (salaire == null)
        {
            return NotFound();
        }

        return View(salaire);
    }

    // POST: SALAIRES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idsalaire)
    {
        var salaire = await _context.Salaires.FindAsync(idsalaire);
        if (salaire != null)
        {
            _context.Salaires.Remove(salaire);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SalaireExists(int? idsalaire)
    {
        return _context.Salaires.Any(e => e.IdSalaire == idsalaire);
    }
}
