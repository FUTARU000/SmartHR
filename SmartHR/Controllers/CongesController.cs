
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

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
    public async Task<IActionResult> Details(int? idconge)
    {
        if (idconge == null)
        {
            return NotFound();
        }

        var conge = await _context.Conges
            .FirstOrDefaultAsync(m => m.IdConge == idconge);
        if (conge == null)
        {
            return NotFound();
        }

        return View(conge);
    }

    // GET: CONGES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONGES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdConge,TypeConge,DateDebut,DateFin,Motif,DateDemande,IdEmploye,IdStatut,Employe,Statut")] Conge conge)
    {
        if (ModelState.IsValid)
        {
            _context.Add(conge);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(conge);
    }

    // GET: CONGES/Edit/5
    public async Task<IActionResult> Edit(int? idconge)
    {
        if (idconge == null)
        {
            return NotFound();
        }

        var conge = await _context.Conges.FindAsync(idconge);
        if (conge == null)
        {
            return NotFound();
        }
        return View(conge);
    }

    // POST: CONGES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idconge, [Bind("IdConge,TypeConge,DateDebut,DateFin,Motif,DateDemande,IdEmploye,IdStatut,Employe,Statut")] Conge conge)
    {
        if (idconge != conge.IdConge)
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
        return View(conge);
    }

    // GET: CONGES/Delete/5
    public async Task<IActionResult> Delete(int? idconge)
    {
        if (idconge == null)
        {
            return NotFound();
        }

        var conge = await _context.Conges
            .FirstOrDefaultAsync(m => m.IdConge == idconge);
        if (conge == null)
        {
            return NotFound();
        }

        return View(conge);
    }

    // POST: CONGES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idconge)
    {
        var conge = await _context.Conges.FindAsync(idconge);
        if (conge != null)
        {
            _context.Conges.Remove(conge);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CongeExists(int? idconge)
    {
        return _context.Conges.Any(e => e.IdConge == idconge);
    }
}
