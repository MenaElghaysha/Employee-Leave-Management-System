import type { EmployeeDetails } from '../api/types'
import StateMessage from '../components/StateMessage'
import { formatDate } from '../format'
import { useApi } from '../hooks/useApi'

export default function ProfilePage() {
  const { data, error, reload } = useApi<EmployeeDetails>('/employees/me')

  if (error) return <StateMessage onRetry={reload}>{`Unable to load your profile. ${error}`}</StateMessage>
  if (!data) return <StateMessage>Loading profile…</StateMessage>

  const rows = [
    ['Employee ID', data.id],
    ['Full name', data.fullName],
    ['Email', data.email],
    ['Department', data.department],
    ['Job title', data.jobTitle],
    ['Hire date', formatDate(data.hireDate)],
    ['Manager', data.manager ?? 'None'],
    ['Role', data.role],
  ]

  return (
    <>
      <h1>My profile</h1>
      <dl className="card details">
        {rows.map(([label, value]) => (
          <div key={label}>
            <dt>{label}</dt>
            <dd>{value}</dd>
          </div>
        ))}
      </dl>
    </>
  )
}
