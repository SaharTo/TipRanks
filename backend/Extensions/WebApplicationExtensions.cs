using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TipRanks.Backend.Services;

namespace TipRanks.Backend.Extensions;

/// <summary>
/// Extension methods for WebApplication to configure startup operations
/// Single Responsibility: Handle application startup data loading and background tasks
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Loads initial data and schedules automatic refresh
    /// </summary>
    /// <param name="app">The WebApplication instance</param>
    /// <returns>Task representing the async operation</returns>
    public static async Task LoadDataAtStartupAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dataLoader = scope.ServiceProvider.GetRequiredService<IDataLoader>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<WebApplication>>();

        try
        {
            // Load initial data
            await dataLoader.LoadDataAsync();
            logger.LogInformation("Initial data loaded successfully");

            // Schedule automatic refresh every 24 hours
            var timer = new System.Timers.Timer(TimeSpan.FromHours(24).TotalMilliseconds);
            timer.Elapsed += async (sender, e) =>
            {
                using var refreshScope = app.Services.CreateScope();
                var refreshLoader = refreshScope.ServiceProvider.GetRequiredService<IDataLoader>();
                var refreshLogger = refreshScope.ServiceProvider.GetRequiredService<ILogger<WebApplication>>();
                
                try
                {
                    await refreshLoader.LoadDataAsync();
                    refreshLogger.LogInformation("Data refreshed successfully");
                }
                catch (Exception ex)
                {
                    refreshLogger.LogError(ex, "Error refreshing data");
                }
            };
            timer.AutoReset = true;
            timer.Start();
            
            logger.LogInformation("Automatic data refresh scheduled for every 24 hours");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load initial data");
            throw;
        }
    }
}

