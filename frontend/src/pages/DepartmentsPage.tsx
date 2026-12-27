import { useState } from 'react'
import { api } from '../api/client'
import type { Department } from '../api/types'
import ConfirmDialog from '../components/ConfirmDialog'
import DataTable, { type Column } from '../components/DataTable'
import Field from '../components/Field'
import FormModal from '../components/FormModal'
import { useApi } from '../hooks/useApi'
import { useSubmit } from '../hooks/useSubmit'

export default function DepartmentsPage() {
  const { data, loading, error, reload } = useApi<Department[]>('/departments')
  const [editing, setEditing] = useState<Department | 'new' | null>(null)
  const [deleting, setDeleting] = useState<Department | null>(null)

  const columns: Column<Department>[] = [
    { header: 'Name', render: (d) => d.name },
    { header: 'Employees', render: (d) => d.employeeCount },
    {
      header: 'Actions',
      render: (d) => (
        <div className="row-actions">
          <button className="button" onClick={() => setEditing(d)}>
            Edit
          </button>
          <button className="button" onClick={() => setDeleting(d)}>
            Delete
          </button>
        </div>
      ),
    },
  ]

  function handleDone() {
    setEditing(null)
    setDeleting(null)
    reload()
  }

  return (
    <>
      <div className="page-header">
        <h1>Departments</h1>
        <button className="button primary" onClick={() => setEditing('new')}>
          Add department
        </button>
      </div>
      <DataTable name="departments" columns={columns} rows={data} loading={loading} error={error} onRetry={reload} />

      {editing && (
        <DepartmentForm
          department={editing === 'new' ? undefined : editing}
          onSaved={handleDone}
          onClose={() => setEditing(null)}
        />
      )}
      {deleting && (
        <ConfirmDialog
          title="Delete department"
          confirmLabel="Delete"
          action={() => api.delete(`/departments/${deleting.id}`)}
          onDone={handleDone}
          onClose={() => setDeleting(null)}
        >
          Delete {deleting.name}? Only departments without employees can be deleted.
        </ConfirmDialog>
      )}
    </>
  )
}

interface FormProps {
  department?: Department
  onSaved: () => void
  onClose: () => void
}

function DepartmentForm({ department, onSaved, onClose }: FormProps) {
  const [name, setName] = useState(department?.name ?? '')
  const { submit, saving, error, fieldErrors } = useSubmit()

  const save = () => (department ? api.put(`/departments/${department.id}`, { name }) : api.post('/departments', { name }))

  return (
    <FormModal
      title={department ? 'Edit department' : 'Add department'}
      submitLabel="Save"
      saving={saving}
      error={error}
      onSubmit={() => submit(save, onSaved)}
      onClose={onClose}
    >
      <Field label="Name" errors={fieldErrors.name}>
        <input required maxLength={100} value={name} onChange={(e) => setName(e.target.value)} />
      </Field>
    </FormModal>
  )
}
