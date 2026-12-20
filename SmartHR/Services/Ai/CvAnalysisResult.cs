namespace SmartHR.Services.Ai;

/// <summary>
/// What the AI extracted from one CV, compared to one job offer.
/// Every value is checked and cleaned by the service before it reaches the forms.
/// </summary>
public class CvAnalysisResult
{
    // Candidate
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;

    /// <summary>One of Choices.NiveauxEtude, or empty if unknown.</summary>
    public string NiveauEtude { get; set; } = string.Empty;

    /// <summary>0 to 20 (20 = "20 ans et plus"), null if unknown.</summary>
    public int? AnneesExperience { get; set; }

    // Analysis
    public List<string> Competences { get; set; } = new();
    public List<string> Formations { get; set; } = new();
    public List<string> Experiences { get; set; } = new();
    public string Resume { get; set; } = string.Empty;

    /// <summary>0 to 100: how well the CV matches the job offer.</summary>
    public int ScoreCorrespondance { get; set; }

    /// <summary>"Retenir", "À étudier" or "Ne pas retenir".</summary>
    public string Recommandation { get; set; } = string.Empty;

    public List<string> PointsForts { get; set; } = new();
    public List<string> PointsFaibles { get; set; } = new();

    /// <summary>Model that produced the analysis, e.g. "gemini-3.5-flash".</summary>
    public string Modele { get; set; } = string.Empty;
}

/// <summary>
/// Error with a message that can be shown to the recruiter as is.
/// </summary>
public class AiServiceException : Exception
{
    public AiServiceException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>
/// Reads a CV (PDF) and compares it to a job offer.
/// </summary>
public interface ICvAnalysisService
{
    Task<CvAnalysisResult> AnalyzeAsync(
        byte[] pdf,
        string offreTitre,
        string? offreDescription,
        string? offreCompetences,
        string? offreNiveauExperience,
        CancellationToken cancellationToken = default);
}
