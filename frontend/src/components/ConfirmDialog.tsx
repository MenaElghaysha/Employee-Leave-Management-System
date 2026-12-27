import type { ReactNode } from 'react'
import { useSubmit } from '../hooks/useSubmit'
import FormModal from './FormModal'

interface Props {
  title: string
  confirmLabel: string
  action: () => Promise<unknown>
  onDone: () => void
  onClose: () => void
  children: ReactNode
}

export default function ConfirmDialog({ title, confirmLabel, action, onDone, onClose, children }: Props) {
  const { submit, saving, error } = useSubmit()

  return (
    <FormModal
      title={title}
      submitLabel={confirmLabel}
      danger
      saving={saving}
      error={error}
      onSubmit={() => submit(action, onDone)}
      onClose={onClose}
    >
      <p>{children}</p>
    </FormModal>
  )
}
