import { useState } from 'react'
import { api } from '../../api/client'
import type { LeaveType } from '../../api/types'
import Badge from '../../components/Badge'
import DataTable, { type Column } from '../../components/DataTable'
import Field from '../../components/Field'
import FormModal from '../../components/FormModal'
import { useApi } from '../../hooks/useApi'
import { useSubmit } from '../../hooks/useSubmit'

export default function LeaveTypesPage() {
  const { data, loading, error, reload } = useApi<LeaveType[]>('/leave-types')
  const [editing, setEditing] = useState<LeaveType | 'new' | null>(null)

  const columns: Column<LeaveType>[] = [
    { header: 'Name', render: (t) => t.name },
    { header: 'Days per year', render: (t) => t.daysPerYear },
    { header: 'Status', render: (t) => <Badge status={t.isActive ? 'Active' : 'Inactive'} /> },
    {
      header: 'Actions',
      render: (t) => (
        <button className="button" onClick={() => setEditing(t)}>
          Edit
        </button>
      ),
    },
  ]

  return (
    <>
      <div className="page-header">
        <h1>Leave types</h1>
        <button className="button primary" onClick={() => setEditing('new')}>
          Add leave type
        </button>
      </div>
      <DataTable name="leave types" columns={columns} rows={data} loading={loading} error={error} onRetry={reload} />

      {editing && (
        <LeaveTypeForm
          leaveType={editing === 'new' ? undefined : editing}
          onSaved={() => {
            setEditing(null)
            reload()
          }}
          onClose={() => setEditing(null)}
        />
      )}
    </>
  )
}

interface FormProps {
  leaveType?: LeaveType
  onSaved: () => void
  onClose: () => void
}

function LeaveTypeForm({ leaveType, onSaved, onClose }: FormProps) {
  const [name, setName] = useState(leaveType?.name ?? '')
  const [daysPerYear, setDaysPerYear] = useState(String(leaveType?.daysPerYear ?? ''))
  const [isActive, setIsActive] = useState(leaveType?.isActive ?? true)
  const { submit, saving, error, fieldErrors } = useSubmit()

  function save() {
    const body = { name, daysPerYear: Number(daysPerYear), isActive }
    return leaveType ? api.put(`/leave-types/${leaveType.id}`, body) : api.post('/leave-types', body)
  }

  return (
    <FormModal
      title={leaveType ? 'Edit leave type' : 'Add leave type'}
      submitLabel="Save"
      saving={saving}
      error={error}
      onSubmit={() => submit(save, onSaved)}
      onClose={onClose}
    >
      <Field label="Name" errors={fieldErrors.name}>
        <input required maxLength={100} value={name} onChange={(e) => setName(e.target.value)} />
      </Field>
      <Field label="Days per year" errors={fieldErrors.daysPerYear}>
        <input
          type="number"
          required
          min={0}
          max={366}
          value={daysPerYear}
          onChange={(e) => setDaysPerYear(e.target.value)}
        />
      </Field>
      <label className="checkbox">
        <input type="checkbox" checked={isActive} onChange={(e) => setIsActive(e.target.checked)} />
        Employees can request this type
      </label>
    </FormModal>
  )
}
