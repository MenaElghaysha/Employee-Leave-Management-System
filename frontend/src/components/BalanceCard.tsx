import type { LeaveBalance } from '../api/types'

export default function BalanceCard({ balance }: { balance: LeaveBalance }) {
  const { leaveType, allocated, used, pending, remaining } = balance
  const width = (days: number) => ({ width: `${allocated > 0 ? (days / allocated) * 100 : 0}%` })

  return (
    <div className="card balance">
      <h3>{leaveType}</h3>
      <p className="balance-remaining">
        <strong>{remaining}</strong> days remaining
      </p>
      <div className="balance-bar" aria-hidden>
        <span className="used" style={width(used)} />
        <span className="pending" style={width(pending)} />
      </div>
      <dl>
        <div>
          <dt>Allocated</dt>
          <dd>{allocated}</dd>
        </div>
        <div>
          <dt className="used">Used</dt>
          <dd>{used}</dd>
        </div>
        <div>
          <dt className="pending">Pending</dt>
          <dd>{pending}</dd>
        </div>
      </dl>
    </div>
  )
}
