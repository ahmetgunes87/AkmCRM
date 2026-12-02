import { useQuery } from '@tanstack/react-query'
import { AlertTriangle, ArrowLeft, CheckCircle2, Download, Eye, Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { FileField, FilterSelect, FormActions, SelectField, TextArea, TextField, useApiForm } from '../components/form'
import { Avatar, Badge, Button, Card, Confirm, Empty, ErrorState, IconButton, ListCard, Modal, PageHeader, Spinner, Table, type Column } from '../components/ui'
import { api, download, openFile, toFormData } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, toDateInput } from '../lib/format'
import { nameOf, showError, useAction, useEnums, useList } from '../lib/queries'

interface ListItem {
  userId: number
  fullName: string
  profilePhoto: string | null
  position: string | null
  isActive: boolean
  documentCount: number
  missingCount: number
  expiredCount: number
  expiringCount: number
}
interface PersonnelDocument {
  id: number
  documentType: number
  title: string | null
  fileName: string
  originalName: string
  expirationDate: string | null
  explanation: string | null
  createUserFullName: string
  createdDate: string
  version: string | null
}
interface PersonnelFile {
  userId: number
  fullName: string
  email: string
  position: string | null
  isActive: boolean
  startDateOfWork: string | null
  documents: PersonnelDocument[]
  missingTypes: number[]
}

/** Sunucudaki EnumItem.PersonnelDocumentType.Diger */
const OTHER = 99
/** Sunucudaki PersonnelDocumentTypes.ExpiringDays */
const EXPIRING_DAYS = 30
const resource = 'personnel-files'

function expiry(date: string | null) {
  if (!date) return null
  const today = new Date()
  today.setHours(0, 0, 0, 0)
  const days = Math.round((new Date(date.slice(0, 10) + 'T00:00:00').getTime() - today.getTime()) / 86_400_000)
  if (days < 0) return <Badge tone="bad">Süresi doldu</Badge>
  if (days <= EXPIRING_DAYS) return <Badge tone="warn">{days === 0 ? 'Bugün doluyor' : `${days} gün kaldı`}</Badge>
  return null
}

/** İndirilen dosyaya, sunucuda dönüştürülmüş olabileceği için gerçek uzantı verilir. */
function downloadName(item: PersonnelDocument) {
  const extension = item.fileName.slice(item.fileName.lastIndexOf('.'))
  const base = item.originalName.includes('.') ? item.originalName.slice(0, item.originalName.lastIndexOf('.')) : item.originalName
  return base + extension
}

