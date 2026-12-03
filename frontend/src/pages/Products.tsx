import { useQuery } from '@tanstack/react-query'
import { GripVertical, Pencil, Plus, Trash2 } from 'lucide-react'
import { useState, type KeyboardEvent, type PointerEvent } from 'react'
import { useBulkStatus } from '../components/BulkStatus'
import { CheckField, FormActions, TextField, useApiForm } from '../components/form'
import { Badge, Button, Card, Confirm, Empty, ErrorState, IconButton, Modal, PageHeader, Spinner, Table } from '../components/ui'
import { api } from '../lib/api'
import { fmtNumber } from '../lib/format'
import { useAuth } from '../lib/auth'
import { useAction } from '../lib/queries'

interface Product {
  id: number
  productName: string
  stock: number
  order: number
  status: boolean
}

function ProductForm({ product, onClose }: { product?: Product; onClose: () => void }) {
  const save = useAction((body: object) => (product ? api.put(`/products/${product.id}`, body) : api.post('/products', body)), {
    invalidate: ['products'], success: product ? 'Ürün güncellendi.' : 'Ürün eklendi.', onSuccess: onClose, silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm(
    { productName: product?.productName ?? '', stock: product?.stock ?? 0, status: product?.status ?? true }, (values) => save.mutateAsync(values))
  return (
    <Modal title={product ? 'Ürünü düzenle' : 'Ürün ekle'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <TextField form={form} name="productName" label="Ürün adı" required />
        <TextField form={form} name="stock" type="number" label="Stok miktarı" required />
        <CheckField form={form} name="status" label="Talep edilebilir" />
        <FormActions submitting={submitting} onCancel={onClose} />
      </form>
    </Modal>
  )
}

/** Sürükleme tutamacı: fareyle/dokunarak sürüklenir, odaklıyken ok tuşlarıyla bir sıra taşınır. */
function DragHandle({ onStart, onStep }: { onStart: (event: PointerEvent<HTMLButtonElement>) => void; onStep: (delta: number) => void }) {
  const key = (event: KeyboardEvent<HTMLButtonElement>) => {
    const delta = event.key === 'ArrowUp' ? -1 : event.key === 'ArrowDown' ? 1 : 0
    if (!delta) return
    event.preventDefault()
    onStep(delta)
  }
  return (
    <button type="button" aria-label="Sürükleyerek sırala (ok tuşlarıyla da taşınabilir)" title="Sürükleyerek sırala"
      className="-ml-1.5 inline-flex size-8 cursor-grab touch-none items-center justify-center rounded-md text-muted hover:bg-sunken hover:text-ink active:cursor-grabbing"
      onPointerDown={onStart} onKeyDown={key}>
      <GripVertical size={17} />
    </button>
  )
}

export function ProductsPage() {
  const { can } = useAuth()
  const { data, error, isPending } = useQuery({ queryKey: ['products', 'all'], queryFn: () => api.get<Product[]>('/products') })
  const [editing, setEditing] = useState<Product | 'new'>()
  const [deleting, setDeleting] = useState<Product>()
  const bulk = useBulkStatus<Product>({ path: '/products', invalidate: ['products'], noun: 'ürün', enabled: can('Products.Update') })
  const remove = useAction((id: number) => api.delete(`/products/${id}`), { invalidate: ['products'], success: 'Ürün silindi.', onSuccess: () => setDeleting(undefined) })
  // Sürükle-bırak: kaydedilene kadar yeni sıra yalnızca burada tutulur.
  const sortable = can('Products.Update')
  const [order, setOrder] = useState<number[]>()
  const [dragging, setDragging] = useState<number>()
  const saved = (data ?? []).map((x) => x.id)
  // Bu arada eklenen/silinen ürünler: silinenler çıkar, yeniler sona eklenir.
  const normalize = (list?: number[]) => (list ? [...list.filter((id) => saved.includes(id)), ...saved.filter((id) => !list.includes(id))] : [...saved])
  const ids = normalize(order)
  const rows = ids.map((id) => data!.find((x) => x.id === id)!)
  const dirty = ids.join() !== saved.join()
  // Art arda gelen hareketler yeniden çizimi beklemez; bu yüzden her zaman son sıradan ve ürünün kendisinden hesaplanır.
  const move = (id: number, to: (from: number) => number) => setOrder((current) => {
    const next = normalize(current)
    const from = next.indexOf(id), target = Math.max(0, Math.min(next.length - 1, to(from)))
    if (from === target) return current
    next.splice(target, 0, ...next.splice(from, 1))
    return next
  })
  /**
   * Sürükleme sayfa düzeyinde izlenir: satırlar yer değiştirirken tutulan eleman DOM'da taşınsa da sürükleme kopmaz.
   * Satırlar aynı yükseklikte olduğundan, imlecin bulunduğu satır yuvası hedef sıradır.
   */
  const startDrag = (id: number, event: PointerEvent<HTMLButtonElement>) => {
    if (event.button !== 0) return
    event.preventDefault()
    const slots = [...event.currentTarget.closest('tbody')!.rows].map((row) => {
      const box = row.getBoundingClientRect()
      return { top: box.top + window.scrollY, bottom: box.bottom + window.scrollY }
    })
    setDragging(id)
    const onMove = (e: globalThis.PointerEvent) => {
      const y = e.clientY + window.scrollY
      const slot = y < slots[0].top ? 0 : y >= slots[slots.length - 1].bottom ? slots.length - 1 : slots.findIndex((x) => y >= x.top && y < x.bottom)
      if (slot >= 0) move(id, () => slot)
    }
    const onEnd = () => {
      window.removeEventListener('pointermove', onMove)
      window.removeEventListener('pointerup', onEnd)
      window.removeEventListener('pointercancel', onEnd)
      setDragging(undefined)
    }
    window.addEventListener('pointermove', onMove)
    window.addEventListener('pointerup', onEnd)
    window.addEventListener('pointercancel', onEnd)
  }
  const saveOrder = useAction(() => api.put<number>('/products/order', { ids }), {
    invalidate: ['products'], success: 'Ürün sıralaması kaydedildi.', onSuccess: () => setOrder(undefined),
  })
  const resetOrder = () => setOrder(undefined)
  return (
    <>
      <PageHeader title="Ürünler" description={sortable ? 'Personelin talep edebileceği ürünler. Sırayı değiştirmek için satırları tutamaçtan sürükleyin; talep ekranında bu sırayla görünür.' : 'Personelin talep edebileceği ürünler ve stok miktarları.'} actions={can('Products.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Ürün ekle</Button>} />
      <Card>
        {bulk.bar}
        {isPending ? <Spinner /> : error ? <ErrorState error={error} /> : !data.length ? <Empty title="Henüz ürün yok" /> : (
          <Table rows={rows} rowKey={(x) => x.id} onRowClick={can('Products.Update') ? setEditing : undefined} selection={bulk.selection}
            rowClassName={(x) => x.id === dragging && 'relative z-10 bg-surface shadow-lg ring-1 ring-brand/40'} columns={[
            {
              header: 'Sıra', className: 'w-24 whitespace-nowrap tabular-nums text-muted', cell: (x) => {
                const index = rows.indexOf(x)
                return (
                  <span className="inline-flex items-center gap-1">
                    {sortable && <DragHandle onStart={(event) => startDrag(x.id, event)} onStep={(delta) => move(x.id, (from) => from + delta)} />}
                    {index + 1}
                  </span>
                )
              },
            },
            { header: 'Ürün adı', cell: (x) => <span className="font-medium">{x.productName}</span> },
            { header: 'Stok', align: 'right', cell: (x) => <span className={x.stock === 0 ? 'font-medium text-bad-ink' : ''}>{fmtNumber(x.stock)}</span> },
            { header: 'Durum', cell: (x) => (x.status ? <Badge tone="good">Aktif</Badge> : <Badge>Pasif</Badge>) },
            {
              header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
                <>
                  {can('Products.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
                  {can('Products.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
                </>
              ),
            },
          ]} />
        )}
        {sortable && dirty && (
          <div className="sticky bottom-0 flex flex-wrap items-center gap-2 rounded-b-xl border-t border-line bg-brand-soft px-5 py-3 text-sm">
            <span className="font-medium">Sıralama değişti; kaydedene kadar uygulanmaz.</span>
            <Button variant="secondary" size="sm" className="ml-auto" disabled={saveOrder.isPending} onClick={resetOrder}>Vazgeç</Button>
            <Button size="sm" loading={saveOrder.isPending} onClick={() => saveOrder.mutate()}>Sıralamayı kaydet</Button>
          </div>
        )}
      </Card>
      {editing && <ProductForm product={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {deleting && <Confirm title="Ürünü sil" message={`${deleting.productName} silinecek. Geçmiş taleplerde adı görünmeye devam eder.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
