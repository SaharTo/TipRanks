# TipRanks Backend

ASP.NET Core 9 Web API for TipRanks autocomplete functionality.

## Tech Stack

- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **NUnit** - Unit testing framework
- **Moq** - Mocking framework for tests
- **DotNetEnv** - Environment variable management
- **Swagger/OpenAPI** - API documentation

## Architecture & Design Principles

### SOLID Principles Applied

1. **Single Responsibility Principle (SRP)**

   - `AutocompleteController`: Only handles HTTP requests/responses
   - `AutocompleteService`: Only handles search logic
   - `DataLoader`: Only handles data loading and caching
   - `RateLimitingMiddleware`: Only handles rate limiting

2. **Open/Closed Principle (OCP)**

   - Services implement interfaces (`IDataLoader`, `IAutocompleteService`)
   - Easy to extend with new data sources or search algorithms without modifying existing code

3. **Liskov Substitution Principle (LSP)**

   - All models implement interfaces (`IStock`, `IExpert`)
   - Any implementation can be substituted without breaking functionality

4. **Interface Segregation Principle (ISP)**

   - Interfaces are focused and specific (`IDataLoader`, `IAutocompleteService`)
   - Clients only depend on methods they actually use

5. **Dependency Inversion Principle (DIP)**
   - High-level modules depend on abstractions (interfaces)
   - Dependencies are injected via constructor injection
   - Easy to swap implementations (e.g., for testing with mocks)

### Clean Architecture

```
backend/
├── Models/          # Domain entities and interfaces
├── Services/        # Business logic (interfaces + implementations)
├── Controllers/     # API endpoints (thin controllers)
├── Middleware/     # Cross-cutting concerns (rate limiting)
├── Tests/          # Unit tests
└── Program.cs       # Dependency injection and startup configuration
```

### Key Design Decisions

1. **In-Memory Cache**: Data loaded from JSON files is cached in memory for fast access
2. **Automatic Refresh**: Cache refreshes every 24 hours automatically
3. **Interface-Based Design**: All services expose interfaces for testability and extensibility
4. **Separation of Concerns**: Clear separation between data access, business logic, and API layer

## Installation

### Prerequisites

- .NET 9.0 SDK ([Download](https://dotnet.microsoft.com/download))
- Visual Studio, VS Code, or Rider (optional but recommended)

### Setup

1. Navigate to the backend directory:

```bash
cd backend
```

2. Restore NuGet packages:

```bash
dotnet restore TipRanks.Backend.csproj
```

3. Create `.env` file (copy from `.env.example`):

```bash
cp .env.example .env
```

4. Configure environment variables in `.env`:

```env
API_PORT=5000
CORS__AllowedOrigins=http://localhost:5173
RateLimit__MaxRequests=1000
RateLimit__WindowMinutes=60
```

## Running the Application

### Development Mode

```bash
dotnet run --project TipRanks.Backend.csproj
```

The API will be available at `http://localhost:5000` (or the port specified in `.env`).

### Troubleshooting Port Issues

If you get an error like `Address already in use` or `Failed to bind to address`, it means port 5000 is already occupied. Here are solutions:

**Option 1: Find and kill the process using port 5000**

```bash
# Find the process using port 5000
lsof -ti:5000

# Kill the process (replace PID with the number from above)
kill -9 $(lsof -ti:5000)

# Or on macOS/Linux, kill all dotnet processes
pkill -f dotnet
```

**Option 2: Use a different port**

Set the `API_PORT` environment variable to use a different port:

```bash
# In your terminal
export API_PORT=5001
dotnet run --project TipRanks.Backend.csproj

# Or modify your .env file
# API_PORT=5001
```

**Option 3: Check if the app is already running**

Make sure you don't have another instance of the application running in a different terminal window.

### Production Mode

```bash
dotnet build TipRanks.Backend.csproj --configuration Release
dotnet run --project TipRanks.Backend.csproj
```

### API Documentation

Once running, visit:

- Swagger UI: `http://localhost:5000/swagger`

## Testing

### Run All Tests

```bash
dotnet test TipRanks.Backend.Tests.csproj
```

### Test Coverage

The test project includes:

- Unit tests for `AutocompleteService` with mocked dependencies
- Unit tests for `DataLoader` with temporary file system
- Tests cover edge cases, empty queries, case-insensitive search, and sorting logic

## API Endpoints

### GET /api/autocomplete

Searches both stocks and experts based on the query parameter.

**Query Parameters:**

- `query` (required): Search text

**Response:**

```json
[
  {
    "type": "stock",
    "ticker": "AAPL",
    "name": "Apple Inc",
    "marketCap": 3900351316097
  },
  {
    "type": "expert",
    "name": "David Chen",
    "expertType": "blogger"
  }
]
```

**Features:**

- Case-insensitive search
- Stocks matched by ticker OR name
- Experts matched by name
- Exact matches prioritized over partial matches
- Maximum 10 results
- Sorted by match quality, then alphabetically

**Example Requests:**

```bash
curl "http://localhost:5000/api/autocomplete?query=a"
curl "http://localhost:5000/api/autocomplete?query=AAPL"
curl "http://localhost:5000/api/autocomplete?query=david"
```

## Environment Variables

| Variable                   | Description                                  | Default                 |
| -------------------------- | -------------------------------------------- | ----------------------- |
| `API_PORT`                 | Port for the API to listen on                | `5000`                  |
| `CORS__AllowedOrigins`     | Comma-separated list of allowed CORS origins | `http://localhost:5173` |
| `RateLimit__MaxRequests`   | Maximum requests per window                  | `1000`                  |
| `RateLimit__WindowMinutes` | Rate limit window in minutes                 | `60`                    |

## Build Commands

```bash
# Build the project
dotnet build TipRanks.Backend.csproj

# Clean build artifacts
dotnet clean TipRanks.Backend.csproj
```

## Data Loading

- JSON files (`stocks.json` and `experts.json`) are loaded at application startup
- Data is cached in memory for 24 hours
- Cache automatically refreshes every 24 hours
- If files are missing, the application will log an error but continue running (empty results)

## Rate Limiting

The API includes a generous rate limiter middleware:

- Default: 1000 requests per 60 minutes per IP
- Configurable via environment variables
- Only applies to `/api/*` endpoints

## Extensibility

To add new data providers or search sources:

1. Create a new model implementing `IStock` or `IExpert`
2. Extend `IDataLoader` to load from the new source
3. Update `AutocompleteService` to include the new source in searches
4. No changes needed to controllers or API contracts

## Error Handling

- Invalid queries return 400 Bad Request
- Server errors return 500 with error message
- Rate limit exceeded returns 429 Too Many Requests
- All errors are logged for debugging
