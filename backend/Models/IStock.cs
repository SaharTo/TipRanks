namespace TipRanks.Backend.Models;

/// <summary>
/// Interface for stock entity
/// </summary>
public interface IStock
{
    string Ticker { get; }
    string Name { get; }
    long MarketCap { get; }
}

