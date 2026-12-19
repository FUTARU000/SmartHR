
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class AdministrateursController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdministrateursController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ADMINISTRATEURS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Administrateurs.ToListAsync());
    }

    // GET: ADMINISTRATEURS/Details/5
    public async Task<IActionResult> Details(int? idadministrateur)
    {
        if (idadministrateur == null)
        {
            return NotFound();
        }

        var administrateur = await _context.Administrateurs
            .FirstOrDefaultAsync(m => m.IdAdministrateur == idadministrateur);
        if (administrateur == null)
        {
            return NotFound();
        }

        return View(administrateur);
    }

    // GET: ADMINISTRATEURS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ADMINISTRATEURS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdAdministrateur,Nom,Prenom,Email,MotDePasseHash,DateCreation,DerniereConnexion,EstActif,JournauxActions")] Administrateur administrateur)
    {
        if (ModelState.IsValid)
        {
            _context.Add(administrateur);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(administrateur);
    }

    // GET: ADMINISTRATEURS/Edit/5
    public async Task<IActionResult> Edit(int? idadministrateur)
    {
        if (idadministrateur == null)
        {
            return NotFound();
        }

        var administrateur = await _context.Administrateurs.FindAsync(idadministrateur);
        if (administrateur == null)
        {
            return NotFound();
        }
        return View(administrateur);
    }

    // POST: ADMINISTRATEURS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idadministrateur, [Bind("IdAdministrateur,Nom,Prenom,Email,MotDePasseHash,DateCreation,DerniereConnexion,EstActif,JournauxActions")] Administrateur administrateur)
    {
        if (idadministrateur != administrateur.IdAdministrateur)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(administrateur);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdministrateurExists(administrateur.IdAdministrateur))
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
        return View(administrateur);
    }

    // GET: ADMINISTRATEURS/Delete/5
    public async Task<IActionResult> Delete(int? idadministrateur)
    {
        if (idadministrateur == null)
        {
            return NotFound();
        }

        var administrateur = await _context.Administrateurs
            .FirstOrDefaultAsync(m => m.IdAdministrateur == idadministrateur);
        if (administrateur == null)
        {
            return NotFound();
        }

        return View(administrateur);
    }

    // POST: ADMINISTRATEURS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idadministrateur)
    {
        var administrateur = await _context.Administrateurs.FindAsync(idadministrateur);
        if (administrateur != null)
        {
            _context.Administrateurs.Remove(administrateur);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AdministrateurExists(int? idadministrateur)
    {
        return _context.Administrateurs.Any(e => e.IdAdministrateur == idadministrateur);
    }
}
