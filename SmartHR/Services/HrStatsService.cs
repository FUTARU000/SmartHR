using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;

namespace SmartHR.Services;

/// <summary>One bar or point of a chart.</summary>
public record ChartPoint(string Label, decimal Value);

/// <summary>
/// HR indicators calculated live from the database
/// (Business Intelligence page and Dashboard).
/// </summary>
public class HrStats
{
    public DateTime CalculeLe { get; set; }

    // Same fields as the DashboardBI table (saved by "Enregistrer un instantané")
    public int NombreEmployes { get; set; }
    public int NombreDepartements { get; set; }
    public int NombreCandidatures { get; set; }
    /// <summary>Employees hired in the last 12 months.</summary>
    public int NombreRecrutements { get; set; }
    /// <summary>Absences that touch the last 30 days.</summary>
    public int NombreAbsences { get; set; }
    /// <summary>Leaves that touch the last 30 days.</summary>
    public int NombreConges { get; set; }
    /// <summary>Absence working days / (employees x working days), last 30 days, in %.</summary>
    public decimal? TauxAbsence { get; set; }
    /// <summary>Average net salary of the latest payroll month.</summary>
    public decimal? SalaireMoyen { get; set; }
    public string? PeriodeSalaire { get; set; }

    // Extra indicators
    public int CongesEnCours { get; set; }
    public decimal? NoteMoyenne { get; set; }
    public decimal? ProgressionObjectifs { get; set; }
    public decimal? ScoreCvMoyen { get; set; }

    // Charts
    public List<ChartPoint> EffectifParDepartement { get; set; } = new();
    public List<ChartPoint> JoursAbsenceParMois { get; set; } = new();
    public List<ChartPoint> MasseSalarialeParMois { get; set; } = new();
    public List<ChartPoint> CandidaturesParStatut { get; set; } = new();
}

public interface IHrStatsService
{
    Task<HrStats> CalculerAsync(CancellationToken cancellationToken = default);
}

