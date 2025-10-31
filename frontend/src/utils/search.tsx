import React from 'react'
import type { AutocompleteResult, GroupedResults } from '../types'

/**
 * Groups autocomplete results by type (stocks and experts)
 * @param results - Array of autocomplete results
 * @returns Grouped results object
 */
export function groupResults(results: AutocompleteResult[]): GroupedResults {
  return {
    stocks: results.filter(r => r.type === 'stock'),
    experts: results.filter(r => r.type === 'expert'),
  }
}

/**
 * Highlights matching text in a string
 * @param text - The text to highlight matches in
 * @param query - The search query
 * @returns JSX element with highlighted text
 */
export function highlightMatch(text: string, query: string): React.JSX.Element {
  if (!query.trim()) {
    return <>{text}</>
  }

  const regex = new RegExp(`(${query.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')})`, 'gi')
  const parts = text.split(regex)

  return (
    <>
      {parts.map((part, index) => {
        if (part.toLowerCase() === query.toLowerCase()) {
          return <mark key={index}>{part}</mark>
        }
        return <span key={index}>{part}</span>
      })}
    </>
  )
}

