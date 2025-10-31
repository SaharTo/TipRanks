import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import AutocompleteSearch from '../AutocompleteSearch'
import * as api from '../../services/api'

// Mock the API module
vi.mock('../../services/api')

describe('AutocompleteSearch', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  afterEach(() => {
    vi.restoreAllMocks()
  })

  it('renders search input', () => {
    vi.mocked(api.fetchAutocomplete).mockResolvedValue([])
    render(<AutocompleteSearch />)
    expect(screen.getByPlaceholderText('Search stocks and experts...')).toBeInTheDocument()
  })

  it('calls API after debounce delay', async () => {
    const user = userEvent.setup()
    vi.mocked(api.fetchAutocomplete).mockResolvedValue([])

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, 'apple')

    // Wait for debounce
    await waitFor(() => {
      expect(api.fetchAutocomplete).toHaveBeenCalled()
    }, { timeout: 500 })

    expect(api.fetchAutocomplete).toHaveBeenCalledWith('apple')
  })

  it('displays stock results', async () => {
    const user = userEvent.setup()
    const mockResults = [
      {
        type: 'stock' as const,
        ticker: 'AAPL',
        name: 'Apple Inc',
        marketCap: 1000000,
      },
    ]

    vi.mocked(api.fetchAutocomplete).mockResolvedValue(mockResults)

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, 'app')

    await waitFor(() => {
      expect(screen.getByText('Stocks')).toBeInTheDocument()
    })

    expect(screen.getByText(/AAPL/i)).toBeInTheDocument()
    expect(screen.getByText(/Apple Inc/i)).toBeInTheDocument()
  })

  it('displays expert results', async () => {
    const user = userEvent.setup()
    const mockResults = [
      {
        type: 'expert' as const,
        name: 'David Chen',
        expertType: 'blogger',
      },
    ]

    vi.mocked(api.fetchAutocomplete).mockResolvedValue(mockResults)

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, 'david')

    await waitFor(() => {
      expect(screen.getByText('Experts')).toBeInTheDocument()
    })

    expect(screen.getByText(/David Chen/i)).toBeInTheDocument()
  })

  it('groups results by type', async () => {
    const user = userEvent.setup()
    const mockResults = [
      {
        type: 'stock' as const,
        ticker: 'AAPL',
        name: 'Apple Inc',
        marketCap: 1000000,
      },
      {
        type: 'expert' as const,
        name: 'David Chen',
        expertType: 'blogger',
      },
    ]

    vi.mocked(api.fetchAutocomplete).mockResolvedValue(mockResults)

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, 'a')

    await waitFor(() => {
      expect(screen.getByText('Stocks')).toBeInTheDocument()
      expect(screen.getByText('Experts')).toBeInTheDocument()
    })
  })

  it('shows loading state', async () => {
    const user = userEvent.setup()
    vi.mocked(api.fetchAutocomplete).mockImplementation(
      () => new Promise(resolve => setTimeout(() => resolve([]), 100))
    )

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, 'test')

    // Should show loading indicator
    await waitFor(() => {
      expect(screen.getByText('Searching...')).toBeInTheDocument()
    })
  })

  it('handles API errors gracefully', async () => {
    const user = userEvent.setup()
    vi.mocked(api.fetchAutocomplete).mockRejectedValue(new Error('API Error'))

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, 'test')

    await waitFor(() => {
      expect(screen.getByText(/Failed to fetch results/i)).toBeInTheDocument()
    })
  })

  it('does not call API for empty query', async () => {
    const user = userEvent.setup()
    vi.mocked(api.fetchAutocomplete).mockResolvedValue([])

    render(<AutocompleteSearch />)
    const input = screen.getByPlaceholderText('Search stocks and experts...')

    await user.type(input, '   ')

    await waitFor(() => {
      // Should not call API for whitespace-only queries
      expect(api.fetchAutocomplete).not.toHaveBeenCalled()
    }, { timeout: 400 })
  })
})

