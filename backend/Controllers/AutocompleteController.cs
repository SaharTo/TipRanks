using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TipRanks.Backend.Models;
using TipRanks.Backend.Services;

namespace TipRanks.Backend.Controllers;

/// <summary>
/// Controller for autocomplete functionality
/// Single Responsibility: Handle autocomplete HTTP requests
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AutocompleteController : ControllerBase
{
    private readonly IAutocompleteService _autocompleteService;
    private readonly ILogger<AutocompleteController> _logger;

    public AutocompleteController(
        IAutocompleteService autocompleteService,
        ILogger<AutocompleteController> logger)
    {
        _autocompleteService = autocompleteService;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/autocomplete?query={text}
    /// Searches both stocks and experts, returns up to 10 results
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AutocompleteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAutocomplete([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Query parameter is required");
        }

        try
        {
            var results = await _autocompleteService.SearchAsync(query, maxResults: 10);
            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing autocomplete query: {Query}", query);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }
}

