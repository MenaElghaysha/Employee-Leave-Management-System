import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { logout } from '../api/client'
import type { Role } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { useSubmit } from '../hooks/useSubmit'

const links: { to: string; label: string; roles?: Role[] }[] = [
  { to: '/', label: 'Dashboard' },
  { to: '/my-leave', label: 'My leave' },
  { to: '/leave-requests', label: 'Leave requests', roles: ['Manager', 'Administrator'] },
  { to: '/employees', label: 'Employees', roles: ['Manager', 'Administrator'] },
  { to: '/departments', label: 'Departments', roles: ['Administrator'] },
  { to: '/leave-types', label: 'Leave types', roles: ['Administrator'] },
  { to: '/audit-log', label: 'Audit log', roles: ['Administrator'] },
  { to: '/profile', label: 'My profile' },
]

export default function Layout() {
  const navigate = useNavigate()
  const { submit, saving, error } = useSubmit()
  const user = useAuth().user!

  return (
    <div className="layout">
      <aside className="sidebar">
        <p className="brand">Employee Management</p>
        <nav>
          {links
            .filter((link) => !link.roles || link.roles.includes(user.role))
            .map((link) => (
              <NavLink key={link.to} to={link.to} end>
                {link.label}
              </NavLink>
            ))}
        </nav>
        <div className="account">
          <strong>{user.fullName}</strong>
          <span>{user.role}</span>
          <button className="button" onClick={() => submit(logout, () => navigate('/'))} disabled={saving}>
            Sign out
          </button>
          {error && <span className="error-text">{error}</span>}
        </div>
      </aside>
      <main>
        <Outlet />
      </main>
    </div>
  )
}
