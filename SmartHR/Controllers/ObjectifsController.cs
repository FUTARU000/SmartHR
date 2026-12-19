
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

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
        return View(await _context.Objectifs.ToListAsync());
    }

    // GET: OBJECTIFS/Details/5
    public async Task<IActionResult> Details(int? idobjectif)
    {
        if (idobjectif == null)
        {
            return NotFound();
        }

        var objectif = await _context.Objectifs
            .FirstOrDefaultAsync(m => m.IdObjectif == idobjectif);
        if (objectif == null)
        {
            return NotFound();
        }

        return View(objectif);
    }

    // GET: OBJECTIFS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: OBJECTIFS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdObjectif,Titre,Description,DateDebut,DateFin,PourcentageProgression,IdEmploye,IdStatut,Employe,Statut")] Objectif objectif)
    {
        if (ModelState.IsValid)
        {
            _context.Add(objectif);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(objectif);
    }

    // GET: OBJECTIFS/Edit/5
    public async Task<IActionResult> Edit(int? idobjectif)
    {
        if (idobjectif == null)
        {
            return NotFound();
        }

        var objectif = await _context.Objectifs.FindAsync(idobjectif);
        if (objectif == null)
        {
            return NotFound();
        }
        return View(objectif);
    }

    // POST: OBJECTIFS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idobjectif, [Bind("IdObjectif,Titre,Description,DateDebut,DateFin,PourcentageProgression,IdEmploye,IdStatut,Employe,Statut")] Objectif objectif)
    {
        if (idobjectif != objectif.IdObjectif)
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
        return View(objectif);
    }

    // GET: OBJECTIFS/Delete/5
    public async Task<IActionResult> Delete(int? idobjectif)
    {
        if (idobjectif == null)
        {
            return NotFound();
        }

        var objectif = await _context.Objectifs
            .FirstOrDefaultAsync(m => m.IdObjectif == idobjectif);
        if (objectif == null)
        {
            return NotFound();
        }

        return View(objectif);
    }

    // POST: OBJECTIFS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idobjectif)
    {
        var objectif = await _context.Objectifs.FindAsync(idobjectif);
        if (objectif != null)
        {
            _context.Objectifs.Remove(objectif);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ObjectifExists(int? idobjectif)
    {
        return _context.Objectifs.Any(e => e.IdObjectif == idobjectif);
    }
}
