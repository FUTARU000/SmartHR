using System.ComponentModel.DataAnnotations;

namespace SmartHR.ViewModels;

/// <summary>Step 1: choose the employee and the prediction type.</summary>
public class PredictionRequestViewModel
{
    [Display(Name = "Employé")]
    public int? IdEmploye { get; set; }

    [Display(Name = "Type de prédiction")]
    public int? IdTypePrediction { get; set; }
}

/// <summary>Step 2: the AI result, editable, saved only when HR clicks Save.</summary>
public class PredictionReviewViewModel
{
    [Required]
    public int IdEmploye { get; set; }

    [Required]
    public int IdTypePrediction { get; set; }

    [Range(0, 100, ErrorMessage = "Le score doit être entre 0 et 100.")]
    public int Score { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Niveau")]
    public string NiveauRisque { get; set; } = "Moyen";

    [Required(ErrorMessage = "Le résultat est obligatoire.")]
    [StringLength(1000, ErrorMessage = "1000 caractères maximum.")]
    [Display(Name = "Résultat et facteurs")]
    public string Resultat { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "1000 caractères maximum.")]
    [Display(Name = "Recommandations")]
    public string? Recommandation { get; set; }

    [StringLength(50)]
    public string? VersionModele { get; set; }

    // Display only
    public string EmployeNom { get; set; } = string.Empty;
    public string TypeNom { get; set; } = string.Empty;
    public string? Fiabilite { get; set; }

    /// <summary>The anonymized data that was sent to the AI ("label : value").</summary>
    public List<string> Profil { get; set; } = new();
}
