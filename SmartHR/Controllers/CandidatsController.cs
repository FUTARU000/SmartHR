
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class CandidatsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CandidatsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CANDIDATS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Candidats.ToListAsync());
    }

    // GET: CANDIDATS/Details/5
    public async Task<IActionResult> Details(int? idcandidat)
    {
        if (idcandidat == null)
        {
            return NotFound();
        }

        var candidat = await _context.Candidats
            .FirstOrDefaultAsync(m => m.IdCandidat == idcandidat);
        if (candidat == null)
        {
            return NotFound();
        }

        return View(candidat);
    }

    // GET: CANDIDATS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CANDIDATS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdCandidat,Nom,Prenom,Email,Telephone,Adresse,NiveauEtude,AnneesExperience")] Candidat candidat)
    {
        if (ModelState.IsValid)
        {
            _context.Add(candidat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(candidat);
    }

    // GET: CANDIDATS/Edit/5
    public async Task<IActionResult> Edit(int? idcandidat)
    {
        if (idcandidat == null)
        {
            return NotFound();
        }

        var candidat = await _context.Candidats.FindAsync(idcandidat);
        if (candidat == null)
        {
            return NotFound();
        }
        return View(candidat);
    }

    // POST: CANDIDATS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idcandidat, [Bind("IdCandidat,Nom,Prenom,Email,Telephone,Adresse,NiveauEtude,AnneesExperience")] Candidat candidat)
    {
        if (idcandidat != candidat.IdCandidat)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(candidat);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CandidatExists(candidat.IdCandidat))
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
        return View(candidat);
    }

    // GET: CANDIDATS/Delete/5
    public async Task<IActionResult> Delete(int? idcandidat)
    {
        if (idcandidat == null)
        {
            return NotFound();
        }

        var candidat = await _context.Candidats
            .FirstOrDefaultAsync(m => m.IdCandidat == idcandidat);
        if (candidat == null)
        {
            return NotFound();
        }

        return View(candidat);
    }

    // POST: CANDIDATS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idcandidat)
    {
        var candidat = await _context.Candidats.FindAsync(idcandidat);
        if (candidat != null)
        {
            _context.Candidats.Remove(candidat);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CandidatExists(int? idcandidat)
    {
        return _context.Candidats.Any(e => e.IdCandidat == idcandidat);
    }
}
