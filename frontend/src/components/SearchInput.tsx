import { useEffect, useRef, useState } from 'react'

interface Props {
  label: string
  onSearch: (text: string) => void
}

/** Waits until the user stops typing, so not every key press calls the API. */
export default function SearchInput({ label, onSearch }: Props) {
  const [text, setText] = useState('')
  const timer = useRef<number>(undefined)

  useEffect(() => () => clearTimeout(timer.current), [])

  function handleChange(value: string) {
    setText(value)
    clearTimeout(timer.current)
    timer.current = window.setTimeout(() => onSearch(value.trim()), 300)
  }

  return (
    <input type="search" aria-label={label} placeholder={label} value={text} onChange={(e) => handleChange(e.target.value)} />
  )
}
