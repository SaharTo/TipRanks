import type { AutocompleteResult } from '../types'

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'

/**
 * Fetches autocomplete results from the backend API
 * @param query - Search query string
 * @returns Promise resolving to array of autocomplete results
 */
export async function fetchAutocomplete(query: string): Promise<AutocompleteResult[]> {
  if (!query.trim()) {
    return []
  }

  try {
    const response = await fetch(`${API_URL}/api/autocomplete?query=${encodeURIComponent(query)}`)
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`)
    }
    
    const data: AutocompleteResult[] = await response.json()
    return data
  } catch (error) {
    console.error('Error fetching autocomplete:', error)
    throw error
  }
}

