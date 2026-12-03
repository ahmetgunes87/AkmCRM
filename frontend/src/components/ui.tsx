import { useQuery } from '@tanstack/react-query'
import { ChevronLeft, ChevronRight, ImageOff, Inbox, LoaderCircle, Search, TriangleAlert, X } from 'lucide-react'
import { useEffect, useRef, useState, type ButtonHTMLAttributes, type ReactNode } from 'react'
import { NavLink } from 'react-router-dom'
import { api } from '../lib/api'
import type { ListState } from '../lib/queries'

export const cx = (...parts: (string | false | null | undefined)[]) => parts.filter(Boolean).join(' ')

/* ---------- Düğmeler ---------- */

const variants = {
  primary: 'bg-brand text-on-brand hover:bg-brand-strong',
  secondary: 'border border-line bg-surface text-ink hover:bg-sunken',
  ghost: 'text-muted hover:bg-sunken hover:text-ink',
  danger: 'bg-bad text-white hover:brightness-90',
}

export function Button({
  variant = 'primary', size = 'md', loading, icon, className, children, disabled, type = 'button', ...rest
}: ButtonHTMLAttributes<HTMLButtonElement> & { variant?: keyof typeof variants; size?: 'sm' | 'md'; loading?: boolean; icon?: ReactNode }) {
  return (
    <button
      type={type}
      disabled={disabled || loading}
      className={cx(
        'inline-flex shrink-0 items-center justify-center gap-2 rounded-lg font-medium transition-colors disabled:opacity-55',
        size === 'sm' ? 'h-8 px-2.5 text-[13px]' : 'h-10 px-4 text-sm',
        variants[variant], className,
      )}
      {...rest}
    >
      {loading ? <LoaderCircle size={16} className="animate-spin" /> : icon}
      {children}
    </button>
  )
}

export function IconButton({ label, className, children, ...rest }: ButtonHTMLAttributes<HTMLButtonElement> & { label: string }) {
  return (
    <button
      type="button" aria-label={label} title={label}
      className={cx('inline-flex size-9 items-center justify-center rounded-lg text-muted transition-colors hover:bg-sunken hover:text-ink disabled:opacity-40', className)}
      {...rest}
    >
      {children}
    </button>
  )
}

/* ---------- Yerleşim ---------- */

export function PageHeader({ title, description, actions }: { title: string; description?: ReactNode; actions?: ReactNode }) {
  useEffect(() => {
    document.title = `${title} · AKM CRM`
  }, [title])
  return (
    <header className="mb-5 flex flex-wrap items-end justify-between gap-3">
      <div className="min-w-0">
        <h1 className="text-[1.6rem] leading-tight font-semibold tracking-tight">{title}</h1>
        {description && <p className="mt-1 max-w-2xl text-sm text-muted">{description}</p>}
      </div>
      {actions && <div className="flex flex-wrap gap-2">{actions}</div>}
    </header>
  )
}

export function Card({ title, action, className, children }: { title?: ReactNode; action?: ReactNode; className?: string; children: ReactNode }) {
  return (
    <section className={cx('min-w-0 rounded-xl border border-line bg-surface', className)}>
      {title && (
        <div className="flex min-h-14 items-center justify-between gap-3 border-b border-line px-5 py-3">
          <h2 className="font-semibold">{title}</h2>
          {action}
        </div>
      )}
      {children}
    </section>
  )
}

export function Tabs({ items }: { items: { to: string; label: string; end?: boolean }[] }) {
  return (
    <nav className="mb-5 flex gap-1 overflow-x-auto border-b border-line">
      {items.map((item) => (
        <NavLink
          key={item.to} to={item.to} end={item.end ?? true}
          className={({ isActive }) =>
            cx('-mb-px border-b-2 px-3.5 py-2.5 text-sm font-medium whitespace-nowrap transition-colors',
              isActive ? 'border-brand text-brand' : 'border-transparent text-muted hover:text-ink')}
        >
          {item.label}
        </NavLink>
      ))}
    </nav>
  )
}

/* ---------- Durumlar ---------- */

const tones = {
  good: 'bg-good-soft text-good-ink',
  warn: 'bg-warn-soft text-warn-ink',
  bad: 'bg-bad-soft text-bad-ink',
  info: 'bg-info-soft text-info-ink',
  neutral: 'bg-sunken text-muted',
  brand: 'bg-brand-soft text-brand-strong',
}
export type Tone = keyof typeof tones

