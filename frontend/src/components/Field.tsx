import type { ReactNode } from 'react'

interface Props {
  label: string
  errors?: string[]
  children: ReactNode
}

export default function Field({ label, errors, children }: Props) {
  return (
    <div className="field">
      <label>
        <span>{label}</span>
        {children}
      </label>
      {errors?.map((error) => (
        <span key={error} className="error-text" role="alert">
          {error}
        </span>
      ))}
    </div>
  )
}
