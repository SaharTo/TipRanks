# TipRanks - Stock & Expert Autocomplete

Full-stack monorepo project providing autocomplete search functionality for stocks and financial experts.

## Project Structure

```
TipRanks/
├── backend/          # ASP.NET Core 9 Web API
│   ├── Models/       # Domain models and interfaces
│   ├── Services/     # Business logic
│   ├── Controllers/  # API endpoints
│   ├── Middleware/   # Cross-cutting concerns
│   ├── Tests/        # Unit tests
│   ├── stocks.json   # Stock data
│   └── experts.json  # Expert data
│
└── frontend/         # React + Vite + TypeScript
    ├── src/
    │   ├── components/  # React components
    │   ├── hooks/       # Custom hooks
    │   ├── services/    # API services
    │   ├── utils/       # Utility functions
    │   └── types/       # TypeScript types
    └── tests/           # Unit tests
```

## Quick Start

### Prerequisites

- **.NET 9.0 SDK** ([Download](https://dotnet.microsoft.com/download))
- **Node.js 18+** ([Download](https://nodejs.org/))
- **npm** or **yarn**

### Backend Setup

```bash
cd backend
dotnet restore
cp .env.example .env  # Edit .env with your settings
dotnet run
```

Backend runs on `http://localhost:5000` (or configured port).

### Frontend Setup

```bash
cd frontend
npm install
cp .env.example .env  # Edit .env with API URL
npm run dev
```

Frontend runs on `http://localhost:5173`.

## Features

### Backend

- ✅ ASP.NET Core 9 Web API
- ✅ In-memory caching with 24-hour auto-refresh
- ✅ Dependency Injection throughout
- ✅ Rate limiting middleware
- ✅ Environment variable support (.env)
- ✅ NUnit unit tests with mocking
- ✅ Swagger/OpenAPI documentation
- ✅ Clean architecture following SOLID principles

### Frontend

- ✅ React 18 with TypeScript
- ✅ Vite for fast development
- ✅ Debounced API calls (300ms)
- ✅ Grouped results (Stocks/Experts)
- ✅ Text highlighting
- ✅ Clean, Google-like UI
- ✅ Vitest unit tests
- ✅ Environment variable support

## API Endpoint

### GET /api/autocomplete?query={text}

Searches both stocks and experts.

**Example Request:**
```bash
curl "http://localhost:5000/api/autocomplete?query=a"
```

**Example Response:**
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

## Testing

### Backend Tests

```bash
cd backend
dotnet test
```

### Frontend Tests

```bash
cd frontend
npm test
```

## Documentation

- [Backend README](./backend/README.md) - Backend architecture, API docs, and setup
- [Frontend README](./frontend/README.md) - Frontend architecture, components, and setup

## Architecture Highlights

### SOLID Principles (Backend)

- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Extensible through interfaces
- **Liskov Substitution**: Interfaces can be swapped
- **Interface Segregation**: Focused, specific interfaces
- **Dependency Inversion**: Depend on abstractions

### Clean Code (Frontend)

- **Separation of Concerns**: Components, services, utils
- **Type Safety**: Full TypeScript coverage
- **Reusability**: Custom hooks and utilities
- **Testability**: Isolated, mockable functions

## Environment Variables

### Backend (.env)

```env
API_PORT=5000
CORS__AllowedOrigins=http://localhost:5173
RateLimit__MaxRequests=1000
RateLimit__WindowMinutes=60
```

### Frontend (.env)

```env
VITE_API_URL=http://localhost:5000
```

## Data Files

- `backend/stocks.json` - Stock data (ticker, name, marketCap)
- `backend/experts.json` - Expert data (name, firm, type)

Data is loaded at startup and cached in memory for 24 hours.

## Development

### Backend Development

```bash
cd backend
dotnet watch run  # Auto-reload on changes
```

### Frontend Development

```bash
cd frontend
npm run dev  # Vite dev server with HMR
```

## Production Build

### Backend

```bash
cd backend
dotnet build --configuration Release
dotnet run --configuration Release
```

### Frontend

```bash
cd frontend
npm run build  # Output in dist/
```

## License

This project is a demonstration/portfolio piece.

