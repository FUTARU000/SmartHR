using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;
using SmartHR.Helpers;
using SmartHR.Models;
using SmartHR.Services;
using SmartHR.Services.Ai;
using SmartHR.ViewModels;

namespace SmartHR.Controllers;

/// <summary>
/// AI CV import:
///   1. Index      upload a PDF CV and choose the job offer
///   2. Analyser   the AI reads the CV -> pre-filled review form
///   3. Enregistrer the recruiter checks and saves:
///                  Candidat (created or updated by email) + Candidature + AnalyseCV
///   (Annuler deletes the uploaded file if the recruiter gives up)
/// Nothing is written to the database before the recruiter clicks Save.
/// </summary>
public class CvImportController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _files;
    private readonly ICvAnalysisService _ai;
    private readonly ILogger<CvImportController> _logger;

    public CvImportController(
        ApplicationDbContext context,
        IFileStorageService files,
        ICvAnalysisService ai,
        ILogger<CvImportController> logger)
    {
        _context = context;
        _files = files;
        _ai = ai;
        _logger = logger;
    }

    // GET: /CvImport
    public async Task<IActionResult> Index(int? idOffre)
    {
        ViewData["IdOffre"] = await LookupLists.OffresEmploiAsync(_context, idOffre);
        return View(new CvUploadViewModel { IdOffre = idOffre });
    }

    // POST: /CvImport/Analyser
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Analyser(CvUploadViewModel model, IFormFile? cvFichier, CancellationToken cancellationToken)
    {
        if (model.IdOffre == null)
            ModelState.AddModelError(nameof(model.IdOffre), "Choisissez l'offre d'emploi.");

        if (cvFichier == null)
            ModelState.AddModelError("cvFichier", "Choisissez le CV (PDF).");
        else if (_files.Validate(cvFichier, UploadKind.Pdf) is string fileError)
            ModelState.AddModelError("cvFichier", fileError);

        var offre = model.IdOffre == null
            ? null
            : await _context.OffresEmploi.AsNoTracking().FirstOrDefaultAsync(o => o.IdOffre == model.IdOffre, cancellationToken);

        if (model.IdOffre != null && offre == null)
            ModelState.AddModelError(nameof(model.IdOffre), "Offre introuvable.");

        if (!ModelState.IsValid)
            return await UploadView(model);

        byte[] pdf;
        using (var ms = new MemoryStream())
        {
            await cvFichier!.CopyToAsync(ms, cancellationToken);
            pdf = ms.ToArray();
        }

        CvAnalysisResult result;
        try
        {
            result = await _ai.AnalyzeAsync(
                pdf, offre!.Titre, offre.Description, offre.CompetencesRequises, offre.NiveauExperience, cancellationToken);
        }
        catch (AiServiceException ex)
        {
            _logger.LogWarning(ex, "CV analysis failed");
            ModelState.AddModelError(string.Empty, ex.Message);
            return await UploadView(model);
        }

        // Keep the PDF now so the review page can show it; deleted again by Annuler.
        var cheminCV = await _files.SaveAsync(cvFichier, "cv");

        var review = new CvReviewViewModel
        {
            Prenom = result.Prenom,
            Nom = result.Nom,
            Email = result.Email,
            Telephone = NullIfEmpty(result.Telephone),
            Adresse = NullIfEmpty(result.Adresse),
            NiveauEtude = NullIfEmpty(result.NiveauEtude),
            AnneesExperience = result.AnneesExperience,
            IdOffre = offre.IdOffre,
            OffreTitre = offre.Titre,
            DateCandidature = new DateTime(DateTime.Now.Ticks - DateTime.Now.Ticks % TimeSpan.TicksPerMinute),
            CheminCV = cheminCV,
            ScoreCorrespondance = result.ScoreCorrespondance,
            Recommandation = result.Recommandation,
            Resume = result.Resume,
            Competences = Lines(result.Competences),
            Formations = Lines(result.Formations),
            Experiences = Lines(result.Experiences),
            PointsForts = Lines(result.PointsForts),
            PointsFaibles = Lines(result.PointsFaibles),
            Modele = result.Modele
        };

        // Clear posted values so the review form shows the AI values.
        ModelState.Clear();
        return await ReviewView(review);
    }

    // POST: /CvImport/Enregistrer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enregistrer(CvReviewViewModel model)
    {
        if (!IsUploadedCv(model.CheminCV))
        {
            ModelState.AddModelError(string.Empty, "Le fichier CV est introuvable. Recommencez l'import.");
        }

        var offre = await _context.OffresEmploi.AsNoTracking().FirstOrDefaultAsync(o => o.IdOffre == model.IdOffre);
        if (offre == null)
            ModelState.AddModelError(string.Empty, "Offre introuvable.");
        else
            model.OffreTitre = offre.Titre;

        if (!ModelState.IsValid)
            return await ReviewView(model);

        var email = model.Email.Trim().ToLowerInvariant();

        // Same email = same person: update the existing candidate instead of creating a duplicate.
        var candidat = await _context.Candidats.FirstOrDefaultAsync(c => c.Email.ToLower() == email);
        if (candidat == null)
        {
            candidat = new Candidat { Email = email };
            _context.Candidats.Add(candidat);
        }

        candidat.Prenom = model.Prenom.Trim();
        candidat.Nom = model.Nom.Trim();
        candidat.Telephone = NullIfEmpty(model.Telephone);
        candidat.Adresse = NullIfEmpty(model.Adresse);
        candidat.NiveauEtude = NullIfEmpty(model.NiveauEtude);
        candidat.AnneesExperience = model.AnneesExperience;

        var candidature = new Candidature
        {
            Candidat = candidat,
            IdOffre = model.IdOffre,
            IdStatut = model.IdStatut!.Value,
            DateCandidature = model.DateCandidature,
            CheminCV = model.CheminCV,
            Commentaire = NullIfEmpty(model.Commentaire)
        };
        _context.Candidatures.Add(candidature);

        var analyse = new AnalyseCV
        {
            Candidature = candidature,
            DateAnalyse = DateTime.Now,
            CompetencesDetectees = NullIfEmpty(model.Competences),
            FormationsDetectees = NullIfEmpty(model.Formations),
            ExperiencesDetectees = NullIfEmpty(model.Experiences),
            ResumeCV = NullIfEmpty(model.Resume),
            ScoreCorrespondance = model.ScoreCorrespondance,
            ResultatAnalyse = BuildResultat(model)
        };
        _context.AnalysesCV.Add(analyse);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Saving AI CV import failed");
            ModelState.AddModelError(string.Empty,
                "L'enregistrement a échoué. Vérifiez les informations (email ou téléphone déjà utilisés ?) puis réessayez.");
            return await ReviewView(model);
        }

        TempData["SuccessMessage"] = $"Candidature de {candidat.Prenom} {candidat.Nom} enregistrée avec son analyse IA.";
        return RedirectToAction("Details", "AnalysesCV", new { id = analyse.IdAnalyseCV });
    }

    // POST: /CvImport/Annuler
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(string? cheminCV, int? idOffre)
    {
        // Delete the uploaded PDF only if no candidature uses it.
        if (IsUploadedCv(cheminCV) && !await _context.Candidatures.AnyAsync(c => c.CheminCV == cheminCV))
            _files.Delete(cheminCV);

        return RedirectToAction(nameof(Index), new { idOffre });
    }

    // ------------------------------------------------------------------

    private async Task<IActionResult> UploadView(CvUploadViewModel model)
    {
        ViewData["IdOffre"] = await LookupLists.OffresEmploiAsync(_context, model.IdOffre);
        return View(nameof(Index), model);
    }

    private async Task<IActionResult> ReviewView(CvReviewViewModel model)
    {
        ViewData["IdStatut"] = await LookupLists.StatutsAsync(_context, "Candidature", model.IdStatut);

        var email = model.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var existant = await _context.Candidats.AsNoTracking()
            .Where(c => email != "" && c.Email.ToLower() == email)
            .Select(c => c.Prenom + " " + c.Nom)
            .FirstOrDefaultAsync();
        model.CandidatExistant = existant;

        return View("Review", model);
    }

    private static bool IsUploadedCv(string? path) =>
        FileStorageService.IsStoredFile(path) && path!.StartsWith("cv/", StringComparison.Ordinal);

    private static string BuildResultat(CvReviewViewModel m)
    {
        var parts = new List<string> { $"Recommandation : {m.Recommandation}" };

        if (!string.IsNullOrWhiteSpace(m.PointsForts))
            parts.Add("Points forts :\n" + Bullets(m.PointsForts));
        if (!string.IsNullOrWhiteSpace(m.PointsFaibles))
            parts.Add("Points à améliorer :\n" + Bullets(m.PointsFaibles));
        if (!string.IsNullOrWhiteSpace(m.Modele))
            parts.Add($"Analyse générée par {m.Modele}, vérifiée par le recruteur.");

        return string.Join("\n\n", parts);
    }

    private static string Bullets(string text) =>
        string.Join("\n", text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).Select(l => "- " + l.TrimStart('-', ' ')));

    private static string Lines(IEnumerable<string> items) => string.Join("\n", items);

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
