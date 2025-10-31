using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace TipRanks.Backend.Middleware;

/// <summary>
/// Simple rate limiting middleware
/// Provides generous rate limiting to prevent abuse
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly Dictionary<string, RateLimitInfo> _requestCounts = new();
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly int _maxRequests;
    private readonly TimeSpan _windowSize;

    public RateLimitingMiddleware(
        RequestDelegate next,
        ILogger<RateLimitingMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;

        // Get rate limit configuration from environment or use defaults (very generous)
        _maxRequests = int.TryParse(configuration["RateLimit:MaxRequests"], out var maxRequests)
            ? maxRequests
            : 1000; // Default: 1000 requests

        var windowMinutes = int.TryParse(configuration["RateLimit:WindowMinutes"], out var window)
            ? window
            : 60; // Default: 60 minutes window

        _windowSize = TimeSpan.FromMinutes(windowMinutes);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only rate limit API endpoints
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        bool rateLimitExceeded = false;

        await _semaphore.WaitAsync();
        try
        {
            CleanupExpiredEntries();

            if (_requestCounts.TryGetValue(clientIp, out var rateLimitInfo))
            {
                if (DateTime.UtcNow - rateLimitInfo.WindowStart < _windowSize)
                {
                    rateLimitInfo.Count++;
                    if (rateLimitInfo.Count > _maxRequests)
                    {
                        rateLimitExceeded = true;
                    }
                }
                else
                {
                    // Reset window
                    rateLimitInfo.WindowStart = DateTime.UtcNow;
                    rateLimitInfo.Count = 1;
                }
            }
            else
            {
                _requestCounts[clientIp] = new RateLimitInfo
                {
                    WindowStart = DateTime.UtcNow,
                    Count = 1
                };
            }
        }
        finally
        {
            _semaphore.Release();
        }

        if (rateLimitExceeded)
        {
            _logger.LogWarning("Rate limit exceeded for IP: {ClientIp}", clientIp);
            context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
            await context.Response.WriteAsync("Rate limit exceeded. Please try again later.");
            return;
        }

        await _next(context);
    }

    private void CleanupExpiredEntries()
    {
        var expiredKeys = _requestCounts
            .Where(kvp => DateTime.UtcNow - kvp.Value.WindowStart > _windowSize)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _requestCounts.Remove(key);
        }
    }

    private class RateLimitInfo
    {
        public DateTime WindowStart { get; set; }
        public int Count { get; set; }
    }
}

