import { useState } from 'react'
import { api } from '../../api/client'
import type { LeaveBalance } from '../../api/types'
import Field from '../../components/Field'
import FormModal from '../../components/FormModal'
import { useApi } from '../../hooks/useApi'
import { useSubmit } from '../../hooks/useSubmit'

interface Props {
  balances: LeaveBalance[]
  onSaved: () => void
  onClose: () => void
}

export default function LeaveRequestForm({ balances, onSaved, onClose }: Props) {
  const { submit, saving, error, fieldErrors } = useSubmit()
  const [form, setForm] = useState({ leaveTypeId: '', startDate: '', endDate: '', reason: '' })
  const set = (changes: Partial<typeof form>) => setForm((current) => ({ ...current, ...changes }))

  const { startDate, endDate } = form
  const endsBeforeStart = startDate !== '' && endDate !== '' && endDate < startDate
  const hasValidDates = startDate !== '' && endDate !== '' && !endsBeforeStart
  const workingDays = useApi<{ days: number }>(
    hasValidDates ? `/leave-requests/working-days?start=${startDate}&end=${endDate}` : null,
  )

  function save() {
    return api.post('/leave-requests', { ...form, leaveTypeId: Number(form.leaveTypeId) })
  }

  return (
    <FormModal
      title="Request leave"
      submitLabel="Submit request"
      saving={saving}
      error={error}
      onSubmit={() => !endsBeforeStart && submit(save, onSaved)}
      onClose={onClose}
    >
      <Field label="Leave type" errors={fieldErrors.leaveTypeId}>
        <select required value={form.leaveTypeId} onChange={(e) => set({ leaveTypeId: e.target.value })}>
          <option value="">Select…</option>
          {balances.map((b) => (
            <option key={b.leaveTypeId} value={b.leaveTypeId}>
              {b.leaveType} ({b.remaining} days left in {b.year})
            </option>
          ))}
        </select>
      </Field>
      <div className="form-grid">
        <Field label="From" errors={fieldErrors.startDate}>
          <input type="date" required value={startDate} onChange={(e) => set({ startDate: e.target.value })} />
        </Field>
        <Field
          label="To"
          errors={endsBeforeStart ? ['The end date cannot be before the start date.'] : fieldErrors.endDate}
        >
          <input type="date" required value={endDate} onChange={(e) => set({ endDate: e.target.value })} />
        </Field>
      </div>
      {hasValidDates && workingDays.data && !workingDays.loading && (
        <p className="hint">Requested leave: {workingDays.data.days} day(s). Weekends are not counted.</p>
      )}
      <Field label="Reason" errors={fieldErrors.reason}>
        <textarea required maxLength={500} rows={3} value={form.reason} onChange={(e) => set({ reason: e.target.value })} />
      </Field>
    </FormModal>
  )
}
