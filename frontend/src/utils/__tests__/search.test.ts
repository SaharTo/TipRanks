import { describe, it, expect } from 'vitest'
import { groupResults } from '../search'
import type { AutocompleteResult } from '../../types'

describe('search utilities', () => {
  describe('groupResults', () => {
    it('groups results by type correctly', () => {
      const results: AutocompleteResult[] = [
        {
          type: 'stock',
          ticker: 'AAPL',
          name: 'Apple Inc',
          marketCap: 1000000,
        },
        {
          type: 'expert',
          name: 'David Chen',
          expertType: 'blogger',
        },
        {
          type: 'stock',
          ticker: 'MSFT',
          name: 'Microsoft',
          marketCap: 2000000,
        },
      ]

      const grouped = groupResults(results)

      expect(grouped.stocks).toHaveLength(2)
      expect(grouped.experts).toHaveLength(1)
      expect(grouped.stocks[0].ticker).toBe('AAPL')
      expect(grouped.experts[0].name).toBe('David Chen')
    })

    it('handles empty results', () => {
      const results: AutocompleteResult[] = []
      const grouped = groupResults(results)

      expect(grouped.stocks).toHaveLength(0)
      expect(grouped.experts).toHaveLength(0)
    })

    it('handles only stocks', () => {
      const results: AutocompleteResult[] = [
        {
          type: 'stock',
          ticker: 'AAPL',
          name: 'Apple Inc',
          marketCap: 1000000,
        },
      ]

      const grouped = groupResults(results)

      expect(grouped.stocks).toHaveLength(1)
      expect(grouped.experts).toHaveLength(0)
    })

    it('handles only experts', () => {
      const results: AutocompleteResult[] = [
        {
          type: 'expert',
          name: 'David Chen',
          expertType: 'blogger',
        },
      ]

      const grouped = groupResults(results)

      expect(grouped.stocks).toHaveLength(0)
      expect(grouped.experts).toHaveLength(1)
    })
  })
})

