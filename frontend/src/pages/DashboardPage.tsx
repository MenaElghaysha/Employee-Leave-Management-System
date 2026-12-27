import type { Dashboard } from '../api/types'
import BalanceCard from '../components/BalanceCard'
import StatCard from '../components/StatCard'
import StateMessage from '../components/StateMessage'
import { useApi } from '../hooks/useApi'

export default function DashboardPage() {
  const { data, error, reload } = useApi<Dashboard>('/dashboard')

  if (error) return <StateMessage onRetry={reload}>{`Unable to load the dashboard. ${error}`}</StateMessage>
  if (!data) return <StateMessage>Loading dashboard…</StateMessage>

  const { personal, team, system } = data

  return (
    <>
      <h1>Dashboard</h1>

      {system && (
        <section>
          <h2>Company</h2>
          <div className="cards">
            <StatCard label="Total employees" value={system.totalEmployees} />
            <StatCard label="Active employees" value={system.activeEmployees} />
            <StatCard label="Departments" value={system.departments} />
            <StatCard label="Pending leave requests" value={system.pendingLeaveRequests} />
            <StatCard label="Approved this month" value={system.approvedThisMonth} />
          </div>
        </section>
      )}

      {team && (
        <section>
          <h2>My team</h2>
          <div className="cards">
            <StatCard label="Team members" value={team.teamMembers} />
            <StatCard label="Pending requests" value={team.pendingRequests} />
            <StatCard label="Approved this month" value={team.approvedThisMonth} />
            <StatCard label="Currently away" value={team.employeesCurrentlyAway} />
          </div>
        </section>
      )}

      <section>
        <h2>My leave</h2>
        <div className="cards">
          <StatCard label="Pending requests" value={personal.pendingRequests} />
          <StatCard label="Approved this year" value={personal.approvedThisYear} />
          <StatCard label="Rejected requests" value={personal.rejectedRequests} />
        </div>
        <div className="cards wide">
          {personal.balances.map((balance) => (
            <BalanceCard key={balance.leaveTypeId} balance={balance} />
          ))}
        </div>
      </section>
    </>
  )
}
