namespace TipRanks.Backend.Models;

/// <summary>
/// Response model for autocomplete endpoint
/// </summary>
public class AutocompleteResponse
{
    public string Type { get; set; } = string.Empty;

    // Stock properties
    public string? Ticker { get; set; }
    public string? Name { get; set; }
    public long? MarketCap { get; set; }

    // Expert properties
    public string? ExpertType { get; set; }

    // Internal property for sorting (not serialized)
    [System.Text.Json.Serialization.JsonIgnore]
    public string? MatchType { get; set; }
}

