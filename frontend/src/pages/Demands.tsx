import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { DecisionField, FormActions, MultiSelect, SelectField, TextArea, TextField, useApiForm } from '../components/form'
import { PersonnelFilters } from '../components/PersonnelFilters'
import { Button, Confirm, Details, IconButton, ListCard, Modal, PageHeader, StatusBadge, type Column } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime } from '../lib/format'
import { useAction, useActiveProducts, useList } from '../lib/queries'

interface Demand {
  id: number
  productId: number
  productName: string
  requestUserFullName: string
  requestDate: string
  amount: number
  explanation: string
  responseUserFullName: string | null
  responseMessage: string | null
  responseDate: string | null
  status: boolean | null
  version: string | null
}

const columns: Column<Demand>[] = [
  { header: 'Ürün', cell: (x) => <span className="font-medium">{x.productName}</span> },
  { header: 'Adet', align: 'right', cell: (x) => x.amount },
  { header: 'Talep tarihi', cell: (x) => fmtDate(x.requestDate), className: 'tabular-nums' },
  { header: 'Açıklama', cell: (x) => <span className="line-clamp-1">{x.explanation}</span> },
  { header: 'Durum', cell: (x) => <StatusBadge status={x.status} /> },
]

function DemandForm({ item, onClose }: { item?: Demand; onClose: () => void }) {
  const products = useActiveProducts()
  // Talepteki ürün pasifleşmiş olsa da seçili kalabilsin.
  const options = item && !products.some((x) => x.id === item.productId) ? [{ id: item.productId, name: item.productName }, ...products] : products
  const save = useAction((body: object) => (item ? api.put(`/demands/${item.id}`, body) : api.post('/demands', body)), { invalidate: ['demands'], success: item ? 'Talebiniz güncellendi.' : 'Talebiniz gönderildi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm({ productId: (item?.productId ?? null) as number | null, amount: item?.amount ?? 1, explanation: item?.explanation ?? '' }, (values) => save.mutateAsync({ ...values, version: item?.version }))
  return (
    <Modal title={item ? 'Talebi düzenle' : 'Ürün talep et'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        {item?.status === false && <p className="rounded-lg bg-warn-soft px-3.5 py-2.5 text-sm text-warn-ink sm:col-span-2">Bu talep reddedilmişti. Kaydettiğinizde yeniden onaya gönderilir.</p>}
        <SelectField form={form} name="productId" label="Ürün" required options={options} />
        <TextField form={form} name="amount" type="number" label="Adet" required />
        <TextArea form={form} name="explanation" label="Açıklama" required />
        <FormActions submitting={submitting} onCancel={onClose} label={item ? 'Kaydet' : 'Talebi gönder'} />
      </form>
    </Modal>
  )
}

function DecideForm({ demand, onClose }: { demand: Demand; onClose: () => void }) {
  const products = useActiveProducts()
  const options = products.some((x) => x.id === demand.productId) ? products : [{ id: demand.productId, name: demand.productName }, ...products]
  const save = useAction((body: object) => api.put(`/demands/${demand.id}/decision`, body), { invalidate: ['demands', 'products'], success: 'Talep düzenlendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    { productId: demand.productId as number | null, amount: demand.amount, responseMessage: demand.responseMessage ?? '', status: demand.status }, (values) => save.mutateAsync({ ...values, version: demand.version }))
  return (
    <form onSubmit={onSubmit} className="mt-5 grid gap-4 border-t border-line pt-5 sm:grid-cols-2" noValidate>
      <SelectField form={form} name="productId" label="Ürün" required options={options} />
      <TextField form={form} name="amount" type="number" label="Adet" required />
      <TextArea form={form} name="responseMessage" label="Mesajınız" className="sm:col-span-2" />
      <DecisionField form={form} name="status" label="Karar" hint="Onaylandığında ürün stoğundan düşülür." className="sm:col-span-2" />
      <div className="sm:col-span-2"><FormActions submitting={submitting} /></div>
    </form>
  )
}

function DemandModal({ demand, personnel, onClose }: { demand: Demand; personnel?: boolean; onClose: () => void }) {
  const { can } = useAuth()
  return (
    <Modal title={<span className="flex items-center gap-3">Talep detayı <StatusBadge status={demand.status} /></span>} onClose={onClose}>
      <Details rows={[
        ['Talep eden', personnel && demand.requestUserFullName], ['Ürün', demand.productName], ['Adet', demand.amount], ['Talep tarihi', fmtDate(demand.requestDate)], ['Açıklama', demand.explanation],
        ['Düzenleyen', demand.responseUserFullName], ['Düzenleme tarihi', demand.responseDate && fmtDateTime(demand.responseDate)], ['Yanıt', demand.responseMessage],
      ]} />
      {personnel && demand.status !== true && can('PersonnelDemands.Update') && <DecideForm demand={demand} onClose={onClose} />}
    </Modal>
  )
}

export function MyDemandsPage() {
  const { can } = useAuth()
  const list = useList<Demand>('demands', '/demands/mine')
  const [editing, setEditing] = useState<Demand | 'new'>()
  const [selected, setSelected] = useState<Demand>()
  const [deleting, setDeleting] = useState<Demand>()
  const remove = useAction((id: number) => api.delete(`/demands/${id}`), { invalidate: ['demands'], success: 'Talep silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Taleplerim" actions={can('MyDemands.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Ürün talep et</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Henüz talebiniz yok"
        columns={[...columns, { header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (<>
          {x.status !== true && can('MyDemands.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
          {x.status === null && can('MyDemands.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
        </>) }]} />
      {editing && <DemandForm item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {selected && <DemandModal demand={selected} onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="Talebi sil" message={`${deleting.productName} talebi silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

export function PersonnelDemandsPage() {
  const { can } = useAuth()
  const products = useActiveProducts()
  const list = useList<Demand>('demands', '/demands/personnel')
  const [selected, setSelected] = useState<Demand>()
  const [deleting, setDeleting] = useState<Demand>()
  const remove = useAction((id: number) => api.delete(`/demands/${id}`), { invalidate: ['demands'], success: 'Talep silindi.', onSuccess: () => setDeleting(undefined) })
  const all: Column<Demand>[] = [{ header: 'Personel', cell: (x) => <span className="font-medium">{x.requestUserFullName}</span> }, ...columns]
  if (can('PersonnelDemands.Delete')) all.push({ header: '', align: 'right', cell: (x) => <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> })
  return (
    <>
      <PageHeader title="Personel Talepleri" description="Tarih seçilmezse geçen yıl ve bu yılın talepleri listelenir." />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Talep yok" columns={all} toolbar={
        <PersonnelFilters list={list} exportPath="/demands/export" fileName="talepler.xlsx">
          <MultiSelect label="Ürün" options={products} value={(list.filters.productIds as number[]) ?? []} onChange={(productIds) => list.setFilters({ productIds })} />
        </PersonnelFilters>
      } />
      {selected && <DemandModal demand={selected} personnel onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="Talebi sil" message={`${deleting.requestUserFullName} adlı personelin talebi silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
