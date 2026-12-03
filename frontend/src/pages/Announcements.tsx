import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { useBulkStatus } from '../components/BulkStatus'
import { CheckField, FileField, FormActions, TextArea, TextField, useApiForm } from '../components/form'
import { AuthImage, Badge, Button, Confirm, Details, IconButton, ListCard, Modal, PageHeader } from '../components/ui'
import { api, toFormData } from '../lib/api'
import { fmtDate, fmtDateTime, today, toDateInput } from '../lib/format'
import { useAuth } from '../lib/auth'
import { useAction, useList } from '../lib/queries'

export interface Announcement {
  id: number
  title: string
  date: string
  explanation: string | null
  image: string | null
  createUserFullName: string
  createdDate: string
  updateUserFullName: string | null
  updatedDate: string | null
  status: boolean
}

function AnnouncementForm({ item, onClose }: { item?: Announcement; onClose: () => void }) {
  const save = useAction((body: FormData) => (item ? api.put(`/announcements/${item.id}`, body) : api.post('/announcements', body)), {
    invalidate: ['announcements'], success: item ? 'Duyuru güncellendi.' : 'Duyuru eklendi.', onSuccess: onClose, silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm(
    { title: item?.title ?? '', date: toDateInput(item?.date) || today(), explanation: item?.explanation ?? '', status: item?.status ?? true, image: undefined as FileList | undefined },
    (values) => save.mutateAsync(toFormData(values)),
  )
  return (
    <Modal title={item ? 'Duyuruyu düzenle' : 'Duyuru ekle'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <TextField form={form} name="title" label="Başlık" required />
        <TextField form={form} name="date" type="date" label="Tarih" required />
        <TextArea form={form} name="explanation" label="Açıklama" rows={5} />
        <FileField form={form} name="image" label="Görsel" hint={item?.image ? 'Yeni dosya seçerseniz mevcut görsel değişir.' : undefined} />
        <CheckField form={form} name="status" label="Yayında" />
        <FormActions submitting={submitting} onCancel={onClose} />
      </form>
    </Modal>
  )
}

export function AnnouncementsPage() {
  const { can } = useAuth()
  const list = useList<Announcement>('announcements', '/announcements')
  const [editing, setEditing] = useState<Announcement | 'new'>()
  const [selected, setSelected] = useState<Announcement>()
  const [deleting, setDeleting] = useState<Announcement>()
  const bulk = useBulkStatus<Announcement>({
    path: '/announcements', invalidate: ['announcements'], noun: 'duyuru', enabled: can('Announcements.Update'),
    active: 'Yayına al', passive: 'Taslağa al', done: ['yayına alındı', 'taslağa alındı'],
  })
  const remove = useAction((id: number) => api.delete(`/announcements/${id}`), { invalidate: ['announcements'], success: 'Duyuru silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Duyurular" actions={can('Announcements.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Duyuru ekle</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty="Henüz duyuru yok" selection={bulk.selection} bar={bulk.bar} columns={[
        { header: 'Başlık', cell: (x) => <span className="font-medium">{x.title}</span> },
        { header: 'Tarih', cell: (x) => fmtDate(x.date), className: 'tabular-nums' },
        { header: 'Ekleyen', cell: (x) => x.createUserFullName },
        { header: 'Durum', cell: (x) => (x.status ? <Badge tone="good">Yayında</Badge> : <Badge>Taslak</Badge>) },
        {
          header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
            <>
              {can('Announcements.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
              {can('Announcements.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
            </>
          ),
        },
      ]} />
      {editing && <AnnouncementForm item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {selected && (
        <Modal title={selected.title} wide onClose={() => setSelected(undefined)}>
          {selected.image && <AuthImage path={`announcements/${selected.image}`} alt="" className="mb-4 max-h-96 min-h-32 w-full rounded-lg object-contain" />}
          <Details rows={[
            ['Tarih', fmtDate(selected.date)], ['Açıklama', selected.explanation], ['Ekleyen', `${selected.createUserFullName}, ${fmtDateTime(selected.createdDate)}`],
            ['Güncelleyen', selected.updateUserFullName && `${selected.updateUserFullName}, ${fmtDateTime(selected.updatedDate)}`],
          ]} />
        </Modal>
      )}
      {deleting && <Confirm title="Duyuruyu sil" message={`"${deleting.title}" duyurusu silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
