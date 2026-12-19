
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class PostesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PostesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: POSTES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Postes.ToListAsync());
    }

    // GET: POSTES/Details/5
    public async Task<IActionResult> Details(int? idposte)
    {
        if (idposte == null)
        {
            return NotFound();
        }

        var poste = await _context.Postes
            .FirstOrDefaultAsync(m => m.IdPoste == idposte);
        if (poste == null)
        {
            return NotFound();
        }

        return View(poste);
    }

    // GET: POSTES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: POSTES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPoste,Intitule,Description,SalaireMin,SalaireMax,IdDepartement,Departement")] Poste poste)
    {
        if (ModelState.IsValid)
        {
            _context.Add(poste);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(poste);
    }

    // GET: POSTES/Edit/5
    public async Task<IActionResult> Edit(int? idposte)
    {
        if (idposte == null)
        {
            return NotFound();
        }

        var poste = await _context.Postes.FindAsync(idposte);
        if (poste == null)
        {
            return NotFound();
        }
        return View(poste);
    }

    // POST: POSTES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idposte, [Bind("IdPoste,Intitule,Description,SalaireMin,SalaireMax,IdDepartement,Departement")] Poste poste)
    {
        if (idposte != poste.IdPoste)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(poste);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PosteExists(poste.IdPoste))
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
        return View(poste);
    }

    // GET: POSTES/Delete/5
    public async Task<IActionResult> Delete(int? idposte)
    {
        if (idposte == null)
        {
            return NotFound();
        }

        var poste = await _context.Postes
            .FirstOrDefaultAsync(m => m.IdPoste == idposte);
        if (poste == null)
        {
            return NotFound();
        }

        return View(poste);
    }

    // POST: POSTES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idposte)
    {
        var poste = await _context.Postes.FindAsync(idposte);
        if (poste != null)
        {
            _context.Postes.Remove(poste);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PosteExists(int? idposte)
    {
        return _context.Postes.Any(e => e.IdPoste == idposte);
    }
}
