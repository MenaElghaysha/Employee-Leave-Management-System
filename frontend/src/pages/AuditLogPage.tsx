import type { AuditLog, Paged } from '../api/types'
import DataTable, { type Column } from '../components/DataTable'
import Pagination from '../components/Pagination'
import SearchInput from '../components/SearchInput'
import SelectFilter from '../components/SelectFilter'
import { formatDateTime } from '../format'
import { useApi } from '../hooks/useApi'
import { useListQuery } from '../hooks/useListQuery'

const entities = [
  { value: 'Employee', label: 'Employee' },
  { value: 'User', label: 'User (roles)' },
  { value: 'LeaveRequest', label: 'Leave request' },
  { value: 'LeaveType', label: 'Leave type' },
  { value: 'Department', label: 'Department' },
]

const columns: Column<AuditLog>[] = [
  { header: 'Date', sortBy: 'date', render: (log) => formatDateTime(log.date) },
  { header: 'User', sortBy: 'userName', render: (log) => log.userName },
  { header: 'Action', sortBy: 'action', render: (log) => log.action },
  { header: 'Entity', render: (log) => log.entity },
  { header: 'Entity ID', render: (log) => log.entityId },
  { header: 'Details', render: (log) => log.details },
]

export default function AuditLogPage() {
  const list = useListQuery({ by: 'date', desc: true })
  const { data, loading, error, reload } = useApi<Paged<AuditLog>>(`/audit-logs?${list.queryString}`)

  return (
    <>
      <h1>Audit log</h1>
      <div className="filters">
        <SearchInput label="Search user or action" onSearch={(text) => list.setFilter('search', text)} />
        <SelectFilter
          label="Entity"
          value={list.filters.entity}
          options={entities}
          onChange={(value) => list.setFilter('entity', value)}
        />
      </div>
      <DataTable
        name="audit entries"
        columns={columns}
        rows={data?.items}
        loading={loading}
        error={error}
        onRetry={reload}
        sort={list.sort}
        onSort={list.toggleSort}
      />
      <Pagination result={data} onPage={list.setPage} />
    </>
  )
}