public class HrStatsService : IHrStatsService
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");
    private readonly ApplicationDbContext _db;

    public HrStatsService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<HrStats> CalculerAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var debut30 = today.AddDays(-29);
        var debut12Mois = new DateOnly(today.Year, today.Month, 1).AddMonths(-11);

        var stats = new HrStats
        {
            CalculeLe = DateTime.Now,
            NombreEmployes = await _db.Employes.CountAsync(ct),
            NombreDepartements = await _db.Departements.CountAsync(ct),
            NombreCandidatures = await _db.Candidatures.CountAsync(ct),
            NombreRecrutements = await _db.Employes.CountAsync(e => e.DateEmbauche >= today.AddMonths(-12), ct),
            NombreConges = await _db.Conges.CountAsync(c => c.DateFin >= debut30 && c.DateDebut <= today, ct),
            CongesEnCours = await _db.Conges.CountAsync(c => c.DateDebut <= today && c.DateFin >= today, ct)
        };

        // ---- Absences (last 30 days and last 12 months) ----
        var absences = await _db.Absences.AsNoTracking()
            .Where(a => a.DateFin >= debut12Mois && a.DateDebut <= today)
            .Select(a => new { a.DateDebut, a.DateFin })
            .ToListAsync(ct);

        stats.NombreAbsences = absences.Count(a => a.DateFin >= debut30 && a.DateDebut <= today);

        var joursOuvres30 = JoursOuvres(debut30, today);
        if (stats.NombreEmployes > 0 && joursOuvres30 > 0)
        {
            var joursAbsence = absences.Sum(a => JoursOuvres(Max(a.DateDebut, debut30), Min(a.DateFin, today)));
            stats.TauxAbsence = Math.Round(100m * joursAbsence / (stats.NombreEmployes * joursOuvres30), 2);
        }

        foreach (var mois in Mois12(debut12Mois))
        {
            var fin = mois.AddMonths(1).AddDays(-1);
            var jours = absences.Sum(a => JoursOuvres(Max(a.DateDebut, mois), Min(a.DateFin, fin)));
            stats.JoursAbsenceParMois.Add(new ChartPoint(Libelle(mois), jours));
        }

        // ---- Payroll ----
        var cle12 = debut12Mois.Year * 100 + debut12Mois.Month;
        var salaires = await _db.Salaires.AsNoTracking()
            .Where(s => s.Annee * 100 + s.Mois >= cle12)
            .Select(s => new { s.Annee, s.Mois, s.SalaireNet })
            .ToListAsync(ct);

        foreach (var mois in Mois12(debut12Mois))
        {
            var total = salaires.Where(s => s.Annee == mois.Year && s.Mois == mois.Month).Sum(s => s.SalaireNet);
            stats.MasseSalarialeParMois.Add(new ChartPoint(Libelle(mois), total));
        }

        var dernier = await _db.Salaires.AsNoTracking()
            .OrderByDescending(s => s.Annee).ThenByDescending(s => s.Mois)
            .Select(s => new { s.Annee, s.Mois })
            .FirstOrDefaultAsync(ct);

        if (dernier != null)
        {
            stats.SalaireMoyen = Math.Round(await _db.Salaires
                .Where(s => s.Annee == dernier.Annee && s.Mois == dernier.Mois)
                .AverageAsync(s => s.SalaireNet, ct), 2);
            stats.PeriodeSalaire = Libelle(new DateOnly(dernier.Annee, dernier.Mois, 1));
        }

        // ---- Departments and applications ----
        stats.EffectifParDepartement = (await _db.Departements.AsNoTracking()
                .Select(d => new { d.Nom, Total = _db.Employes.Count(e => e.IdDepartement == d.IdDepartement) })
                .ToListAsync(ct))
            .OrderByDescending(d => d.Total).ThenBy(d => d.Nom)
            .Select(d => new ChartPoint(d.Nom, d.Total))
            .ToList();

        stats.CandidaturesParStatut = (await _db.Candidatures.AsNoTracking()
                .GroupBy(c => c.Statut.Libelle)
                .Select(g => new { Statut = g.Key, Total = g.Count() })
                .ToListAsync(ct))
            .OrderByDescending(g => g.Total)
            .Select(g => new ChartPoint(g.Statut, g.Total))
            .ToList();

        // ---- Performance and AI ----
        if (await _db.Evaluations.AnyAsync(ct))
            stats.NoteMoyenne = Math.Round(await _db.Evaluations.AverageAsync(e => e.Note, ct), 2);

        if (await _db.Objectifs.AnyAsync(ct))
            stats.ProgressionObjectifs = Math.Round(await _db.Objectifs.AverageAsync(o => o.PourcentageProgression, ct), 0);

        if (await _db.AnalysesCV.AnyAsync(a => a.ScoreCorrespondance != null, ct))
            stats.ScoreCvMoyen = Math.Round(await _db.AnalysesCV
                .Where(a => a.ScoreCorrespondance != null)
                .AverageAsync(a => a.ScoreCorrespondance!.Value, ct), 0);

        return stats;
    }

    // Monday to Friday between two dates (inclusive). 0 if the range is empty.
    internal static int JoursOuvres(DateOnly debut, DateOnly fin)
    {
        if (fin < debut) return 0;

        var jours = 0;
        for (var d = debut; d <= fin; d = d.AddDays(1))
        {
            if (d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
                jours++;
        }
        return jours;
    }

    private static IEnumerable<DateOnly> Mois12(DateOnly premier) =>
        Enumerable.Range(0, 12).Select(i => premier.AddMonths(i));

    private static string Libelle(DateOnly mois) =>
        Fr.TextInfo.ToTitleCase(mois.ToString("MMM yyyy", Fr));

    private static DateOnly Max(DateOnly a, DateOnly b) => a > b ? a : b;
    private static DateOnly Min(DateOnly a, DateOnly b) => a < b ? a : b;
}
