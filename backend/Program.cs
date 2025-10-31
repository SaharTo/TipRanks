using DotNetEnv;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TipRanks.Backend.Middleware;
using TipRanks.Backend.Services;

// Load environment variables
Env.Load();

// Build application
var builder = WebApplication.CreateBuilder(args);

// Configure services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

// Register application services
builder.Services.AddScoped<IDataLoader, DataLoader>();
builder.Services.AddScoped<IAutocompleteService, AutocompleteService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration["CORS:AllowedOrigins"]?.Split(',') ?? new[] { "http://localhost:5173" })
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Build and configure application
var app = builder.Build();

// Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseMiddleware<RateLimitingMiddleware>();
app.UseAuthorization();
app.MapControllers();

// Load data at startup
await TipRanks.Backend.Extensions.WebApplicationExtensions.LoadDataAtStartupAsync(app);

// Start the application
var port = Environment.GetEnvironmentVariable("API_PORT") ?? builder.Configuration["API_PORT"] ?? "5000";
app.Run($"http://localhost:{port}");

