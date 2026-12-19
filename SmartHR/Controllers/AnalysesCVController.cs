
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

public class AnalysesCVController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnalysesCVController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ANALYSECVS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.AnalysesCV.ToListAsync());
    }

    // GET: ANALYSECVS/Details/5
    public async Task<IActionResult> Details(int? idanalysecv)
    {
        if (idanalysecv == null)
        {
            return NotFound();
        }

        var analysecv = await _context.AnalysesCV
            .FirstOrDefaultAsync(m => m.IdAnalyseCV == idanalysecv);
        if (analysecv == null)
        {
            return NotFound();
        }

        return View(analysecv);
    }

    // GET: ANALYSECVS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ANALYSECVS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdAnalyseCV,DateAnalyse,CompetencesDetectees,FormationsDetectees,ExperiencesDetectees,ResumeCV,ScoreCorrespondance,ResultatAnalyse")] AnalyseCV analysecv)
    {
        if (ModelState.IsValid)
        {
            _context.Add(analysecv);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(analysecv);
    }

    // GET: ANALYSECVS/Edit/5
    public async Task<IActionResult> Edit(int? idanalysecv)
    {
        if (idanalysecv == null)
        {
            return NotFound();
        }

        var analysecv = await _context.AnalysesCV.FindAsync(idanalysecv);
        if (analysecv == null)
        {
            return NotFound();
        }
        return View(analysecv);
    }

    // POST: ANALYSECVS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idanalysecv, [Bind("IdAnalyseCV,DateAnalyse,CompetencesDetectees,FormationsDetectees,ExperiencesDetectees,ResumeCV,ScoreCorrespondance,ResultatAnalyse")] AnalyseCV analysecv)
    {
        if (idanalysecv != analysecv.IdAnalyseCV)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(analysecv);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnalyseCVExists(analysecv.IdAnalyseCV))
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
        return View(analysecv);
    }

    // GET: ANALYSECVS/Delete/5
    public async Task<IActionResult> Delete(int? idanalysecv)
    {
        if (idanalysecv == null)
        {
            return NotFound();
        }

        var analysecv = await _context.AnalysesCV
            .FirstOrDefaultAsync(m => m.IdAnalyseCV == idanalysecv);
        if (analysecv == null)
        {
            return NotFound();
        }

        return View(analysecv);
    }

    // POST: ANALYSECVS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idanalysecv)
    {
        var analysecv = await _context.AnalysesCV.FindAsync(idanalysecv);
        if (analysecv != null)
        {
            _context.AnalysesCV.Remove(analysecv);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AnalyseCVExists(int? idanalysecv)
    {
        return _context.AnalysesCV.Any(e => e.IdAnalyseCV == idanalysecv);
    }
}
