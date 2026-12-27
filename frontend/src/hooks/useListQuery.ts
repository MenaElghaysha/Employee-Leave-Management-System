import { useState } from 'react'

export interface Sort {
  by: string
  desc: boolean
}

/** Holds page, sorting and filters of a list and turns them into a query string for the API. */
export function useListQuery(initialSort: Sort, initialFilters: Record<string, string> = {}) {
  const [page, setPage] = useState(1)
  const [sort, setSort] = useState(initialSort)
  const [filters, setFilters] = useState(initialFilters)

  function setFilter(name: string, value: string) {
    setFilters((current) => ({ ...current, [name]: value }))
    setPage(1)
  }

  function toggleSort(by: string) {
    setSort((current) => ({ by, desc: current.by === by && !current.desc }))
    setPage(1)
  }

  const params = new URLSearchParams({ page: String(page), sortBy: sort.by, sortDesc: String(sort.desc) })
  Object.entries(filters).forEach(([name, value]) => value && params.set(name, value))

  return { queryString: params.toString(), sort, toggleSort, filters, setFilter, setPage }
}
