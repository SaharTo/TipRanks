using System.Text.Json.Serialization;

namespace TipRanks.Backend.Models;

/// <summary>
/// Expert model representing a financial expert
/// </summary>
public class Expert : IExpert
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("firm")]
    public string Firm { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}

