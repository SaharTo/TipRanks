/**
 * Autocomplete response type from the backend API
 */
export interface AutocompleteResult {
  type: 'stock' | 'expert'
  ticker?: string
  name?: string
  marketCap?: number
  expertType?: string
}

/**
 * Grouped results for display
 */
export interface GroupedResults {
  stocks: AutocompleteResult[]
  experts: AutocompleteResult[]
}

