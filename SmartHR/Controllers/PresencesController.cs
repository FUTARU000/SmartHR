
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class PresencesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PresencesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PRESENCES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Presences.ToListAsync());
    }

    // GET: PRESENCES/Details/5
    public async Task<IActionResult> Details(int? idpresence)
    {
        if (idpresence == null)
        {
            return NotFound();
        }

        var presence = await _context.Presences
            .FirstOrDefaultAsync(m => m.IdPresence == idpresence);
        if (presence == null)
        {
            return NotFound();
        }

        return View(presence);
    }

    // GET: PRESENCES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRESENCES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPresence,DatePresence,HeureEntree,HeureSortie,NombreHeures,Commentaire,IdEmploye,IdStatut,Employe,Statut")] Presence presence)
    {
        if (ModelState.IsValid)
        {
            _context.Add(presence);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(presence);
    }

    // GET: PRESENCES/Edit/5
    public async Task<IActionResult> Edit(int? idpresence)
    {
        if (idpresence == null)
        {
            return NotFound();
        }

        var presence = await _context.Presences.FindAsync(idpresence);
        if (presence == null)
        {
            return NotFound();
        }
        return View(presence);
    }

    // POST: PRESENCES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idpresence, [Bind("IdPresence,DatePresence,HeureEntree,HeureSortie,NombreHeures,Commentaire,IdEmploye,IdStatut,Employe,Statut")] Presence presence)
    {
        if (idpresence != presence.IdPresence)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(presence);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PresenceExists(presence.IdPresence))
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
        return View(presence);
    }

    // GET: PRESENCES/Delete/5
    public async Task<IActionResult> Delete(int? idpresence)
    {
        if (idpresence == null)
        {
            return NotFound();
        }

        var presence = await _context.Presences
            .FirstOrDefaultAsync(m => m.IdPresence == idpresence);
        if (presence == null)
        {
            return NotFound();
        }

        return View(presence);
    }

    // POST: PRESENCES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idpresence)
    {
        var presence = await _context.Presences.FindAsync(idpresence);
        if (presence != null)
        {
            _context.Presences.Remove(presence);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PresenceExists(int? idpresence)
    {
        return _context.Presences.Any(e => e.IdPresence == idpresence);
    }
}
