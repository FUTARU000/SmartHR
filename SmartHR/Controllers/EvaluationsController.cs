
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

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
        var evaluations = await _context.Evaluations
            .AsNoTracking()
            .Include(e => e.Employe)
            .Include(e => e.Objectif)
            .OrderByDescending(e => e.DateEvaluation)
            .ToListAsync();

        return View(evaluations);
    }

    // GET: EVALUATIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var evaluation = await _context.Evaluations
            .AsNoTracking()
            .Include(e => e.Employe)
            .Include(e => e.Objectif)
            .FirstOrDefaultAsync(m => m.IdEvaluation == id);
        if (evaluation == null)
        {
            return NotFound();
        }

        return View(evaluation);
    }

    // GET: EVALUATIONS/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: EVALUATIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdEvaluation,DateEvaluation,Note,Commentaire,PointsForts,PointsAmelioration,IdEmploye,IdObjectif")] Evaluation evaluation)
    {
        await CheckObjectifAsync(evaluation);

        if (ModelState.IsValid)
        {
            _context.Add(evaluation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(evaluation);
        return View(evaluation);
    }

    // GET: EVALUATIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var evaluation = await _context.Evaluations.FindAsync(id);
        if (evaluation == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(evaluation);
        return View(evaluation);
    }

    // POST: EVALUATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdEvaluation,DateEvaluation,Note,Commentaire,PointsForts,PointsAmelioration,IdEmploye,IdObjectif")] Evaluation evaluation)
    {
        if (id != evaluation.IdEvaluation)
        {
            return NotFound();
        }

        await CheckObjectifAsync(evaluation);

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
        await LoadLookupsAsync(evaluation);
        return View(evaluation);
    }

    // GET: EVALUATIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var evaluation = await _context.Evaluations
            .AsNoTracking()
            .Include(e => e.Employe)
            .Include(e => e.Objectif)
            .FirstOrDefaultAsync(m => m.IdEvaluation == id);
        if (evaluation == null)
        {
            return NotFound();
        }

        return View(evaluation);
    }

    // POST: EVALUATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var evaluation = await _context.Evaluations.FindAsync(id);
        if (evaluation != null)
        {
            _context.Evaluations.Remove(evaluation);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // The objective must belong to the evaluated employee.
    private async Task CheckObjectifAsync(Evaluation evaluation)
    {
        if (evaluation.IdObjectif == null)
            return;

        var proprietaire = await _context.Objectifs
            .Where(o => o.IdObjectif == evaluation.IdObjectif)
            .Select(o => (int?)o.IdEmploye)
            .FirstOrDefaultAsync();

        if (proprietaire != evaluation.IdEmploye)
            ModelState.AddModelError(nameof(Evaluation.IdObjectif), "Cet objectif n'appartient pas à l'employé évalué.");
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Evaluation? evaluation)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, evaluation?.IdEmploye);
        ViewData["IdObjectif"] = await LookupLists.ObjectifsAsync(_context, evaluation?.IdObjectif);
    }

    private bool EvaluationExists(int? id)
    {
        return _context.Evaluations.Any(e => e.IdEvaluation == id);
    }
}
