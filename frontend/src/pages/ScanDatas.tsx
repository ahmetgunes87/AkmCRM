import { useQuery } from '@tanstack/react-query'
import { ArrowLeft, Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { DateRange, FormActions, MultiSelect, SelectField, TextArea, TextField, useApiForm } from '../components/form'
import { ExportButton } from '../components/PersonnelFilters'
import { Button, Card, Confirm, cx, Details, ErrorState, IconButton, ListCard, Modal, PageHeader, Spinner } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, toDateInput } from '../lib/format'
import { nameOf, useAction, useCities, useDistricts, useEnums, useList, useMunicipalities, useTowns, useUserLookup } from '../lib/queries'

interface ScanData {
  id: number
  cityId: number
  townId: number
  districtId: number
  cityName: string
  townName: string
  districtName: string
  street: string
  buildingNumber: string
  buildingName: string
  elevatorCount: number
  maintenanceFirm: string
  managerFullName: string
  tagDate: string | null
  tagColor: number | null
  contact: string | null
  explanation: string | null
  createUserId: number
  userFullName: string
  createdDate: string
  updatedDate: string | null
}

const tagClass: Record<number, string> = { 0: 'bg-line', 1: 'bg-[#e3b02b]', 2: 'bg-[#cf4040]', 3: 'bg-[#2f74c0]', 4: 'bg-[#2f9e54]' }

function Tag({ color }: { color: number | null }) {
  const enums = useEnums()
  return (
    <span className="inline-flex items-center gap-2 whitespace-nowrap">
      <span className={cx('h-4 w-2.5 rounded-sm', tagClass[color ?? 0])} /> {nameOf(enums.tagColors, color ?? 0)}
    </span>
  )
}

