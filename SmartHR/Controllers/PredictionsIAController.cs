using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;
using SmartHR.Services;
using SmartHR.Services.Ai;
using SmartHR.ViewModels;

/// <summary>
/// AI Predictions:
///   Generer      choose an employee and a prediction type
///   (POST)       anonymized profile -> Gemini -> editable result
///   Enregistrer  HR saves the (possibly corrected) prediction
/// Predictions are not typed by hand: no Create/Edit forms.
/// </summary>
public class PredictionsIAController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmployeProfilService _profils;
    private readonly IPredictionService _ai;
    private readonly ILogger<PredictionsIAController> _logger;

    public PredictionsIAController(
        ApplicationDbContext context,
        IEmployeProfilService profils,
        IPredictionService ai,
        ILogger<PredictionsIAController> logger)
    {
        _context = context;
        _profils = profils;
        _ai = ai;
        _logger = logger;
    }

    private IQueryable<PredictionIA> WithNames() =>
        _context.PredictionsIA
            .AsNoTracking()
            .Include(p => p.Employe)
            .Include(p => p.TypePrediction);

    // GET: PredictionsIA
    public async Task<IActionResult> Index()
    {
        return View(await WithNames().OrderByDescending(p => p.DatePrediction).ToListAsync());
    }

    // GET: PredictionsIA/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var prediction = await WithNames().FirstOrDefaultAsync(m => m.IdPrediction == id);
        if (prediction == null)
        {
            return NotFound();
        }

        return View(prediction);
    }

    // Old links to Create go to the AI page.
    public IActionResult Create() => RedirectToAction(nameof(Generer));

    // GET: PredictionsIA/Generer
    public async Task<IActionResult> Generer(int? idEmploye, int? idTypePrediction)
    {
        return await RequestView(new PredictionRequestViewModel { IdEmploye = idEmploye, IdTypePrediction = idTypePrediction });
    }

    // POST: PredictionsIA/Generer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generer(PredictionRequestViewModel model, CancellationToken cancellationToken)
    {
        if (model.IdEmploye == null)
            ModelState.AddModelError(nameof(model.IdEmploye), "Choisissez un employé.");
        if (model.IdTypePrediction == null)
            ModelState.AddModelError(nameof(model.IdTypePrediction), "Choisissez un type de prédiction.");

        var employe = model.IdEmploye == null ? null : await _context.Employes.AsNoTracking()
            .Where(e => e.IdEmploye == model.IdEmploye)
            .Select(e => new { e.Prenom, e.Nom })
            .FirstOrDefaultAsync(cancellationToken);
        var type = model.IdTypePrediction == null ? null : await _context.TypesPrediction.AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdTypePrediction == model.IdTypePrediction, cancellationToken);

        if (model.IdEmploye != null && employe == null)
            ModelState.AddModelError(nameof(model.IdEmploye), "Employé introuvable.");
        if (model.IdTypePrediction != null && type == null)
            ModelState.AddModelError(nameof(model.IdTypePrediction), "Type introuvable.");

        if (!ModelState.IsValid)
            return await RequestView(model);

        var profil = await _profils.ConstruireAsync(model.IdEmploye!.Value, cancellationToken);

        PredictionResult result;
        try
        {
            result = await _ai.PredireAsync(type!.Nom, type.Description, profil, cancellationToken);
        }
        catch (AiServiceException ex)
        {
            _logger.LogWarning(ex, "Prediction failed");
            ModelState.AddModelError(string.Empty, ex.Message);
            return await RequestView(model);
        }

        var review = new PredictionReviewViewModel
        {
            IdEmploye = model.IdEmploye.Value,
            IdTypePrediction = type.IdTypePrediction,
            EmployeNom = $"{employe!.Prenom} {employe.Nom}",
            TypeNom = type.Nom,
            Score = result.Score,
            NiveauRisque = result.Niveau,
            Resultat = BuildResultat(result),
            Recommandation = Truncate(string.Join("\n", result.Recommandations.Select(r => "- " + r)), 1000),
            VersionModele = Truncate(result.Modele, 50),
            Fiabilite = result.Fiabilite,
            Profil = profil.Select(p => $"{p.Key} : {p.Value}").ToList()
        };

        ModelState.Clear();
        return View("Review", review);
    }

    // POST: PredictionsIA/Enregistrer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enregistrer(PredictionReviewViewModel model)
    {
        if (!GeminiPredictionService.Niveaux.Contains(model.NiveauRisque))
            ModelState.AddModelError(nameof(model.NiveauRisque), "Niveau invalide.");

        if (!await _context.Employes.AnyAsync(e => e.IdEmploye == model.IdEmploye)
            || !await _context.TypesPrediction.AnyAsync(t => t.IdTypePrediction == model.IdTypePrediction))
        {
            ModelState.AddModelError(string.Empty, "Employé ou type de prédiction introuvable.");
        }

        if (!ModelState.IsValid)
            return View("Review", model);

        var prediction = new PredictionIA
        {
            IdEmploye = model.IdEmploye,
            IdTypePrediction = model.IdTypePrediction,
            DatePrediction = DateTime.Now,
            Score = model.Score,
            NiveauRisque = model.NiveauRisque,
            Resultat = model.Resultat.Trim(),
            Recommandation = string.IsNullOrWhiteSpace(model.Recommandation) ? null : model.Recommandation.Trim(),
            VersionModele = model.VersionModele
        };

        _context.PredictionsIA.Add(prediction);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Prédiction « {model.TypeNom} » enregistrée pour {model.EmployeNom}.";
        return RedirectToAction(nameof(Details), new { id = prediction.IdPrediction });
    }

    // GET: PredictionsIA/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var prediction = await WithNames().FirstOrDefaultAsync(m => m.IdPrediction == id);
        if (prediction == null)
        {
            return NotFound();
        }

        return View(prediction);
    }

    // POST: PredictionsIA/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var prediction = await _context.PredictionsIA.FindAsync(id);
        if (prediction != null)
        {
            _context.PredictionsIA.Remove(prediction);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------------

    private async Task<IActionResult> RequestView(PredictionRequestViewModel model)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, model.IdEmploye);
        ViewData["IdTypePrediction"] = new SelectList(
            await _context.TypesPrediction.AsNoTracking().OrderBy(t => t.Nom).ToListAsync(),
            nameof(TypePrediction.IdTypePrediction), nameof(TypePrediction.Nom), model.IdTypePrediction);

        return View(nameof(Generer), model);
    }

    // Explanation + key factors, kept within the 1000-character column.
    private static string BuildResultat(PredictionResult r)
    {
        var text = r.Explication;
        if (r.Facteurs.Count > 0)
            text += "\n\nFacteurs clés :\n" + string.Join("\n", r.Facteurs.Select(f => "- " + f));
        if (!string.IsNullOrEmpty(r.Fiabilite))
            text += $"\n\nFiabilité : {r.Fiabilite}";

        return Truncate(text, 1000);
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..(max - 1)].TrimEnd() + "…";
}
