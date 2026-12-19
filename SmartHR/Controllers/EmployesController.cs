
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;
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
            ViewData["IdDepartement"] = new SelectList(
                await _context.Departements.ToListAsync(),
                "IdDepartement",
                "Nom",
                departementId);

            ViewData["IdPoste"] = new SelectList(
                await _context.Postes.ToListAsync(),
                "IdPoste",
                "Intitule",
                posteId);

            ViewData["IdStatut"] = new SelectList(
                await _context.Statuts.ToListAsync(),
                "IdStatut",
                "Libelle",
                statutId);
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
            return View();
        }

        // POST: Employes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Matricule,Nom,Prenom,Email,Telephone,Adresse,DateNaissance,DateEmbauche,Sexe,NiveauEtude,IdDepartement,IdPoste,IdStatut")]
            Employe employe)
        {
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
            [Bind("IdEmploye,Matricule,Nom,Prenom,Email,Telephone,Adresse,DateNaissance,DateEmbauche,Sexe,NiveauEtude,IdDepartement,IdPoste,IdStatut")]
            Employe employe)
        {
            if (id != employe.IdEmploye)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existingEmploye = await _context.Employes.FindAsync(id);

                if (existingEmploye == null)
                    return NotFound();

                existingEmploye.Matricule = employe.Matricule;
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
