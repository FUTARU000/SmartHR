using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;

namespace SmartHR.Helpers;

/// <summary>
/// Builds the dropdown lists (SelectList) used by the Create/Edit forms,
/// so every form always shows the records that currently exist in the database.
/// Example: a newly created Departement immediately appears in the Employe form.
/// </summary>
public static class LookupLists
{
    public static async Task<SelectList> DepartementsAsync(ApplicationDbContext db, object? selected = null)
    {
        var items = await db.Departements.AsNoTracking()
            .OrderBy(d => d.Nom)
            .Select(d => new { Id = d.IdDepartement, Text = d.Nom })
            .ToListAsync();

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> PostesAsync(ApplicationDbContext db, object? selected = null)
    {
        var items = await db.Postes.AsNoTracking()
            .OrderBy(p => p.Intitule)
            .Select(p => new { Id = p.IdPoste, Text = p.Intitule })
            .ToListAsync();

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> EmployesAsync(ApplicationDbContext db, object? selected = null)
    {
        var rows = await db.Employes.AsNoTracking()
            .OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
            .Select(e => new { e.IdEmploye, e.Matricule, e.Prenom, e.Nom })
            .ToListAsync();

        var items = rows.Select(e => new
        {
            Id = e.IdEmploye,
            Text = $"{e.Matricule} - {e.Prenom} {e.Nom}"
        });

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> CandidatsAsync(ApplicationDbContext db, object? selected = null)
    {
        var rows = await db.Candidats.AsNoTracking()
            .OrderBy(c => c.Nom).ThenBy(c => c.Prenom)
            .Select(c => new { c.IdCandidat, c.Prenom, c.Nom, c.Email })
            .ToListAsync();

        var items = rows.Select(c => new
        {
            Id = c.IdCandidat,
            Text = $"{c.Prenom} {c.Nom} ({c.Email})"
        });

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> OffresEmploiAsync(ApplicationDbContext db, object? selected = null)
    {
        var items = await db.OffresEmploi.AsNoTracking()
            .OrderByDescending(o => o.DatePublication)
            .Select(o => new { Id = o.IdOffre, Text = o.Titre })
            .ToListAsync();

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> CandidaturesAsync(ApplicationDbContext db, object? selected = null)
    {
        var rows = await db.Candidatures.AsNoTracking()
            .OrderByDescending(c => c.DateCandidature)
            .Select(c => new
            {
                c.IdCandidature,
                c.Candidat.Prenom,
                c.Candidat.Nom,
                Offre = c.OffreEmploi.Titre
            })
            .ToListAsync();

        var items = rows.Select(c => new
        {
            Id = c.IdCandidature,
            Text = $"#{c.IdCandidature} - {c.Prenom} {c.Nom} / {c.Offre}"
        });

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> ObjectifsAsync(ApplicationDbContext db, object? selected = null)
    {
        var rows = await db.Objectifs.AsNoTracking()
            .OrderBy(o => o.Titre)
            .Select(o => new { o.IdObjectif, o.Titre, o.Employe.Prenom, o.Employe.Nom })
            .ToListAsync();

        var items = rows.Select(o => new
        {
            Id = o.IdObjectif,
            Text = $"{o.Titre} ({o.Prenom} {o.Nom})"
        });

        return new SelectList(items, "Id", "Text", selected);
    }

    public static async Task<SelectList> AdministrateursAsync(ApplicationDbContext db, object? selected = null)
    {
        var rows = await db.Administrateurs.AsNoTracking()
            .OrderBy(a => a.Nom)
            .Select(a => new { a.IdAdministrateur, a.Prenom, a.Nom, a.Email })
            .ToListAsync();

        var items = rows.Select(a => new
        {
            Id = a.IdAdministrateur,
            Text = $"{a.Prenom} {a.Nom} ({a.Email})"
        });

        return new SelectList(items, "Id", "Text", selected);
    }

    /// <summary>
    /// Statuses are grouped by "Domaine" (Employe, Conge, Contrat, ...).
    /// Shows only the statuses of the given domain. If none match the domain
    /// name, it shows all statuses with their domain so nothing is hidden.
    /// </summary>
    public static async Task<SelectList> StatutsAsync(ApplicationDbContext db, string domaine, object? selected = null)
    {
        var all = await db.Statuts.AsNoTracking()
            .OrderBy(s => s.Domaine).ThenBy(s => s.Libelle)
            .Select(s => new { s.IdStatut, s.Libelle, s.Domaine })
            .ToListAsync();

        var wanted = Normalize(domaine);
        var matching = all
            .Where(s =>
            {
                var d = Normalize(s.Domaine);
                return d.Length > 0 && (d.Contains(wanted) || wanted.Contains(d));
            })
            .ToList();

        var items = matching.Count > 0
            ? matching.Select(s => new { Id = s.IdStatut, Text = s.Libelle })
            : all.Select(s => new { Id = s.IdStatut, Text = $"{s.Libelle} ({s.Domaine})" });

        return new SelectList(items, "Id", "Text", selected);
    }

    // "Congé" -> "conge", "Offre d'emploi" -> "offredemploi"
    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var decomposed = value.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
                && char.IsLetterOrDigit(c))
            {
                sb.Append(char.ToLowerInvariant(c));
            }
        }

        return sb.ToString();
    }
}
