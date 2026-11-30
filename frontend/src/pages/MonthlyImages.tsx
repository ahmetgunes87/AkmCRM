import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { FileField, FormActions, SelectField, useApiForm, type Option } from '../components/form'
import { AuthImage, Button, Confirm, Details, IconButton, ListCard, Modal, PageHeader, type Column } from '../components/ui'
import { api, toFormData } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDateTime, months, yearsFrom } from '../lib/format'
import { nameOf, useAction, useEnums, useList, useUserLookup } from '../lib/queries'

interface Item {
  id: number
  year: number
  month: number
  image: string
  createUserFullName: string
  createdDate: string
}
interface Employee extends Item {
  userId: number
  userFullName: string
}
interface Collection extends Item {
  dataType: number
}

interface Config<T extends Item> {
  title: string
  addLabel: string
  empty: string
  resource: string
  module: 'EmployeesOfTheMonth' | 'CollectionDatas'
  folder: string
  field: 'userId' | 'dataType'
  fieldLabel: string
  options: Option[]
  valueOf: (item: T) => Option
  nameOf: (item: T) => string
}

function ItemForm<T extends Item>({ config, item, onClose }: { config: Config<T>; item?: T; onClose: () => void }) {
  const current = item && config.valueOf(item)
  // Kayıttaki personel pasif olsa da seçili kalabilsin.
  const options = current && !config.options.some((x) => x.id === current.id) ? [current, ...config.options] : config.options
  const last = new Date()
  last.setDate(1)
  last.setMonth(last.getMonth() - 1)
  const save = useAction((body: FormData) => (item ? api.put(`/${config.resource}/${item.id}`, body) : api.post(`/${config.resource}`, body)), { invalidate: [config.resource], success: item ? 'Kayıt güncellendi.' : 'Kayıt eklendi.', onSuccess: onClose, silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    {
      userId: null as number | null, dataType: null as number | null, ...(current && { [config.field]: current.id }),
      year: (item?.year ?? last.getFullYear()) as number | null, month: (item?.month ?? last.getMonth() + 1) as number | null,
      image: undefined as FileList | undefined },
    (values) => save.mutateAsync(toFormData(values)),
  )
  return (
    <Modal title={item ? 'Kaydı düzenle' : config.addLabel} onClose={onClose}>
      <form onSubmit={onSubmit} className="grid gap-4 sm:grid-cols-2" noValidate>
        <SelectField form={form} name={config.field} label={config.fieldLabel} required options={options} className="sm:col-span-2" />
        <SelectField form={form} name="year" label="Yıl" required options={yearsFrom(2021).map((x) => ({ id: x, name: String(x) }))} />
        <SelectField form={form} name="month" label="Ay" required options={months.map((name, i) => ({ id: i + 1, name }))} />
        <FileField form={form} name="image" label="Görsel" required={!item} hint={item ? 'Yeni dosya seçmezseniz mevcut görsel korunur.' : undefined} className="sm:col-span-2" />
        <div className="sm:col-span-2"><FormActions submitting={submitting} onCancel={onClose} /></div>
      </form>
    </Modal>
  )
}

/** Ay bazında görsel içeren listeler (ayın elemanı ve tahsilat verisi). */
function MonthlyPage<T extends Item>({ config }: { config: Config<T> }) {
  const { can } = useAuth()
  const list = useList<T>(config.resource, `/${config.resource}`)
  const [editing, setEditing] = useState<T | 'new'>()
  const [selected, setSelected] = useState<T>()
  const [deleting, setDeleting] = useState<T>()
  const remove = useAction((id: number) => api.delete(`/${config.resource}/${id}`), { invalidate: [config.resource], success: 'Kayıt silindi.', onSuccess: () => setDeleting(undefined) })
  const columns: Column<T>[] = [
    { header: 'Görsel', cell: (x) => <AuthImage path={`${config.folder}/${x.image}`} alt="" className="h-12 w-16 rounded-md object-cover" fallback={<span className="block h-12 w-16 rounded-md bg-sunken" />} />, className: 'w-28' },
    { header: config.fieldLabel, cell: (x) => <span className="font-medium">{config.nameOf(x)}</span> },
    { header: 'Dönem', cell: (x) => `${months[x.month - 1]} ${x.year}` },
    { header: 'Ekleyen', cell: (x) => x.createUserFullName },
    {
      header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
        <>
          {can(`${config.module}.Update`) && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
          {can(`${config.module}.Delete`) && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
        </>
      ),
    },
  ]
  return (
    <>
      <PageHeader title={config.title} actions={can(`${config.module}.Create`) && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>{config.addLabel}</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} searchable={config.field === 'userId'} empty={config.empty} columns={columns} />
      {editing && <ItemForm config={config} item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {selected && (
        <Modal title={config.nameOf(selected)} wide onClose={() => setSelected(undefined)}>
          <AuthImage path={`${config.folder}/${selected.image}`} alt={config.nameOf(selected)} className="mb-4 max-h-[60dvh] min-h-32 w-full rounded-lg object-contain" />
          <Details rows={[['Dönem', `${months[selected.month - 1]} ${selected.year}`], ['Ekleyen', selected.createUserFullName], ['Ekleme tarihi', fmtDateTime(selected.createdDate)]]} />
        </Modal>
      )}
      {deleting && <Confirm title="Kaydı sil" message={`${months[deleting.month - 1]} ${deleting.year} dönemine ait ${config.nameOf(deleting)} kaydı silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

export function EmployeesPage() {
  const users = useUserLookup({ activeOnly: true })
  return (
    <MonthlyPage<Employee> config={{
      title: 'Ayın Elemanları', addLabel: 'Ayın elemanı ekle', empty: 'Henüz kayıt yok', resource: 'employees-of-the-month', module: 'EmployeesOfTheMonth', folder: 'employes', field: 'userId', fieldLabel: 'Personel',
      options: users.map((x) => ({ id: x.id, name: x.fullName })), nameOf: (x) => x.userFullName, valueOf: (x) => ({ id: x.userId, name: x.userFullName }),
    }} />
  )
}

export function CollectionsPage() {
  const enums = useEnums()
  return (
    <MonthlyPage<Collection> config={{
      title: 'Tahsilat Verileri', addLabel: 'Tahsilat verisi ekle', empty: 'Henüz kayıt yok', resource: 'collection-datas', module: 'CollectionDatas', folder: 'datas', field: 'dataType', fieldLabel: 'Veri tipi',
      options: enums.dataTypes, nameOf: (x) => nameOf(enums.dataTypes, x.dataType), valueOf: (x) => ({ id: x.dataType, name: nameOf(enums.dataTypes, x.dataType) }),
    }} />
  )
}
