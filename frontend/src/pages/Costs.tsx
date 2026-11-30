import { FileText, Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { DecisionField, FileField, FormActions, MultiSelect, SelectField, TextArea, TextField, useApiForm } from '../components/form'
import { PersonnelFilters } from '../components/PersonnelFilters'
import { Button, Confirm, Details, IconButton, ListCard, Modal, PageHeader, StatusBadge, type Column } from '../components/ui'
import { api, openFile, toFormData } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, fmtMoney, toDateTimeInput } from '../lib/format'
import { nameOf, showError, useAction, useEnums, useList } from '../lib/queries'

interface Cost {
  id: number
  costType: number
  requestUserId: number
  requestUserFullName: string
  image: string
  requestDate: string
  invoiceNumber: string
  vat: number
  invoiceDate: string
  amount: number
  explanation: string
  responseUserFullName: string | null
  responseDate: string | null
  status: boolean | null
  version: string | null
}

function useColumns(): Column<Cost>[] {
  const enums = useEnums()
  return [
    { header: 'Masraf tipi', cell: (x) => <span className="font-medium">{nameOf(enums.costTypes, x.costType)}</span> },
    { header: 'Fatura / fiş no', cell: (x) => x.invoiceNumber },
    { header: 'Fatura tarihi', cell: (x) => fmtDateTime(x.invoiceDate), className: 'whitespace-nowrap tabular-nums' },
    { header: 'Tutar', align: 'right', cell: (x) => fmtMoney(x.amount), className: 'whitespace-nowrap' },
    { header: 'Durum', cell: (x) => <StatusBadge status={x.status} /> },
  ]
}

function CostForm({ item, onClose }: { item?: Cost; onClose: () => void }) {
  const enums = useEnums()
  const save = useAction((body: FormData) => (item ? api.put(`/costs/${item.id}`, body) : api.post('/costs', body)), { invalidate: ['costs'], success: item ? 'Masraf güncellendi.' : 'Masraf eklendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    {
      costType: (item?.costType ?? null) as number | null, vat: (item?.vat ?? null) as number | null, invoiceNumber: item?.invoiceNumber ?? '', invoiceDate: toDateTimeInput(item?.invoiceDate),
      amount: (item?.amount ?? '') as number | '', explanation: item?.explanation ?? '', image: undefined as FileList | undefined,
    },
    (values) => save.mutateAsync(toFormData({ ...values, version: item?.version })),
  )
  return (
    <Modal title={item ? 'Masrafı düzenle' : 'Masraf ekle'} onClose={onClose}>
      <form onSubmit={onSubmit} className="grid gap-4 sm:grid-cols-2" noValidate>
        {item?.status === false && <p className="rounded-lg bg-warn-soft px-3.5 py-2.5 text-sm text-warn-ink sm:col-span-2">Bu talep reddedilmişti. Kaydettiğinizde yeniden onaya gönderilir.</p>}
        <SelectField form={form} name="costType" label="Masraf tipi" required options={enums.costTypes} />
        <TextField form={form} name="invoiceNumber" label="Fatura / fiş no" required />
        <TextField form={form} name="invoiceDate" type="datetime-local" label="Fatura / fiş tarihi" required />
        <TextField form={form} name="amount" type="number" step="0.01" label="Tutar (TL)" required />
        <SelectField form={form} name="vat" label="KDV oranı" required options={enums.vatRates} />
        <FileField form={form} name="image" label="Fatura / fiş resmi" required={!item} hint={item ? 'Yeni dosya seçmezseniz mevcut fiş korunur.' : undefined} />
        <TextArea form={form} name="explanation" label="Açıklama" required className="sm:col-span-2" />
        <div className="sm:col-span-2"><FormActions submitting={submitting} onCancel={onClose} label={item ? 'Kaydet' : 'Masraf ekle'} /></div>
      </form>
    </Modal>
  )
}

