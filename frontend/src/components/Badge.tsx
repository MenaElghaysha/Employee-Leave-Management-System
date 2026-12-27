import type { LeaveStatus } from '../api/types'

export default function Badge({ status }: { status: LeaveStatus | 'Active' | 'Inactive' }) {
  return <span className={`badge ${status.toLowerCase()}`}>{status}</span>
}
