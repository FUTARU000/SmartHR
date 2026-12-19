
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class AdministrateursController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<Administrateur> _passwordHasher = new();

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
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var administrateur = await _context.Administrateurs
            .FirstOrDefaultAsync(m => m.IdAdministrateur == id);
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
    public async Task<IActionResult> Create([Bind("IdAdministrateur,Nom,Prenom,Email,MotDePasseHash,DateCreation,DerniereConnexion,EstActif")] Administrateur administrateur)
    {
        if (await _context.Administrateurs.AnyAsync(a => a.Email == administrateur.Email))
        {
            ModelState.AddModelError(nameof(Administrateur.Email), "Un administrateur avec cet email existe déjà.");
        }

        if (ModelState.IsValid)
        {
            // The form field holds the plain password: store it hashed,
            // in the same format the login pages check (PasswordHasher).
            administrateur.MotDePasseHash = _passwordHasher.HashPassword(administrateur, administrateur.MotDePasseHash);
            _context.Add(administrateur);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(administrateur);
    }

    // GET: ADMINISTRATEURS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var administrateur = await _context.Administrateurs.AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAdministrateur == id);
        if (administrateur == null)
        {
            return NotFound();
        }

        // Never show the stored hash in the form.
        administrateur.MotDePasseHash = string.Empty;
        return View(administrateur);
    }

    // POST: ADMINISTRATEURS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdAdministrateur,Nom,Prenom,Email,MotDePasseHash,DateCreation,DerniereConnexion,EstActif")] Administrateur administrateur)
    {
        if (id != administrateur.IdAdministrateur)
        {
            return NotFound();
        }

        if (await _context.Administrateurs.AnyAsync(a =>
                a.Email == administrateur.Email && a.IdAdministrateur != administrateur.IdAdministrateur))
        {
            ModelState.AddModelError(nameof(Administrateur.Email), "Un administrateur avec cet email existe déjà.");
        }

        // Password left empty = keep the current password.
        var keepPassword = string.IsNullOrWhiteSpace(administrateur.MotDePasseHash);
        if (keepPassword)
        {
            ModelState.Remove(nameof(Administrateur.MotDePasseHash));
        }

        if (ModelState.IsValid)
        {
            if (keepPassword)
            {
                administrateur.MotDePasseHash = await _context.Administrateurs
                    .Where(a => a.IdAdministrateur == administrateur.IdAdministrateur)
                    .Select(a => a.MotDePasseHash)
                    .SingleAsync();
            }
            else
            {
                administrateur.MotDePasseHash = _passwordHasher.HashPassword(administrateur, administrateur.MotDePasseHash);
            }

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
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var administrateur = await _context.Administrateurs
            .FirstOrDefaultAsync(m => m.IdAdministrateur == id);
        if (administrateur == null)
        {
            return NotFound();
        }

        return View(administrateur);
    }

    // POST: ADMINISTRATEURS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var administrateur = await _context.Administrateurs.FindAsync(id);
        if (administrateur != null)
        {
            _context.Administrateurs.Remove(administrateur);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AdministrateurExists(int? id)
    {
        return _context.Administrateurs.Any(e => e.IdAdministrateur == id);
    }
}
