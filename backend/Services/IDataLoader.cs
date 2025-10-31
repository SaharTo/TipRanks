using TipRanks.Backend.Models;

namespace TipRanks.Backend.Services;

/// <summary>
/// Interface for loading and managing data from JSON files
/// </summary>
public interface IDataLoader
{
    Task LoadDataAsync();
    IReadOnlyList<Stock> GetStocks();
    IReadOnlyList<Expert> GetExperts();
    bool IsDataLoaded { get; }
}

