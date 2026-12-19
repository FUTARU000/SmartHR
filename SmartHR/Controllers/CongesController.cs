
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class CongesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CongesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CONGES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Conges.ToListAsync());
    }

    // GET: CONGES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var conge = await _context.Conges
            .FirstOrDefaultAsync(m => m.IdConge == id);
        if (conge == null)
        {
            return NotFound();
        }

        return View(conge);
    }

    // GET: CONGES/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: CONGES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdConge,TypeConge,DateDebut,DateFin,Motif,DateDemande,IdEmploye,IdStatut")] Conge conge)
    {
        if (ModelState.IsValid)
        {
            _context.Add(conge);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(conge);
        return View(conge);
    }

    // GET: CONGES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var conge = await _context.Conges.FindAsync(id);
        if (conge == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(conge);
        return View(conge);
    }

    // POST: CONGES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdConge,TypeConge,DateDebut,DateFin,Motif,DateDemande,IdEmploye,IdStatut")] Conge conge)
    {
        if (id != conge.IdConge)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(conge);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CongeExists(conge.IdConge))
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
        await LoadLookupsAsync(conge);
        return View(conge);
    }

    // GET: CONGES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var conge = await _context.Conges
            .FirstOrDefaultAsync(m => m.IdConge == id);
        if (conge == null)
        {
            return NotFound();
        }

        return View(conge);
    }

    // POST: CONGES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var conge = await _context.Conges.FindAsync(id);
        if (conge != null)
        {
            _context.Conges.Remove(conge);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Conge? conge)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, conge?.IdEmploye);
        ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Conge", conge?.IdStatut);
    }

    private bool CongeExists(int? id)
    {
        return _context.Conges.Any(e => e.IdConge == id);
    }
}
