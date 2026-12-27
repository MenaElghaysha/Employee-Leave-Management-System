import { useState } from 'react'
import { api } from '../../api/client'
import { roles, type Department, type EmployeeListItem, type Manager, type Paged } from '../../api/types'
import { useAuth } from '../../auth/AuthContext'
import Badge from '../../components/Badge'
import ConfirmDialog from '../../components/ConfirmDialog'
import DataTable, { type Column } from '../../components/DataTable'
import Pagination from '../../components/Pagination'
import SearchInput from '../../components/SearchInput'
import SelectFilter from '../../components/SelectFilter'
import { formatDate } from '../../format'
import { useApi } from '../../hooks/useApi'
import { useListQuery } from '../../hooks/useListQuery'
import { useSubmit } from '../../hooks/useSubmit'
import EmployeeForm from './EmployeeForm'

const columns: Column<EmployeeListItem>[] = [
  { header: 'ID', sortBy: 'id', render: (e) => e.id },
  { header: 'Full name', sortBy: 'name', render: (e) => e.fullName },
  { header: 'Email', sortBy: 'email', render: (e) => e.email },
  { header: 'Department', sortBy: 'department', render: (e) => e.department },
  { header: 'Job title', sortBy: 'jobTitle', render: (e) => e.jobTitle },
  { header: 'Hire date', sortBy: 'hireDate', render: (e) => formatDate(e.hireDate) },
  { header: 'Manager', render: (e) => e.manager ?? 'None' },
  { header: 'Role', render: (e) => e.role },
  { header: 'Status', render: (e) => <Badge status={e.isActive ? 'Active' : 'Inactive'} /> },
]

/** Administrators manage all employees here. Managers see their own team, read-only. */
export default function EmployeesPage() {
  const isAdministrator = useAuth().user?.role === 'Administrator'
  const list = useListQuery({ by: 'name', desc: false })
  const { data, loading, error, reload } = useApi<Paged<EmployeeListItem>>(`/employees?${list.queryString}`)
  const departments = useApi<Department[]>('/departments')
  const managers = useApi<Manager[]>(isAdministrator ? '/employees/managers' : null)

  const [editing, setEditing] = useState<number | 'new' | null>(null)
  const [deactivating, setDeactivating] = useState<EmployeeListItem | null>(null)
  const activation = useSubmit()

  function handleDone() {
    setEditing(null)
    setDeactivating(null)
    reload()
    managers.reload()
  }

  const actions: Column<EmployeeListItem> = {
    header: 'Actions',
    render: (e) => (
      <div className="row-actions">
        <button className="button" onClick={() => setEditing(e.id)}>
          Edit
        </button>
        {e.isActive ? (
          <button className="button" onClick={() => setDeactivating(e)}>
            Deactivate
          </button>
        ) : (
          <button
            className="button"
            disabled={activation.saving}
            onClick={() => activation.submit(() => api.post(`/employees/${e.id}/activate`), handleDone)}
          >
            Activate
          </button>
        )}
      </div>
    ),
  }

  return (
    <>
      <div className="page-header">
        <h1>{isAdministrator ? 'Employees' : 'My team'}</h1>
        {isAdministrator && (
          <button className="button primary" onClick={() => setEditing('new')}>
            Add employee
          </button>
        )}
      </div>

      <div className="filters">
        <SearchInput label="Search name or email" onSearch={(text) => list.setFilter('search', text)} />
        <SelectFilter
          label="Department"
          value={list.filters.departmentId}
          options={(departments.data ?? []).map((d) => ({ value: d.id, label: d.name }))}
          onChange={(value) => list.setFilter('departmentId', value)}
        />
        <SelectFilter
          label="Status"
          value={list.filters.isActive}
          options={[
            { value: 'true', label: 'Active' },
            { value: 'false', label: 'Inactive' },
          ]}
          onChange={(value) => list.setFilter('isActive', value)}
        />
        <SelectFilter
          label="Role"
          value={list.filters.role}
          options={roles.map((role) => ({ value: role, label: role }))}
          onChange={(value) => list.setFilter('role', value)}
        />
        {isAdministrator && (
          <SelectFilter
            label="Manager"
            value={list.filters.managerId}
            options={(managers.data ?? []).map((m) => ({ value: m.id, label: m.fullName }))}
            onChange={(value) => list.setFilter('managerId', value)}
          />
        )}
      </div>

      {activation.error && (
        <p className="alert" role="alert">
          {activation.error}
        </p>
      )}

      <DataTable
        name="employees"
        columns={isAdministrator ? [...columns, actions] : columns}
        rows={data?.items}
        loading={loading}
        error={error}
        onRetry={reload}
        sort={list.sort}
        onSort={list.toggleSort}
      />
      <Pagination result={data} onPage={list.setPage} />

      {editing && (
        <EmployeeForm
          employeeId={editing === 'new' ? undefined : editing}
          departments={departments.data ?? []}
          managers={managers.data ?? []}
          onSaved={handleDone}
          onClose={() => setEditing(null)}
        />
      )}
      {deactivating && (
        <ConfirmDialog
          title="Deactivate employee"
          confirmLabel="Deactivate"
          action={() => api.delete(`/employees/${deactivating.id}`)}
          onDone={handleDone}
          onClose={() => setDeactivating(null)}
        >
          Deactivate {deactivating.fullName}? They can no longer sign in and their pending leave requests are cancelled.
          Their history is kept.
        </ConfirmDialog>
      )}
    </>
  )
}
