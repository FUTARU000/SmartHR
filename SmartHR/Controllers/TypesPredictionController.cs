
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class TypesPredictionController : Controller
{
    private readonly ApplicationDbContext _context;

    public TypesPredictionController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TYPEPREDICTIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.TypesPrediction.ToListAsync());
    }

    // GET: TYPEPREDICTIONS/Details/5
    public async Task<IActionResult> Details(int? idtypeprediction)
    {
        if (idtypeprediction == null)
        {
            return NotFound();
        }

        var typeprediction = await _context.TypesPrediction
            .FirstOrDefaultAsync(m => m.IdTypePrediction == idtypeprediction);
        if (typeprediction == null)
        {
            return NotFound();
        }

        return View(typeprediction);
    }

    // GET: TYPEPREDICTIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TYPEPREDICTIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdTypePrediction,Nom,Description")] TypePrediction typeprediction)
    {
        if (ModelState.IsValid)
        {
            _context.Add(typeprediction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(typeprediction);
    }

    // GET: TYPEPREDICTIONS/Edit/5
    public async Task<IActionResult> Edit(int? idtypeprediction)
    {
        if (idtypeprediction == null)
        {
            return NotFound();
        }

        var typeprediction = await _context.TypesPrediction.FindAsync(idtypeprediction);
        if (typeprediction == null)
        {
            return NotFound();
        }
        return View(typeprediction);
    }

    // POST: TYPEPREDICTIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idtypeprediction, [Bind("IdTypePrediction,Nom,Description")] TypePrediction typeprediction)
    {
        if (idtypeprediction != typeprediction.IdTypePrediction)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(typeprediction);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TypePredictionExists(typeprediction.IdTypePrediction))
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
        return View(typeprediction);
    }

    // GET: TYPEPREDICTIONS/Delete/5
    public async Task<IActionResult> Delete(int? idtypeprediction)
    {
        if (idtypeprediction == null)
        {
            return NotFound();
        }

        var typeprediction = await _context.TypesPrediction
            .FirstOrDefaultAsync(m => m.IdTypePrediction == idtypeprediction);
        if (typeprediction == null)
        {
            return NotFound();
        }

        return View(typeprediction);
    }

    // POST: TYPEPREDICTIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idtypeprediction)
    {
        var typeprediction = await _context.TypesPrediction.FindAsync(idtypeprediction);
        if (typeprediction != null)
        {
            _context.TypesPrediction.Remove(typeprediction);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TypePredictionExists(int? idtypeprediction)
    {
        return _context.TypesPrediction.Any(e => e.IdTypePrediction == idtypeprediction);
    }
}
