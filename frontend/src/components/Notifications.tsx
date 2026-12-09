import { useQuery, useQueryClient } from '@tanstack/react-query'
import { Award, Bell, Cake, CalendarClock, CalendarDays, FileClock, FileWarning, HandCoins, LifeBuoy, PartyPopper, ReceiptText, ShieldAlert, ShoppingBasket, type LucideIcon } from 'lucide-react'
import { useEffect, useRef, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, type Page } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDateTime } from '../lib/format'
import { useAction } from '../lib/queries'
import { cx, ErrorState, Spinner } from './ui'

export interface Notification {
  id: number
  type: string
  title: string
  message: string
  path: string
  createdDate: string
  isRead: boolean
}

/** Anahtarlar sunucudaki NotificationType ile aynıdır. */
const icons: Record<string, LucideIcon> = { TicketAssigned: LifeBuoy, Permit: CalendarDays, Cost: ReceiptText, Advance: HandCoins, Demand: ShoppingBasket, EmployeeOfTheMonth: Award,
  DocumentExpiring: FileClock, DocumentExpired: FileWarning, PendingPermits: CalendarClock, PendingCosts: ReceiptText, PendingAdvances: HandCoins, Birthday: Cake, WorkAnniversary: PartyPopper,
  PermitRequested: CalendarDays, CostRequested: ReceiptText, AdvanceRequested: HandCoins, DemandRequested: ShoppingBasket, AccountLocked: ShieldAlert,
}
const invalidate = ['notifications']

/** Rozet en geç yarım dakikada ve sekmeye dönünce güncellenir. */
export function useUnreadCount() {
  const { user } = useAuth()
  const client = useQueryClient()
  const { data = 0 } = useQuery({
    queryKey: ['notifications', 'unread', user?.id], queryFn: () => api.get<number>('/notifications/unread-count'),
    enabled: !!user, refetchInterval: 30_000, refetchOnWindowFocus: 'always',
  })
  const previous = useRef(data)
  useEffect(() => {
    // Sayı değiştiyse açık listeler de eskimiştir.
    if (previous.current !== data) void client.invalidateQueries({ queryKey: ['notifications'], predicate: (x) => x.queryKey[1] !== 'unread' })
    previous.current = data
  }, [client, data])
  return data
}

export function useNotificationActions() {
  const navigate = useNavigate()
  const client = useQueryClient()
  const read = useAction((id: number) => api.put(`/notifications/${id}/read`), { invalidate, silentError: true })
  const readAll = useAction(() => api.put('/notifications/read'), { invalidate })
  const remove = useAction((id: number) => api.delete(`/notifications/${id}`), { invalidate })
  const removeRead = useAction(() => api.delete('/notifications/read'), { invalidate, success: 'Okunan bildirimler silindi.' })
  const open = (item: Notification) => {
    if (!item.isRead) read.mutate(item.id)
    // Açılan sayfa bildirimin anlattığı güncel durumu göstersin.
    const resource = item.path.split('/')[1] || 'dashboard'
    void client.invalidateQueries({ queryKey: [resource] })
    navigate(item.path)
  }
  return { open, readAll, remove, removeRead }
}

export function NotificationRow({ item, onOpen }: { item: Notification; onOpen: (item: Notification) => void }) {
  const Icon = icons[item.type] ?? Bell
  return (
    <button type="button" onClick={() => onOpen(item)} className="flex min-w-0 flex-1 items-start gap-3 px-4 py-3.5 text-left hover:bg-sunken">
      <span className={cx('mt-0.5 flex size-9 shrink-0 items-center justify-center rounded-full', item.isRead ? 'bg-sunken text-muted' : 'bg-brand-soft text-brand-strong')}><Icon size={18} /></span>
      <span className="min-w-0 flex-1">
        <span className="flex items-center gap-2">
          <span className={cx('text-sm', item.isRead ? 'text-muted' : 'font-semibold')}>{item.title}</span>
          {!item.isRead && <span className="size-2 shrink-0 rounded-full bg-brand"><span className="sr-only">Okunmadı</span></span>}
        </span>
        <span className="mt-0.5 line-clamp-3 text-sm break-words text-muted">{item.message}</span>
        <time dateTime={item.createdDate} className="mt-1 block text-[13px] text-muted tabular-nums">{fmtDateTime(item.createdDate)}</time>
      </span>
    </button>
  )
}

export function CountBadge({ count, className }: { count: number; className?: string }) {
  if (!count) return null
  return <span className={cx('inline-flex h-[18px] min-w-[18px] items-center justify-center rounded-full bg-bad px-1 text-[11px] font-semibold text-white tabular-nums', className)}>{count > 99 ? '99+' : count}</span>
}

export function NotificationBell() {
  const count = useUnreadCount()
  const [open, setOpen] = useState(false)
  const root = useRef<HTMLDivElement>(null)
  useEffect(() => {
    if (!open) return
    const pointer = (event: PointerEvent) => !root.current?.contains(event.target as Node) && setOpen(false)
    const key = (event: KeyboardEvent) => event.key === 'Escape' && setOpen(false)
    document.addEventListener('pointerdown', pointer)
    document.addEventListener('keydown', key)
    return () => {
      document.removeEventListener('pointerdown', pointer)
      document.removeEventListener('keydown', key)
    }
  }, [open])
  const label = count ? `Bildirimler, ${count} okunmamış` : 'Bildirimler'
  return (
    <div ref={root} className="relative">
      <button type="button" aria-label={label} title={label} aria-expanded={open} onClick={() => setOpen(!open)}
        className="relative inline-flex size-9 items-center justify-center rounded-lg text-muted hover:bg-sunken hover:text-ink">
        <Bell size={19} />
        <CountBadge count={count} className="absolute -top-0.5 -right-0.5" />
      </button>
      {open && <BellPanel count={count} onClose={() => setOpen(false)} />}
    </div>
  )
}

function BellPanel({ count, onClose }: { count: number; onClose: () => void }) {
  const { open, readAll } = useNotificationActions()
  const { data, error, isPending } = useQuery({
    queryKey: ['notifications', 'recent'], queryFn: () => api.get<Page<Notification>>('/notifications', { pageSize: 6 }), refetchOnMount: 'always',
  })
  return (
    <div role="region" aria-label="Son bildirimler" className="fixed inset-x-3 top-16 z-30 mt-1 overflow-hidden rounded-xl border border-line bg-surface shadow-xl sm:absolute sm:inset-x-auto sm:top-full sm:right-0 sm:w-96">
      <div className="flex min-h-12 items-center justify-between gap-3 border-b border-line px-4">
        <h2 className="font-semibold">Bildirimler</h2>
        {count > 0 && <button type="button" disabled={readAll.isPending} className="text-sm font-medium text-brand hover:underline" onClick={() => readAll.mutate()}>Tümünü okundu say</button>}
      </div>
      <div className="max-h-[60dvh] overflow-y-auto">
        {isPending ? <Spinner /> : error ? <ErrorState error={error} /> : !data.items.length ? <p className="px-4 py-8 text-center text-sm text-muted">Henüz bildiriminiz yok.</p> : (
          <ul className="divide-y divide-line">
            {data.items.map((item) => <li key={item.id} className="flex"><NotificationRow item={item} onOpen={(x) => { onClose(); open(x) }} /></li>)}
          </ul>
        )}
      </div>
      <Link to="/notifications" onClick={onClose} className="block border-t border-line py-3 text-center text-sm font-medium text-brand hover:bg-sunken">Tüm bildirimler</Link>
    </div>
  )
}
