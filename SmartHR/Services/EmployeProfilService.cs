using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;

namespace SmartHR.Services;

/// <summary>
/// Builds the ANONYMIZED facts about one employee that are sent to the AI
/// for a prediction. The same list is shown on screen, so HR can see exactly
/// what was shared. Never included: name, matricule, email, phone, address,
/// birth date, sex.
/// </summary>
public interface IEmployeProfilService
{
    Task<List<KeyValuePair<string, string>>> ConstruireAsync(int idEmploye, CancellationToken cancellationToken = default);
}

public class EmployeProfilService : IEmployeProfilService
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");
    private readonly ApplicationDbContext _db;

    public EmployeProfilService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<KeyValuePair<string, string>>> ConstruireAsync(int idEmploye, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var debut12 = today.AddMonths(-12);
        var profil = new List<KeyValuePair<string, string>>();
        void Add(string label, string value) => profil.Add(new(label, value));

        var e = await _db.Employes.AsNoTracking()
            .Where(x => x.IdEmploye == idEmploye)
            .Select(x => new
            {
                x.DateEmbauche,
                x.NiveauEtude,
                Departement = x.Departement.Nom,
                Poste = x.Poste.Intitule,
                x.Poste.SalaireMin,
                x.Poste.SalaireMax,
                Statut = x.Statut.Libelle
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Employé introuvable.");

        // ---- Position ----
        var mois = (today.Year - e.DateEmbauche.Year) * 12 + today.Month - e.DateEmbauche.Month;
        Add("Ancienneté", mois >= 12 ? $"{mois / 12} an(s) et {mois % 12} mois" : $"{Math.Max(mois, 0)} mois");
        Add("Département", e.Departement);
        Add("Poste", e.Poste);
        Add("Statut actuel", e.Statut);
        Add("Niveau d'étude", e.NiveauEtude ?? "non renseigné");

        // ---- Contract ----
        var contrat = await _db.Contrats.AsNoTracking()
            .Where(c => c.IdEmploye == idEmploye)
            .OrderByDescending(c => c.DateDebut)
            .Select(c => new { c.TypeContrat, c.DateFin })
            .FirstOrDefaultAsync(ct);

        if (contrat == null)
        {
            Add("Contrat", "aucun contrat enregistré");
        }
        else if (contrat.DateFin is DateOnly fin)
        {
            var jours = fin.DayNumber - today.DayNumber;
            Add("Contrat", jours >= 0
                ? $"{contrat.TypeContrat}, se termine dans {jours} jours"
                : $"{contrat.TypeContrat}, terminé depuis {-jours} jours");
        }
        else
        {
            Add("Contrat", $"{contrat.TypeContrat}, sans date de fin");
        }

        // ---- Pay ----
        var cle12 = debut12.Year * 100 + debut12.Month;
        var salaires = await _db.Salaires.AsNoTracking()
            .Where(s => s.IdEmploye == idEmploye && s.Annee * 100 + s.Mois >= cle12)
            .OrderBy(s => s.Annee).ThenBy(s => s.Mois)
            .Select(s => s.SalaireNet)
            .ToListAsync(ct);

        if (salaires.Count == 0)
        {
            Add("Salaire", "aucune fiche de paie sur 12 mois");
        }
        else
        {
            var dernier = salaires[^1];
            var evolution = salaires[0] > 0 ? Math.Round(100 * (dernier - salaires[0]) / salaires[0], 1) : 0;
            Add("Salaire net (dernier mois)", $"{dernier.ToString("N0", Fr)} MAD");
            Add("Évolution du salaire sur 12 mois", $"{evolution.ToString("+0.#;-0.#;0", Fr)} % ({salaires.Count} fiches de paie)");

            if (e.SalaireMin is decimal min && e.SalaireMax is decimal max && max > min)
            {
                var position = dernier <= min ? "en bas de la fourchette du poste"
                    : dernier >= max ? "en haut de la fourchette du poste"
                    : "dans la fourchette du poste";
                Add("Position salariale", position);
            }
        }

        var primes = await _db.Primes.AsNoTracking()
            .Where(p => p.IdEmploye == idEmploye && p.DateAttribution >= debut12)
            .Select(p => p.Montant)
            .ToListAsync(ct);
        Add("Primes sur 12 mois", primes.Count == 0 ? "aucune" : $"{primes.Count} prime(s), total {primes.Sum().ToString("N0", Fr)} MAD");

        // ---- Absences and leave ----
        var absences = await _db.Absences.AsNoTracking()
            .Where(a => a.IdEmploye == idEmploye && a.DateFin >= debut12)
            .Select(a => new { a.DateDebut, a.DateFin, a.TypeAbsence })
            .ToListAsync(ct);

        if (absences.Count == 0)
        {
            Add("Absences sur 12 mois", "aucune");
        }
        else
        {
            var jours = absences.Sum(a => HrStatsService.JoursOuvres(a.DateDebut < debut12 ? debut12 : a.DateDebut, a.DateFin > today ? today : a.DateFin));
            var types = string.Join(", ", absences.GroupBy(a => a.TypeAbsence).Select(g => $"{g.Key} ×{g.Count()}"));
            Add("Absences sur 12 mois", $"{absences.Count} absence(s), {jours} jour(s) ouvré(s) : {types}");
        }

        var conges = await _db.Conges.AsNoTracking()
            .Where(c => c.IdEmploye == idEmploye && c.DateFin >= debut12)
            .Select(c => new { c.DateDebut, c.DateFin })
            .ToListAsync(ct);
        Add("Congés sur 12 mois", conges.Count == 0
            ? "aucun"
            : $"{conges.Count} congé(s), {conges.Sum(c => HrStatsService.JoursOuvres(c.DateDebut, c.DateFin))} jour(s) ouvré(s)");

        // ---- Performance ----
        var notes = await _db.Evaluations.AsNoTracking()
            .Where(v => v.IdEmploye == idEmploye)
            .OrderByDescending(v => v.DateEvaluation)
            .Take(4)
            .Select(v => new { v.DateEvaluation, v.Note })
            .ToListAsync(ct);
        Add("Dernières évaluations", notes.Count == 0
            ? "aucune"
            : string.Join(", ", notes.Select(n => $"{n.Note.ToString("0.##", Fr)}/20 ({n.DateEvaluation:MM/yyyy})")));

        var objectifs = await _db.Objectifs.AsNoTracking()
            .Where(o => o.IdEmploye == idEmploye)
            .Select(o => new { o.PourcentageProgression, o.DateFin })
            .ToListAsync(ct);
        if (objectifs.Count == 0)
        {
            Add("Objectifs", "aucun");
        }
        else
        {
            var atteints = objectifs.Count(o => o.PourcentageProgression >= 100);
            var retard = objectifs.Count(o => o.DateFin < today && o.PourcentageProgression < 100);
            var moyenne = Math.Round(objectifs.Average(o => o.PourcentageProgression));
            Add("Objectifs", $"{objectifs.Count} au total, {atteints} atteint(s), {retard} en retard, progression moyenne {moyenne} %");
        }

        return profil;
    }
}