function DocumentForm({ userId, item, type, onClose }: { userId: number; item?: PersonnelDocument; type?: number; onClose: () => void }) {
  const enums = useEnums()
  const save = useAction((body: FormData) => (item ? api.put(`/personnel-files/documents/${item.id}`, body) : api.post(`/personnel-files/${userId}/documents`, body)), {
    invalidate: [resource], success: item ? 'Belge güncellendi.' : 'Belge eklendi.', onSuccess: onClose, silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm(
    {
      documentType: (item?.documentType ?? type ?? null) as number | null, title: item?.title ?? '', expirationDate: toDateInput(item?.expirationDate),
      explanation: item?.explanation ?? '', file: undefined as FileList | undefined,
    },
    (values) => save.mutateAsync(toFormData({ ...values, version: item?.version ?? undefined })),
  )
  const other = form.watch('documentType') === OTHER
  return (
    <form onSubmit={onSubmit} className="grid gap-4 sm:grid-cols-2" noValidate>
      <SelectField form={form} name="documentType" label="Belge türü" required options={enums.personnelDocumentTypes} className="sm:col-span-2" />
      <TextField form={form} name="title" label={other ? 'Belge adı' : 'Ek ad'} required={other} placeholder={other ? 'Örn. Banka hesap cüzdanı' : 'İsteğe bağlı'}
        rules={{ maxLength: { value: 100, message: 'En fazla 100 karakter olabilir.' } }} />
      <TextField form={form} name="expirationDate" type="date" label="Geçerlilik tarihi" hint="Süreli belgelerde doldurun." />
      <TextArea form={form} name="explanation" label="Açıklama" rows={2} rules={{ maxLength: { value: 500, message: 'En fazla 500 karakter olabilir.' } }} className="sm:col-span-2" />
      <FileField form={form} name="file" label="Dosya" required={!item} accept="image/jpeg,image/png,application/pdf"
        hint={item ? `Yeni dosya seçmezseniz mevcut dosya (${item.originalName}) korunur.` : 'PDF, JPG veya PNG, en fazla 10 MB'} className="sm:col-span-2" />
      <div className="sm:col-span-2"><FormActions submitting={submitting} onCancel={onClose} /></div>
    </form>
  )
}

/** Tek personelin özlük dosyası; hem kendi sayfasında hem kullanıcı ayrıntısındaki sekmede kullanılır. */
export function PersonnelFilePanel({ userId }: { userId: number }) {
  const { can } = useAuth()
  const enums = useEnums()
  const { data, error, isPending, refetch } = useQuery({ queryKey: [resource, 'detail', userId], queryFn: () => api.get<PersonnelFile>(`/personnel-files/${userId}`) })
  const [editing, setEditing] = useState<{ item?: PersonnelDocument; type?: number }>()
  const [deleting, setDeleting] = useState<PersonnelDocument>()
  const remove = useAction((id: number) => api.delete(`/personnel-files/documents/${id}`), { invalidate: [resource], success: 'Belge silindi.', onSuccess: () => setDeleting(undefined) })
  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} onRetry={() => void refetch()} />
  const typeName = (x: PersonnelDocument) => (x.documentType === OTHER && x.title ? x.title : nameOf(enums.personnelDocumentTypes, x.documentType))
  const path = (x: PersonnelDocument) => `personnel/${userId}/${x.fileName}`
  const missing = data.missingTypes.length
  const columns: Column<PersonnelDocument>[] = [
    {
      header: 'Belge', cell: (x) => (
        <div className="min-w-0 wrap-anywhere">
          <span className="font-medium">{typeName(x)}</span>
          {x.title && x.documentType !== OTHER && <span className="text-muted"> · {x.title}</span>}
          {x.explanation && <p className="mt-0.5 text-[13px] text-muted">{x.explanation}</p>}
        </div>
      ),
    },
    { header: 'Geçerlilik', className: 'whitespace-nowrap', cell: (x) => (x.expirationDate ? <span className="flex flex-wrap items-center gap-2 tabular-nums">{fmtDate(x.expirationDate)} {expiry(x.expirationDate)}</span> : <span className="text-muted">Süresiz</span>) },
    { header: 'Ekleyen', className: 'whitespace-nowrap', cell: (x) => <><span>{x.createUserFullName}</span><span className="block text-[13px] text-muted tabular-nums">{fmtDateTime(x.createdDate)}</span></> },
    {
      header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
        <>
          <IconButton label="Görüntüle" onClick={() => openFile(path(x)).catch(showError)}><Eye size={17} /></IconButton>
          <IconButton label="İndir" onClick={() => download(`/files/${path(x)}`, {}, downloadName(x)).catch(showError)}><Download size={17} /></IconButton>
          {can('PersonnelFiles.Update') && <IconButton label="Düzenle" onClick={() => setEditing({ item: x })}><Pencil size={17} /></IconButton>}
          {can('PersonnelFiles.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
        </>
      ),
    },
  ]
  return (
    <div className="space-y-5">
      <Card title="Zorunlu belgeler" action={missing === 0 ? <Badge tone="good"><CheckCircle2 size={14} /> Tamam</Badge> : <Badge tone="warn">{missing} eksik</Badge>}>
        <div className="p-5">
          {missing === 0 ? <p className="text-sm text-muted">Zorunlu belgelerin hepsi dosyada.</p> : (
            <>
              <p className="mb-3 text-sm text-muted">Dosyada bulunmayan zorunlu belgeler{can('PersonnelFiles.Create') && '; eklemek için tıklayın'}:</p>
              <div className="flex flex-wrap gap-2">
                {data.missingTypes.map((type) => can('PersonnelFiles.Create') ? (
                  <button key={type} type="button" onClick={() => setEditing({ type })} className="inline-flex items-center gap-1.5 rounded-lg border border-dashed border-line px-3 py-1.5 text-sm hover:border-brand hover:text-brand">
                    <Plus size={15} /> {nameOf(enums.personnelDocumentTypes, type)}
                  </button>
                ) : <Badge key={type}>{nameOf(enums.personnelDocumentTypes, type)}</Badge>)}
              </div>
            </>
          )}
        </div>
      </Card>
      <Card title={`Belgeler (${data.documents.length})`} action={can('PersonnelFiles.Create') && <Button size="sm" icon={<Plus size={16} />} onClick={() => setEditing({})}>Belge ekle</Button>}>
        {data.documents.length ? <Table rows={data.documents} rowKey={(x) => x.id} columns={columns} /> : <Empty title="Henüz belge eklenmemiş" hint="Kimlik, diploma, sözleşme gibi belgeleri PDF veya görsel olarak ekleyebilirsiniz." />}
      </Card>
      {editing && (
        <Modal title={editing.item ? 'Belgeyi düzenle' : 'Belge ekle'} onClose={() => setEditing(undefined)}>
          <DocumentForm userId={userId} item={editing.item} type={editing.type} onClose={() => setEditing(undefined)} />
        </Modal>
      )}
      {deleting && <Confirm title="Belgeyi sil" message={`${data.fullName} personelinin ${typeName(deleting)} belgesi ve dosyası silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </div>
  )
}

const statuses = [
  { id: 'missing', name: 'Eksik belgesi olanlar' },
  { id: 'expired', name: 'Süresi dolan belgesi olanlar' },
  { id: 'expiring', name: `${EXPIRING_DAYS} gün içinde süresi dolacaklar` },
]
const activity = [{ id: 'true', name: 'Aktif personel' }, { id: 'false', name: 'Pasif personel' }]

export function PersonnelFilesPage() {
  const navigate = useNavigate()
  const list = useList<ListItem>(resource, '/personnel-files', { isActive: 'true' })
  const columns: Column<ListItem>[] = [
    {
      header: 'Personel', cell: (x) => (
        <span className="flex items-center gap-3">
          <Avatar name={x.fullName} photo={x.profilePhoto} />
          <span className="min-w-0">
            <span className="block font-medium">{x.fullName}</span>
            {x.position && <span className="block text-[13px] text-muted">{x.position}</span>}
          </span>
          {!x.isActive && <Badge>Pasif</Badge>}
        </span>
      ),
    },
    { header: 'Belge', align: 'right', cell: (x) => x.documentCount },
    { header: 'Zorunlu belgeler', cell: (x) => (x.missingCount ? <Badge tone="warn">{x.missingCount} eksik</Badge> : <Badge tone="good">Tamam</Badge>) },
    {
      header: 'Geçerlilik', cell: (x) => (
        <span className="flex flex-wrap gap-1.5">
          {x.expiredCount > 0 && <Badge tone="bad"><AlertTriangle size={13} /> {x.expiredCount} süresi doldu</Badge>}
          {x.expiringCount > 0 && <Badge tone="warn">{x.expiringCount} yaklaşıyor</Badge>}
          {!x.expiredCount && !x.expiringCount && <span className="text-muted">-</span>}
        </span>
      ),
    },
  ]
  return (
    <>
      <PageHeader title="Özlük Dosyaları" description="Personelin kimlik, diploma, sözleşme, sağlık raporu gibi belgeleri. Bir personele tıklayarak dosyasını açın." />
      <ListCard list={list} rowKey={(x) => x.userId} onRowClick={(x) => navigate(`/personnel/files/${x.userId}`)} empty="Kayıt bulunamadı" columns={columns}
        toolbar={(
          <>
            <FilterSelect label="Tüm personel" options={activity} value={String(list.filters.isActive ?? '')} onChange={(isActive) => list.setFilters({ isActive })} />
            <FilterSelect label="Tüm durumlar" options={statuses} value={String(list.filters.status ?? '')} onChange={(status) => list.setFilters({ status })} />
          </>
        )} />
    </>
  )
}

export function PersonnelFileDetailPage() {
  const userId = Number(useParams().userId)
  const { data } = useQuery({ queryKey: [resource, 'detail', userId], queryFn: () => api.get<PersonnelFile>(`/personnel-files/${userId}`) })
  return (
    <div className="mx-auto max-w-5xl">
      <Link to="/personnel/files" className="mb-3 inline-flex items-center gap-1.5 text-sm text-muted hover:text-ink"><ArrowLeft size={16} /> Özlük Dosyaları</Link>
      <PageHeader title={data?.fullName ?? 'Özlük dosyası'}
        description={data && [data.position, data.startDateOfWork && `İşe giriş ${fmtDate(data.startDateOfWork)}`, !data.isActive && 'Pasif'].filter(Boolean).join(' · ')} />
      <PersonnelFilePanel userId={userId} />
    </div>
  )
}
