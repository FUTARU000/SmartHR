
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;
using SmartHR.Helpers;
using SmartHR.Models;

namespace SmartHR.Controllers
{
    public class EmployesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Load dropdowns for Department, Position and Status
        private async Task LoadDropdowns(
            int? departementId = null,
            int? posteId = null,
            int? statutId = null)
        {
            ViewData["IdDepartement"] = await LookupLists.DepartementsAsync(_context, departementId);
            ViewData["IdPoste"] = await LookupLists.PostesAsync(_context, posteId);
            ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Employe", statutId);
        }

        // Next matricule = highest existing number + 1, keeping the same
        // prefix and zero padding: "1" -> "2", "EMP009" -> "EMP010".
        // If there is no employee yet, the first matricule is "1".
        private async Task<string> NextMatriculeAsync()
        {
            var matricules = await _context.Employes
                .Select(e => e.Matricule)
                .ToListAsync();

            string prefix = string.Empty;
            int digits = 1;
            long max = 0;

            foreach (var m in matricules)
            {
                var match = System.Text.RegularExpressions.Regex.Match(m ?? string.Empty, @"^(.*?)(\d+)$");
                if (!match.Success || !long.TryParse(match.Groups[2].Value, out var n))
                    continue;

                if (n > max)
                {
                    max = n;
                    prefix = match.Groups[1].Value;
                    digits = match.Groups[2].Value.Length;
                }
            }

            return prefix + (max + 1).ToString().PadLeft(digits, '0');
        }

        // Matricule and Email are UNIQUE in the database: check before saving
        // so the form shows a message instead of crashing.
        private async Task CheckUniqueAsync(Employe employe)
        {
            if (await _context.Employes.AnyAsync(e =>
                    e.Matricule == employe.Matricule && e.IdEmploye != employe.IdEmploye))
            {
                ModelState.AddModelError(nameof(Employe.Matricule), "Ce matricule est déjà utilisé.");
            }

            if (await _context.Employes.AnyAsync(e =>
                    e.Email == employe.Email && e.IdEmploye != employe.IdEmploye))
            {
                ModelState.AddModelError(nameof(Employe.Email), "Cet email est déjà utilisé.");
            }
        }

        // GET: Employes
        public async Task<IActionResult> Index()
        {
            var employes = await _context.Employes
                .Include(e => e.Departement)
                .Include(e => e.Poste)
                .Include(e => e.Statut)
                .AsNoTracking()
                .ToListAsync();

            return View(employes);
        }

        // GET: Employes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var employe = await _context.Employes
                .Include(e => e.Departement)
                .Include(e => e.Poste)
                .Include(e => e.Statut)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdEmploye == id);

            if (employe == null)
                return NotFound();

            return View(employe);
        }

        // GET: Employes/Create
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            // Show the next matricule (read-only in the form).
            var employe = new Employe
            {
                Matricule = await NextMatriculeAsync(),
                DateEmbauche = DateOnly.FromDateTime(DateTime.Today)
            };

            return View(employe);
        }

        // POST: Employes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nom,Prenom,Email,Telephone,Adresse,DateNaissance,DateEmbauche,Sexe,NiveauEtude,IdDepartement,IdPoste,IdStatut")]
            Employe employe)
        {
            // Matricule is generated here, never typed by the user.
            ModelState.Remove(nameof(Employe.Matricule));
            employe.Matricule = await NextMatriculeAsync();

            await CheckUniqueAsync(employe);

            if (ModelState.IsValid)
            {
                _context.Employes.Add(employe);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(
                employe.IdDepartement,
                employe.IdPoste,
                employe.IdStatut);

            return View(employe);
        }

        // GET: Employes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var employe = await _context.Employes.FindAsync(id);

            if (employe == null)
                return NotFound();

            await LoadDropdowns(
                employe.IdDepartement,
                employe.IdPoste,
                employe.IdStatut);

            return View(employe);
        }

        // POST: Employes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdEmploye,Nom,Prenom,Email,Telephone,Adresse,DateNaissance,DateEmbauche,Sexe,NiveauEtude,IdDepartement,IdPoste,IdStatut")]
            Employe employe)
        {
            if (id != employe.IdEmploye)
                return NotFound();

            // The matricule never changes after creation.
            ModelState.Remove(nameof(Employe.Matricule));
            employe.Matricule = await _context.Employes
                .Where(e => e.IdEmploye == id)
                .Select(e => e.Matricule)
                .FirstOrDefaultAsync() ?? string.Empty;

            await CheckUniqueAsync(employe);

            if (ModelState.IsValid)
            {
                var existingEmploye = await _context.Employes.FindAsync(id);

                if (existingEmploye == null)
                    return NotFound();

                existingEmploye.Nom = employe.Nom;
                existingEmploye.Prenom = employe.Prenom;
                existingEmploye.Email = employe.Email;
                existingEmploye.Telephone = employe.Telephone;
                existingEmploye.Adresse = employe.Adresse;
                existingEmploye.DateNaissance = employe.DateNaissance;
                existingEmploye.DateEmbauche = employe.DateEmbauche;
                existingEmploye.Sexe = employe.Sexe;
                existingEmploye.NiveauEtude = employe.NiveauEtude;
                existingEmploye.IdDepartement = employe.IdDepartement;
                existingEmploye.IdPoste = employe.IdPoste;
                existingEmploye.IdStatut = employe.IdStatut;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeExists(id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(
                employe.IdDepartement,
                employe.IdPoste,
                employe.IdStatut);

            return View(employe);
        }

        // GET: Employes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var employe = await _context.Employes
                .Include(e => e.Departement)
                .Include(e => e.Poste)
                .Include(e => e.Statut)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdEmploye == id);

            if (employe == null)
                return NotFound();

            return View(employe);
        }

        // POST: Employes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employe = await _context.Employes.FindAsync(id);

            if (employe != null)
            {
                _context.Employes.Remove(employe);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EmployeExists(int id)
        {
            return _context.Employes.Any(e => e.IdEmploye == id);
        }
    }
}
