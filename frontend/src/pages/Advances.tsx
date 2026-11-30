import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { DecisionField, FormActions, TextArea, TextField, useApiForm } from '../components/form'
import { PersonnelFilters } from '../components/PersonnelFilters'
import { Button, Confirm, Details, IconButton, ListCard, Modal, PageHeader, StatusBadge, type Column } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, fmtMoney } from '../lib/format'
import { useAction, useList } from '../lib/queries'

interface Advance {
  id: number
  requestUserFullName: string
  requestDate: string
  amount: number
  explanation: string
  responseUserFullName: string | null
  responseDate: string | null
  responseMessage: string | null
  status: boolean | null
  version: string | null
}

const Status = ({ status }: { status: boolean | null }) => <StatusBadge status={status} approved="Ödendi" pending="Ödeme bekliyor" />

const columns: Column<Advance>[] = [
  { header: 'Talep tarihi', cell: (x) => fmtDate(x.requestDate), className: 'tabular-nums' },
  { header: 'Açıklama', cell: (x) => x.explanation },
  { header: 'Tutar', align: 'right', cell: (x) => <span className="font-medium">{fmtMoney(x.amount)}</span>, className: 'whitespace-nowrap' },
  { header: 'Durum', cell: (x) => <Status status={x.status} /> },
]

function AdvanceForm({ item, onClose }: { item?: Advance; onClose: () => void }) {
  const save = useAction((body: object) => (item ? api.put(`/advances/${item.id}`, body) : api.post('/advances', body)), { invalidate: ['advances'], success: item ? 'Avans talebiniz güncellendi.' : 'Avans talebiniz gönderildi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm({ amount: (item?.amount ?? '') as number | '', explanation: item?.explanation ?? '' }, (values) => save.mutateAsync({ ...values, version: item?.version }))
  return (
    <Modal title={item ? 'Avans talebini düzenle' : 'Avans talep et'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        {item?.status === false && <p className="rounded-lg bg-warn-soft px-3.5 py-2.5 text-sm text-warn-ink sm:col-span-2">Bu talep reddedilmişti. Kaydettiğinizde yeniden onaya gönderilir.</p>}
        <TextField form={form} name="amount" type="number" step="0.01" label="Tutar (TL)" required hint="Maaşınızın en fazla %30'u kadar" />
        <TextField form={form} name="explanation" label="Açıklama" required />
        <FormActions submitting={submitting} onCancel={onClose} label={item ? 'Kaydet' : 'Talebi gönder'} />
      </form>
    </Modal>
  )
}

function DecideForm({ advance, onClose }: { advance: Advance; onClose: () => void }) {
  const save = useAction((body: object) => api.put(`/advances/${advance.id}/decision`, body), { invalidate: ['advances'], success: 'Avans düzenlendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    { amount: advance.amount, responseMessage: advance.responseMessage ?? '', status: advance.status }, (values) => save.mutateAsync({ ...values, version: advance.version }))
  return (
    <form onSubmit={onSubmit} className="mt-5 space-y-4 border-t border-line pt-5" noValidate>
      <TextField form={form} name="amount" type="number" step="0.01" label="Tutar (TL)" required />
      <TextArea form={form} name="responseMessage" label="Mesajınız" />
      <DecisionField form={form} name="status" label="Karar" approveLabel="Ödendi" />
      <FormActions submitting={submitting} />
    </form>
  )
}

function AdvanceModal({ advance, personnel, onClose }: { advance: Advance; personnel?: boolean; onClose: () => void }) {
  const { can } = useAuth()
  return (
    <Modal title={<span className="flex items-center gap-3">Avans detayı <Status status={advance.status} /></span>} onClose={onClose}>
      <Details rows={[
        ['Talep eden', personnel && advance.requestUserFullName], ['Tutar', fmtMoney(advance.amount)], ['Talep tarihi', fmtDate(advance.requestDate)], ['Açıklama', advance.explanation],
        ['Düzenleyen', advance.responseUserFullName], ['Düzenleme tarihi', advance.responseDate && fmtDateTime(advance.responseDate)], ['Yanıt', advance.responseMessage],
      ]} />
      {personnel && advance.status !== true && can('PersonnelAdvances.Update') && <DecideForm advance={advance} onClose={onClose} />}
    </Modal>
  )
}

export function MyAdvancesPage() {
  const { can } = useAuth()
  const list = useList<Advance>('advances', '/advances/mine')
  const [editing, setEditing] = useState<Advance | 'new'>()
  const [selected, setSelected] = useState<Advance>()
  const [deleting, setDeleting] = useState<Advance>()
  const remove = useAction((id: number) => api.delete(`/advances/${id}`), { invalidate: ['advances'], success: 'Avans talebi silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Avanslarım" description="Ayda bir kez, ayın 15'ine kadar avans talep edebilirsiniz." actions={can('MyAdvances.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Avans talep et</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Henüz avans talebiniz yok"
        columns={[...columns, { header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (<>
          {x.status !== true && can('MyAdvances.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
          {x.status === null && can('MyAdvances.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
        </>) }]} />
      {editing && <AdvanceForm item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {selected && <AdvanceModal advance={selected} onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="Avans talebini sil" message={`${fmtMoney(deleting.amount)} tutarındaki talep silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

export function PersonnelAdvancesPage() {
  const { can } = useAuth()
  const list = useList<Advance>('advances', '/advances/personnel')
  const [selected, setSelected] = useState<Advance>()
  const [deleting, setDeleting] = useState<Advance>()
  const remove = useAction((id: number) => api.delete(`/advances/${id}`), { invalidate: ['advances'], success: 'Avans silindi.', onSuccess: () => setDeleting(undefined) })
  const all: Column<Advance>[] = [{ header: 'Personel', cell: (x) => <span className="font-medium">{x.requestUserFullName}</span> }, ...columns]
  if (can('PersonnelAdvances.Delete')) all.push({ header: '', align: 'right', cell: (x) => <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> })
  return (
    <>
      <PageHeader title="Personel Avansları" />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Avans talebi yok" columns={all} toolbar={<PersonnelFilters list={list} exportPath="/advances/export" fileName="avanslar.xlsx" />} />
      {selected && <AdvanceModal advance={selected} personnel onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="Avansı sil" message={`${deleting.requestUserFullName} adlı personelin avans kaydı silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
