namespace SmartHR.Services.Ai;

/// <summary>
/// Settings from the "Ai" section of appsettings.json.
/// The API key is NOT stored there: set it with User Secrets
///   dotnet user-secrets set "Ai:ApiKey" "your-key"
/// </summary>
public class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>Only "Gemini" for now. Another provider can be added later.</summary>
    public string Provider { get; set; } = "Gemini";

    /// <summary>Gemini model id, e.g. "gemini-3.5-flash" (free tier).</summary>
    public string Model { get; set; } = "gemini-3.5-flash";

    /// <summary>Read from User Secrets (development) or environment variables.</summary>
    public string? ApiKey { get; set; }

    public int TimeoutSeconds { get; set; } = 90;

    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta";
}
