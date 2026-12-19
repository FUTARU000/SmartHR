
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class EvaluationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EvaluationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EVALUATIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Evaluations.ToListAsync());
    }

    // GET: EVALUATIONS/Details/5
    public async Task<IActionResult> Details(int? idevaluation)
    {
        if (idevaluation == null)
        {
            return NotFound();
        }

        var evaluation = await _context.Evaluations
            .FirstOrDefaultAsync(m => m.IdEvaluation == idevaluation);
        if (evaluation == null)
        {
            return NotFound();
        }

        return View(evaluation);
    }

    // GET: EVALUATIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EVALUATIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdEvaluation,DateEvaluation,Note,Commentaire,PointsForts,PointsAmelioration,IdEmploye,IdObjectif,Employe,Objectif")] Evaluation evaluation)
    {
        if (ModelState.IsValid)
        {
            _context.Add(evaluation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(evaluation);
    }

    // GET: EVALUATIONS/Edit/5
    public async Task<IActionResult> Edit(int? idevaluation)
    {
        if (idevaluation == null)
        {
            return NotFound();
        }

        var evaluation = await _context.Evaluations.FindAsync(idevaluation);
        if (evaluation == null)
        {
            return NotFound();
        }
        return View(evaluation);
    }

    // POST: EVALUATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idevaluation, [Bind("IdEvaluation,DateEvaluation,Note,Commentaire,PointsForts,PointsAmelioration,IdEmploye,IdObjectif,Employe,Objectif")] Evaluation evaluation)
    {
        if (idevaluation != evaluation.IdEvaluation)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(evaluation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EvaluationExists(evaluation.IdEvaluation))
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
        return View(evaluation);
    }

    // GET: EVALUATIONS/Delete/5
    public async Task<IActionResult> Delete(int? idevaluation)
    {
        if (idevaluation == null)
        {
            return NotFound();
        }

        var evaluation = await _context.Evaluations
            .FirstOrDefaultAsync(m => m.IdEvaluation == idevaluation);
        if (evaluation == null)
        {
            return NotFound();
        }

        return View(evaluation);
    }

    // POST: EVALUATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idevaluation)
    {
        var evaluation = await _context.Evaluations.FindAsync(idevaluation);
        if (evaluation != null)
        {
            _context.Evaluations.Remove(evaluation);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EvaluationExists(int? idevaluation)
    {
        return _context.Evaluations.Any(e => e.IdEvaluation == idevaluation);
    }
}
