
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;
using SmartHR.Models;

namespace SmartHR.Controllers
{
    public class DepartementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Departements
        public async Task<IActionResult> Index()
        {
            var departements = await _context.Departements
                .AsNoTracking()
                .ToListAsync();

            return View(departements);
        }

        // GET: Departements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var departement = await _context.Departements
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDepartement == id);

            if (departement == null)
                return NotFound();

            return View(departement);
        }

        // GET: Departements/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Departements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nom,Description,DateCreation")] Departement departement)
        {
            // Department names must be unique (UNIQUE constraint in the database).
            // Check first so the user sees a message instead of a crash.
            if (await _context.Departements.AnyAsync(d =>
                    d.Nom == departement.Nom))
            {
                ModelState.AddModelError(nameof(Departement.Nom),
                    "Un département avec ce nom existe déjà.");
            }

            if (ModelState.IsValid)
            {
                _context.Departements.Add(departement);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(departement);
        }

        // GET: Departements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var departement = await _context.Departements
                .FindAsync(id);

            if (departement == null)
                return NotFound();

            return View(departement);
        }

        // POST: Departements/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdDepartement,Nom,Description,DateCreation")] Departement departement)
        {
            if (id != departement.IdDepartement)
                return NotFound();

            // Department names must be unique (UNIQUE constraint in the database).
            // Check first so the user sees a message instead of a crash.
            if (await _context.Departements.AnyAsync(d =>
                    d.Nom == departement.Nom &&
                    d.IdDepartement != departement.IdDepartement))
            {
                ModelState.AddModelError(nameof(Departement.Nom),
                    "Un département avec ce nom existe déjà.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(departement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartementExists(departement.IdDepartement))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(departement);
        }

        // GET: Departements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var departement = await _context.Departements
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDepartement == id);

            if (departement == null)
                return NotFound();

            return View(departement);
        }

        // POST: Departements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departement = await _context.Departements
                .FindAsync(id);

            if (departement != null)
            {
                _context.Departements.Remove(departement);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DepartementExists(int id)
        {
            return _context.Departements
                .Any(e => e.IdDepartement == id);
        }
    }
}