export function Badge({ tone = 'neutral', children }: { tone?: Tone; children: ReactNode }) {
  return <span className={cx('inline-flex items-center gap-1.5 rounded-md px-2 py-0.5 text-[13px] font-medium whitespace-nowrap', tones[tone])}>{children}</span>
}

export function StatusBadge({ status, approved = 'Onaylandı', pending = 'Onay bekliyor' }: { status: boolean | null; approved?: string; pending?: string }) {
  if (status === true) return <Badge tone="good">{approved}</Badge>
  if (status === false) return <Badge tone="bad">Reddedildi</Badge>
  return <Badge tone="warn">{pending}</Badge>
}

export const Spinner = ({ label = 'Yükleniyor' }: { label?: string }) => (
  <div role="status" className="flex items-center justify-center gap-2 p-10 text-sm text-muted">
    <LoaderCircle size={18} className="animate-spin" /> {label}
  </div>
)

export function Empty({ title, hint, action }: { title: string; hint?: string; action?: ReactNode }) {
  return (
    <div className="flex flex-col items-center gap-2 px-6 py-12 text-center">
      <Inbox size={28} className="text-muted" strokeWidth={1.5} />
      <p className="font-medium">{title}</p>
      {hint && <p className="max-w-sm text-sm text-muted">{hint}</p>}
      {action}
    </div>
  )
}

export function ErrorState({ error, onRetry }: { error: Error; onRetry?: () => void }) {
  return (
    <div className="flex flex-col items-center gap-3 px-6 py-12 text-center">
      <TriangleAlert size={28} className="text-bad" strokeWidth={1.5} />
      <p className="text-sm">{error.message}</p>
      {onRetry && <Button variant="secondary" size="sm" onClick={onRetry}>Tekrar dene</Button>}
    </div>
  )
}

/* ---------- Kullanıcı ve görsel ---------- */

/** Yetki gerektiren görseli jeton ile indirir. */
export function AuthImage({ path, alt, className, fallback }: { path: string; alt: string; className?: string; fallback?: ReactNode }) {
  const { data, isError } = useQuery({
    queryKey: ['file', path], queryFn: () => api.blob(`/files/${path}`), staleTime: Infinity, retry: false,
  })
  const [url, setUrl] = useState<string>()
  useEffect(() => {
    if (!data) return
    const next = URL.createObjectURL(data)
    setUrl(next)
    return () => URL.revokeObjectURL(next)
  }, [data])
  if (isError) return <>{fallback ?? <span className={cx('flex items-center justify-center gap-2 bg-sunken text-sm text-muted', className)}><ImageOff size={18} /> Görsel bulunamadı</span>}</>
  if (!url) return <span className={cx('block animate-pulse bg-sunken', className)} />
  return <img src={url} alt={alt} className={className} />
}

export function Avatar({ name, photo, size = 36 }: { name: string; photo?: string | null; size?: number }) {
  const initials = name.split(' ').filter(Boolean).map((x) => x[0]).slice(0, 2).join('').toLocaleUpperCase('tr')
  const letters = <span className="flex size-full items-center justify-center bg-brand-soft font-semibold text-brand-strong" style={{ fontSize: size * 0.36 }}>{initials}</span>
  return (
    <span className="block shrink-0 overflow-hidden rounded-full" style={{ width: size, height: size }}>
      {photo && photo !== 'user.png' ? <AuthImage path={`profilephotos/${photo}`} alt="" className="size-full object-cover" fallback={letters} /> : letters}
    </span>
  )
}

/* ---------- Pencere ---------- */