function DecideForm({ cost, onClose }: { cost: Cost; onClose: () => void }) {
  const save = useAction((body: object) => api.put(`/costs/${cost.id}/decision`, body), { invalidate: ['costs'], success: 'Masraf düzenlendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm({ status: cost.status }, (values) => save.mutateAsync({ ...values, version: cost.version }))
  return (
    <form onSubmit={onSubmit} className="mt-5 border-t border-line pt-5">
      <DecisionField form={form} name="status" label="Karar" />
      <FormActions submitting={submitting} />
    </form>
  )
}

function CostModal({ cost, personnel, onClose }: { cost: Cost; personnel?: boolean; onClose: () => void }) {
  const enums = useEnums()
  const { can } = useAuth()
  return (
    <Modal title={<span className="flex items-center gap-3">Masraf detayı <StatusBadge status={cost.status} /></span>} onClose={onClose}>
      <Details rows={[
        ['Personel', personnel && cost.requestUserFullName], ['Masraf tipi', nameOf(enums.costTypes, cost.costType)], ['Fatura / fiş no', cost.invoiceNumber], ['Fatura tarihi', fmtDateTime(cost.invoiceDate)],
        ['Tutar', fmtMoney(cost.amount)], ['KDV oranı', `%${cost.vat}`], ['Talep tarihi', fmtDate(cost.requestDate)], ['Açıklama', cost.explanation],
        ['Fatura / fiş', cost.image && <Button size="sm" variant="secondary" icon={<FileText size={15} />} onClick={() => openFile(`costs/${cost.requestUserId}/${cost.image}`).catch(showError)}>Görseli aç</Button>],
        ['Düzenleyen', cost.responseUserFullName], ['Düzenleme tarihi', cost.responseDate && fmtDateTime(cost.responseDate)],
      ]} />
      {personnel && cost.status !== true && can('PersonnelCosts.Update') && <DecideForm cost={cost} onClose={onClose} />}
    </Modal>
  )
}

export function MyCostsPage() {
  const { can } = useAuth()
  const list = useList<Cost>('costs', '/costs/mine')
  const columns = useColumns()
  const [editing, setEditing] = useState<Cost | 'new'>()
  const [selected, setSelected] = useState<Cost>()
  const [deleting, setDeleting] = useState<Cost>()
  const remove = useAction((id: number) => api.delete(`/costs/${id}`), { invalidate: ['costs'], success: 'Masraf silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Masraflarım" actions={can('MyCosts.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Masraf ekle</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Henüz masraf girmediniz"
        columns={[...columns, { header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (<>
          {x.status !== true && can('MyCosts.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
          {x.status === null && can('MyCosts.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
        </>) }]} />
      {editing && <CostForm item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {selected && <CostModal cost={selected} onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="Masrafı sil" message={`${deleting.invoiceNumber} numaralı masraf silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

export function PersonnelCostsPage() {
  const { can } = useAuth()
  const enums = useEnums()
  const list = useList<Cost>('costs', '/costs/personnel')
  const columns = useColumns()
  const [selected, setSelected] = useState<Cost>()
  const [deleting, setDeleting] = useState<Cost>()
  const remove = useAction((id: number) => api.delete(`/costs/${id}`), { invalidate: ['costs'], success: 'Masraf silindi.', onSuccess: () => setDeleting(undefined) })
  const all: Column<Cost>[] = [{ header: 'Personel', cell: (x) => <span className="font-medium">{x.requestUserFullName}</span> }, ...columns]
  if (can('PersonnelCosts.Delete')) all.push({ header: '', align: 'right', cell: (x) => <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> })
  return (
    <>
      <PageHeader title="Personel Masrafları" description="Tarih seçilmezse geçen yıl ve bu yılın masrafları listelenir." />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Masraf kaydı yok" columns={all} toolbar={
        <PersonnelFilters list={list} exportPath="/costs/export" fileName="masraflar.xlsx">
          <MultiSelect label="Masraf tipi" options={enums.costTypes} value={(list.filters.costTypes as number[]) ?? []} onChange={(costTypes) => list.setFilters({ costTypes })} />
        </PersonnelFilters>
      } />
      {selected && <CostModal cost={selected} personnel onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="Masrafı sil" message={`${deleting.requestUserFullName} adlı personelin ${fmtMoney(deleting.amount)} tutarındaki masrafı silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
