using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using SmartHR.Helpers;
using static SmartHR.Services.Ai.AiText;

namespace SmartHR.Services.Ai;

/// <summary>
/// CV analysis with Google Gemini (REST API, no extra NuGet package).
///
/// 1. The PDF is sent as base64 "inlineData" with the job offer.
/// 2. Gemini is asked to answer in JSON that follows a fixed schema.
/// 3. The answer is checked and cleaned (lengths, dropdown values, score 0-100)
///    before it is shown to the recruiter, who reviews it and clicks Save.
///
/// Free tier note: Google may use free-tier prompts to improve its products,
/// so use test CVs, or a paid tier for real candidates.
/// </summary>
public partial class GeminiCvAnalysisService : ICvAnalysisService
{
    private readonly GeminiClient _gemini;

    public GeminiCvAnalysisService(HttpClient http, IOptions<AiOptions> options, ILogger<GeminiCvAnalysisService> logger)
    {
        http.Timeout = TimeSpan.FromSeconds(Math.Max(10, options.Value.TimeoutSeconds));
        _gemini = new GeminiClient(http, options.Value, logger);
    }

    public async Task<CvAnalysisResult> AnalyzeAsync(
        byte[] pdf,
        string offreTitre,
        string? offreDescription,
        string? offreCompetences,
        string? offreNiveauExperience,
        CancellationToken cancellationToken = default)
    {
        var prompt = BuildPrompt(offreTitre, offreDescription, offreCompetences, offreNiveauExperience);
        var base64 = Convert.ToBase64String(pdf);

        var text = await _gemini.GenerateAsync(withSchema => BuildRequest(base64, prompt, withSchema), cancellationToken);

        var result = Clean(GeminiClient.ParseJson<RawResult>(text));
        result.Modele = _gemini.Model;
        return result;
    }

    // ------------------------------------------------------------------
    // Request
    // ------------------------------------------------------------------

    private const string SystemInstruction =
        "Tu es un assistant de recrutement pour une plateforme RH au Maroc. " +
        "Tu lis un CV et tu le compares à une offre d'emploi. " +
        "Tu n'inventes jamais d'information : si une donnée n'est pas dans le CV, laisse le champ vide. " +
        "Tu restes objectif : n'utilise jamais l'âge, le sexe, la situation familiale, la religion, " +
        "l'origine, la nationalité ou une photo pour évaluer un candidat. " +
        "Réponds uniquement avec du JSON valide, en français.";

    private static string BuildPrompt(string titre, string? description, string? competences, string? niveau)
    {
        var niveaux = string.Join(" | ", Choices.NiveauxEtude);

        return $"""
            OFFRE D'EMPLOI
            Titre : {titre}
            Niveau d'expérience demandé : {Or(niveau)}
            Compétences requises : {Or(competences)}
            Description : {Or(description)}

            TÂCHE
            Lis le CV joint (PDF) et remplis le JSON demandé :
            - prenom, nom, email, telephone, adresse : copiés du CV ("" si absent).
            - niveauEtude : le plus haut diplôme obtenu, choisi EXACTEMENT dans cette liste : {niveaux}. "" si inconnu.
            - anneesExperience : années d'expérience professionnelle totales (nombre entier, stages compris pour moitié). -1 si inconnu.
            - competences : compétences techniques et transversales trouvées dans le CV (max 20).
            - formations : diplômes et formations, une ligne chacun avec établissement et année si présents.
            - experiences : postes occupés, une ligne chacun : poste, entreprise, période.
            - resume : résumé du profil en 3 à 4 phrases.
            - scoreCorrespondance : entier de 0 à 100 indiquant l'adéquation du CV avec l'offre
              (compétences requises 50 %, niveau d'expérience 25 %, formation 15 %, autres atouts 10 %).
            - recommandation : exactement "Retenir" (score >= 70), "À étudier" (40 à 69) ou "Ne pas retenir" (< 40).
            - pointsForts : 2 à 4 points forts du candidat pour CETTE offre.
            - pointsFaibles : 1 à 4 écarts ou compétences manquantes pour CETTE offre.
            """;

        static string Or(string? v) => string.IsNullOrWhiteSpace(v) ? "non précisé" : v.Trim();
    }