export function Modal({ title, onClose, children, wide }: { title: ReactNode; onClose: () => void; children: ReactNode; wide?: boolean }) {
  const ref = useRef<HTMLDialogElement>(null)
  useEffect(() => {
    const dialog = ref.current
    if (dialog && !dialog.open) {
      dialog.showModal()
      // Bildirimler pencere karartmasının üstünde kalsın.
      const toaster = document.getElementById('toaster')
      toaster?.hidePopover()
      toaster?.showPopover()
    }
  }, [])
  return (
    <dialog
      ref={ref}
      onCancel={(event) => {
        event.preventDefault()
        onClose()
      }}
      className={cx('max-h-[90dvh] w-[calc(100%-2rem)] overflow-visible rounded-2xl border border-line bg-surface shadow-2xl', wide ? 'max-w-3xl' : 'max-w-lg')}
    >
      <div className="flex max-h-[90dvh] flex-col">
        <div className="flex items-center justify-between gap-4 border-b border-line py-3 pr-3 pl-5">
          <h2 className="text-lg font-semibold">{title}</h2>
          <IconButton label="Kapat" onClick={onClose}><X size={18} /></IconButton>
        </div>
        <div className="overflow-y-auto p-5">{children}</div>
      </div>
    </dialog>
  )
}

export function Confirm({ title, message, confirmLabel = 'Sil', loading, onConfirm, onClose }: {
  title: string; message: ReactNode; confirmLabel?: string; loading?: boolean; onConfirm: () => void; onClose: () => void
}) {
  return (
    <Modal title={title} onClose={onClose}>
      <p className="text-sm text-muted">{message}</p>
      <div className="mt-6 flex justify-end gap-2">
        <Button variant="secondary" onClick={onClose}>Vazgeç</Button>
        <Button variant="danger" loading={loading} onClick={onConfirm}>{confirmLabel}</Button>
      </div>
    </Modal>
  )
}

export function Details({ rows }: { rows: [string, ReactNode][] }) {
  return (
    <dl className="divide-y divide-line text-sm">
      {rows.filter(([, value]) => value !== null && value !== undefined && value !== '' && value !== false).map(([label, value]) => (
        <div key={label} className="grid grid-cols-[minmax(7rem,2fr)_3fr] gap-4 py-2.5">
          <dt className="text-muted">{label}</dt>
          <dd className="min-w-0 break-words whitespace-pre-line">{value}</dd>
        </div>
      ))}
    </dl>
  )
}

/* ---------- Tablo ---------- */

export interface Column<T> {
  header: string
  cell: (row: T) => ReactNode
  align?: 'right'
  className?: string
}

/** Satır seçimi: seçili anahtarlar ve değişince çağrılan fonksiyon. canSelect false dönen satırda kutu çıkmaz. */
export interface Selection<T> {
  selected: (string | number)[]
  onChange: (keys: (string | number)[]) => void
  canSelect?: (row: T) => boolean
}

