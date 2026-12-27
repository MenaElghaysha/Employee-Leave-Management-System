import type { ReactNode } from 'react'
import type { Sort } from '../hooks/useListQuery'
import StateMessage from './StateMessage'

export interface Column<T> {
  header: string
  render: (row: T) => ReactNode
  /** The sortBy value of the API. Leave out for columns that cannot be sorted. */
  sortBy?: string
}

interface Props<T> {
  /** What the rows are, in plural. Used in the loading, empty and error messages. */
  name: string
  columns: Column<T>[]
  rows?: T[]
  loading: boolean
  error?: string
  onRetry: () => void
  sort?: Sort
  onSort?: (by: string) => void
}

export default function DataTable<T extends { id: number }>(props: Props<T>) {
  const { name, columns, rows, loading, error, onRetry, sort, onSort } = props

  if (error) return <StateMessage onRetry={onRetry}>{`Unable to load ${name}. ${error}`}</StateMessage>
  if (!rows) return <StateMessage>{`Loading ${name}…`}</StateMessage>
  if (rows.length === 0) return <StateMessage>{loading ? `Loading ${name}…` : `No ${name} found.`}</StateMessage>

  return (
    <div className="table-wrapper" aria-busy={loading}>
      <table>
        <thead>
          <tr>
            {columns.map(({ header, sortBy }) => {
              const active = sortBy !== undefined && sort?.by === sortBy
              return (
                <th key={header} aria-sort={active ? (sort.desc ? 'descending' : 'ascending') : undefined}>
                  {sortBy && onSort ? (
                    <button className="sort-button" onClick={() => onSort(sortBy)}>
                      {header} <span aria-hidden>{active ? (sort.desc ? '↓' : '↑') : '↕'}</span>
                    </button>
                  ) : (
                    header
                  )}
                </th>
              )
            })}
          </tr>
        </thead>
        <tbody>
          {rows.map((row) => (
            <tr key={row.id}>
              {columns.map((column) => (
                <td key={column.header}>{column.render(row)}</td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
