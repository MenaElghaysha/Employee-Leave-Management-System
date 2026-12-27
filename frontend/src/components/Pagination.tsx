import type { Paged } from '../api/types'

interface Props {
  result?: Paged<unknown>
  onPage: (page: number) => void
}

export default function Pagination({ result, onPage }: Props) {
  if (!result || result.totalCount === 0) return null

  const { page, pageSize, totalCount } = result
  const pages = Math.ceil(totalCount / pageSize)

  return (
    <div className="pagination">
      <span>
        {totalCount} {totalCount === 1 ? 'result' : 'results'}, page {page} of {pages}
      </span>
      <button className="button" onClick={() => onPage(page - 1)} disabled={page <= 1}>
        Previous
      </button>
      <button className="button" onClick={() => onPage(page + 1)} disabled={page >= pages}>
        Next
      </button>
    </div>
  )
}
