import { useState } from 'react'
import { api } from '../../api/client'
import { leaveStatuses, type LeaveBalance, type LeaveRequest, type Paged } from '../../api/types'
import { useAuth } from '../../auth/AuthContext'
import BalanceCard from '../../components/BalanceCard'
import ConfirmDialog from '../../components/ConfirmDialog'
import DataTable, { type Column } from '../../components/DataTable'
import Pagination from '../../components/Pagination'
import SelectFilter from '../../components/SelectFilter'
import StateMessage from '../../components/StateMessage'
import { formatDate } from '../../format'
import { useApi } from '../../hooks/useApi'
import { useListQuery } from '../../hooks/useListQuery'
import LeaveRequestForm from './LeaveRequestForm'
import LeaveStatusCell from './LeaveStatusCell'

export default function MyLeavePage() {
  const user = useAuth().user!
  const balances = useApi<LeaveBalance[]>(`/employees/${user.employeeId}/leave-balances`)
  const list = useListQuery({ by: 'startDate', desc: true })
  const requests = useApi<Paged<LeaveRequest>>(`/leave-requests/mine?${list.queryString}`)

  const [requesting, setRequesting] = useState(false)
  const [cancelling, setCancelling] = useState<LeaveRequest | null>(null)

  function handleDone() {
    setRequesting(false)
    setCancelling(null)
    balances.reload()
    requests.reload()
  }

  const columns: Column<LeaveRequest>[] = [
    { header: 'Type', sortBy: 'leaveType', render: (r) => r.leaveType },
    { header: 'From', sortBy: 'startDate', render: (r) => formatDate(r.startDate) },
    { header: 'To', render: (r) => formatDate(r.endDate) },
    { header: 'Days', sortBy: 'days', render: (r) => r.days },
    { header: 'Reason', render: (r) => r.reason },
    { header: 'Status', sortBy: 'status', render: (r) => <LeaveStatusCell request={r} /> },
    {
      header: 'Actions',
      render: (r) =>
        r.status === 'Pending' && (
          <button className="button" onClick={() => setCancelling(r)}>
            Cancel
          </button>
        ),
    },
  ]

  return (
    <>
      <div className="page-header">
        <h1>My leave</h1>
        <button className="button primary" onClick={() => setRequesting(true)} disabled={!balances.data}>
          Request leave
        </button>
      </div>

      {balances.error && <StateMessage onRetry={balances.reload}>{`Unable to load balances. ${balances.error}`}</StateMessage>}
      <div className="cards wide">
        {balances.data?.map((balance) => (
          <BalanceCard key={balance.leaveTypeId} balance={balance} />
        ))}
      </div>

      <h2>My requests</h2>
      <div className="filters">
        <SelectFilter
          label="Status"
          value={list.filters.status}
          options={leaveStatuses.map((status) => ({ value: status, label: status }))}
          onChange={(value) => list.setFilter('status', value)}
        />
      </div>
      <DataTable
        name="leave requests"
        columns={columns}
        rows={requests.data?.items}
        loading={requests.loading}
        error={requests.error}
        onRetry={requests.reload}
        sort={list.sort}
        onSort={list.toggleSort}
      />
      <Pagination result={requests.data} onPage={list.setPage} />

      {requesting && balances.data && (
        <LeaveRequestForm balances={balances.data} onSaved={handleDone} onClose={() => setRequesting(false)} />
      )}
      {cancelling && (
        <ConfirmDialog
          title="Cancel leave request"
          confirmLabel="Cancel request"
          action={() => api.post(`/leave-requests/${cancelling.id}/cancel`)}
          onDone={handleDone}
          onClose={() => setCancelling(null)}
        >
          Cancel your {cancelling.leaveType} request from {formatDate(cancelling.startDate)} to{' '}
          {formatDate(cancelling.endDate)}?
        </ConfirmDialog>
      )}
    </>
  )
}
