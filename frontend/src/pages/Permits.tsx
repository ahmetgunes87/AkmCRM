import { useQuery } from '@tanstack/react-query'
import { FileText, Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { DecisionField, FileField, FormActions, MultiSelect, SelectField, TextArea, TextField, useApiForm } from '../components/form'
import { PermitBar } from '../components/PermitBar'
import { PersonnelFilters } from '../components/PersonnelFilters'
import { Button, Card, Confirm, Details, ErrorState, IconButton, ListCard, Modal, PageHeader, Spinner, StatusBadge, Table, Tabs, type Column } from '../components/ui'
import { api, openFile, toFormData } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, toDateTimeInput } from '../lib/format'
import { nameOf, showError, useAction, useEnums, useList } from '../lib/queries'

export interface Permit {
  id: number
  permitType: number
  image: string | null
  requestUserId: number
  requestUserFullName: string
  requestDate: string
  startDate: string
  endDate: string
  requestMessage: string | null
  responseUserFullName: string | null
  responseDate: string | null
  taskDate: string | null
  responseMessage: string | null
  status: boolean | null
  version: string | null
}
export interface PermitSummary {
  remainingAnnualLeaveDays: number
  approvedCount: number
  pendingCount: number
  rejectedCount: number
}

const REPORT_TYPE = 14

function usePermitColumns(): Column<Permit>[] {
  const enums = useEnums()
  return [
    { header: 'İzin tipi', cell: (x) => <span className="font-medium">{nameOf(enums.permitTypes, x.permitType)}</span> },
    { header: 'Talep tarihi', cell: (x) => fmtDate(x.requestDate), className: 'tabular-nums' },
    { header: 'Başlangıç', cell: (x) => fmtDateTime(x.startDate), className: 'whitespace-nowrap tabular-nums' },
    { header: 'Bitiş', cell: (x) => fmtDateTime(x.endDate), className: 'whitespace-nowrap tabular-nums' },
    { header: 'Durum', cell: (x) => <StatusBadge status={x.status} /> },
  ]
}

function PermitForm({ item, onClose }: { item?: Permit; onClose: () => void }) {
  const enums = useEnums()
  const save = useAction((body: FormData) => (item ? api.put(`/permits/${item.id}`, body) : api.post('/permits', body)), { invalidate: ['permits'], success: item ? 'İzin talebiniz güncellendi.' : 'İzin talebiniz gönderildi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    {
      permitType: (item?.permitType ?? null) as number | null, startDate: toDateTimeInput(item?.startDate), endDate: toDateTimeInput(item?.endDate),
      requestMessage: item?.requestMessage ?? '', image: undefined as FileList | undefined,
    },
    (values) => save.mutateAsync(toFormData({ ...values, version: item?.version, ...(values.permitType !== REPORT_TYPE && { image: undefined }) })),
  )
  return (
    <Modal title={item ? 'İzin talebini düzenle' : 'İzin talep et'} onClose={onClose}>
      <form onSubmit={onSubmit} className="grid gap-4 sm:grid-cols-2" noValidate>
        {item?.status === false && <p className="rounded-lg bg-warn-soft px-3.5 py-2.5 text-sm text-warn-ink sm:col-span-2">Bu talep reddedilmişti. Kaydettiğinizde yeniden onaya gönderilir.</p>}
        <SelectField form={form} name="permitType" label="İzin tipi" required options={enums.permitTypes} className="sm:col-span-2" />
        {form.watch('permitType') === REPORT_TYPE && <FileField form={form} name="image" label="Rapor dosyası" required={!item?.image} accept="image/jpeg,image/png,application/pdf" hint={item?.image ? 'Yeni dosya seçmezseniz mevcut rapor korunur.' : 'JPG, PNG veya PDF, en fazla 10 MB'} className="sm:col-span-2" />}
        <TextField form={form} name="startDate" type="datetime-local" label="Başlangıç" required />
        <TextField form={form} name="endDate" type="datetime-local" label="Bitiş" required />
        <TextArea form={form} name="requestMessage" label="Talep mesajı" className="sm:col-span-2" />
        <div className="sm:col-span-2"><FormActions submitting={submitting} onCancel={onClose} label={item ? 'Kaydet' : 'Talebi gönder'} /></div>
      </form>
    </Modal>
  )
}

function DecideForm({ permit, onClose }: { permit: Permit; onClose: () => void }) {
  const enums = useEnums()
  const save = useAction((body: object) => api.put(`/permits/${permit.id}/decision`, body), { invalidate: ['permits'], success: 'İzin düzenlendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    {
      permitType: permit.permitType as number | null, startDate: toDateTimeInput(permit.startDate), endDate: toDateTimeInput(permit.endDate),
      taskDate: toDateTimeInput(permit.taskDate), responseMessage: permit.responseMessage ?? '', status: permit.status,
    },
    (values) => save.mutateAsync({ ...values, taskDate: values.taskDate || null, version: permit.version }),
  )
  return (
    <form onSubmit={onSubmit} className="mt-5 grid gap-4 border-t border-line pt-5 sm:grid-cols-2" noValidate>
      <SelectField form={form} name="permitType" label="İzin tipi" required options={enums.permitTypes} />
      <TextField form={form} name="taskDate" type="datetime-local" label="Göreve başlama" />
      <TextField form={form} name="startDate" type="datetime-local" label="Başlangıç" required />
      <TextField form={form} name="endDate" type="datetime-local" label="Bitiş" required />
      <TextArea form={form} name="responseMessage" label="Yanıt mesajı" className="sm:col-span-2" />
      <DecisionField form={form} name="status" label="Karar" className="sm:col-span-2" />
      <div className="sm:col-span-2"><FormActions submitting={submitting} /></div>
    </form>
  )
}