export function ScanDatasPage() {
  const { can, user } = useAuth()
  const navigate = useNavigate()
  const enums = useEnums()
  const all = can('AllScanDatas.Read')
  const users = useUserLookup({ scanUsersOnly: true }, all)
  const municipalities = useMunicipalities(all)
  const list = useList<ScanData>('scan-datas', '/scan-datas')
  const [selected, setSelected] = useState<ScanData>()
  const [deleting, setDeleting] = useState<ScanData>()
  const remove = useAction((id: number) => api.delete(`/scan-datas/${id}`), { invalidate: ['scan-datas'], success: 'Tarama verisi silindi.', onSuccess: () => setDeleting(undefined) })
  const { filters, setFilters } = list
  return (
    <>
      <PageHeader title="Tarama Verileri" description={all ? undefined : 'Bugün girdiğiniz kayıtlar listelenir.'}
        actions={can('ScanDatas.Create') && <Button icon={<Plus size={17} />} onClick={() => navigate('/scan-datas/new')}>Veri ekle</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={setSelected} empty={all ? 'Tarama verisi yok' : 'Bugün henüz veri girmediniz'}
        toolbar={all && (
          <>
            <MultiSelect label="Belediye" options={municipalities.map((x) => ({ id: x.townId, name: x.name, muted: !x.status }))} value={(filters.townIds as number[]) ?? []} onChange={(townIds) => setFilters({ townIds })} />
            <MultiSelect label="Personel" options={users.map((x) => ({ id: x.id, name: x.fullName, muted: !x.isActive }))} value={(filters.userIds as number[]) ?? []} onChange={(userIds) => setFilters({ userIds })} />
            <MultiSelect label="Etiket" options={enums.tagColors} value={(filters.tagColors as number[]) ?? []} onChange={(tagColors) => setFilters({ tagColors })} />
            <DateRange start={(filters.startDate as string) ?? ''} end={(filters.endDate as string) ?? ''} onChange={(startDate, endDate) => setFilters({ startDate, endDate })} />
            <ExportButton path="/scan-datas/export" fileName="tarama-verileri.xlsx" list={list} />
          </>
        )}
        columns={[
          { header: 'Bina', cell: (x) => <><span className="block font-medium">{x.buildingName}</span><span className="text-[13px] text-muted">{x.street} No: {x.buildingNumber}</span></> },
          { header: 'Konum', cell: (x) => <><span className="block">{x.townName}, {x.cityName}</span><span className="text-[13px] text-muted">{x.districtName}</span></> },
          { header: 'Asansör', align: 'right', cell: (x) => x.elevatorCount },
          { header: 'Etiket', cell: (x) => <Tag color={x.tagColor} /> },
          { header: 'Bakım firması', cell: (x) => x.maintenanceFirm },
          { header: 'Ekleyen', cell: (x) => <><span className="block">{x.userFullName}</span><span className="text-[13px] text-muted tabular-nums">{fmtDateTime(x.createdDate)}</span></> },
          {
            header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
              <>
                {(can('AllScanDatas.Update') || (x.createUserId === user!.id && can('ScanDatas.Update'))) && <IconButton label="Düzenle" onClick={() => navigate(`/scan-datas/${x.id}`)}><Pencil size={17} /></IconButton>}
                {(can('AllScanDatas.Delete') || (x.createUserId === user!.id && can('ScanDatas.Delete'))) && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
              </>
            ),
          },
        ]} />
      {selected && (
        <Modal title={selected.buildingName} onClose={() => setSelected(undefined)}>
          <Details rows={[
            ['Kayıt no', `#${selected.id}`], ['İl / ilçe', `${selected.cityName} / ${selected.townName}`], ['Mahalle', selected.districtName], ['Adres', `${selected.street} No: ${selected.buildingNumber}`],
            ['Asansör sayısı', selected.elevatorCount], ['Bakım firması', selected.maintenanceFirm], ['Bina yöneticisi', selected.managerFullName], ['İletişim', selected.contact],
            ['Etiket', <Tag key="tag" color={selected.tagColor} />], ['Etiket tarihi', selected.tagDate && fmtDate(selected.tagDate)], ['Açıklama', selected.explanation],
            ['Ekleyen', selected.userFullName], ['Ekleme tarihi', fmtDateTime(selected.createdDate)], ['Güncelleme', fmtDateTime(selected.updatedDate)],
          ]} />
        </Modal>
      )}
      {deleting && <Confirm title="Tarama verisini sil" message={`${deleting.buildingName} kaydı silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

function ScanForm({ item }: { item?: ScanData }) {
  const navigate = useNavigate()
  const enums = useEnums()
  const cities = useCities()
  const save = useAction((body: object) => (item ? api.put(`/scan-datas/${item.id}`, body) : api.post('/scan-datas', body)), {
    invalidate: ['scan-datas'], success: item ? 'Tarama verisi güncellendi.' : 'Tarama verisi eklendi.', silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm(
    {
      cityId: (item?.cityId ?? null) as number | null, townId: (item?.townId ?? null) as number | null, districtId: (item?.districtId ?? null) as number | null,
      street: item?.street ?? '', buildingName: item?.buildingName ?? '', buildingNumber: item?.buildingNumber ?? '', managerFullName: item?.managerFullName ?? '',
      elevatorCount: item?.elevatorCount ?? 1, maintenanceFirm: item?.maintenanceFirm ?? '', tagDate: toDateInput(item?.tagDate), tagColor: (item?.tagColor ?? 0) as number | null,
      contact: item?.contact ?? '', explanation: item?.explanation ?? '',
    },
    async (values) => {
      await save.mutateAsync({ ...values, tagDate: values.tagDate || null })
      if (item) navigate('/scan-datas')
      else {
        // Sahada art arda giriş için konum korunur.
        form.reset({ ...form.formState.defaultValues, cityId: values.cityId, townId: values.townId, districtId: values.districtId, street: values.street } as typeof values)
        window.scrollTo({ top: 0, behavior: 'smooth' })
      }
    },
  )
  const towns = useTowns(form.watch('cityId') ?? 0)
  const districts = useDistricts(form.watch('townId') ?? 0)
  return (
    <form onSubmit={onSubmit} noValidate className="space-y-5">
      <Card title="Konum">
        <div className="grid gap-4 p-5 sm:grid-cols-3">
          <SelectField form={form} name="cityId" label="İl" required options={cities} onChange={() => { form.setValue('townId', null); form.setValue('districtId', null) }} />
          <SelectField form={form} name="townId" label="İlçe" required options={towns} disabled={!towns.length} onChange={() => form.setValue('districtId', null)} />
          <SelectField form={form} name="districtId" label="Mahalle" required options={districts} disabled={!districts.length} />
          <TextField form={form} name="street" label="Cadde / sokak" required className="sm:col-span-3" />
        </div>
      </Card>
      <Card title="Bina">
        <div className="grid gap-4 p-5 sm:grid-cols-2">
          <TextField form={form} name="buildingName" label="Bina adı" required />
          <TextField form={form} name="buildingNumber" label="Bina numarası" required />
          <TextField form={form} name="managerFullName" label="Bina yöneticisi" required />
          <TextField form={form} name="contact" label="İletişim bilgisi" />
        </div>
      </Card>
      <Card title="Asansör">
        <div className="grid gap-4 p-5 sm:grid-cols-2">
          <TextField form={form} name="elevatorCount" type="number" label="Asansör sayısı" required />
          <TextField form={form} name="maintenanceFirm" label="Bakım firması" required />
          <TextField form={form} name="tagDate" type="date" label="Etiket tarihi" />
          <SelectField form={form} name="tagColor" label="Etiket rengi" options={enums.tagColors} />
          <TextArea form={form} name="explanation" label="Açıklama" className="sm:col-span-2" />
        </div>
      </Card>
      <FormActions submitting={submitting} onCancel={() => navigate('/scan-datas')} />
    </form>
  )
}

export function ScanDataFormPage() {
  const { id } = useParams()
  const isNew = id === 'new'
  const { data, error, isPending } = useQuery({ queryKey: ['scan-datas', 'detail', id], queryFn: () => api.get<ScanData>(`/scan-datas/${id}`), enabled: !isNew, gcTime: 0 })
  return (
    <div className="mx-auto max-w-4xl">
      <Link to="/scan-datas" className="mb-3 inline-flex items-center gap-1.5 text-sm text-muted hover:text-ink"><ArrowLeft size={16} /> Tarama verileri</Link>
      <PageHeader title={isNew ? 'Veri ekle' : 'Veriyi düzenle'} />
      {isNew ? <ScanForm /> : isPending ? <Spinner /> : error ? <ErrorState error={error} /> : <ScanForm item={data} />}
    </div>
  )
}
