using Microsoft.Extensions.Logging;
using TipRanks.Backend.Models;

namespace TipRanks.Backend.Services;

/// <summary>
/// Service for autocomplete search functionality
/// Implements search across stocks and experts with sorting by match quality
/// </summary>
public class AutocompleteService : IAutocompleteService
{
    private readonly IDataLoader _dataLoader;
    private readonly ILogger<AutocompleteService> _logger;

    public AutocompleteService(
        IDataLoader dataLoader,
        ILogger<AutocompleteService> logger)
    {
        _dataLoader = dataLoader;
        _logger = logger;
    }

    public Task<List<AutocompleteResponse>> SearchAsync(string query, int maxResults = 10)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Task.FromResult(new List<AutocompleteResponse>());
        }

        var queryLower = query.Trim().ToLowerInvariant();
        var results = new List<AutocompleteResponse>();

        // Search stocks
        var stocks = _dataLoader.GetStocks();
        foreach (var stock in stocks)
        {
            var tickerMatch = stock.Ticker.ToLowerInvariant();
            var nameMatch = stock.Name.ToLowerInvariant();

            var isExactTickerMatch = tickerMatch.StartsWith(queryLower);
            var isExactNameMatch = nameMatch.StartsWith(queryLower);
            var isPartialTickerMatch = tickerMatch.Contains(queryLower);
            var isPartialNameMatch = nameMatch.Contains(queryLower);

            if (isExactTickerMatch || isExactNameMatch || isPartialTickerMatch || isPartialNameMatch)
            {
                var matchType = (isExactTickerMatch || isExactNameMatch) ? "exact" : "partial";
                results.Add(new AutocompleteResponse
                {
                    Type = "stock",
                    Ticker = stock.Ticker,
                    Name = stock.Name,
                    MarketCap = stock.MarketCap,
                    MatchType = matchType
                });
            }
        }

        // Search experts
        var experts = _dataLoader.GetExperts();
        foreach (var expert in experts)
        {
            var nameMatch = expert.Name.ToLowerInvariant();

            var isExactMatch = nameMatch.StartsWith(queryLower);
            var isPartialMatch = nameMatch.Contains(queryLower);

            if (isExactMatch || isPartialMatch)
            {
                var matchType = isExactMatch ? "exact" : "partial";
                results.Add(new AutocompleteResponse
                {
                    Type = "expert",
                    Name = expert.Name,
                    ExpertType = expert.Type.ToLowerInvariant(),
                    MatchType = matchType
                });
            }
        }

        // Sort: exact matches first, then partial matches
        var sortedResults = results
            .OrderBy(r => r.MatchType == "partial" ? 1 : 0)
            .ThenBy(r => r.Type)
            .ThenBy(r => r.Name ?? r.Ticker ?? string.Empty)
            .Take(maxResults)
            .ToList();

        // Remove MatchType before returning (it's internal)
        sortedResults.ForEach(r => r.MatchType = null);

        return Task.FromResult(sortedResults);
    }
}

