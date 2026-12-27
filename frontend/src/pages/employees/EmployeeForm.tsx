import { useState } from 'react'
import { api } from '../../api/client'
import { roles, type Department, type EmployeeDetails, type Manager, type Role } from '../../api/types'
import Field from '../../components/Field'
import FormModal from '../../components/FormModal'
import Modal from '../../components/Modal'
import StateMessage from '../../components/StateMessage'
import { useApi } from '../../hooks/useApi'
import { useSubmit } from '../../hooks/useSubmit'

interface Props {
  /** Leave out to add a new employee. */
  employeeId?: number
  departments: Department[]
  managers: Manager[]
  onSaved: () => void
  onClose: () => void
}

/** Loads the employee first when editing, then shows the form. */
export default function EmployeeForm(props: Props) {
  const { employeeId, onClose } = props
  const { data, error, reload } = useApi<EmployeeDetails>(employeeId ? `/employees/${employeeId}` : null)

  if (employeeId && !data) {
    return (
      <Modal title="Edit employee" onClose={onClose}>
        {error ? <StateMessage onRetry={reload}>{error}</StateMessage> : <StateMessage>Loading employee…</StateMessage>}
      </Modal>
    )
  }
  return <Form {...props} employee={data} />
}

function Form({ employee, departments, managers, onSaved, onClose }: Props & { employee?: EmployeeDetails }) {
  const { submit, saving, error, fieldErrors } = useSubmit()
  const [form, setForm] = useState({
    fullName: employee?.fullName ?? '',
    email: employee?.email ?? '',
    jobTitle: employee?.jobTitle ?? '',
    hireDate: employee?.hireDate ?? '',
    departmentId: employee ? String(employee.departmentId) : '',
    managerId: employee?.managerId ? String(employee.managerId) : '',
    role: employee?.role ?? ('Employee' as Role),
    password: '',
  })

  const set = (changes: Partial<typeof form>) => setForm((current) => ({ ...current, ...changes }))

  function save() {
    const { password, ...fields } = form
    const body = { ...fields, departmentId: Number(form.departmentId), managerId: Number(form.managerId) || null }
    return employee ? api.put(`/employees/${employee.id}`, body) : api.post('/employees', { ...body, password })
  }

  return (
    <FormModal
      title={employee ? 'Edit employee' : 'Add employee'}
      submitLabel="Save"
      saving={saving}
      error={error}
      onSubmit={() => submit(save, onSaved)}
      onClose={onClose}
    >
      <div className="form-grid">
        <Field label="Full name" errors={fieldErrors.fullName}>
          <input required maxLength={150} value={form.fullName} onChange={(e) => set({ fullName: e.target.value })} />
        </Field>
        <Field label="Email" errors={fieldErrors.email}>
          <input type="email" required maxLength={200} value={form.email} onChange={(e) => set({ email: e.target.value })} />
        </Field>
        <Field label="Job title" errors={fieldErrors.jobTitle}>
          <input required maxLength={100} value={form.jobTitle} onChange={(e) => set({ jobTitle: e.target.value })} />
        </Field>
        <Field label="Hire date" errors={fieldErrors.hireDate}>
          <input type="date" required value={form.hireDate} onChange={(e) => set({ hireDate: e.target.value })} />
        </Field>
        <Field label="Department" errors={fieldErrors.departmentId}>
          <select required value={form.departmentId} onChange={(e) => set({ departmentId: e.target.value })}>
            <option value="">Select…</option>
            {departments.map((d) => (
              <option key={d.id} value={d.id}>
                {d.name}
              </option>
            ))}
          </select>
        </Field>
        <Field label="Manager" errors={fieldErrors.managerId}>
          <select value={form.managerId} onChange={(e) => set({ managerId: e.target.value })}>
            <option value="">None</option>
            {managers
              .filter((m) => m.id !== employee?.id)
              .map((m) => (
                <option key={m.id} value={m.id}>
                  {m.fullName}
                </option>
              ))}
          </select>
        </Field>
        <Field label="Role" errors={fieldErrors.role}>
          <select value={form.role} onChange={(e) => set({ role: e.target.value as Role })}>
            {roles.map((role) => (
              <option key={role}>{role}</option>
            ))}
          </select>
        </Field>
        {!employee && (
          <Field label="Initial password (min. 8 characters)" errors={fieldErrors.password}>
            <input
              type="password"
              autoComplete="new-password"
              required
              minLength={8}
              maxLength={100}
              value={form.password}
              onChange={(e) => set({ password: e.target.value })}
            />
          </Field>
        )}
      </div>
    </FormModal>
  )
}
