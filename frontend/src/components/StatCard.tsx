export default function StatCard({ label, value }: { label: string; value: number }) {
  return (
    <div className="card stat">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  )
}
