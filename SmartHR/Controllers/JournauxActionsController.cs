
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class JournauxActionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public JournauxActionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: JOURNALACTIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.JournauxActions.ToListAsync());
    }

    // GET: JOURNALACTIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var journalaction = await _context.JournauxActions
            .FirstOrDefaultAsync(m => m.IdJournal == id);
        if (journalaction == null)
        {
            return NotFound();
        }

        return View(journalaction);
    }

    // GET: JOURNALACTIONS/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: JOURNALACTIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdJournal,ActionEffectuee,TableConcernee,IdEnregistrement,Description,DateAction,AdresseIP,IdAdministrateur")] JournalAction journalaction)
    {
        if (ModelState.IsValid)
        {
            _context.Add(journalaction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(journalaction);
        return View(journalaction);
    }

    // GET: JOURNALACTIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var journalaction = await _context.JournauxActions.FindAsync(id);
        if (journalaction == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(journalaction);
        return View(journalaction);
    }

    // POST: JOURNALACTIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdJournal,ActionEffectuee,TableConcernee,IdEnregistrement,Description,DateAction,AdresseIP,IdAdministrateur")] JournalAction journalaction)
    {
        if (id != journalaction.IdJournal)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(journalaction);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!JournalActionExists(journalaction.IdJournal))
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
        await LoadLookupsAsync(journalaction);
        return View(journalaction);
    }

    // GET: JOURNALACTIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var journalaction = await _context.JournauxActions
            .FirstOrDefaultAsync(m => m.IdJournal == id);
        if (journalaction == null)
        {
            return NotFound();
        }

        return View(journalaction);
    }

    // POST: JOURNALACTIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var journalaction = await _context.JournauxActions.FindAsync(id);
        if (journalaction != null)
        {
            _context.JournauxActions.Remove(journalaction);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(JournalAction? journalaction)
    {
        ViewData["IdAdministrateur"] = await LookupLists.AdministrateursAsync(_context, journalaction?.IdAdministrateur);
    }

    private bool JournalActionExists(int? id)
    {
        return _context.JournauxActions.Any(e => e.IdJournal == id);
    }
}
