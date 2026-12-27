import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { onSessionChange, refreshSession } from '../api/client'
import type { CurrentUser } from '../api/types'

interface AuthState {
  user: CurrentUser | null
  /** True while the previous session is being restored after a page load. */
  restoring: boolean
}

const AuthContext = createContext<AuthState>({ user: null, restoring: true })

export const useAuth = () => useContext(AuthContext)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null)
  const [restoring, setRestoring] = useState(true)

  useEffect(() => {
    onSessionChange(setUser)
    refreshSession()
      .catch(() => {}) // No connection: show the sign-in page.
      .finally(() => setRestoring(false))
  }, [])

  return <AuthContext value={{ user, restoring }}>{children}</AuthContext>
}
