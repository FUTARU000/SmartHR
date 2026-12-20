using SmartHR.Services;

namespace SmartHR.ViewModels;

/// <summary>One chart card: a Chart.js canvas plus a data table for accessibility.</summary>
public record ChartCardModel(
    string Titre,
    string SousTitre,
    string Type,              // "bar", "hbar" or "line"
    string Format,            // "number", "currency" or "percent"
    string Serie,             // series name shown in the tooltip
    IReadOnlyList<ChartPoint> Points,
    string Css = "");
