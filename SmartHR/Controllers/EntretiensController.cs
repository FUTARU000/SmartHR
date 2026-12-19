
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class EntretiensController : Controller
{
    private readonly ApplicationDbContext _context;

    public EntretiensController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ENTRETIENS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Entretiens.ToListAsync());
    }

    // GET: ENTRETIENS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var entretien = await _context.Entretiens
            .FirstOrDefaultAsync(m => m.IdEntretien == id);
        if (entretien == null)
        {
            return NotFound();
        }

        return View(entretien);
    }

    // GET: ENTRETIENS/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: ENTRETIENS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdEntretien,DateEntretien,TypeEntretien,Lieu,Evaluation,Resultat,IdCandidature")] Entretien entretien)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entretien);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(entretien);
        return View(entretien);
    }

    // GET: ENTRETIENS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var entretien = await _context.Entretiens.FindAsync(id);
        if (entretien == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(entretien);
        return View(entretien);
    }

    // POST: ENTRETIENS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdEntretien,DateEntretien,TypeEntretien,Lieu,Evaluation,Resultat,IdCandidature")] Entretien entretien)
    {
        if (id != entretien.IdEntretien)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(entretien);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EntretienExists(entretien.IdEntretien))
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
        await LoadLookupsAsync(entretien);
        return View(entretien);
    }

    // GET: ENTRETIENS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var entretien = await _context.Entretiens
            .FirstOrDefaultAsync(m => m.IdEntretien == id);
        if (entretien == null)
        {
            return NotFound();
        }

        return View(entretien);
    }

    // POST: ENTRETIENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var entretien = await _context.Entretiens.FindAsync(id);
        if (entretien != null)
        {
            _context.Entretiens.Remove(entretien);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Entretien? entretien)
    {
        ViewData["IdCandidature"] = await LookupLists.CandidaturesAsync(_context, entretien?.IdCandidature);
    }

    private bool EntretienExists(int? id)
    {
        return _context.Entretiens.Any(e => e.IdEntretien == id);
    }
}
