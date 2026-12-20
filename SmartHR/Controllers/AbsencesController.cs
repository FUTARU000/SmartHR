
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;
using SmartHR.Services;

public class AbsencesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _files;

    public AbsencesController(ApplicationDbContext context, IFileStorageService files)
    {
        _context = context;
        _files = files;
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
    public async Task<IActionResult> Create(
        [Bind("IdAbsence,DateDebut,DateFin,TypeAbsence,Motif,IdEmploye")] Absence absence,
        IFormFile? justificatifFichier)
    {
        ValidateJustificatif(justificatifFichier);

        if (ModelState.IsValid)
        {
            if (justificatifFichier != null)
                absence.Justificatif = await _files.SaveAsync(justificatifFichier, "absences");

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
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("IdAbsence,DateDebut,DateFin,TypeAbsence,Motif,IdEmploye")] Absence absence,
        IFormFile? justificatifFichier)
    {
        if (id != absence.IdAbsence)
        {
            return NotFound();
        }

        // Keep the current picture unless a new one is uploaded.
        var ancienJustificatif = await _context.Absences.AsNoTracking()
            .Where(a => a.IdAbsence == absence.IdAbsence)
            .Select(a => a.Justificatif)
            .FirstOrDefaultAsync();
        absence.Justificatif = ancienJustificatif;

        ValidateJustificatif(justificatifFichier);

        if (ModelState.IsValid)
        {
            if (justificatifFichier != null)
                absence.Justificatif = await _files.SaveAsync(justificatifFichier, "absences");

            try
            {
                _context.Update(absence);
                await _context.SaveChangesAsync();

                if (justificatifFichier != null)
                    _files.Delete(ancienJustificatif);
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
        _files.Delete(absence?.Justificatif);
        return RedirectToAction(nameof(Index));
    }

    private void ValidateJustificatif(IFormFile? file)
    {
        if (file == null)
            return;

        var error = _files.Validate(file, UploadKind.Image);
        if (error != null)
            ModelState.AddModelError(nameof(Absence.Justificatif), error);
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
