import { Trash2 } from 'lucide-react'
import { useState } from 'react'
import { Button, Confirm, ListCard, PageHeader, type Column } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDateTime } from '../lib/format'
import { useAction, useList } from '../lib/queries'

interface Log {
  id: number
  userFullName: string
  text: string
  date: string
  canDelete: boolean
}

export function LogsPage() {
  const { can } = useAuth()
  const list = useList<Log>('audit-logs', '/audit-logs')
  const [selected, setSelected] = useState<number[]>([])
  const [confirming, setConfirming] = useState(false)
  const remove = useAction(() => api.post<number>('/audit-logs/delete', { ids: selected }), {
    invalidate: ['audit-logs'], success: 'Seçilen loglar silindi.',
    onSuccess: () => {
      setSelected([])
      setConfirming(false)
    },
  })
  const deletable = can('AuditLogs.Delete')
  const pageIds = list.page?.items.filter((x) => x.canDelete).map((x) => x.id) ?? []
  const allSelected = pageIds.length > 0 && pageIds.every((x) => selected.includes(x))
  const toggle = (ids: number[], checked: boolean) => setSelected((current) => [...current.filter((x) => !ids.includes(x)), ...(checked ? ids : [])].slice(0, 200))

  const columns: Column<Log>[] = [
    { header: 'Tarih', cell: (x) => fmtDateTime(x.date), className: 'w-44 whitespace-nowrap tabular-nums text-muted' },
    { header: 'Kullanıcı', cell: (x) => <span className="font-medium whitespace-nowrap">{x.userFullName}</span> },
    { header: 'Hareket', cell: (x) => <span className="break-words">{x.text}</span> },
  ]
  if (deletable)
    columns.unshift({
      header: '', className: 'w-10',
      cell: (x) => (
        <input type="checkbox" aria-label={`#${x.id} seç`} className="size-4 accent-(--brand)" disabled={!x.canDelete} title={x.canDelete ? undefined : 'Log silme kayıtları silinemez'}
          checked={selected.includes(x.id)} onChange={(event) => toggle([x.id], event.target.checked)} />
      ),
    })

  return (
    <>
      <PageHeader title="Loglar" description="Son 30 günün kullanıcı hareketleri." />
      <ListCard list={list} rowKey={(x) => x.id} empty="Kayıt yok" columns={columns} toolbar={deletable && (
        <>
          <label className="inline-flex h-10 items-center gap-2 px-2 text-sm">
            <input type="checkbox" className="size-4 accent-(--brand)" checked={allSelected} disabled={!pageIds.length} onChange={(event) => toggle(pageIds, event.target.checked)} /> Sayfadakileri seç
          </label>
          <Button variant="secondary" icon={<Trash2 size={16} />} disabled={!selected.length} className="sm:ml-auto" onClick={() => setConfirming(true)}>
            Seçilenleri sil{selected.length > 0 && ` (${selected.length})`}
          </Button>
        </>
      )} />
      {confirming && <Confirm title="Logları sil" message={`${selected.length} log kaydı silinecek. Silme işlemi sizin adınızla loglanır ve bu kayıt silinemez.`} loading={remove.isPending} onConfirm={() => remove.mutate()} onClose={() => setConfirming(false)} />}
    </>
  )
}
