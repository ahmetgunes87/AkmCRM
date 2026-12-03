import { CircleCheck, CircleOff, X } from 'lucide-react'
import { useState } from 'react'
import { toast } from 'sonner'
import { api } from '../lib/api'
import { useAction } from '../lib/queries'
import { Button, Confirm, type Selection } from './ui'

/**
 * Listede seçilen kayıtları toplu aktif/pasif yapma. `enabled` false ise (yetki yok) seçim kutuları çıkmaz.
 * Sunucu değişen kayıt sayısını döner; zaten istenen durumda olanlar atlanır.
 */
export function useBulkStatus<T>({
  path, invalidate, noun, enabled, canSelect, active = 'Aktif yap', passive = 'Pasif yap', done = ['aktif yapıldı', 'pasif yapıldı'], confirmPassive,
}: {
  path: string
  invalidate: string[]
  /** Bildirim metni için: "3 ürün pasif yapıldı." */
  noun: string
  enabled: boolean
  canSelect?: (row: T) => boolean
  active?: string
  passive?: string
  /** Bildirim fiilleri: [aktif, pasif] */
  done?: [string, string]
  /** Verilirse pasif yapmadan önce onay sorulur. */
  confirmPassive?: (count: number) => string
}) {
  const [selected, setSelected] = useState<(string | number)[]>([])
  const [confirming, setConfirming] = useState(false)
  const run = useAction(async (status: boolean) => ({ status, count: await api.put<number>(`${path}/status`, { ids: selected, status }) }), {
    invalidate,
    onSuccess: ({ status, count }) => {
      if (count) toast.success(`${count} ${noun} ${done[status ? 0 : 1]}.`)
      else toast.info('Seçilen kayıtlar zaten bu durumda.')
      setSelected([])
      setConfirming(false)
    },
  })
  const selection: Selection<T> | undefined = enabled ? { selected, onChange: setSelected, canSelect } : undefined
  const bar = enabled && selected.length > 0 && (
    <div className="flex flex-wrap items-center gap-2 border-b border-line bg-brand-soft/50 px-5 py-2.5 text-sm">
      <span className="font-medium tabular-nums">{selected.length} kayıt seçildi</span>
      <span className="mx-1 h-5 w-px bg-line max-sm:hidden" />
      <Button size="sm" variant="secondary" icon={<CircleCheck size={15} />} loading={run.isPending && run.variables} disabled={run.isPending} onClick={() => run.mutate(true)}>{active}</Button>
      <Button size="sm" variant="secondary" icon={<CircleOff size={15} />} loading={run.isPending && !run.variables} disabled={run.isPending}
        onClick={() => (confirmPassive ? setConfirming(true) : run.mutate(false))}>{passive}</Button>
      <Button size="sm" variant="ghost" icon={<X size={15} />} className="ml-auto" disabled={run.isPending} onClick={() => setSelected([])}>Seçimi kaldır</Button>
      {confirming && confirmPassive && (
        <Confirm title={passive} message={confirmPassive(selected.length)} confirmLabel={passive} loading={run.isPending}
          onConfirm={() => run.mutate(false)} onClose={() => setConfirming(false)} />
      )}
    </div>
  )
  return { selection, bar }
}
