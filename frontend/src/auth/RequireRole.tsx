import { Outlet } from 'react-router-dom'
import type { Role } from '../api/types'
import StateMessage from '../components/StateMessage'
import { useAuth } from './AuthContext'

/** Hides pages the user cannot use. The API enforces the same rules on its own. */
export default function RequireRole({ roles }: { roles: Role[] }) {
  const { user } = useAuth()
  return user && roles.includes(user.role) ? (
    <Outlet />
  ) : (
    <StateMessage>You do not have permission to view this page.</StateMessage>
  )
}
