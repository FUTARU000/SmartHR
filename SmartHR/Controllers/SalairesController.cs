
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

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
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salaire = await _context.Salaires
            .FirstOrDefaultAsync(m => m.IdSalaire == id);
        if (salaire == null)
        {
            return NotFound();
        }

        return View(salaire);
    }

    // GET: SALAIRES/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: SALAIRES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdSalaire,Mois,Annee,SalaireBrut,SalaireNet,Retenues,DatePaiement,Commentaire,IdEmploye")] Salaire salaire)
    {
        if (ModelState.IsValid)
        {
            _context.Add(salaire);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(salaire);
        return View(salaire);
    }

    // GET: SALAIRES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salaire = await _context.Salaires.FindAsync(id);
        if (salaire == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(salaire);
        return View(salaire);
    }

    // POST: SALAIRES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdSalaire,Mois,Annee,SalaireBrut,SalaireNet,Retenues,DatePaiement,Commentaire,IdEmploye")] Salaire salaire)
    {
        if (id != salaire.IdSalaire)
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
        await LoadLookupsAsync(salaire);
        return View(salaire);
    }

    // GET: SALAIRES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salaire = await _context.Salaires
            .FirstOrDefaultAsync(m => m.IdSalaire == id);
        if (salaire == null)
        {
            return NotFound();
        }

        return View(salaire);
    }

    // POST: SALAIRES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var salaire = await _context.Salaires.FindAsync(id);
        if (salaire != null)
        {
            _context.Salaires.Remove(salaire);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Salaire? salaire)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, salaire?.IdEmploye);
    }

    private bool SalaireExists(int? id)
    {
        return _context.Salaires.Any(e => e.IdSalaire == id);
    }
}
