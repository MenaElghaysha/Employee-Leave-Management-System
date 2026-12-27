import { useState } from 'react'
import { ApiError } from '../api/client'

/** Runs an API action and tracks its saving state, error message and errors per field. */
export function useSubmit() {
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<ApiError | null>(null)

  async function submit(action: () => Promise<unknown>, onSuccess?: () => void) {
    setSaving(true)
    setError(null)
    try {
      await action()
      onSuccess?.()
    } catch (e) {
      setError(e instanceof ApiError ? e : new ApiError('Something went wrong. Please try again.'))
    } finally {
      setSaving(false)
    }
  }

  return { submit, saving, error: error?.message, fieldErrors: error?.fieldErrors ?? {} }
}
