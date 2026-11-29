const money = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' })
const number = new Intl.NumberFormat('tr-TR')
const date = new Intl.DateTimeFormat('tr-TR', { day: '2-digit', month: '2-digit', year: 'numeric' })
const dateTime = new Intl.DateTimeFormat('tr-TR', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })

export const fmtMoney = (value: number) => money.format(value)
export const fmtNumber = (value: number) => number.format(value)
export const fmtDate = (value?: string | null) => (value ? date.format(new Date(value)) : '-')
export const fmtDateTime = (value?: string | null) => (value ? dateTime.format(new Date(value)) : '-')
/** API tarihini input[type=date] değerine çevirir. */
export const toDateInput = (value?: string | null) => value?.slice(0, 10) ?? ''
export const toDateTimeInput = (value?: string | null) => value?.slice(0, 16) ?? ''
export const today = () => {
  const now = new Date()
  return new Date(now.getTime() - now.getTimezoneOffset() * 60_000).toISOString().slice(0, 10)
}
export const months = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık']
export const yearsFrom = (start: number) => {
  const end = new Date().getFullYear()
  return Array.from({ length: end - start + 1 }, (_, i) => end - i)
}
