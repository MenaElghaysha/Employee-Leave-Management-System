interface Props {
  label: string
  value?: string
  options: { value: string | number; label: string }[]
  onChange: (value: string) => void
}

export default function SelectFilter({ label, value = '', options, onChange }: Props) {
  return (
    <select aria-label={label} value={value} onChange={(e) => onChange(e.target.value)}>
      <option value="">{label}: all</option>
      {options.map((option) => (
        <option key={option.value} value={option.value}>
          {option.label}
        </option>
      ))}
    </select>
  )
}
