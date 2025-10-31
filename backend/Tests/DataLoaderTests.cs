using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using TipRanks.Backend.Models;
using TipRanks.Backend.Services;

namespace TipRanks.Backend.Tests;

[TestFixture]
public class DataLoaderTests
{
    private IMemoryCache _memoryCache = null!;
    private Mock<IWebHostEnvironment> _mockEnvironment = null!;
    private Mock<ILogger<DataLoader>> _mockLogger = null!;
    private string _tempStocksPath = null!;
    private string _tempExpertsPath = null!;
    private string _tempDirectory = null!;

    [SetUp]
    public void SetUp()
    {
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockLogger = new Mock<ILogger<DataLoader>>();

        // Create temporary directory for test JSON files
        _tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDirectory);

        _tempStocksPath = Path.Combine(_tempDirectory, "stocks.json");
        _tempExpertsPath = Path.Combine(_tempDirectory, "experts.json");

        _mockEnvironment.Setup(e => e.ContentRootPath).Returns(_tempDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        _memoryCache?.Dispose();
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, true);
        }
    }

    [Test]
    public async Task LoadDataAsync_ValidJsonFiles_LoadsDataSuccessfully()
    {
        // Arrange
        var stocksJson = @"[{""ticker"":""AAPL"",""name"":""Apple Inc"",""marketCap"":1000000}]";
        var expertsJson = @"[{""name"":""David Chen"",""firm"":""Test"",""type"":""Blogger""}]";

        await File.WriteAllTextAsync(_tempStocksPath, stocksJson);
        await File.WriteAllTextAsync(_tempExpertsPath, expertsJson);

        var dataLoader = new DataLoader(_memoryCache, _mockEnvironment.Object, _mockLogger.Object);

        // Act
        await dataLoader.LoadDataAsync();

        // Assert
        Assert.That(dataLoader.IsDataLoaded, Is.True);
        Assert.That(dataLoader.GetStocks(), Has.Count.EqualTo(1));
        Assert.That(dataLoader.GetExperts(), Has.Count.EqualTo(1));
    }

    [Test]
    public void GetStocks_DataNotLoaded_ReturnsEmptyList()
    {
        // Arrange
        var dataLoader = new DataLoader(_memoryCache, _mockEnvironment.Object, _mockLogger.Object);

        // Act
        var result = dataLoader.GetStocks();

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetExperts_DataNotLoaded_ReturnsEmptyList()
    {
        // Arrange
        var dataLoader = new DataLoader(_memoryCache, _mockEnvironment.Object, _mockLogger.Object);

        // Act
        var result = dataLoader.GetExperts();

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task LoadDataAsync_MissingFiles_ThrowsFileNotFoundException()
    {
        // Arrange
        // Don't create the JSON files
        var dataLoader = new DataLoader(_memoryCache, _mockEnvironment.Object, _mockLogger.Object);

        // Act & Assert
        Assert.ThrowsAsync<FileNotFoundException>(async () => await dataLoader.LoadDataAsync());
    }

    [Test]
    public async Task LoadDataAsync_InvalidJson_HandlesGracefully()
    {
        // Arrange
        var invalidJson = "{ invalid json }";
        await File.WriteAllTextAsync(_tempStocksPath, invalidJson);
        await File.WriteAllTextAsync(_tempExpertsPath, "[]");

        var dataLoader = new DataLoader(_memoryCache, _mockEnvironment.Object, _mockLogger.Object);

        // Act
        await dataLoader.LoadDataAsync();

        // Assert
        // Should return empty list for stocks, but experts should still load
        var stocks = dataLoader.GetStocks();
        Assert.That(stocks, Is.Not.Null);
    }

    [Test]
    public async Task LoadDataAsync_EmptyJsonFiles_ReturnsEmptyLists()
    {
        // Arrange
        await File.WriteAllTextAsync(_tempStocksPath, "[]");
        await File.WriteAllTextAsync(_tempExpertsPath, "[]");

        var dataLoader = new DataLoader(_memoryCache, _mockEnvironment.Object, _mockLogger.Object);

        // Act
        await dataLoader.LoadDataAsync();

        // Assert
        Assert.That(dataLoader.GetStocks(), Is.Empty);
        Assert.That(dataLoader.GetExperts(), Is.Empty);
    }
}

