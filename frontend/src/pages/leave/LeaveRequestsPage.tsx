import { useState } from 'react'
import { api } from '../../api/client'
import { leaveStatuses, type Department, type LeaveRequest, type LeaveType, type Paged } from '../../api/types'
import { useAuth } from '../../auth/AuthContext'
import DataTable, { type Column } from '../../components/DataTable'
import Pagination from '../../components/Pagination'
import SearchInput from '../../components/SearchInput'
import SelectFilter from '../../components/SelectFilter'
import { formatDate } from '../../format'
import { useApi } from '../../hooks/useApi'
import { useListQuery } from '../../hooks/useListQuery'
import { useSubmit } from '../../hooks/useSubmit'
import LeaveStatusCell from './LeaveStatusCell'
import RejectDialog from './RejectDialog'

/** The approval screen. Managers see requests of their team, administrators see all requests. */
export default function LeaveRequestsPage() {
  const user = useAuth().user!
  const list = useListQuery({ by: 'startDate', desc: true }, { status: 'Pending' })
  const { data, loading, error, reload } = useApi<Paged<LeaveRequest>>(`/leave-requests?${list.queryString}`)
  const departments = useApi<Department[]>('/departments')
  const leaveTypes = useApi<LeaveType[]>('/leave-types')

  const [rejecting, setRejecting] = useState<LeaveRequest | null>(null)
  const approval = useSubmit()

  const columns: Column<LeaveRequest>[] = [
    { header: 'Employee', sortBy: 'employee', render: (r) => r.employee },
    { header: 'Department', sortBy: 'department', render: (r) => r.department },
    { header: 'Type', sortBy: 'leaveType', render: (r) => r.leaveType },
    { header: 'From', sortBy: 'startDate', render: (r) => formatDate(r.startDate) },
    { header: 'To', render: (r) => formatDate(r.endDate) },
    { header: 'Days', sortBy: 'days', render: (r) => r.days },
    { header: 'Reason', render: (r) => r.reason },
    { header: 'Status', sortBy: 'status', render: (r) => <LeaveStatusCell request={r} /> },
    {
      header: 'Actions',
      render: (r) =>
        r.status === 'Pending' &&
        r.employeeId !== user.employeeId && (
          <div className="row-actions">
            <button
              className="button primary"
              disabled={approval.saving}
              onClick={() => approval.submit(() => api.post(`/leave-requests/${r.id}/approve`), reload)}
            >
              Approve
            </button>
            <button className="button" disabled={approval.saving} onClick={() => setRejecting(r)}>
              Reject
            </button>
          </div>
        ),
    },
  ]

  return (
    <>
      <h1>{user.role === 'Manager' ? 'Team leave requests' : 'Leave requests'}</h1>

      <div className="filters">
        <SearchInput label="Search employee" onSearch={(text) => list.setFilter('search', text)} />
        <SelectFilter
          label="Status"
          value={list.filters.status}
          options={leaveStatuses.map((status) => ({ value: status, label: status }))}
          onChange={(value) => list.setFilter('status', value)}
        />
        <SelectFilter
          label="Type"
          value={list.filters.leaveTypeId}
          options={(leaveTypes.data ?? []).map((t) => ({ value: t.id, label: t.name }))}
          onChange={(value) => list.setFilter('leaveTypeId', value)}
        />
        <SelectFilter
          label="Department"
          value={list.filters.departmentId}
          options={(departments.data ?? []).map((d) => ({ value: d.id, label: d.name }))}
          onChange={(value) => list.setFilter('departmentId', value)}
        />
        <label>
          From
          <input type="date" value={list.filters.from ?? ''} onChange={(e) => list.setFilter('from', e.target.value)} />
        </label>
        <label>
          To
          <input type="date" value={list.filters.to ?? ''} onChange={(e) => list.setFilter('to', e.target.value)} />
        </label>
      </div>

      {approval.error && (
        <p className="alert" role="alert">
          {approval.error}
        </p>
      )}

      <DataTable
        name="leave requests"
        columns={columns}
        rows={data?.items}
        loading={loading}
        error={error}
        onRetry={reload}
        sort={list.sort}
        onSort={list.toggleSort}
      />
      <Pagination result={data} onPage={list.setPage} />

      {rejecting && (
        <RejectDialog
          request={rejecting}
          onDone={() => {
            setRejecting(null)
            reload()
          }}
          onClose={() => setRejecting(null)}
        />
      )}
    </>
  )
}
