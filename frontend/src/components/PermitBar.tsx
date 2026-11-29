import { useState } from 'react'
import { cx } from './ui'

const parts = [
  { key: 'approvedCount', label: 'Onaylanan', color: 'bg-good' },
  { key: 'pendingCount', label: 'Bekleyen', color: 'bg-warn' },
  { key: 'rejectedCount', label: 'Reddedilen', color: 'bg-bad' },
] as const

/** İzin taleplerinin durum dağılımı. Sayılar etikette yazdığı için renk tek başına anlam taşımaz. */
export function PermitBar(counts: { approvedCount: number; pendingCount: number; rejectedCount: number }) {
  const [active, setActive] = useState<string>()
  const total = counts.approvedCount + counts.pendingCount + counts.rejectedCount
  return (
    <div>
      <div className="flex h-3 gap-0.5 overflow-hidden rounded" role="img" aria-label={parts.map((x) => `${x.label} ${counts[x.key]}`).join(', ')}>
        {total === 0 ? <span className="flex-1 bg-sunken" /> : parts.filter((x) => counts[x.key] > 0).map((x) => (
          <span key={x.key} title={`${x.label}: ${counts[x.key]} (%${Math.round((counts[x.key] * 100) / total)})`} style={{ flexGrow: counts[x.key] }}
            onMouseEnter={() => setActive(x.key)} onMouseLeave={() => setActive(undefined)}
            className={cx('min-w-1 rounded-sm transition-opacity', x.color, active && active !== x.key && 'opacity-35')} />
        ))}
      </div>
      <ul className="mt-3 space-y-1.5 text-sm">
        {parts.map((x) => (
          <li key={x.key} className={cx('flex items-center gap-2 transition-opacity', active && active !== x.key && 'opacity-45')}>
            <span className={cx('size-2.5 rounded-sm', x.color)} /> <span className="flex-1 text-muted">{x.label}</span>
            <span className="font-medium tabular-nums">{counts[x.key]}</span>
            <span className="w-10 text-right text-muted tabular-nums">%{total ? Math.round((counts[x.key] * 100) / total) : 0}</span>
          </li>
        ))}
      </ul>
    </div>
  )
}
