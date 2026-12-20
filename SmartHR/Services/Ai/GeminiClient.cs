using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace SmartHR.Services.Ai;

/// <summary>
/// Shared Gemini REST call used by the AI features (CV analysis, predictions):
/// sends the request, turns HTTP errors into clear French messages, and
/// returns the text of the answer. Asks for JSON with a schema first, and
/// retries once without the schema if the model version rejects it.
/// </summary>
internal sealed class GeminiClient
{
    private readonly HttpClient _http;
    private readonly AiOptions _options;
    private readonly ILogger _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
    };

    public GeminiClient(HttpClient http, AiOptions options, ILogger logger)
    {
        _http = http;
        _options = options;
        _logger = logger;
    }

    public string Model => _options.Model;

    /// <summary>
    /// buildBody(true) must include "responseSchema", buildBody(false) must not.
    /// </summary>
    public async Task<string> GenerateAsync(Func<bool, JsonObject> buildBody, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new AiServiceException(
                "La clé API Gemini n'est pas configurée. Dans le dossier du projet, lancez : " +
                "dotnet user-secrets set \"Ai:ApiKey\" \"votre-clé\" puis redémarrez l'application.");
        }

        try
        {
            return await SendAsync(buildBody(true), cancellationToken);
        }
        catch (SchemaNotSupportedException)
        {
            _logger.LogWarning("Gemini rejected responseSchema, retrying with JSON mode only.");
            return await SendAsync(buildBody(false), cancellationToken);
        }
    }

    /// <summary>Common generationConfig: low temperature, JSON answer, optional schema.</summary>
    public static JsonObject GenerationConfig(JsonObject? schema)
    {
        var config = new JsonObject
        {
            ["temperature"] = 0.2,
            ["maxOutputTokens"] = 16384,
            ["responseMimeType"] = "application/json"
        };

        if (schema != null)
            config["responseSchema"] = schema;

        return config;
    }

    /// <summary>Reads the JSON answer, even if wrapped in ```json fences or text.</summary>
    public static T ParseJson<T>(string text) where T : class
    {
        var json = text.Trim();
        var start = json.IndexOf('{');
        var end = json.LastIndexOf('}');
        if (start >= 0 && end > start)
            json = json[start..(end + 1)];

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions)
                   ?? throw new AiServiceException("Réponse vide du service d'IA.");
        }
        catch (JsonException ex)
        {
            throw new AiServiceException("La réponse de l'IA n'est pas au format attendu. Réessayez.", ex);
        }
    }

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
}

/// <summary>Small text helpers to clean AI answers.</summary>
internal static class AiText
{
    public static string Text(string? value, int max)
    {
        var v = Regex.Replace(value ?? string.Empty, @"\s+", " ").Trim();
        return v.Length > max ? v[..max].Trim() : v;
    }

    public static List<string> Items(List<string?>? values, int maxItems, int maxLength = 300) =>
        (values ?? new())
            .Select(v => Text(v, maxLength))
            .Where(v => v.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(maxItems)
            .ToList();

    // "Bac + 5 (Ingénieur)" -> "bac5ingenieur"
    public static string Simplify(string? value)
    {
        var sb = new StringBuilder();
        foreach (var c in (value ?? string.Empty).Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }

    public static JsonObject Str() => new() { ["type"] = "STRING" };
    public static JsonObject Int() => new() { ["type"] = "INTEGER" };
    public static JsonObject List() => new() { ["type"] = "ARRAY", ["items"] = Str() };

    public static JsonObject ObjectSchema(JsonObject properties)
    {
        var required = new JsonArray();
        foreach (var p in properties)
            required.Add(p.Key);

        return new JsonObject { ["type"] = "OBJECT", ["properties"] = properties, ["required"] = required };
    }
}
