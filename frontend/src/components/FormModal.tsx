import type { ReactNode } from 'react'
import Modal from './Modal'

interface Props {
  title: string
  submitLabel: string
  danger?: boolean
  saving: boolean
  error?: string
  onSubmit: () => void
  onClose: () => void
  children: ReactNode
}

/** A dialog with a form. Also used for confirmations, where the content is just text. */
export default function FormModal(props: Props) {
  const { title, submitLabel, danger, saving, error, onSubmit, onClose, children } = props

  return (
    <Modal title={title} onClose={onClose}>
      <form
        onSubmit={(e) => {
          e.preventDefault()
          onSubmit()
        }}
      >
        {children}
        {error && (
          <p className="alert" role="alert">
            {error}
          </p>
        )}
        <div className="form-actions">
          <button type="button" className="button" onClick={onClose} disabled={saving}>
            Cancel
          </button>
          <button type="submit" className={`button ${danger ? 'danger' : 'primary'}`} disabled={saving}>
            {saving ? 'Please wait…' : submitLabel}
          </button>
        </div>
      </form>
    </Modal>
  )
}
