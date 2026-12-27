import type { ReactNode } from 'react'

interface Props {
  children: ReactNode
  onRetry?: () => void
}

/** Shown in place of content: loading, empty, error or no access. */
export default function StateMessage({ children, onRetry }: Props) {
  return (
    <div className="state-message" role="status">
      <p>{children}</p>
      {onRetry && (
        <button className="button" onClick={onRetry}>
          Try again
        </button>
      )}
    </div>
  )
}
