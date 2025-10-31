using TipRanks.Backend.Models;

namespace TipRanks.Backend.Services;

/// <summary>
/// Interface for autocomplete search functionality
/// </summary>
public interface IAutocompleteService
{
    Task<List<AutocompleteResponse>> SearchAsync(string query, int maxResults = 10);
}

