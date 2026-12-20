using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SmartHR.Helpers;

/// <summary>
/// Fixed option lists used by the forms (contract types, leave types, ...),
/// based on Moroccan labour practice (Code du travail).
/// Change a list here and every form that uses it is updated.
/// </summary>
public static class Choices
{
    // Contrats and Offres d'emploi
    public static readonly string[] TypesContrat =
    {
        "CDI - Contrat à durée indéterminée",
        "CDD - Contrat à durée déterminée",
        "CDD saisonnier",
        "Contrat de travail temporaire (Intérim)",
        "Contrat ANAPEC (Idmaj)",
        "Contrat de stage",
        "Contrat de chantier",
        "Contrat à temps partiel",
        "Freelance / Prestation de service"
    };

    // Congés
    public static readonly string[] TypesConge =
    {
        "Congé annuel payé",
        "Congé de maladie",
        "Congé de maternité",
        "Congé de paternité",
        "Congé de mariage",
        "Congé pour décès",
        "Congé pour circoncision",
        "Congé pour opération chirurgicale (conjoint ou enfant)",
        "Congé sans solde",
        "Congé exceptionnel"
    };

    // Absences
    public static readonly string[] TypesAbsence =
    {
        "Maladie (certificat médical)",
        "Accident de travail",
        "Absence autorisée",
        "Absence justifiée",
        "Absence non justifiée",
        "Retard",
        "Mise à pied",
        "Événement familial"
    };

    // Offres d'emploi
    public static readonly string[] NiveauxExperience =
    {
        "Débutant (moins d'un an)",
        "1 à 2 ans",
        "3 à 5 ans",
        "5 à 10 ans",
        "Plus de 10 ans"
    };

    // Employés and Candidats (Moroccan education levels)
    public static readonly string[] NiveauxEtude =
    {
        "Sans diplôme",
        "Niveau Bac",
        "Baccalauréat",
        "Bac+2 (DTS, BTS, DUT, DEUG)",
        "Bac+3 (Licence)",
        "Bac+5 (Master, Diplôme d'ingénieur)",
        "Doctorat"
    };

    // Entretiens
    public static readonly string[] TypesEntretien =
    {
        "Entretien téléphonique",
        "Entretien en visioconférence",
        "Entretien RH",
        "Entretien technique",
        "Test pratique / Mise en situation",
        "Entretien avec le manager",
        "Entretien final"
    };

    /// <summary>
    /// Options for a text field. If the record already has a value that is
    /// not in the list (older data), it is kept as an extra option.
    /// </summary>
    public static SelectList For(IEnumerable<string> values, string? current = null)
    {
        var list = values.ToList();

        if (!string.IsNullOrWhiteSpace(current) && !list.Contains(current))
            list.Insert(0, current);

        return new SelectList(list, current);
    }

    public static SelectList Mois(int? selected = null)
    {
        var fr = new CultureInfo("fr-FR");
        var items = Enumerable.Range(1, 12).Select(m => new
        {
            Value = m,
            Text = fr.TextInfo.ToTitleCase(fr.DateTimeFormat.GetMonthName(m))
        });

        return new SelectList(items, "Value", "Text", selected);
    }

    public static SelectList Annees(int? selected = null)
    {
        var thisYear = DateTime.Today.Year;
        var years = Enumerable.Range(thisYear - 5, 7).Reverse().ToList();

        if (selected is int y && y > 0 && !years.Contains(y))
            years.Add(y);

        return new SelectList(years, selected ?? thisYear);
    }

    /// <summary>
    /// 0 to 20 years. AnneesExperience is a decimal column, so the
    /// selected option is set here instead of by asp-for.
    /// </summary>
    public static List<SelectListItem> AnneesExperience(decimal? current = null)
    {
        var items = new List<SelectListItem>
        {
            new("-- Choisir --", "", current == null)
        };

        for (var i = 0; i <= 20; i++)
        {
            var text = i switch
            {
                0 => "Moins d'un an",
                1 => "1 an",
                20 => "20 ans et plus",
                _ => $"{i} ans"
            };

            items.Add(new SelectListItem(text, i.ToString(CultureInfo.InvariantCulture), current == i));
        }

        // Older value like 2.5 years: keep it as an option.
        if (current is decimal c && (c != decimal.Truncate(c) || c < 0 || c > 20))
        {
            items.Insert(1, new SelectListItem(
                $"{c.ToString(CultureInfo.CurrentCulture)} ans",
                c.ToString(CultureInfo.CurrentCulture),
                true));
        }

        return items;
    }
}
