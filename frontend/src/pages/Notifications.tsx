import { CheckCheck, ChevronLeft, ChevronRight, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { NotificationRow, useNotificationActions, useUnreadCount, type Notification } from '../components/Notifications'
import { Button, Card, Confirm, cx, Empty, ErrorState, IconButton, PageHeader, Spinner } from '../components/ui'
import { useList } from '../lib/queries'

export function NotificationsPage() {
  const list = useList<Notification>('notifications', '/notifications')
  const { query, page } = list
  const unread = useUnreadCount()
  const { open, readAll, remove, removeRead } = useNotificationActions()
  const [confirming, setConfirming] = useState(false)
  const unreadOnly = list.filters.unreadOnly === true
  // Son sayfadaki son bildirim silinince boş sayfada kalınmasın.
  if (page && !page.items.length && list.pageIndex > 0 && !query.isPlaceholderData) list.setPageIndex(Math.max(page.pages - 1, 0))
  return (
    <>
      <PageHeader title="Bildirimler" description="Size veya departmanınıza açılan destekler, taleplerinizin sonuçları ve ayın elemanı seçimleri."
        actions={
          <>
            <Button variant="secondary" icon={<CheckCheck size={17} />} disabled={!unread} loading={readAll.isPending} onClick={() => readAll.mutate()}>Tümünü okundu say</Button>
            <Button variant="secondary" icon={<Trash2 size={17} />} onClick={() => setConfirming(true)}>Okunanları sil</Button>
          </>
        } />
      <div role="tablist" className="mb-5 flex gap-1 border-b border-line">
        {([[false, 'Tümü'], [true, `Okunmamış${unread ? ` (${unread})` : ''}`]] as const).map(([value, label]) => (
          <button key={String(value)} type="button" role="tab" aria-selected={unreadOnly === value} onClick={() => list.setFilters({ unreadOnly: value })}
            className={cx('-mb-px border-b-2 px-3.5 py-2.5 text-sm font-medium', unreadOnly === value ? 'border-brand text-brand' : 'border-transparent text-muted hover:text-ink')}>{label}</button>
        ))}
      </div>
      <Card>
        {query.isPending ? <Spinner /> : query.isError ? <ErrorState error={query.error} onRetry={() => void query.refetch()} /> : !page?.items.length ? (
          <Empty title={unreadOnly ? 'Okunmamış bildiriminiz yok' : 'Henüz bildiriminiz yok'} />
        ) : (
          <>
            <ul className={cx('divide-y divide-line', query.isPlaceholderData && 'opacity-60')}>
              {page.items.map((item) => (
                <li key={item.id} className="flex items-center pr-3 hover:bg-sunken">
                  <NotificationRow item={item} onOpen={open} />
                  <IconButton label="Bildirimi sil" onClick={() => remove.mutate(item.id)}><Trash2 size={17} /></IconButton>
                </li>
              ))}
            </ul>
            {page.pages > 1 && (
              <div className="flex items-center justify-end gap-1 border-t border-line px-5 py-2.5 text-[13px] text-muted">
                <IconButton label="Önceki sayfa" disabled={!page.hasPrevious} onClick={() => list.setPageIndex(list.pageIndex - 1)}><ChevronLeft size={18} /></IconButton>
                <span className="px-1 tabular-nums">{page.index + 1} / {page.pages}</span>
                <IconButton label="Sonraki sayfa" disabled={!page.hasNext} onClick={() => list.setPageIndex(list.pageIndex + 1)}><ChevronRight size={18} /></IconButton>
              </div>
            )}
          </>
        )}
      </Card>
      {confirming && <Confirm title="Okunan bildirimleri sil" message="Okunmuş bütün bildirimleriniz silinecek. Okunmamış olanlar kalır." loading={removeRead.isPending}
        onConfirm={() => removeRead.mutate(undefined, { onSuccess: () => setConfirming(false) })} onClose={() => setConfirming(false)} />}
    </>
  )
}
