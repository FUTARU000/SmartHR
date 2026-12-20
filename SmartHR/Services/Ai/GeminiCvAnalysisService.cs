using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using SmartHR.Helpers;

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
    private readonly HttpClient _http;
    private readonly AiOptions _options;
    private readonly ILogger<GeminiCvAnalysisService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
    };

    public GeminiCvAnalysisService(HttpClient http, IOptions<AiOptions> options, ILogger<GeminiCvAnalysisService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
        _http.Timeout = TimeSpan.FromSeconds(Math.Max(10, _options.TimeoutSeconds));
    }

    public async Task<CvAnalysisResult> AnalyzeAsync(
        byte[] pdf,
        string offreTitre,
        string? offreDescription,
        string? offreCompetences,
        string? offreNiveauExperience,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new AiServiceException(
                "La clé API Gemini n'est pas configurée. Dans le dossier du projet, lancez : " +
                "dotnet user-secrets set \"Ai:ApiKey\" \"votre-clé\" puis redémarrez l'application.");
        }

        var prompt = BuildPrompt(offreTitre, offreDescription, offreCompetences, offreNiveauExperience);
        var base64 = Convert.ToBase64String(pdf);

        string responseText;
        try
        {
            responseText = await SendAsync(BuildRequest(base64, prompt, withSchema: true), cancellationToken);
        }
        catch (SchemaNotSupportedException)
        {
            // Some model versions reject "responseSchema": ask for JSON without it.
            _logger.LogWarning("Gemini rejected responseSchema, retrying with JSON mode only.");
            responseText = await SendAsync(BuildRequest(base64, prompt, withSchema: false), cancellationToken);
        }

        var raw = ParseJson(responseText);
        var result = Clean(raw);
        result.Modele = _options.Model;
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

    private static JsonObject BuildRequest(string pdfBase64, string prompt, bool withSchema)
    {
        var generationConfig = new JsonObject
        {
            ["temperature"] = 0.2,
            ["maxOutputTokens"] = 16384,
            ["responseMimeType"] = "application/json"
        };

        if (withSchema)
            generationConfig["responseSchema"] = ResponseSchema();

        return new JsonObject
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
            ["generationConfig"] = generationConfig
        };
    }

    // JSON format Gemini must follow (OpenAPI-style schema used by "responseSchema").
    private static JsonObject ResponseSchema()
    {
        static JsonObject Str() => new() { ["type"] = "STRING" };
        static JsonObject Int() => new() { ["type"] = "INTEGER" };
        static JsonObject List() => new() { ["type"] = "ARRAY", ["items"] = Str() };

        var properties = new JsonObject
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
        };

        var required = new JsonArray();
        foreach (var p in properties)
            required.Add(p.Key);

        return new JsonObject
        {
            ["type"] = "OBJECT",
            ["properties"] = properties,
            ["required"] = required
        };
    }

    // ------------------------------------------------------------------
    // HTTP call and error messages
    // ------------------------------------------------------------------

    private sealed class SchemaNotSupportedException : Exception { }

    private async Task<string> SendAsync(JsonObject body, CancellationToken cancellationToken)
    {
        var url = $"{_options.BaseUrl.TrimEnd('/')}/models/{Uri.EscapeDataString(_options.Model)}:generateContent";

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json")
        };
        request.Headers.Add("x-goog-api-key", _options.ApiKey);

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AiServiceException("L'analyse a pris trop de temps. Réessayez dans un instant.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Gemini request failed");
            throw new AiServiceException(
                "Impossible de joindre le service d'IA. Vérifiez la connexion internet du serveur.", ex);
        }

        using (response)
        {
            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var apiMessage = ReadErrorMessage(text);
                _logger.LogWarning("Gemini returned {Status}: {Message}", (int)response.StatusCode, apiMessage);

                if (response.StatusCode == HttpStatusCode.BadRequest
                    && apiMessage.Contains("schema", StringComparison.OrdinalIgnoreCase)
                    && body["generationConfig"]?["responseSchema"] != null)
                {
                    throw new SchemaNotSupportedException();
                }

                throw new AiServiceException(ErrorFor(response.StatusCode, apiMessage));
            }

            return ExtractText(text);
        }
    }

    private string ErrorFor(HttpStatusCode status, string apiMessage)
    {
        if (apiMessage.Contains("API key", StringComparison.OrdinalIgnoreCase)
            || apiMessage.Contains("API_KEY", StringComparison.OrdinalIgnoreCase))
        {
            return "La clé API Gemini est invalide. Vérifiez la valeur enregistrée dans User Secrets (Ai:ApiKey).";
        }

        return status switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                "La clé API Gemini a été refusée ou n'a pas accès à ce modèle.",
            HttpStatusCode.NotFound =>
                $"Le modèle « {_options.Model} » est introuvable. Vérifiez Ai:Model dans appsettings.json.",
            HttpStatusCode.TooManyRequests =>
                "La limite d'utilisation gratuite de Gemini est atteinte. Attendez une minute puis réessayez.",
            HttpStatusCode.RequestEntityTooLarge =>
                "Le fichier est trop volumineux pour être analysé.",
            >= HttpStatusCode.InternalServerError =>
                "Le service Gemini est momentanément indisponible. Réessayez dans quelques minutes.",
            _ => $"Le service d'IA a refusé la demande ({(int)status}). {apiMessage}"
        };
    }

    private static string ReadErrorMessage(string body)
    {
        try
        {
            return JsonNode.Parse(body)?["error"]?["message"]?.GetValue<string>() ?? body;
        }
        catch (JsonException)
        {
            return body.Length > 300 ? body[..300] : body;
        }
    }

    // Response: candidates[0].content.parts[].text (thought parts are skipped).
    private static string ExtractText(string body)
    {
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(body);
        }
        catch (JsonException ex)
        {
            throw new AiServiceException("Réponse illisible du service d'IA.", ex);
        }

        var blockReason = root?["promptFeedback"]?["blockReason"]?.GetValue<string>();
        if (!string.IsNullOrEmpty(blockReason))
            throw new AiServiceException("Le document a été refusé par le filtre de sécurité de Gemini.");

        var candidate = root?["candidates"]?.AsArray().FirstOrDefault();
        if (candidate == null)
            throw new AiServiceException("Le service d'IA n'a renvoyé aucune réponse. Réessayez.");

        var finish = candidate["finishReason"]?.GetValue<string>();
        if (finish == "MAX_TOKENS")
            throw new AiServiceException("La réponse de l'IA est incomplète (document trop long). Réessayez.");
        if (finish is not null and not "STOP")
            throw new AiServiceException($"L'IA n'a pas pu analyser ce document ({finish}).");

        var sb = new StringBuilder();
        foreach (var part in candidate["content"]?["parts"]?.AsArray() ?? new JsonArray())
        {
            if (part?["thought"]?.GetValue<bool>() == true)
                continue;

            sb.Append(part?["text"]?.GetValue<string>());
        }

        if (sb.Length == 0)
            throw new AiServiceException("Le service d'IA a renvoyé une réponse vide. Réessayez.");

        return sb.ToString();
    }

    // ------------------------------------------------------------------
    // Reading and cleaning the JSON answer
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

    private static RawResult ParseJson(string text)
    {
        var json = text.Trim();

        // Accept answers wrapped in ```json ... ``` or with text around the object.
        var start = json.IndexOf('{');
        var end = json.LastIndexOf('}');
        if (start >= 0 && end > start)
            json = json[start..(end + 1)];

        try
        {
            return JsonSerializer.Deserialize<RawResult>(json, JsonOptions)
                   ?? throw new AiServiceException("Réponse vide du service d'IA.");
        }
        catch (JsonException ex)
        {
            throw new AiServiceException("La réponse de l'IA n'est pas au format attendu. Réessayez.", ex);
        }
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

    private static string Text(string? value, int max)
    {
        var v = Regex.Replace(value ?? string.Empty, @"\s+", " ").Trim();
        return v.Length > max ? v[..max].Trim() : v;
    }

    private static List<string> Items(List<string?>? values, int maxItems) =>
        (values ?? new())
            .Select(v => Text(v, 300))
            .Where(v => v.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(maxItems)
            .ToList();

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

    // "Bac + 5 (Ingénieur)" -> "bac5ingenieur"
    private static string Simplify(string? value)
    {
        var sb = new StringBuilder();
        foreach (var c in (value ?? string.Empty).Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}
