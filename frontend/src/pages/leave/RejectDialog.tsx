import { useState } from 'react'
import { api } from '../../api/client'
import type { LeaveRequest } from '../../api/types'
import Field from '../../components/Field'
import FormModal from '../../components/FormModal'
import { useSubmit } from '../../hooks/useSubmit'

interface Props {
  request: LeaveRequest
  onDone: () => void
  onClose: () => void
}

export default function RejectDialog({ request, onDone, onClose }: Props) {
  const [reason, setReason] = useState('')
  const { submit, saving, error, fieldErrors } = useSubmit()

  return (
    <FormModal
      title={`Reject leave of ${request.employee}`}
      submitLabel="Reject"
      danger
      saving={saving}
      error={error}
      onSubmit={() => submit(() => api.post(`/leave-requests/${request.id}/reject`, { reason }), onDone)}
      onClose={onClose}
    >
      <Field label="Reason" errors={fieldErrors.reason}>
        <textarea required maxLength={500} rows={3} value={reason} onChange={(e) => setReason(e.target.value)} />
      </Field>
    </FormModal>
  )
}
