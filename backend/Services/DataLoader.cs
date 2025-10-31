using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using TipRanks.Backend.Models;

namespace TipRanks.Backend.Services;

/// <summary>
/// Service responsible for loading and caching data from JSON files
/// Implements IDataLoader interface following Interface Segregation Principle
/// </summary>
public class DataLoader : IDataLoader
{
    private readonly IMemoryCache _cache;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<DataLoader> _logger;
    private const string StocksCacheKey = "Stocks";
    private const string ExpertsCacheKey = "Experts";

    public DataLoader(
        IMemoryCache cache,
        IWebHostEnvironment environment,
        ILogger<DataLoader> logger)
    {
        _cache = cache;
        _environment = environment;
        _logger = logger;
    }

    public bool IsDataLoaded => _cache.TryGetValue(StocksCacheKey, out _) &&
                                _cache.TryGetValue(ExpertsCacheKey, out _);

    public async Task LoadDataAsync()
    {
        try
        {
            var stocksPath = Path.Combine(_environment.ContentRootPath, "stocks.json");
            var expertsPath = Path.Combine(_environment.ContentRootPath, "experts.json");

            if (!File.Exists(stocksPath) || !File.Exists(expertsPath))
            {
                _logger.LogError("JSON files not found");
                throw new FileNotFoundException("Required JSON files not found");
            }

            // Load stocks
            List<Stock> stocks;
            try
            {
                var stocksJson = await File.ReadAllTextAsync(stocksPath);
                stocks = JsonSerializer.Deserialize<List<Stock>>(stocksJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Stock>();
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize stocks.json. Using empty list.");
                stocks = new List<Stock>();
            }

            // Load experts
            List<Expert> experts;
            try
            {
                var expertsJson = await File.ReadAllTextAsync(expertsPath);
                experts = JsonSerializer.Deserialize<List<Expert>>(expertsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Expert>();
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize experts.json. Using empty list.");
                experts = new List<Expert>();
            }

            // Cache with 24 hour expiration
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
            };

            _cache.Set(StocksCacheKey, stocks, cacheOptions);
            _cache.Set(ExpertsCacheKey, experts, cacheOptions);

            _logger.LogInformation("Data loaded successfully. Stocks: {StockCount}, Experts: {ExpertCount}",
                stocks.Count, experts.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading data from JSON files");
            throw;
        }
    }

    public IReadOnlyList<Stock> GetStocks()
    {
        if (_cache.TryGetValue(StocksCacheKey, out List<Stock>? stocks) && stocks != null)
        {
            return stocks;
        }

        return new List<Stock>();
    }

    public IReadOnlyList<Expert> GetExperts()
    {
        if (_cache.TryGetValue(ExpertsCacheKey, out List<Expert>? experts) && experts != null)
        {
            return experts;
        }

        return new List<Expert>();
    }
}

