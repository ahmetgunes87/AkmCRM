import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { ArrowLeft, Plus, Trash2 } from 'lucide-react'
import { Link, Navigate, Route, Routes, useLocation, useNavigate, useParams } from 'react-router-dom'
import { CheckField, FilterSelect, FormActions, PasswordField, SelectField, TextField, useApiForm } from '../components/form'
import { Avatar, Badge, Button, Card, Confirm, cx, ErrorState, IconButton, ListCard, PageHeader, Spinner, Tabs } from '../components/ui'
import { UserPermissionsPanel } from '../components/UserPermissions'
import { SessionsPanel } from '../components/Sessions'
import { useBulkStatus } from '../components/BulkStatus'
import { PersonnelFilePanel } from './PersonnelFiles'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, toDateInput } from '../lib/format'
import { useAction, useDepartments, useEnums, useList } from '../lib/queries'

interface UserRow {
  id: number
  fullName: string
  email: string
  profilePhoto: string | null
  isActive: boolean
  phone: string | null
  position: string | null
  startDateOfWork: string | null
  roles: string[]
}
interface User {
  id: number
  fullName: string
  email: string
  isActive: boolean
  mustChangePassword: boolean
  lockoutEndDate: string | null
}
export interface UserDetail {
  identityNumber: string
  school: string
  job: string
  position: string
  experience: number
  phone: string
  iban: string
  salary: number
  dateOfBirth: string
  startDateOfWork: string
  endDateOfWork: string | null
}

