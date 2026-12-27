import type { AuthResponse, CurrentUser } from './types'

export class ApiError extends Error {
  constructor(
    message: string,
    readonly status = 0,
    readonly fieldErrors: Record<string, string[]> = {},
  ) {
    super(message)
  }
}

type SessionListener = (user: CurrentUser | null) => void

// The access token lives in memory only. The refresh token is an HttpOnly cookie that scripts cannot read.
let accessToken: string | null = null
let notifySession: SessionListener = () => {}
let refreshing: Promise<boolean> | null = null

export function onSessionChange(listener: SessionListener) {
  notifySession = listener
}

function setSession(auth: AuthResponse | null) {
  accessToken = auth?.accessToken ?? null
  notifySession(auth?.user ?? null)
}

async function send(method: string, path: string, body?: unknown, signal?: AbortSignal) {
  const headers: Record<string, string> = {}
  if (accessToken) headers.Authorization = `Bearer ${accessToken}`
  if (body !== undefined) headers['Content-Type'] = 'application/json'

  try {
    return await fetch(`/api${path}`, { method, headers, body: JSON.stringify(body), signal })
  } catch (error) {
    if (signal?.aborted) throw error
    throw new ApiError('Unable to reach the server. Please try again.')
  }
}

async function read<T>(response: Response): Promise<T> {
  const body = response.status === 204 ? undefined : await response.json().catch(() => undefined)
  if (!response.ok) {
    throw new ApiError(body?.message ?? 'Something went wrong. Please try again.', response.status, body?.errors)
  }
  return body as T
}

async function exchangeRefreshToken() {
  const response = await send('POST', '/auth/refresh')
  setSession(response.ok ? await response.json() : null)
  return response.ok
}

/** Gets new tokens. Refresh tokens work only once, so calls are shared, also between browser tabs. */
export function refreshSession() {
  refreshing ??= (
    navigator.locks ? navigator.locks.request('refresh-session', exchangeRefreshToken) : exchangeRefreshToken()
  ).finally(() => (refreshing = null))
  return refreshing
}

async function request<T>(method: string, path: string, body?: unknown, signal?: AbortSignal): Promise<T> {
  let response = await send(method, path, body, signal)
  if (response.status === 401 && (await refreshSession())) {
    response = await send(method, path, body, signal)
  }
  return read<T>(response)
}

export const api = {
  get: <T>(path: string, signal?: AbortSignal) => request<T>('GET', path, undefined, signal),
  post: <T = void>(path: string, body?: unknown) => request<T>('POST', path, body),
  put: (path: string, body: unknown) => request<void>('PUT', path, body),
  delete: (path: string) => request<void>('DELETE', path),
}

export async function login(email: string, password: string) {
  setSession(await read<AuthResponse>(await send('POST', '/auth/login', { email, password })))
}

export async function logout() {
  await send('POST', '/auth/logout')
  setSession(null)
}
