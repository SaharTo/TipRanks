# TipRanks Frontend

React + Vite + TypeScript frontend for TipRanks autocomplete search.

## Tech Stack

- **React 18** - UI library
- **Vite** - Build tool and dev server
- **TypeScript** - Type safety
- **Vitest** - Testing framework
- **Testing Library** - Component testing utilities

## Architecture & Design Principles

### Clean Code Principles

1. **Separation of Concerns**
   - Components: UI rendering and user interaction
   - Services: API communication (`api.ts`)
   - Utils: Pure functions for data transformation (`search.tsx`)
   - Hooks: Reusable logic (`useDebounce.ts`)

2. **Single Responsibility**
   - `AutocompleteSearch`: Handles search UI and state
   - `useDebounce`: Handles debounce logic
   - `groupResults`: Groups results by type
   - `highlightMatch`: Handles text highlighting

3. **Type Safety**
   - All functions and components use TypeScript types
   - Interfaces defined in `types/index.ts`
   - No `any` types used

4. **Reusability**
   - Custom hooks can be reused across components
   - Utility functions are pure and testable
   - Services are isolated and mockable

### Project Structure

```
frontend/
├── src/
│   ├── components/        # React components
│   │   ├── AutocompleteSearch.tsx
│   │   └── __tests__/     # Component tests
│   ├── hooks/             # Custom React hooks
│   │   ├── useDebounce.ts
│   │   └── __tests__/     # Hook tests
│   ├── services/          # API services
│   │   └── api.ts
│   ├── types/             # TypeScript type definitions
│   │   └── index.ts
│   ├── utils/             # Utility functions
│   │   ├── search.tsx
│   │   └── __tests__/     # Utility tests
│   ├── test/              # Test setup
│   │   └── setup.ts
│   ├── App.tsx            # Main app component
│   ├── main.tsx           # React entry point
│   └── index.css          # Global styles
├── index.html
├── package.json
├── vite.config.ts
└── tsconfig.json
```

## Installation

### Prerequisites

- Node.js 18+ ([Download](https://nodejs.org/))
- npm or yarn

### Setup

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Create `.env` file (copy from `.env.example`):
```bash
cp .env.example .env
```

4. Configure environment variables in `.env`:
```env
VITE_API_URL=http://localhost:5000
```

## Running the Application

### Development Mode

```bash
npm run dev
```

The app will be available at `http://localhost:5173`.

### Production Build

```bash
npm run build
```

The production build will be in the `dist/` directory.

### Preview Production Build

```bash
npm run preview
```

## Testing

### Run All Tests

```bash
npm test
```

### Run Tests with UI

```bash
npm run test:ui
```

### Run Tests with Coverage

```bash
npm run test:coverage
```

### Test Coverage

The test suite includes:
- Component tests for `AutocompleteSearch` (rendering, user interaction, API calls)
- Hook tests for `useDebounce` (debounce behavior, timer management)
- Utility tests for `groupResults` (grouping logic, edge cases)

## Features

### Autocomplete Search

- **Debounced API Calls**: 300ms debounce to reduce API requests
- **Grouped Results**: Stocks and Experts displayed in separate sections
- **Text Highlighting**: Matching text is highlighted in results
- **Loading States**: Shows loading indicator while fetching
- **Error Handling**: Displays user-friendly error messages
- **Clean UI**: Google-like search interface with modern design

### UI Components

1. **Search Input**
   - Rounded search box with shadow
   - Focus states and hover effects
   - Loading indicator

2. **Dropdown Results**
   - Grouped by type (Stocks/Experts)
   - Clickable items
   - Highlighted matching text
   - Smooth animations

## Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `VITE_API_URL` | Backend API URL | `http://localhost:5000` |

**Note**: Vite requires the `VITE_` prefix for environment variables to be accessible in the frontend.

## Build Commands

```bash
# Development server
npm run dev

# Production build
npm run build

# Preview production build
npm run preview

# Run tests
npm test

# Lint code
npm run lint
```

## Component Details

### AutocompleteSearch

Main search component that handles:
- User input
- Debounced API calls
- Result display with grouping
- Text highlighting
- Loading and error states

**Props**: None (self-contained)

### useDebounce Hook

Custom hook for debouncing values:
```typescript
const debouncedValue = useDebounce(value, delay)
```

**Parameters**:
- `value`: Value to debounce
- `delay`: Delay in milliseconds

**Returns**: Debounced value

### API Service

`fetchAutocomplete(query: string)` - Fetches autocomplete results from backend.

## Styling

- **No CSS Framework**: Pure CSS for minimal dependencies
- **Modern Design**: Clean, Google-like interface
- **Responsive**: Works on desktop and mobile
- **Accessible**: Proper ARIA labels and semantic HTML

## TypeScript

All code is strongly typed:
- Interfaces for all data structures
- Type-safe API responses
- Type-safe component props
- No `any` types

## Extensibility

To add new features:

1. **New Components**: Add to `src/components/`
2. **New Hooks**: Add to `src/hooks/`
3. **New Utils**: Add to `src/utils/`
4. **New Services**: Add to `src/services/`
5. **New Types**: Add to `src/types/`

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Performance

- Debounced API calls reduce server load
- Efficient re-renders with React hooks
- Optimized bundle size with Vite
- Fast development experience with HMR

