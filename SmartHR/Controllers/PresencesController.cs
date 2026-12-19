
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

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
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var presence = await _context.Presences
            .FirstOrDefaultAsync(m => m.IdPresence == id);
        if (presence == null)
        {
            return NotFound();
        }

        return View(presence);
    }

    // GET: PRESENCES/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: PRESENCES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPresence,DatePresence,HeureEntree,HeureSortie,NombreHeures,Commentaire,IdEmploye,IdStatut")] Presence presence)
    {
        if (await _context.Presences.AnyAsync(p =>
                p.IdEmploye == presence.IdEmploye &&
                p.DatePresence == presence.DatePresence &&
                p.IdPresence != presence.IdPresence))
        {
            ModelState.AddModelError(nameof(Presence.DatePresence),
                "Cet employé a déjà une présence enregistrée pour cette date.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(presence);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(presence);
        return View(presence);
    }

    // GET: PRESENCES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var presence = await _context.Presences.FindAsync(id);
        if (presence == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(presence);
        return View(presence);
    }

    // POST: PRESENCES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdPresence,DatePresence,HeureEntree,HeureSortie,NombreHeures,Commentaire,IdEmploye,IdStatut")] Presence presence)
    {
        if (id != presence.IdPresence)
        {
            return NotFound();
        }

        if (await _context.Presences.AnyAsync(p =>
                p.IdEmploye == presence.IdEmploye &&
                p.DatePresence == presence.DatePresence &&
                p.IdPresence != presence.IdPresence))
        {
            ModelState.AddModelError(nameof(Presence.DatePresence),
                "Cet employé a déjà une présence enregistrée pour cette date.");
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
        await LoadLookupsAsync(presence);
        return View(presence);
    }

    // GET: PRESENCES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var presence = await _context.Presences
            .FirstOrDefaultAsync(m => m.IdPresence == id);
        if (presence == null)
        {
            return NotFound();
        }

        return View(presence);
    }

    // POST: PRESENCES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var presence = await _context.Presences.FindAsync(id);
        if (presence != null)
        {
            _context.Presences.Remove(presence);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Presence? presence)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, presence?.IdEmploye);
        ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Presence", presence?.IdStatut);
    }

    private bool PresenceExists(int? id)
    {
        return _context.Presences.Any(e => e.IdPresence == id);
    }
}