function PermitModal({ permit, personnel, onClose }: { permit: Permit; personnel?: boolean; onClose: () => void }) {
  const enums = useEnums()
  const { can } = useAuth()
  return (
    <Modal title={<span className="flex items-center gap-3">İzin detayı <StatusBadge status={permit.status} /></span>} wide={personnel} onClose={onClose}>
      <Details rows={[
        ['Talep eden', personnel && permit.requestUserFullName], ['İzin tipi', nameOf(enums.permitTypes, permit.permitType)], ['Talep tarihi', fmtDateTime(permit.requestDate)],
        ['Başlangıç', fmtDateTime(permit.startDate)], ['Bitiş', fmtDateTime(permit.endDate)],
        ['Rapor', permit.image && <Button size="sm" variant="secondary" icon={<FileText size={15} />} onClick={() => openFile(`reports/${permit.requestUserId}/${permit.image}`).catch(showError)}>Dosyayı aç</Button>],
        ['Talep mesajı', permit.requestMessage], ['Göreve başlama', permit.taskDate && fmtDateTime(permit.taskDate)], ['Düzenleyen', permit.responseUserFullName],
        ['Düzenleme tarihi', permit.responseDate && fmtDateTime(permit.responseDate)], ['Yanıt', permit.responseMessage],
      ]} />
      {personnel && permit.status !== true && can('PersonnelPermits.Update') && <DecideForm permit={permit} onClose={onClose} />}
    </Modal>
  )
}

export function MyPermitsPage() {
  const { can } = useAuth()
  const list = useList<Permit>('permits', '/permits/mine')
  const summary = useQuery({ queryKey: ['permits', 'summary'], queryFn: () => api.get<PermitSummary>('/permits/summary') })
  const columns = usePermitColumns()
  const [editing, setEditing] = useState<Permit | 'new'>()
  const [selected, setSelected] = useState<Permit>()
  const [deleting, setDeleting] = useState<Permit>()
  const remove = useAction((id: number) => api.delete(`/permits/${id}`), { invalidate: ['permits'], success: 'İzin talebi silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="İzinlerim" actions={can('MyPermits.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>İzin talep et</Button>}
        description={summary.data && <>Kalan yıllık izin hakkınız: <strong className="text-ink">{summary.data.remainingAnnualLeaveDays} gün</strong></>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Henüz izin talebiniz yok"
        columns={[...columns, { header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (<>
          {x.status !== true && can('MyPermits.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
          {x.status === null && can('MyPermits.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
        </>) }]} />
      {editing && <PermitForm item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {selected && <PermitModal permit={selected} onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="İzin talebini sil" message="Bu talep silinecek." loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

function PermitTabs() {
  const { can } = useAuth()
  if (!can('PermitTable.Read')) return null
  return <Tabs items={[{ to: '/personnel/permits', label: 'Talepler' }, { to: '/personnel/permits/table', label: 'İzin tablosu' }]} />
}

export function PersonnelPermitsPage() {
  const { can } = useAuth()
  const enums = useEnums()
  const list = useList<Permit>('permits', '/permits/personnel')
  const columns = usePermitColumns()
  const [selected, setSelected] = useState<Permit>()
  const [deleting, setDeleting] = useState<Permit>()
  const remove = useAction((id: number) => api.delete(`/permits/${id}`), { invalidate: ['permits'], success: 'İzin silindi.', onSuccess: () => setDeleting(undefined) })
  const all: Column<Permit>[] = [{ header: 'Personel', cell: (x) => <span className="font-medium">{x.requestUserFullName}</span> }, ...columns]
  if (can('PersonnelPermits.Delete')) all.push({ header: '', align: 'right', cell: (x) => <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> })
  return (
    <>
      <PageHeader title="Personel İzinleri" description="Tarih seçilmezse geçen yıl ve bu yılın talepleri listelenir." />
      <PermitTabs />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="İzin talebi yok" columns={all} toolbar={
        <PersonnelFilters list={list} exportPath="/permits/export" fileName="izinler.xlsx">
          <MultiSelect label="İzin tipi" options={enums.permitTypes} value={(list.filters.permitTypes as number[]) ?? []} onChange={(permitTypes) => list.setFilters({ permitTypes })} />
        </PersonnelFilters>
      } />
      {selected && <PermitModal permit={selected} personnel onClose={() => setSelected(undefined)} />}
      {deleting && <Confirm title="İzni sil" message={`${deleting.requestUserFullName} adlı personelin izin kaydı silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

interface Row extends PermitSummary {
  userId: number
  fullName: string
  email: string
}

export function PermitTablePage() {
  const { data, error, isPending } = useQuery({ queryKey: ['permits', 'table'], queryFn: () => api.get<Row[]>('/permits/table') })
  return (
    <>
      <PageHeader title="Personel İzinleri" description="Aktif personelin kalan yıllık izni ve talep özeti." />
      <PermitTabs />
      <Card>
        {isPending ? <Spinner /> : error ? <ErrorState error={error} /> : (
          <Table rows={data} rowKey={(x) => x.userId} columns={[
            { header: 'Ad soyad', cell: (x) => <><span className="block font-medium">{x.fullName}</span><span className="text-[13px] text-muted">{x.email}</span></> },
            { header: 'Kalan yıllık izin', align: 'right', cell: (x) => <span className={x.remainingAnnualLeaveDays < 0 ? 'font-semibold text-bad-ink' : 'font-semibold'}>{x.remainingAnnualLeaveDays} gün</span> },
            { header: 'Talep durumları', className: 'min-w-64', cell: (x) => <PermitBar {...x} /> },
          ]} />
        )}
      </Card>
    </>
  )
}
