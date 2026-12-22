using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;
using SmartHR.Models;
using SmartHR.Services;
using System.Diagnostics;

namespace SmartHR.Controllers
{
    /// <summary>One line of the "Activité récente" feed on the dashboard.</summary>
    public record ActiviteRecente(DateTime Date, string Icone, string Texte, string Controleur, int Id);

    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHrStatsService _stats;

        public HomeController(ApplicationDbContext context, IHrStatsService stats)
        {
            _context = context;
            _stats = stats;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            ViewData["Activites"] = await ActivitesRecentesAsync(cancellationToken);
            return View(await _stats.CalculerAsync(cancellationToken));
        }

        // Latest records of several modules, newest first.
        private async Task<List<ActiviteRecente>> ActivitesRecentesAsync(CancellationToken ct)
        {
            const int n = 6;
            var items = new List<ActiviteRecente>();

            items.AddRange((await _context.Employes.AsNoTracking()
                    .OrderByDescending(e => e.DateCreation).Take(n)
                    .Select(e => new { e.DateCreation, e.Prenom, e.Nom, e.IdEmploye }).ToListAsync(ct))
                .Select(e => new ActiviteRecente(e.DateCreation, "bi-person-plus", $"Nouvel employé : {e.Prenom} {e.Nom}", "Employes", e.IdEmploye)));

            items.AddRange((await _context.Conges.AsNoTracking()
                    .OrderByDescending(c => c.DateDemande).Take(n)
                    .Select(c => new { c.DateDemande, c.TypeConge, c.Employe.Prenom, c.Employe.Nom, c.IdConge }).ToListAsync(ct))
                .Select(c => new ActiviteRecente(c.DateDemande, "bi-calendar-check", $"{c.TypeConge} demandé par {c.Prenom} {c.Nom}", "Conges", c.IdConge)));

            items.AddRange((await _context.Candidatures.AsNoTracking()
                    .OrderByDescending(c => c.DateCandidature).Take(n)
                    .Select(c => new { c.DateCandidature, c.Candidat.Prenom, c.Candidat.Nom, Offre = c.OffreEmploi.Titre, c.IdCandidature }).ToListAsync(ct))
                .Select(c => new ActiviteRecente(c.DateCandidature, "bi-send", $"Candidature de {c.Prenom} {c.Nom} ({c.Offre})", "Candidatures", c.IdCandidature)));

            items.AddRange((await _context.AnalysesCV.AsNoTracking()
                    .OrderByDescending(a => a.DateAnalyse).Take(n)
                    .Select(a => new { a.DateAnalyse, a.ScoreCorrespondance, a.IdAnalyseCV }).ToListAsync(ct))
                .Select(a => new ActiviteRecente(a.DateAnalyse, "bi-stars", $"Analyse IA d'un CV : score {a.ScoreCorrespondance:0}/100", "AnalysesCV", a.IdAnalyseCV)));

            items.AddRange((await _context.PredictionsIA.AsNoTracking()
                    .OrderByDescending(p => p.DatePrediction).Take(n)
                    .Select(p => new { p.DatePrediction, p.NiveauRisque, p.Employe.Prenom, p.Employe.Nom, p.IdPrediction }).ToListAsync(ct))
                .Select(p => new ActiviteRecente(p.DatePrediction, "bi-robot", $"Prédiction IA pour {p.Prenom} {p.Nom} : {p.NiveauRisque ?? "—"}", "PredictionsIA", p.IdPrediction)));

            return items.OrderByDescending(i => i.Date).Take(8).ToList();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
