const dateFormat = new Intl.DateTimeFormat('en-GB', { day: '2-digit', month: 'short', year: 'numeric' })
const dateTimeFormat = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium', timeStyle: 'short' })

/** Formats a plain date such as "2026-09-10" without shifting it between time zones. */
export const formatDate = (date: string) => dateFormat.format(new Date(`${date}T00:00:00`))

export const formatDateTime = (date: string) => dateTimeFormat.format(new Date(date))
