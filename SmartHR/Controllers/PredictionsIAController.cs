
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class PredictionsIAController : Controller
{
    private readonly ApplicationDbContext _context;

    public PredictionsIAController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PREDICTIONIAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.PredictionsIA.ToListAsync());
    }

    // GET: PREDICTIONIAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var predictionia = await _context.PredictionsIA
            .FirstOrDefaultAsync(m => m.IdPrediction == id);
        if (predictionia == null)
        {
            return NotFound();
        }

        return View(predictionia);
    }

    // GET: PREDICTIONIAS/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: PREDICTIONIAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPrediction,DatePrediction,Score,NiveauRisque,Resultat,Recommandation,VersionModele,IdEmploye")] PredictionIA predictionia)
    {
        if (ModelState.IsValid)
        {
            _context.Add(predictionia);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(predictionia);
        return View(predictionia);
    }

    // GET: PREDICTIONIAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var predictionia = await _context.PredictionsIA.FindAsync(id);
        if (predictionia == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(predictionia);
        return View(predictionia);
    }

    // POST: PREDICTIONIAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdPrediction,DatePrediction,Score,NiveauRisque,Resultat,Recommandation,VersionModele,IdEmploye")] PredictionIA predictionia)
    {
        if (id != predictionia.IdPrediction)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(predictionia);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PredictionIAExists(predictionia.IdPrediction))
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
        await LoadLookupsAsync(predictionia);
        return View(predictionia);
    }

    // GET: PREDICTIONIAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var predictionia = await _context.PredictionsIA
            .FirstOrDefaultAsync(m => m.IdPrediction == id);
        if (predictionia == null)
        {
            return NotFound();
        }

        return View(predictionia);
    }

    // POST: PREDICTIONIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var predictionia = await _context.PredictionsIA.FindAsync(id);
        if (predictionia != null)
        {
            _context.PredictionsIA.Remove(predictionia);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(PredictionIA? predictionia)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, predictionia?.IdEmploye);
    }

    private bool PredictionIAExists(int? id)
    {
        return _context.PredictionsIA.Any(e => e.IdPrediction == id);
    }
}
