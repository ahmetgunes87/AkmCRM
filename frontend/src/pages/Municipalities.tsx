import { useQuery } from '@tanstack/react-query'
import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useBulkStatus } from '../components/BulkStatus'
import { CheckField, FilterSelect, FormActions, SelectField, TextField, useApiForm } from '../components/form'
import { Badge, Button, Card, Confirm, Empty, ErrorState, IconButton, Modal, PageHeader, SearchInput, Spinner, Table } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { useAction, useAllCities, useTowns } from '../lib/queries'

interface Municipality {
  id: number
  name: string
  cityId: number
  cityName: string
  townId: number
  townName: string
  status: boolean
}

// Yeni ilde belediye tanımlanınca tarama ekranındaki il listesi de değişir.
const invalidate = ['municipalities', 'cities']

function MunicipalityForm({ item, onClose }: { item?: Municipality; onClose: () => void }) {
  const cities = useAllCities()
  const save = useAction((body: object) => (item ? api.put(`/municipalities/${item.id}`, body) : api.post('/municipalities', body)), {
    invalidate, success: item ? 'Belediye güncellendi.' : 'Belediye eklendi.', onSuccess: onClose, silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm(
    { name: item?.name ?? '', cityId: (item?.cityId ?? null) as number | null, townId: (item?.townId ?? null) as number | null, status: item?.status ?? true },
    ({ name, townId, status }) => save.mutateAsync({ name, townId, status }))
  const towns = useTowns(form.watch('cityId') ?? 0)
  return (
    <Modal title={item ? 'Belediyeyi düzenle' : 'Belediye ekle'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <TextField form={form} name="name" label="Belediye adı" required placeholder="Örn. Besni Belediyesi" />
        <div className="grid gap-4 sm:grid-cols-2">
          <SelectField form={form} name="cityId" label="İl" required options={cities} onChange={() => form.setValue('townId', null)} />
          <SelectField form={form} name="townId" label="İlçe" required options={towns} disabled={!towns.length} />
        </div>
        <p className="text-sm text-muted">Tarama verileri seçilen ilçeye göre bu belediyeyle eşleşir.</p>
        <CheckField form={form} name="status" label="Aktif" />
        <FormActions submitting={submitting} onCancel={onClose} />
      </form>
    </Modal>
  )
}

export function MunicipalitiesPage() {
  const { can } = useAuth()
  const { data, error, isPending } = useQuery({ queryKey: ['municipalities', 'all'], queryFn: () => api.get<Municipality[]>('/municipalities') })
  const [editing, setEditing] = useState<Municipality | 'new'>()
  const [deleting, setDeleting] = useState<Municipality>()
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const bulk = useBulkStatus<Municipality>({ path: '/municipalities', invalidate, noun: 'belediye', enabled: can('Municipalities.Update') })
  const clearSelection = bulk.selection?.onChange
  // Arama/filtre değişince seçim temizlenir: görünmeyen kayıtlar yanlışlıkla değişmesin.
  useEffect(() => clearSelection?.([]), [search, status])
  const remove = useAction((id: number) => api.delete(`/municipalities/${id}`), { invalidate, success: 'Belediye silindi.', onSuccess: () => setDeleting(undefined) })
  const term = search.trim().toLocaleLowerCase('tr')
  const rows = (data ?? []).filter((x) => (!status || String(x.status) === status) && `${x.name} ${x.cityName} ${x.townName}`.toLocaleLowerCase('tr').includes(term))
  return (
    <>
      <PageHeader title="Belediyeler" description="Tarama verilerinin filtrelendiği belediyeler." actions={can('Municipalities.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Belediye ekle</Button>} />
      <Card>
        {isPending ? <Spinner /> : error ? <ErrorState error={error} /> : (
          <>
            <div className="flex flex-wrap items-center gap-2 border-b border-line p-3">
              <SearchInput value={search} onChange={setSearch} />
              <FilterSelect label="Tüm durumlar" options={[{ id: 'true', name: 'Aktif' }, { id: 'false', name: 'Pasif' }]} value={status} onChange={setStatus} />
              <span className="ml-auto text-sm text-muted tabular-nums">{rows.length} belediye</span>
            </div>
            {bulk.bar}
            {!rows.length ? <Empty title="Belediye bulunamadı" /> : (
              <Table rows={rows} rowKey={(x) => x.id} onRowClick={can('Municipalities.Update') ? setEditing : undefined} selection={bulk.selection} columns={[
                { header: 'Belediye', cell: (x) => <span className="font-medium">{x.name}</span> },
                { header: 'İl', cell: (x) => x.cityName },
                { header: 'İlçe', cell: (x) => x.townName },
                { header: 'Durum', cell: (x) => (x.status ? <Badge tone="good">Aktif</Badge> : <Badge>Pasif</Badge>) },
                {
                  header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
                    <>
                      {can('Municipalities.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
                      {can('Municipalities.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
                    </>
                  ),
                },
              ]} />
            )}
          </>
        )}
      </Card>
      {editing && <MunicipalityForm item={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {deleting && <Confirm title="Belediyeyi sil" message={`${deleting.name} silinecek. Bu ilçeye ait tarama verileri silinmez; yalnızca belediye filtresinden kalkar.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
