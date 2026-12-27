import { useCallback, useEffect, useState } from 'react'
import { api } from '../api/client'

interface ApiState<T> {
  data?: T
  error?: string
  loading: boolean
}

/** Loads data from the API and tracks its loading and error state. Pass null to skip loading. */
export function useApi<T>(path: string | null) {
  const [state, setState] = useState<ApiState<T>>({ loading: path !== null })
  const [version, setVersion] = useState(0)

  useEffect(() => {
    if (path === null) return
    const controller = new AbortController()
    setState((previous) => ({ data: previous.data, loading: true }))

    api
      .get<T>(path, controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) setState({ data, loading: false })
      })
      .catch((error: Error) => {
        if (!controller.signal.aborted) setState({ error: error.message, loading: false })
      })

    return () => controller.abort()
  }, [path, version])

  const reload = useCallback(() => setVersion((v) => v + 1), [])
  return { ...state, reload }
}
