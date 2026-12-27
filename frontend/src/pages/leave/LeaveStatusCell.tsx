import type { LeaveRequest } from '../../api/types'
import Badge from '../../components/Badge'

/** Shows the status, who decided, and the reason when the request was rejected. */
export default function LeaveStatusCell({ request }: { request: LeaveRequest }) {
  return (
    <div className="status-cell">
      <Badge status={request.status} />
      {request.decidedBy && <small>by {request.decidedBy}</small>}
      {request.rejectionReason && <small>Reason: {request.rejectionReason}</small>}
    </div>
  )
}
