import { useState, useEffect } from 'react'
import { fetchAutocomplete } from '../services/api'
import { groupResults, highlightMatch } from '../utils/search'
import { useDebounce } from '../hooks/useDebounce'
import type { AutocompleteResult } from '../types'
import './AutocompleteSearch.css'

/**
 * AutocompleteSearch component
 * Provides a Google-like search interface with debounced API calls
 */
export default function AutocompleteSearch() {
  const [query, setQuery] = useState('')
  const [results, setResults] = useState<AutocompleteResult[]>([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [showDropdown, setShowDropdown] = useState(false)

  const debouncedQuery = useDebounce(query, 300)

  useEffect(() => {
    if (!debouncedQuery.trim()) {
      setResults([])
      setShowDropdown(false)
      return
    }

    setLoading(true)
    setError(null)

    fetchAutocomplete(debouncedQuery)
      .then(data => {
        setResults(data)
        setShowDropdown(true)
      })
      .catch(err => {
        setError('Failed to fetch results. Please try again.')
        console.error(err)
        setResults([])
      })
      .finally(() => {
        setLoading(false)
      })
  }, [debouncedQuery])

  const groupedResults = groupResults(results)
  const hasResults = groupedResults.stocks.length > 0 || groupedResults.experts.length > 0

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setQuery(e.target.value)
  }

  const handleInputFocus = () => {
    if (hasResults) {
      setShowDropdown(true)
    }
  }

  const handleInputBlur = () => {
    // Delay hiding dropdown to allow clicking on results
    setTimeout(() => setShowDropdown(false), 200)
  }

  const handleResultClick = () => {
    setShowDropdown(false)
  }

  return (
    <div className="autocomplete-container">
      <div className="search-box-container">
        <input
          type="text"
          className="search-input"
          placeholder="Search stocks and experts..."
          value={query}
          onChange={handleInputChange}
          onFocus={handleInputFocus}
          onBlur={handleInputBlur}
          aria-label="Search input"
        />
        {loading && <div className="loading-indicator">Searching...</div>}
      </div>

      {error && <div className="error-message">{error}</div>}

      {showDropdown && (hasResults || loading) && (
        <div className="dropdown">
          {loading && !hasResults && (
            <div className="dropdown-item">Loading...</div>
          )}

          {groupedResults.stocks.length > 0 && (
            <div className="dropdown-section">
              <div className="dropdown-section-header">Stocks</div>
              {groupedResults.stocks.map((stock, index) => (
                <div
                  key={`stock-${index}`}
                  className="dropdown-item"
                  onClick={handleResultClick}
                >
                  <div className="item-primary">
                    {highlightMatch(stock.ticker || '', query)}
                  </div>
                  <div className="item-secondary">
                    {highlightMatch(stock.name || '', query)}
                  </div>
                  {stock.marketCap && (
                    <div className="item-tertiary">
                      ${(stock.marketCap / 1e12).toFixed(2)}T market cap
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}

          {groupedResults.experts.length > 0 && (
            <div className="dropdown-section">
              <div className="dropdown-section-header">Experts</div>
              {groupedResults.experts.map((expert, index) => (
                <div
                  key={`expert-${index}`}
                  className="dropdown-item"
                  onClick={handleResultClick}
                >
                  <div className="item-primary">
                    {highlightMatch(expert.name || '', query)}
                  </div>
                  <div className="item-secondary">
                    {expert.expertType || 'Expert'}
                  </div>
                </div>
              ))}
            </div>
          )}

          {!loading && !hasResults && query.trim() && (
            <div className="dropdown-item no-results">
              No results found for "{query}"
            </div>
          )}
        </div>
      )}
    </div>
  )
}

