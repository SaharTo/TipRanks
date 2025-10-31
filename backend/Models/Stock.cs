using System.Text.Json.Serialization;

namespace TipRanks.Backend.Models;

/// <summary>
/// Stock model representing a company stock
/// </summary>
public class Stock : IStock
{
    [JsonPropertyName("ticker")]
    public string Ticker { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("marketCap")]
    public long MarketCap { get; set; }
}