export function UsersPage() {
  const { can, user: auth } = useAuth()
  const [deleting, setDeleting] = useState<UserRow>()
  const remove = useAction((id: number) => api.delete(`/users/${id}`), { invalidate: ['users', 'user-lookup', 'permissions'], success: 'Kullanıcı silindi.', onSuccess: () => setDeleting(undefined) })
  const navigate = useNavigate()
  const roles = useDepartments()
  const list = useList<UserRow>('users', '/users', { isActive: 'true' })
  const bulk = useBulkStatus<UserRow>({
    path: '/users', invalidate: ['users', 'user-lookup', 'permissions'], noun: 'kullanıcı', enabled: can('Users.Update'),
    canSelect: (x) => x.id !== auth!.id && (auth!.isAdmin || !x.roles.includes('Admin')),
    confirmPassive: (count) => `Seçilen ${count} hesap pasif yapılacak ve açık oturumları kapatılacak. Pasif hesaplar giriş yapamaz.`,
  })
  return (
    <>
      <PageHeader title="Kullanıcılar" actions={can('Users.Create') && <Button icon={<Plus size={17} />} onClick={() => navigate('/users/new')}>Kullanıcı ekle</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={(x) => navigate(`/users/${x.id}`)} empty="Kullanıcı yok" selection={bulk.selection} bar={bulk.bar}
        toolbar={
          <>
            <FilterSelect label="Tüm roller" options={roles} value={String(list.filters.roleId ?? '')} onChange={(roleId) => list.setFilters({ roleId })} />
            <FilterSelect label="Tüm hesaplar" options={[{ id: 'true', name: 'Aktif' }, { id: 'false', name: 'Pasif' }]} value={String(list.filters.isActive ?? '')} onChange={(isActive) => list.setFilters({ isActive })} />
          </>
        }
        columns={[
          { header: 'Kullanıcı', cell: (x) => <span className="flex items-center gap-3"><Avatar name={x.fullName} photo={x.profilePhoto} /><span><span className="block font-medium">{x.fullName}</span><span className="text-[13px] text-muted">{x.email}</span></span></span> },
          { header: 'Pozisyon', cell: (x) => x.position ?? '-' },
          { header: 'Telefon', cell: (x) => x.phone ?? '-', className: 'whitespace-nowrap tabular-nums' },
          { header: 'İşe giriş', cell: (x) => fmtDate(x.startDateOfWork), className: 'tabular-nums' },
          { header: 'Roller', cell: (x) => <span className="flex flex-wrap gap-1">{x.roles.length ? x.roles.map((role) => <Badge key={role} tone="brand">{role}</Badge>) : <Badge tone="warn">Rol yok</Badge>}</span> },
          { header: 'Durum', cell: (x) => (x.isActive ? <Badge tone="good">Aktif</Badge> : <Badge>Pasif</Badge>) },
          { header: '', align: 'right', cell: (x) => can('Users.Delete') && x.id !== auth!.id && (auth!.isAdmin || !x.roles.includes('Admin')) && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> },
        ]} />
      {deleting && <Confirm title="Kullanıcıyı sil" message={`${deleting.fullName} hesabı silinecek ve oturumları kapatılacak. Geçmiş kayıtlarda adı görünmeye devam eder.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

/** Kilitli hesap ve parola değiştirme zorunluluğu uyarıları. */
function AccountAlerts({ user }: { user: User }) {
  const { can } = useAuth()
  const unlock = useAction(() => api.post(`/users/${user.id}/unlock`), { invalidate: ['users'], success: 'Hesap kilidi kaldırıldı.' })
  if (!user.lockoutEndDate && !user.mustChangePassword) return null
  return (
    <div className="space-y-2">
      {user.lockoutEndDate && (
        <div className="flex flex-wrap items-center gap-3 rounded-lg border border-line bg-warn-soft px-4 py-3 text-sm">
          <span className="min-w-0 flex-1">Hatalı giriş denemeleri nedeniyle hesap <b className="tabular-nums">{fmtDateTime(user.lockoutEndDate)}</b>'e kadar kilitli.</span>
          {can('Users.Update') && <Button size="sm" variant="secondary" loading={unlock.isPending} onClick={() => unlock.mutate()}>Kilidi kaldır</Button>}
        </div>
      )}
      {user.mustChangePassword && (
        <p className="rounded-lg border border-line bg-sunken px-4 py-3 text-sm text-muted">Kullanıcı ilk girişinde kendi parolasını belirleyecek.</p>
      )}
    </div>
  )
}

function AccountForm({ user }: { user?: User }) {
  const { can, user: current } = useAuth()
  const auth = current!
  const navigate = useNavigate()
  const save = useAction((body: object) => (user ? api.put(`/users/${user.id}`, body) : api.post<number>('/users', body)), {
    invalidate: ['users', 'user-lookup'], success: user ? 'Kullanıcı güncellendi.' : 'Kullanıcı eklendi. Giriş yapabilmesi için Admin rol ve yetkilerini belirlemelidir.',
    onSuccess: (id) => !user && navigate(`/users/${id as number}${auth.isAdmin ? '/permissions' : ''}`, { replace: true }), silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm({ fullName: user?.fullName ?? '', email: user?.email ?? '', password: '', isActive: user?.isActive ?? true }, async (values) => {
    await save.mutateAsync({ ...values, password: values.password || null })
    form.setValue('password', '')
  })
  return (
    <form onSubmit={onSubmit} className="space-y-4" noValidate>
      {user && <AccountAlerts user={user} />}
      <TextField form={form} name="fullName" label="Ad soyad" required />
      <TextField form={form} name="email" type="email" label="Email" required autoComplete="off" />
      <PasswordField form={form} name="password" label={user ? 'Yeni parola' : 'Parola'} required={!user} autoComplete="new-password"
        hint={user ? 'Değiştirmek istemiyorsanız boş bırakın. Belirlediğiniz parolayı kullanıcı ilk girişinde değiştirmek zorunda kalır.'
          : 'En az 10 karakter; büyük ve küçük harf, rakam ve özel karakter içermeli. Kullanıcı ilk girişinde kendi parolasını belirlemek zorunda kalır.'} />
      <CheckField form={form} name="isActive" label="Hesap aktif" />
      {can(user ? 'Users.Update' : 'Users.Create') && <FormActions submitting={submitting} />}
    </form>
  )
}

const digits = (value: string, max: number) => value.replace(/\D/g, '').slice(0, max)
const phoneMask = (value: string) => digits(value, 11).replace(/^(\d{4})(\d{0,3})(\d{0,4}).*/, (_, a, b, c) => [a, b, c].filter(Boolean).join(' '))
const ibanMask = (value: string) => {
  const raw = digits(value, 24)
  return raw ? `TR${raw}`.replace(/(.{4})(?=.)/g, '$1 ') : ''
}

function DetailForm({ userId, detail }: { userId: number; detail: UserDetail | null }) {
  const { can } = useAuth()
  const enums = useEnums()
  const save = useAction((body: object) => api.put(`/users/${userId}/detail`, body), { invalidate: ['users', 'permits'], success: 'Kişisel bilgiler kaydedildi.', silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    {
      identityNumber: detail?.identityNumber ?? '', school: detail?.school ?? '', job: detail?.job ?? '', position: detail?.position ?? '', experience: (detail?.experience ?? null) as number | null,
      phone: detail?.phone ?? '', iban: detail?.iban ?? '', salary: (detail?.salary ?? '') as number | '', dateOfBirth: toDateInput(detail?.dateOfBirth),
      startDateOfWork: toDateInput(detail?.startDateOfWork), endDateOfWork: toDateInput(detail?.endDateOfWork),
    },
    (values) => save.mutateAsync({ ...values, endDateOfWork: values.endDateOfWork || null }),
  )
  return (
    <form onSubmit={onSubmit} className="grid gap-4 sm:grid-cols-2" noValidate>
      <TextField form={form} name="identityNumber" label="TC Kimlik No" required onInput={(x) => digits(x, 11)} />
      <TextField form={form} name="dateOfBirth" type="date" label="Doğum tarihi" required />
      <TextField form={form} name="phone" label="Telefon" required placeholder="0599 999 9999" onInput={phoneMask} />
      <TextField form={form} name="school" label="Son mezun olunan okul" required />
      <TextField form={form} name="job" label="Meslek" required />
      <TextField form={form} name="position" label="Pozisyon" required />
      <SelectField form={form} name="experience" label="Tecrübe" required options={enums.experiences} />
      <TextField form={form} name="salary" type="number" step="0.01" label="Maaş (TL)" required />
      <TextField form={form} name="iban" label="Iban" required placeholder="TR00 0000 0000 0000 0000 0000 00" onInput={ibanMask} className="sm:col-span-2" />
      <TextField form={form} name="startDateOfWork" type="date" label="İşe giriş tarihi" required />
      <TextField form={form} name="endDateOfWork" type="date" label="İşten çıkış tarihi" />
      {can('UserDetails.Update') && <div className="sm:col-span-2"><FormActions submitting={submitting} /></div>}
    </form>
  )
}

function Load<T>({ queryKey, path, children }: { queryKey: (string | number)[]; path: string; children: (data: T | null) => React.ReactNode }) {
  const { data, error, isPending } = useQuery({ queryKey, queryFn: async () => (await api.get<T | undefined>(path)) ?? null, gcTime: 0 })
  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} />
  return children(data)
}

export function UserEditPage() {
  const { id } = useParams()
  const { can, user: auth } = useAuth()
  const isNew = id === 'new'
  const { pathname } = useLocation()
  const permissions = pathname.endsWith('/permissions')
  const files = pathname.endsWith('/files') && can('PersonnelFiles.Read')
  const sessions = pathname.endsWith('/sessions') && auth!.isAdmin
  const { data: user, error, isPending } = useQuery({ queryKey: ['users', 'detail', id], queryFn: () => api.get<User>(`/users/${id}`), enabled: !isNew })
  if (!isNew && isPending) return <Spinner />
  if (error) return <ErrorState error={error} />
  const base = `/users/${id}`
  return (
    <div className={cx('mx-auto', permissions || files ? 'max-w-5xl' : 'max-w-3xl')}>
      <Link to="/users" className="mb-3 inline-flex items-center gap-1.5 text-sm text-muted hover:text-ink"><ArrowLeft size={16} /> Kullanıcılar</Link>
      <PageHeader title={isNew ? 'Kullanıcı ekle' : user!.fullName} description={user?.email} />
      {!isNew && <Tabs items={[{ to: base, label: 'Hesap' }, ...(can('UserDetails.Read') ? [{ to: `${base}/personal`, label: 'Kişisel bilgiler' }] : []), ...(can('PersonnelFiles.Read') ? [{ to: `${base}/files`, label: 'Özlük dosyası' }] : []), ...(auth!.isAdmin ? [{ to: `${base}/permissions`, label: 'Yetkiler' }, { to: `${base}/sessions`, label: 'Oturumlar' }] : [])]} />}
      {permissions && auth!.isAdmin ? <UserPermissionsPanel key={id} userId={Number(id)} /> : files && !isNew ? <PersonnelFilePanel key={id} userId={Number(id)} /> : (
        <Card className="p-5 sm:p-6">
          {isNew ? <AccountForm /> : (
            <Routes>
              <Route index element={<AccountForm key={id} user={user} />} />
              {sessions && <Route path="sessions" element={<SessionsPanel key={id} path={`/users/${id}/sessions`} admin />} />}
              <Route path="personal" element={<Load<UserDetail> queryKey={['users', 'personal', id!]} path={`${base}/detail`}>{(x) => <DetailForm userId={Number(id)} detail={x} />}</Load>} />
              <Route path="*" element={<Navigate to={base} replace />} />
            </Routes>
          )}
        </Card>
      )}
    </div>
  )
}
