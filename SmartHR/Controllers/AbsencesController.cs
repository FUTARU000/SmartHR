
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class AbsencesController : Controller
{
    private readonly ApplicationDbContext _context;

    public AbsencesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ABSENCES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Absences.ToListAsync());
    }

    // GET: ABSENCES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var absence = await _context.Absences
            .FirstOrDefaultAsync(m => m.IdAbsence == id);
        if (absence == null)
        {
            return NotFound();
        }

        return View(absence);
    }

    // GET: ABSENCES/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: ABSENCES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdAbsence,DateDebut,DateFin,TypeAbsence,Motif,Justificatif,IdEmploye")] Absence absence)
    {
        if (ModelState.IsValid)
        {
            _context.Add(absence);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(absence);
        return View(absence);
    }

    // GET: ABSENCES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var absence = await _context.Absences.FindAsync(id);
        if (absence == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(absence);
        return View(absence);
    }

    // POST: ABSENCES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdAbsence,DateDebut,DateFin,TypeAbsence,Motif,Justificatif,IdEmploye")] Absence absence)
    {
        if (id != absence.IdAbsence)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(absence);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AbsenceExists(absence.IdAbsence))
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
        await LoadLookupsAsync(absence);
        return View(absence);
    }

    // GET: ABSENCES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var absence = await _context.Absences
            .FirstOrDefaultAsync(m => m.IdAbsence == id);
        if (absence == null)
        {
            return NotFound();
        }

        return View(absence);
    }

    // POST: ABSENCES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var absence = await _context.Absences.FindAsync(id);
        if (absence != null)
        {
            _context.Absences.Remove(absence);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Absence? absence)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, absence?.IdEmploye);
    }

    private bool AbsenceExists(int? id)
    {
        return _context.Absences.Any(e => e.IdAbsence == id);
    }
}
