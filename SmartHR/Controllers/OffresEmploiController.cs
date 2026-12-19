
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class OffresEmploiController : Controller
{
    private readonly ApplicationDbContext _context;

    public OffresEmploiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: OFFREEMPLOIS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.OffresEmploi.ToListAsync());
    }

    // GET: OFFREEMPLOIS/Details/5
    public async Task<IActionResult> Details(int? idoffre)
    {
        if (idoffre == null)
        {
            return NotFound();
        }

        var offreemploi = await _context.OffresEmploi
            .FirstOrDefaultAsync(m => m.IdOffre == idoffre);
        if (offreemploi == null)
        {
            return NotFound();
        }

        return View(offreemploi);
    }

    // GET: OFFREEMPLOIS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: OFFREEMPLOIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdOffre,Titre,Description,CompetencesRequises,NiveauExperience,TypeContrat,DatePublication,DateLimite,IdDepartement,IdStatut,Departement,Statut")] OffreEmploi offreemploi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(offreemploi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(offreemploi);
    }

    // GET: OFFREEMPLOIS/Edit/5
    public async Task<IActionResult> Edit(int? idoffre)
    {
        if (idoffre == null)
        {
            return NotFound();
        }

        var offreemploi = await _context.OffresEmploi.FindAsync(idoffre);
        if (offreemploi == null)
        {
            return NotFound();
        }
        return View(offreemploi);
    }

    // POST: OFFREEMPLOIS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idoffre, [Bind("IdOffre,Titre,Description,CompetencesRequises,NiveauExperience,TypeContrat,DatePublication,DateLimite,IdDepartement,IdStatut,Departement,Statut")] OffreEmploi offreemploi)
    {
        if (idoffre != offreemploi.IdOffre)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(offreemploi);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OffreEmploiExists(offreemploi.IdOffre))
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
        return View(offreemploi);
    }

    // GET: OFFREEMPLOIS/Delete/5
    public async Task<IActionResult> Delete(int? idoffre)
    {
        if (idoffre == null)
        {
            return NotFound();
        }

        var offreemploi = await _context.OffresEmploi
            .FirstOrDefaultAsync(m => m.IdOffre == idoffre);
        if (offreemploi == null)
        {
            return NotFound();
        }

        return View(offreemploi);
    }

    // POST: OFFREEMPLOIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idoffre)
    {
        var offreemploi = await _context.OffresEmploi.FindAsync(idoffre);
        if (offreemploi != null)
        {
            _context.OffresEmploi.Remove(offreemploi);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OffreEmploiExists(int? idoffre)
    {
        return _context.OffresEmploi.Any(e => e.IdOffre == idoffre);
    }
}
