using System.ComponentModel.DataAnnotations;

namespace SmartHR.ViewModels;

/// <summary>Step 1: upload a CV and choose the job offer.</summary>
public class CvUploadViewModel
{
    [Display(Name = "Offre d'emploi")]
    public int? IdOffre { get; set; }
}

/// <summary>
/// Step 2: everything the AI found, pre-filled and editable.
/// Nothing is saved until the recruiter submits this form.
/// </summary>
public class CvReviewViewModel
{
    // ---- Candidat ----
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [StringLength(300)]
    public string? Adresse { get; set; }

    [StringLength(100)]
    [Display(Name = "Niveau d'étude")]
    public string? NiveauEtude { get; set; }

    [Range(0, 60)]
    [Display(Name = "Années d'expérience")]
    public decimal? AnneesExperience { get; set; }

    // ---- Candidature ----
    [Required]
    public int IdOffre { get; set; }

    [Required(ErrorMessage = "Choisissez un statut.")]
    [Display(Name = "Statut")]
    public int? IdStatut { get; set; }

    [Display(Name = "Date de candidature")]
    public DateTime DateCandidature { get; set; } = DateTime.Now;

    [StringLength(1000)]
    public string? Commentaire { get; set; }

    /// <summary>Stored path of the uploaded PDF, e.g. "cv/3f2a...e1.pdf".</summary>
    [Required]
    public string CheminCV { get; set; } = string.Empty;

    // ---- Analyse (editable, one item per line) ----
    [Range(0, 100, ErrorMessage = "Le score doit être entre 0 et 100.")]
    [Display(Name = "Score de correspondance")]
    public int ScoreCorrespondance { get; set; }

    [Display(Name = "Recommandation")]
    public string Recommandation { get; set; } = string.Empty;

    [Display(Name = "Résumé du profil")]
    public string? Resume { get; set; }

    [Display(Name = "Compétences détectées")]
    public string? Competences { get; set; }

    [Display(Name = "Formations")]
    public string? Formations { get; set; }

    [Display(Name = "Expériences")]
    public string? Experiences { get; set; }

    [Display(Name = "Points forts")]
    public string? PointsForts { get; set; }

    [Display(Name = "Points à améliorer")]
    public string? PointsFaibles { get; set; }

    public string? Modele { get; set; }

    // ---- Display only ----
    public string OffreTitre { get; set; } = string.Empty;

    /// <summary>Set when a candidate with the same email already exists.</summary>
    public string? CandidatExistant { get; set; }
}
