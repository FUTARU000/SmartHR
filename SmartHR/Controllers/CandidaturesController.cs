
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;
using SmartHR.Services;

public class CandidaturesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _files;

    public CandidaturesController(ApplicationDbContext context, IFileStorageService files)
    {
        _context = context;
        _files = files;
    }

    // GET: CANDIDATURES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Candidatures.ToListAsync());
    }

    // GET: CANDIDATURES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var candidature = await _context.Candidatures
            .FirstOrDefaultAsync(m => m.IdCandidature == id);
        if (candidature == null)
        {
            return NotFound();
        }

        return View(candidature);
    }

    // GET: CANDIDATURES/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: CANDIDATURES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdCandidature,DateCandidature,Commentaire,IdCandidat,IdOffre,IdStatut")] Candidature candidature,
        IFormFile? cvFichier,
        IFormFile? lettreFichier)
    {
        // The CV path is filled from the uploaded file, not typed in the form.
        ModelState.Remove(nameof(Candidature.CheminCV));

        if (cvFichier == null)
            ModelState.AddModelError(nameof(Candidature.CheminCV), "Le CV (PDF) est obligatoire.");

        ValidatePdfs(cvFichier, lettreFichier);

        if (ModelState.IsValid)
        {
            candidature.CheminCV = await _files.SaveAsync(cvFichier!, "cv");

            if (lettreFichier != null)
                candidature.LettreMotivation = await _files.SaveAsync(lettreFichier, "lettres");

            _context.Add(candidature);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(candidature);
        return View(candidature);
    }

    // GET: CANDIDATURES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var candidature = await _context.Candidatures.FindAsync(id);
        if (candidature == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(candidature);
        return View(candidature);
    }

    // POST: CANDIDATURES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("IdCandidature,DateCandidature,Commentaire,IdCandidat,IdOffre,IdStatut")] Candidature candidature,
        IFormFile? cvFichier,
        IFormFile? lettreFichier)
    {
        if (id != candidature.IdCandidature)
        {
            return NotFound();
        }

        // Keep the current files unless new ones are uploaded.
        var anciens = await _context.Candidatures.AsNoTracking()
            .Where(c => c.IdCandidature == candidature.IdCandidature)
            .Select(c => new { c.CheminCV, c.LettreMotivation })
            .FirstOrDefaultAsync();

        if (anciens == null)
        {
            return NotFound();
        }

        candidature.CheminCV = anciens.CheminCV;
        candidature.LettreMotivation = anciens.LettreMotivation;
        ModelState.Remove(nameof(Candidature.CheminCV));

        ValidatePdfs(cvFichier, lettreFichier);

        if (ModelState.IsValid)
        {
            if (cvFichier != null)
                candidature.CheminCV = await _files.SaveAsync(cvFichier, "cv");

            if (lettreFichier != null)
                candidature.LettreMotivation = await _files.SaveAsync(lettreFichier, "lettres");

            try
            {
                _context.Update(candidature);
                await _context.SaveChangesAsync();

                if (cvFichier != null)
                    _files.Delete(anciens.CheminCV);
                if (lettreFichier != null)
                    _files.Delete(anciens.LettreMotivation);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CandidatureExists(candidature.IdCandidature))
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
        await LoadLookupsAsync(candidature);
        return View(candidature);
    }

    // GET: CANDIDATURES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var candidature = await _context.Candidatures
            .FirstOrDefaultAsync(m => m.IdCandidature == id);
        if (candidature == null)
        {
            return NotFound();
        }

        return View(candidature);
    }

    // POST: CANDIDATURES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var candidature = await _context.Candidatures.FindAsync(id);
        if (candidature != null)
        {
            // The AI analyses belong to this candidature: delete them with it.
            _context.AnalysesCV.RemoveRange(_context.AnalysesCV.Where(a => a.IdCandidature == candidature.IdCandidature));
            _context.Candidatures.Remove(candidature);
        }

        await _context.SaveChangesAsync();
        _files.Delete(candidature?.CheminCV);
        _files.Delete(candidature?.LettreMotivation);
        return RedirectToAction(nameof(Index));
    }

    private void ValidatePdfs(IFormFile? cv, IFormFile? lettre)
    {
        if (cv != null && _files.Validate(cv, UploadKind.Pdf) is string cvError)
            ModelState.AddModelError(nameof(Candidature.CheminCV), cvError);

        if (lettre != null && _files.Validate(lettre, UploadKind.Pdf) is string lettreError)
            ModelState.AddModelError(nameof(Candidature.LettreMotivation), lettreError);
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Candidature? candidature)
    {
        ViewData["IdCandidat"] = await LookupLists.CandidatsAsync(_context, candidature?.IdCandidat);
        ViewData["IdOffre"] = await LookupLists.OffresEmploiAsync(_context, candidature?.IdOffre);
        ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Candidature", candidature?.IdStatut);
    }

    private bool CandidatureExists(int? id)
    {
        return _context.Candidatures.Any(e => e.IdCandidature == id);
    }
}