export function Table<T>({ columns, rows, rowKey, onRowClick, dim, selection, rowClassName }: {
  columns: Column<T>[]; rows: T[]; rowKey: (row: T) => string | number; onRowClick?: (row: T) => void; dim?: boolean; selection?: Selection<T>
  rowClassName?: (row: T) => string | false | undefined
}) {
  const selectable = selection ? rows.filter((row) => selection.canSelect?.(row) ?? true).map(rowKey) : []
  const chosen = new Set(selection?.selected)
  const all = selectable.length > 0 && selectable.every((key) => chosen.has(key))
  const some = !all && selectable.some((key) => chosen.has(key))
  const toggle = (key: string | number, on: boolean) => selection!.onChange(on ? [...selection!.selected, key] : selection!.selected.filter((x) => x !== key))
  const box = 'size-4 cursor-pointer align-middle accent-(--brand)'
  return (
    <div className="overflow-x-auto">
      <table className={cx('w-full text-sm transition-opacity max-md:min-w-[42rem]', dim && 'opacity-60')}>
        <thead>
          <tr className="border-b border-line bg-sunken text-left text-[13px] text-muted">
            {selection && (
              <th scope="col" className="w-10 py-2.5 pr-0 pl-5">
                <input type="checkbox" aria-label="Tümünü seç" className={box} disabled={!selectable.length} checked={all}
                  ref={(input) => { if (input) input.indeterminate = some }}
                  onChange={(event) => selection.onChange(event.target.checked
                    ? [...new Set([...selection.selected, ...selectable])]
                    : selection.selected.filter((x) => !selectable.includes(x)))} />
              </th>
            )}
            {columns.map((column, i) => (
              <th key={i} scope="col" className={cx('px-4 py-2.5 font-medium whitespace-nowrap first:pl-5 last:pr-5', column.align === 'right' && 'text-right', column.className)}>{column.header}</th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-line">
          {rows.map((row) => (
            <tr
              key={rowKey(row)}
              onClick={onRowClick && ((event) => {
                // Satır içindeki düğme ve bağlantılar kendi işini yapar.
                if (!(event.target as HTMLElement).closest('button,a,input,label')) onRowClick(row)
              })}
              className={cx(onRowClick && 'cursor-pointer hover:bg-sunken', chosen.has(rowKey(row)) && 'bg-brand-soft/40', rowClassName?.(row))}
            >
              {selection && (
                <td className="w-10 py-3 pr-0 pl-5 align-middle" onClick={(event) => event.stopPropagation()}>
                  {(selection.canSelect?.(row) ?? true) && (
                    <input type="checkbox" aria-label="Seç" className={box} checked={chosen.has(rowKey(row))} onChange={(event) => toggle(rowKey(row), event.target.checked)} />
                  )}
                </td>
              )}
              {columns.map((column, i) => (
                <td key={i} className={cx('px-4 py-3 align-middle first:pl-5 last:pr-5', column.align === 'right' && 'text-right tabular-nums', column.className)}>{column.cell(row)}</td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

export function SearchInput({ value, onChange }: { value: string; onChange: (value: string) => void }) {
  return (
    <label className="relative min-w-52 flex-1 sm:max-w-xs">
      <Search size={16} className="absolute top-1/2 left-3 -translate-y-1/2 text-muted" />
      <input
        type="search" value={value} onChange={(event) => onChange(event.target.value)} placeholder="Ara" aria-label="Ara"
        className="h-10 w-full rounded-lg border border-line bg-surface pr-3 pl-9 text-sm placeholder:text-muted"
      />
    </label>
  )
}

export function ListCard<T>({ list, columns, rowKey, onRowClick, toolbar, empty, searchable = true, selection, bar }: {
  list: ListState<T>; columns: Column<T>[]; rowKey: (row: T) => string | number; onRowClick?: (row: T) => void
  toolbar?: ReactNode; empty: string; searchable?: boolean; selection?: Selection<T>; bar?: ReactNode
}) {
  const { query, page } = list
  // Sayfa, arama veya filtre değişince seçim temizlenir: görünmeyen kayıtlar yanlışlıkla değişmesin.
  const listKey = JSON.stringify([list.pageIndex, list.search, list.filters])
  const clear = selection?.onChange
  useEffect(() => clear?.([]), [listKey])
  const filtered = list.search !== '' || Object.values(list.filters).some((x) => (Array.isArray(x) ? x.length : x))
  return (
    <Card>
      {(searchable || toolbar) && (
        <div className="flex flex-wrap items-center gap-2 border-b border-line p-3">
          {searchable && <SearchInput value={list.search} onChange={list.setSearch} />}
          {toolbar}
        </div>
      )}
      {bar}
      {query.isPending ? <Spinner /> : query.isError ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : !page?.items.length ? (
        <Empty title={filtered ? 'Aramanızla eşleşen kayıt yok' : empty} hint={filtered ? 'Filtreleri değiştirip tekrar deneyin.' : undefined} />
      ) : (
        <>
          <Table columns={columns} rows={page.items} rowKey={rowKey} onRowClick={onRowClick} dim={query.isPlaceholderData} selection={selection} />
          <div className="flex items-center justify-between gap-3 border-t border-line px-5 py-2.5 text-[13px] text-muted">
            <span className="tabular-nums">
              {page.count.toLocaleString('tr-TR')} kayıttan {page.index * page.size + 1}-{page.index * page.size + page.items.length} arası
            </span>
            {page.pages > 1 && (
              <div className="flex items-center gap-1">
                <IconButton label="Önceki sayfa" disabled={!page.hasPrevious} onClick={() => list.setPageIndex(list.pageIndex - 1)}><ChevronLeft size={18} /></IconButton>
                <span className="px-1 tabular-nums">{page.index + 1} / {page.pages}</span>
                <IconButton label="Sonraki sayfa" disabled={!page.hasNext} onClick={() => list.setPageIndex(list.pageIndex + 1)}><ChevronRight size={18} /></IconButton>
              </div>
            )}
          </div>
        </>
      )}
    </Card>
  )
}