    private static JsonObject BuildRequest(string pdfBase64, string prompt, bool withSchema) => new()
    {
        ["systemInstruction"] = new JsonObject
        {
            ["parts"] = new JsonArray { new JsonObject { ["text"] = SystemInstruction } }
        },
        ["contents"] = new JsonArray
        {
            new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray
                {
                    new JsonObject
                    {
                        ["inlineData"] = new JsonObject
                        {
                            ["mimeType"] = "application/pdf",
                            ["data"] = pdfBase64
                        }
                    },
                    new JsonObject { ["text"] = prompt }
                }
            }
        },
        ["generationConfig"] = GeminiClient.GenerationConfig(withSchema ? ResponseSchema() : null)
    };

    // JSON format Gemini must follow (OpenAPI-style schema used by "responseSchema").
    private static JsonObject ResponseSchema() => ObjectSchema(new JsonObject
    {
        ["prenom"] = Str(),
        ["nom"] = Str(),
        ["email"] = Str(),
        ["telephone"] = Str(),
        ["adresse"] = Str(),
        ["niveauEtude"] = Str(),
        ["anneesExperience"] = Int(),
        ["competences"] = List(),
        ["formations"] = List(),
        ["experiences"] = List(),
        ["resume"] = Str(),
        ["scoreCorrespondance"] = Int(),
        ["recommandation"] = Str(),
        ["pointsForts"] = List(),
        ["pointsFaibles"] = List()
    });

    // ------------------------------------------------------------------
    // Cleaning the JSON answer
    // ------------------------------------------------------------------

    private sealed class RawResult
    {
        public string? Prenom { get; set; }
        public string? Nom { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public string? Adresse { get; set; }
        public string? NiveauEtude { get; set; }
        public double? AnneesExperience { get; set; }
        public List<string?>? Competences { get; set; }
        public List<string?>? Formations { get; set; }
        public List<string?>? Experiences { get; set; }
        public string? Resume { get; set; }
        public double? ScoreCorrespondance { get; set; }
        public string? Recommandation { get; set; }
        public List<string?>? PointsForts { get; set; }
        public List<string?>? PointsFaibles { get; set; }
    }

    private static CvAnalysisResult Clean(RawResult raw)
    {
        var score = (int)Math.Round(Math.Clamp(raw.ScoreCorrespondance ?? 0, 0, 100));

        return new CvAnalysisResult
        {
            Prenom = Text(raw.Prenom, 100),
            Nom = Text(raw.Nom, 100),
            Email = CleanEmail(raw.Email),
            Telephone = Text(raw.Telephone, 30),
            Adresse = Text(raw.Adresse, 300),
            NiveauEtude = MapNiveauEtude(raw.NiveauEtude),
            AnneesExperience = raw.AnneesExperience is double y && y >= 0
                ? (int)Math.Round(Math.Min(y, 20))
                : null,
            Competences = Items(raw.Competences, 25),
            Formations = Items(raw.Formations, 15),
            Experiences = Items(raw.Experiences, 15),
            Resume = Text(raw.Resume, 2000),
            ScoreCorrespondance = score,
            Recommandation = MapRecommandation(raw.Recommandation, score),
            PointsForts = Items(raw.PointsForts, 6),
            PointsFaibles = Items(raw.PointsFaibles, 6)
        };
    }

    private static string CleanEmail(string? value)
    {
        var v = Text(value, 150).ToLowerInvariant();
        return EmailRegex().IsMatch(v) ? v : string.Empty;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    /// <summary>Maps any answer ("Master", "Bac+2 (BTS)", "Ingénieur"...) to a dropdown value.</summary>
    internal static string MapNiveauEtude(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var exact = Choices.NiveauxEtude.FirstOrDefault(n => string.Equals(n, value.Trim(), StringComparison.OrdinalIgnoreCase));
        if (exact != null)
            return exact;

        var v = Simplify(value);

        if (v.Contains("doctor") || v.Contains("phd")) return Choices.NiveauxEtude[6];
        if (v.Contains("bac5") || v.Contains("master") || v.Contains("ingenieur") || v.Contains("mba") || v.Contains("bac6"))
            return Choices.NiveauxEtude[5];
        if (v.Contains("bac3") || v.Contains("bac4") || v.Contains("licence") || v.Contains("bachelor"))
            return Choices.NiveauxEtude[4];
        if (v.Contains("bac2") || v.Contains("dts") || v.Contains("bts") || v.Contains("dut") || v.Contains("deug")
            || v.Contains("technicienspecialise"))
            return Choices.NiveauxEtude[3];
        if (v.Contains("niveaubac")) return Choices.NiveauxEtude[1];
        if (v.Contains("bac")) return Choices.NiveauxEtude[2];
        if (v.Contains("sans")) return Choices.NiveauxEtude[0];

        return string.Empty;
    }

    internal static string MapRecommandation(string? value, int score)
    {
        var v = Simplify(value);
        if (v.Contains("nepas") || v.Contains("rejet")) return "Ne pas retenir";
        if (v.Contains("etudier")) return "À étudier";
        if (v.Contains("retenir") || v.Contains("retenu")) return "Retenir";

        return score >= 70 ? "Retenir" : score >= 40 ? "À étudier" : "Ne pas retenir";
    }
}
