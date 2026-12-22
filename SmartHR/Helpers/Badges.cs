using System.Globalization;
using System.Text;

namespace SmartHR.Helpers;

/// <summary>
/// Picks the color of a status badge (CSS class "hr-badge success|info|warning|danger|primary")
/// from the text of a status or result, so badges stay consistent across modules.
/// </summary>
public static class Badges
{
    public static string ForStatus(string? libelle)
    {
        var v = Simplify(libelle);

        if (v.Length == 0) return "";
        // Negative words first: "inactif" must not match "actif".
        if (Has(v, "retard", "annul", "echou", "refus", "rejet", "inactif", "absent", "licenci", "nonretenu"))
            return "danger";
        if (Has(v, "termin", "atteint", "realis", "valid", "approuv", "accept", "actif", "retenu", "embauch", "present"))
            return "success";
        if (Has(v, "attente", "noncommenc", "afaire", "brouillon", "suspend", "conge"))
            return "warning";
        if (Has(v, "cours", "ouvert", "publi", "entretien"))
            return "info";

        return "primary";
    }

    /// <summary>Evaluation note out of 20.</summary>
    public static (string Css, string Label) ForNote(decimal note) => note switch
    {
        >= 16 => ("success", "Excellent"),
        >= 12 => ("info", "Bien"),
        >= 10 => ("warning", "Moyen"),
        _ => ("danger", "Insuffisant")
    };

    /// <summary>AI risk level: Faible / Moyen / Élevé.</summary>
    public static string ForRisque(string? niveau)
    {
        var v = Simplify(niveau);
        if (v.StartsWith("eleve") || v.StartsWith("haut") || v.StartsWith("fort")) return "danger";
        if (v.StartsWith("moyen") || v.StartsWith("modere")) return "warning";
        if (v.StartsWith("faible") || v.StartsWith("bas")) return "success";
        return "";
    }

    /// <summary>
    /// Prediction level badge. For a risk ("Risque de départ") high is bad (red);
    /// for a potential ("Potentiel de promotion") high is good (green).
    /// </summary>
    public static string ForNiveau(string? niveau, string? typeNom)
    {
        var risque = Simplify(typeNom).Contains("risque") || string.IsNullOrEmpty(typeNom);
        var v = Simplify(niveau);
        var level = v.StartsWith("eleve") || v.StartsWith("haut") || v.StartsWith("fort") ? 2
            : v.StartsWith("moyen") || v.StartsWith("modere") ? 1
            : v.StartsWith("faible") || v.StartsWith("bas") ? 0
            : -1;

        return level switch
        {
            2 => risque ? "danger" : "success",
            1 => risque ? "warning" : "info",
            0 => risque ? "success" : "warning",
            _ => ""
        };
    }

    private static bool Has(string value, params string[] words) => words.Any(value.Contains);

    private static string Simplify(string? value)
    {
        var sb = new StringBuilder();
        foreach (var c in (value ?? "").Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}
