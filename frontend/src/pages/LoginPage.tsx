import { useState, type FormEvent } from 'react'
import { login } from '../api/client'
import Field from '../components/Field'
import { useSubmit } from '../hooks/useSubmit'

export default function LoginPage() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const { submit, saving, error, fieldErrors } = useSubmit()

  function handleSubmit(event: FormEvent) {
    event.preventDefault()
    submit(() => login(email, password))
  }

  return (
    <div className="login">
      <form className="card" onSubmit={handleSubmit}>
        <h1>Employee Management</h1>
        <Field label="Email" errors={fieldErrors.email}>
          <input type="email" autoComplete="username" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </Field>
        <Field label="Password" errors={fieldErrors.password}>
          <input
            type="password"
            autoComplete="current-password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </Field>
        {error && (
          <p className="alert" role="alert">
            {error}
          </p>
        )}
        <button className="button primary" disabled={saving}>
          {saving ? 'Signing in…' : 'Sign in'}
        </button>
      </form>
    </div>
  )
}
