import { useQuery } from '@tanstack/react-query'
import { Pencil, Plus, Settings2, Trash2 } from 'lucide-react'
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

interface AdvanceSettings {
  lastRequestDay: number
  maxSalaryPercent: number
  updateUserFullName: string | null
  updatedDate: string | null
  version: string | null
}

const useAdvanceSettings = () => useQuery({ queryKey: ['advances', 'settings'], queryFn: () => api.get<AdvanceSettings>('/advances/settings') }).data

const periodOf = (day: number) => (day >= 31 ? 'ayın her günü' : day === 1 ? 'yalnızca ayın 1. günü' : `her ayın 1-${day}. günleri arasında`)

const periodText = (day: number) => (day >= 31 ? 'Ayda bir kez avans talep edebilirsiniz.' : `Ayda bir kez, ${periodOf(day)} avans talep edebilirsiniz.`)

const Status = ({ status }: { status: boolean | null }) => <StatusBadge status={status} approved="Ödendi" pending="Ödeme bekliyor" />

const columns: Column<Advance>[] = [
  { header: 'Talep tarihi', cell: (x) => fmtDate(x.requestDate), className: 'tabular-nums' },
  { header: 'Açıklama', cell: (x) => x.explanation },
  { header: 'Tutar', align: 'right', cell: (x) => <span className="font-medium">{fmtMoney(x.amount)}</span>, className: 'whitespace-nowrap' },
  { header: 'Durum', cell: (x) => <Status status={x.status} /> },
]

function AdvanceForm({ item, onClose }: { item?: Advance; onClose: () => void }) {
  const settings = useAdvanceSettings()
  const save = useAction((body: object) => (item ? api.put(`/advances/${item.id}`, body) : api.post('/advances', body)), { invalidate: ['advances'], success: item ? 'Avans talebiniz güncellendi.' : 'Avans talebiniz gönderildi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm({ amount: (item?.amount ?? '') as number | '', explanation: item?.explanation ?? '' }, (values) => save.mutateAsync({ ...values, version: item?.version }))
  return (
    <Modal title={item ? 'Avans talebini düzenle' : 'Avans talep et'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        {item?.status === false && <p className="rounded-lg bg-warn-soft px-3.5 py-2.5 text-sm text-warn-ink sm:col-span-2">Bu talep reddedilmişti. Kaydettiğinizde yeniden onaya gönderilir.</p>}
        <TextField form={form} name="amount" type="number" step="0.01" label="Tutar (TL)" required hint={settings && `Maaşınızın en fazla %${settings.maxSalaryPercent} oranında`} />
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
  const settings = useAdvanceSettings()
  const remove = useAction((id: number) => api.delete(`/advances/${id}`), { invalidate: ['advances'], success: 'Avans talebi silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Avanslarım" description={settings && periodText(settings.lastRequestDay)} actions={can('MyAdvances.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Avans talep et</Button>} />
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

function SettingsForm({ settings, onClose }: { settings: AdvanceSettings; onClose: () => void }) {
  const save = useAction((body: object) => api.put('/advances/settings', body), { invalidate: ['advances'], success: 'Avans kuralı güncellendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    { lastRequestDay: settings.lastRequestDay, maxSalaryPercent: settings.maxSalaryPercent }, (values) => save.mutateAsync({ ...values, version: settings.version }))
  return (
    <Modal title="Avans kuralı" onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <p className="text-sm text-muted">Bu kural tüm personelin yeni avans taleplerine ve düzenlemelerine uygulanır. Varsayılan: ayın 15'ine kadar, maaşın %30'u.</p>
        <TextField form={form} name="lastRequestDay" type="number" step="1" label="Son talep günü" required hint="1-31 arası. 31 girilirse ayın her günü talep yapılabilir."
          rules={{ min: { value: 1, message: 'Son talep günü 1-31 arasında olmalıdır.' }, max: { value: 31, message: 'Son talep günü 1-31 arasında olmalıdır.' } }} />
        <TextField form={form} name="maxSalaryPercent" type="number" step="1" label="Maaş oranı (%)" required hint="Talep edilebilecek en yüksek tutarın maaşa oranı (1-100)."
          rules={{ min: { value: 1, message: 'Maaş oranı 1-100 arasında olmalıdır.' }, max: { value: 100, message: 'Maaş oranı 1-100 arasında olmalıdır.' } }} />
        {settings.updateUserFullName && settings.updatedDate && <p className="text-xs text-muted">Son değiştiren: {settings.updateUserFullName}, {fmtDateTime(settings.updatedDate)}</p>}
        <FormActions submitting={submitting} onCancel={onClose} />
      </form>
    </Modal>
  )
}

export function PersonnelAdvancesPage() {
  const { can, user } = useAuth()
  const settings = useAdvanceSettings()
  const [editingSettings, setEditingSettings] = useState(false)
  const list = useList<Advance>('advances', '/advances/personnel')
  const [selected, setSelected] = useState<Advance>()
  const [deleting, setDeleting] = useState<Advance>()
  const remove = useAction((id: number) => api.delete(`/advances/${id}`), { invalidate: ['advances'], success: 'Avans silindi.', onSuccess: () => setDeleting(undefined) })
  const all: Column<Advance>[] = [{ header: 'Personel', cell: (x) => <span className="font-medium">{x.requestUserFullName}</span> }, ...columns]
  if (can('PersonnelAdvances.Delete')) all.push({ header: '', align: 'right', cell: (x) => <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> })
  return (
    <>
      <PageHeader title="Personel Avansları" description={settings && `Geçerli kural: ${periodOf(settings.lastRequestDay)}, maaşın en fazla %${settings.maxSalaryPercent} oranında.`}
        actions={user?.isAdmin && settings && <Button variant="secondary" icon={<Settings2 size={17} />} onClick={() => setEditingSettings(true)}>Avans kuralı</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Avans talebi yok" columns={all} toolbar={<PersonnelFilters list={list} exportPath="/advances/export" fileName="avanslar.xlsx" />} />
      {selected && <AdvanceModal advance={selected} personnel onClose={() => setSelected(undefined)} />}
      {editingSettings && settings && <SettingsForm settings={settings} onClose={() => setEditingSettings(false)} />}
      {deleting && <Confirm title="Avansı sil" message={`${deleting.requestUserFullName} adlı personelin avans kaydı silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
