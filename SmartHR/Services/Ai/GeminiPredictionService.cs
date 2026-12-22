using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;
using static SmartHR.Services.Ai.AiText;

namespace SmartHR.Services.Ai;

/// <summary>What the AI predicted for one employee.</summary>
public class PredictionResult
{
    /// <summary>0 to 100: how likely / how strong the predicted outcome is.</summary>
    public int Score { get; set; }

    /// <summary>"Faible", "Moyen" or "Élevé".</summary>
    public string Niveau { get; set; } = "Moyen";

    /// <summary>Short explanation of the prediction.</summary>
    public string Explication { get; set; } = string.Empty;

    public List<string> Facteurs { get; set; } = new();

    /// <summary>Concrete HR actions.</summary>
    public List<string> Recommandations { get; set; } = new();

    /// <summary>"Faible", "Moyenne" or "Bonne": how much data the AI had.</summary>
    public string Fiabilite { get; set; } = string.Empty;

    public string Modele { get; set; } = string.Empty;
}

public interface IPredictionService
{
    /// <param name="typeNom">e.g. "Risque de départ"</param>
    /// <param name="profil">Anonymized facts about the employee (label, value).</param>
    Task<PredictionResult> PredireAsync(
        string typeNom,
        string? typeDescription,
        IReadOnlyList<KeyValuePair<string, string>> profil,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// HR predictions with Gemini from an ANONYMIZED employee profile:
/// no name, email, phone, address, birth date or sex is sent.
/// </summary>
public class GeminiPredictionService : IPredictionService
{
    public static readonly string[] Niveaux = { "Faible", "Moyen", "Élevé" };

    private readonly GeminiClient _gemini;

    public GeminiPredictionService(HttpClient http, IOptions<AiOptions> options, ILogger<GeminiPredictionService> logger)
    {
        http.Timeout = TimeSpan.FromSeconds(Math.Max(10, options.Value.TimeoutSeconds));
        _gemini = new GeminiClient(http, options.Value, logger);
    }

    private const string SystemInstruction =
        "Tu es un analyste RH pour une entreprise au Maroc. Tu fais des prédictions prudentes et explicables " +
        "à partir de données RH anonymisées. Tu n'utilises QUE les données fournies, tu n'inventes rien. " +
        "Tu ne tiens jamais compte de l'âge, du sexe, de la situation familiale, de la religion, de l'origine " +
        "ou de l'état de santé. Si les données sont insuffisantes, dis-le et indique une fiabilité faible. " +
        "Ta prédiction aide un responsable RH à décider ; elle ne décide pas à sa place. " +
        "Réponds uniquement avec du JSON valide, en français.";

    public async Task<PredictionResult> PredireAsync(
        string typeNom,
        string? typeDescription,
        IReadOnlyList<KeyValuePair<string, string>> profil,
        CancellationToken cancellationToken = default)
    {
        var donnees = string.Join("\n", profil.Select(p => $"- {p.Key} : {p.Value}"));

        var prompt = $"""
            TYPE DE PRÉDICTION : {typeNom}
            {(string.IsNullOrWhiteSpace(typeDescription) ? "" : "Définition : " + typeDescription.Trim())}

            DONNÉES RH DE L'EMPLOYÉ (anonymisées, date du jour : {DateTime.Today:dd/MM/yyyy})
            {donnees}

            TÂCHE
            Estime « {typeNom} » pour cet employé et remplis le JSON :
            - score : entier de 0 à 100 (0 = très improbable / très faible, 100 = quasi certain / très fort).
            - niveau : exactement "Faible" (score < 35), "Moyen" (35 à 64) ou "Élevé" (>= 65).
            - explication : 2 à 3 phrases qui justifient le score avec les données.
            - facteurs : 3 à 5 facteurs clés tirés des données (ex. "3 absences en 12 mois").
            - recommandations : 2 à 4 actions RH concrètes et réalistes.
            - fiabilite : "Faible", "Moyenne" ou "Bonne" selon la quantité de données disponibles.
            """;

        var text = await _gemini.GenerateAsync(withSchema => new JsonObject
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
                    ["parts"] = new JsonArray { new JsonObject { ["text"] = prompt } }
                }
            },
            ["generationConfig"] = GeminiClient.GenerationConfig(withSchema ? Schema() : null)
        }, cancellationToken);

        var raw = GeminiClient.ParseJson<Raw>(text);
        var score = (int)Math.Round(Math.Clamp(raw.Score ?? 0, 0, 100));

        return new PredictionResult
        {
            Score = score,
            Niveau = MapNiveau(raw.Niveau, score),
            Explication = Text(raw.Explication, 600),
            Facteurs = Items(raw.Facteurs, 5, 150),
            Recommandations = Items(raw.Recommandations, 4, 200),
            Fiabilite = MapFiabilite(raw.Fiabilite),
            Modele = _gemini.Model
        };
    }

    private static JsonObject Schema() => ObjectSchema(new JsonObject
    {
        ["score"] = Int(),
        ["niveau"] = Str(),
        ["explication"] = Str(),
        ["facteurs"] = List(),
        ["recommandations"] = List(),
        ["fiabilite"] = Str()
    });

    private sealed class Raw
    {
        public double? Score { get; set; }
        public string? Niveau { get; set; }
        public string? Explication { get; set; }
        public List<string?>? Facteurs { get; set; }
        public List<string?>? Recommandations { get; set; }
        public string? Fiabilite { get; set; }
    }

    internal static string MapNiveau(string? value, int score)
    {
        var v = Simplify(value);
        if (v.StartsWith("eleve") || v.StartsWith("haut") || v.StartsWith("fort")) return "Élevé";
        if (v.StartsWith("moyen") || v.StartsWith("modere")) return "Moyen";
        if (v.StartsWith("faible") || v.StartsWith("bas")) return "Faible";
        return score >= 65 ? "Élevé" : score >= 35 ? "Moyen" : "Faible";
    }

    private static string MapFiabilite(string? value)
    {
        var v = Simplify(value);
        if (v.StartsWith("bon") || v.StartsWith("elev")) return "Bonne";
        if (v.StartsWith("faible") || v.StartsWith("bas")) return "Faible";
        return "Moyenne";
    }
}
