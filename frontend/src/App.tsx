import { Route, Routes } from 'react-router-dom'
import { useAuth } from './auth/AuthContext'
import RequireRole from './auth/RequireRole'
import Layout from './components/Layout'
import StateMessage from './components/StateMessage'
import AuditLogPage from './pages/AuditLogPage'
import DashboardPage from './pages/DashboardPage'
import DepartmentsPage from './pages/DepartmentsPage'
import EmployeesPage from './pages/employees/EmployeesPage'
import LeaveRequestsPage from './pages/leave/LeaveRequestsPage'
import LeaveTypesPage from './pages/leave/LeaveTypesPage'
import MyLeavePage from './pages/leave/MyLeavePage'
import LoginPage from './pages/LoginPage'
import ProfilePage from './pages/ProfilePage'

export default function App() {
  const { user, restoring } = useAuth()

  if (restoring) return <StateMessage>Loading…</StateMessage>
  if (!user) return <LoginPage />

  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<DashboardPage />} />
        <Route path="profile" element={<ProfilePage />} />
        <Route path="my-leave" element={<MyLeavePage />} />

        <Route element={<RequireRole roles={['Manager', 'Administrator']} />}>
          <Route path="employees" element={<EmployeesPage />} />
          <Route path="leave-requests" element={<LeaveRequestsPage />} />
        </Route>

        <Route element={<RequireRole roles={['Administrator']} />}>
          <Route path="departments" element={<DepartmentsPage />} />
          <Route path="leave-types" element={<LeaveTypesPage />} />
          <Route path="audit-log" element={<AuditLogPage />} />
        </Route>

        <Route path="*" element={<StateMessage>Page not found.</StateMessage>} />
      </Route>
    </Routes>
  )
}
