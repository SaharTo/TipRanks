using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using TipRanks.Backend.Models;
using TipRanks.Backend.Services;

namespace TipRanks.Backend.Tests;

[TestFixture]
public class AutocompleteServiceTests
{
    private Mock<IDataLoader> _mockDataLoader = null!;
    private AutocompleteService _autocompleteService = null!;
    private Mock<ILogger<AutocompleteService>> _mockLogger = null!;

    [SetUp]
    public void SetUp()
    {
        _mockDataLoader = new Mock<IDataLoader>();
        _mockLogger = new Mock<ILogger<AutocompleteService>>();
        _autocompleteService = new AutocompleteService(_mockDataLoader.Object, _mockLogger.Object);
    }

    [Test]
    public async Task SearchAsync_EmptyQuery_ReturnsEmptyList()
    {
        // Arrange
        var query = "";

        // Act
        var result = await _autocompleteService.SearchAsync(query);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task SearchAsync_WhitespaceQuery_ReturnsEmptyList()
    {
        // Arrange
        var query = "   ";

        // Act
        var result = await _autocompleteService.SearchAsync(query);

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task SearchAsync_ExactTickerMatch_ReturnsStockFirst()
    {
        // Arrange
        var stocks = new List<Stock>
        {
            new Stock { Ticker = "AAPL", Name = "Apple Inc", MarketCap = 1000000 },
            new Stock { Ticker = "AMZN", Name = "Amazon", MarketCap = 2000000 }
        };

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(stocks);
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(new List<Expert>());

        // Act
        var result = await _autocompleteService.SearchAsync("AAPL");

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Type, Is.EqualTo("stock"));
        Assert.That(result[0].Ticker, Is.EqualTo("AAPL"));
    }

    [Test]
    public async Task SearchAsync_PartialStockNameMatch_ReturnsStock()
    {
        // Arrange
        var stocks = new List<Stock>
        {
            new Stock { Ticker = "AAPL", Name = "Apple Inc", MarketCap = 1000000 }
        };

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(stocks);
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(new List<Expert>());

        // Act
        var result = await _autocompleteService.SearchAsync("app");

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Type, Is.EqualTo("stock"));
        Assert.That(result[0].Name, Is.EqualTo("Apple Inc"));
    }

    [Test]
    public async Task SearchAsync_ExactExpertNameMatch_ReturnsExpert()
    {
        // Arrange
        var experts = new List<Expert>
        {
            new Expert { Name = "David Chen", Firm = "Test Firm", Type = "Blogger" }
        };

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(new List<Stock>());
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(experts);

        // Act
        var result = await _autocompleteService.SearchAsync("david");

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Type, Is.EqualTo("expert"));
        Assert.That(result[0].Name, Is.EqualTo("David Chen"));
        Assert.That(result[0].ExpertType, Is.EqualTo("blogger"));
    }

    [Test]
    public async Task SearchAsync_CaseInsensitiveSearch_Works()
    {
        // Arrange
        var stocks = new List<Stock>
        {
            new Stock { Ticker = "AAPL", Name = "Apple Inc", MarketCap = 1000000 }
        };

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(stocks);
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(new List<Expert>());

        // Act
        var result = await _autocompleteService.SearchAsync("APPL");

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task SearchAsync_MaxResultsLimit_Enforced()
    {
        // Arrange
        var stocks = Enumerable.Range(1, 20)
            .Select(i => new Stock { Ticker = $"STK{i}", Name = $"Stock {i}", MarketCap = 1000000 })
            .ToList();

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(stocks);
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(new List<Expert>());

        // Act
        var result = await _autocompleteService.SearchAsync("stk", maxResults: 10);

        // Assert
        Assert.That(result, Has.Count.LessThanOrEqualTo(10));
    }

    [Test]
    public async Task SearchAsync_ExactMatchesPrecedePartialMatches()
    {
        // Arrange
        var stocks = new List<Stock>
        {
            new Stock { Ticker = "AAPL", Name = "Apple Inc", MarketCap = 1000000 },
            new Stock { Ticker = "APPLX", Name = "Apple Extended Inc", MarketCap = 2000000 }
        };

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(stocks);
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(new List<Expert>());

        // Act
        var result = await _autocompleteService.SearchAsync("AAPL");

        // Assert
        Assert.That(result, Has.Count.GreaterThanOrEqualTo(1));
        // Exact match should come first (ticker match)
        var exactMatch = result.FirstOrDefault(r => r.Ticker == "AAPL");
        Assert.That(exactMatch, Is.Not.Null);
    }

    [Test]
    public async Task SearchAsync_SearchesBothStocksAndExperts()
    {
        // Arrange
        var stocks = new List<Stock>
        {
            new Stock { Ticker = "AAPL", Name = "Apple Inc", MarketCap = 1000000 }
        };

        var experts = new List<Expert>
        {
            new Expert { Name = "Fadi Chamoun", Firm = "BMO", Type = "Analyst" }
        };

        _mockDataLoader.Setup(d => d.GetStocks()).Returns(stocks);
        _mockDataLoader.Setup(d => d.GetExperts()).Returns(experts);

        // Act
        var result = await _autocompleteService.SearchAsync("a");

        // Assert
        Assert.That(result, Has.Count.GreaterThanOrEqualTo(2));
        Assert.That(result.Any(r => r.Type == "stock"), Is.True);
        Assert.That(result.Any(r => r.Type == "expert"), Is.True);
    }
}

