
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class CandidaturesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CandidaturesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CANDIDATURES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Candidatures.ToListAsync());
    }

    // GET: CANDIDATURES/Details/5
    public async Task<IActionResult> Details(int? idcandidature)
    {
        if (idcandidature == null)
        {
            return NotFound();
        }

        var candidature = await _context.Candidatures
            .FirstOrDefaultAsync(m => m.IdCandidature == idcandidature);
        if (candidature == null)
        {
            return NotFound();
        }

        return View(candidature);
    }

    // GET: CANDIDATURES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CANDIDATURES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdCandidature,DateCandidature,CheminCV,LettreMotivation,Commentaire,IdCandidat,IdOffre,IdStatut,Candidat,OffreEmploi,Statut")] Candidature candidature)
    {
        if (ModelState.IsValid)
        {
            _context.Add(candidature);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(candidature);
    }

    // GET: CANDIDATURES/Edit/5
    public async Task<IActionResult> Edit(int? idcandidature)
    {
        if (idcandidature == null)
        {
            return NotFound();
        }

        var candidature = await _context.Candidatures.FindAsync(idcandidature);
        if (candidature == null)
        {
            return NotFound();
        }
        return View(candidature);
    }

    // POST: CANDIDATURES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idcandidature, [Bind("IdCandidature,DateCandidature,CheminCV,LettreMotivation,Commentaire,IdCandidat,IdOffre,IdStatut,Candidat,OffreEmploi,Statut")] Candidature candidature)
    {
        if (idcandidature != candidature.IdCandidature)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(candidature);
                await _context.SaveChangesAsync();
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
        return View(candidature);
    }

    // GET: CANDIDATURES/Delete/5
    public async Task<IActionResult> Delete(int? idcandidature)
    {
        if (idcandidature == null)
        {
            return NotFound();
        }

        var candidature = await _context.Candidatures
            .FirstOrDefaultAsync(m => m.IdCandidature == idcandidature);
        if (candidature == null)
        {
            return NotFound();
        }

        return View(candidature);
    }

    // POST: CANDIDATURES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idcandidature)
    {
        var candidature = await _context.Candidatures.FindAsync(idcandidature);
        if (candidature != null)
        {
            _context.Candidatures.Remove(candidature);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CandidatureExists(int? idcandidature)
    {
        return _context.Candidatures.Any(e => e.IdCandidature == idcandidature);
    }
}
