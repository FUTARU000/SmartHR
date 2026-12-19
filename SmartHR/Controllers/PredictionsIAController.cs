
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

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
    public async Task<IActionResult> Details(int? idprediction)
    {
        if (idprediction == null)
        {
            return NotFound();
        }

        var predictionia = await _context.PredictionsIA
            .FirstOrDefaultAsync(m => m.IdPrediction == idprediction);
        if (predictionia == null)
        {
            return NotFound();
        }

        return View(predictionia);
    }

    // GET: PREDICTIONIAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PREDICTIONIAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPrediction,DatePrediction,Score,NiveauRisque,Resultat,Recommandation,VersionModele,IdEmploye,Employe")] PredictionIA predictionia)
    {
        if (ModelState.IsValid)
        {
            _context.Add(predictionia);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(predictionia);
    }

    // GET: PREDICTIONIAS/Edit/5
    public async Task<IActionResult> Edit(int? idprediction)
    {
        if (idprediction == null)
        {
            return NotFound();
        }

        var predictionia = await _context.PredictionsIA.FindAsync(idprediction);
        if (predictionia == null)
        {
            return NotFound();
        }
        return View(predictionia);
    }

    // POST: PREDICTIONIAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idprediction, [Bind("IdPrediction,DatePrediction,Score,NiveauRisque,Resultat,Recommandation,VersionModele,IdEmploye,Employe")] PredictionIA predictionia)
    {
        if (idprediction != predictionia.IdPrediction)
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
        return View(predictionia);
    }

    // GET: PREDICTIONIAS/Delete/5
    public async Task<IActionResult> Delete(int? idprediction)
    {
        if (idprediction == null)
        {
            return NotFound();
        }

        var predictionia = await _context.PredictionsIA
            .FirstOrDefaultAsync(m => m.IdPrediction == idprediction);
        if (predictionia == null)
        {
            return NotFound();
        }

        return View(predictionia);
    }

    // POST: PREDICTIONIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idprediction)
    {
        var predictionia = await _context.PredictionsIA.FindAsync(idprediction);
        if (predictionia != null)
        {
            _context.PredictionsIA.Remove(predictionia);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PredictionIAExists(int? idprediction)
    {
        return _context.PredictionsIA.Any(e => e.IdPrediction == idprediction);
    }
}
