import { useQuery } from '@tanstack/react-query'
import { Navigate, Route, Routes } from 'react-router-dom'
import { toast } from 'sonner'
import { FileField, FormActions, PasswordField, TextField, useApiForm } from '../components/form'
import { OtpSettings } from '../components/OtpSettings'
import { SessionsPanel } from '../components/Sessions'
import { Avatar, Card, Details, Empty, ErrorState, PageHeader, Spinner, Tabs } from '../components/ui'
import { api, toFormData, type AuthUser } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtMoney } from '../lib/format'
import { nameOf, useEnums } from '../lib/queries'
import type { UserDetail } from './Users'

export function ChangePasswordForm() {
  const { logout } = useAuth()
  const { form, onSubmit, submitting } = useApiForm({ currentPassword: '', newPassword: '', repeat: '' }, async (values) => {
    await api.put('/account/password', { currentPassword: values.currentPassword, newPassword: values.newPassword })
    toast.success('Parolanız güncellendi. Yeni parolanızla giriş yapın.')
    await logout()
  })
  return (
    <form onSubmit={onSubmit} className="space-y-5" noValidate>
      <PasswordField form={form} name="currentPassword" label="Mevcut parola" required autoComplete="current-password" />
      <PasswordField form={form} name="newPassword" label="Yeni parola" required autoComplete="new-password"
        hint="En az 10 karakter; büyük ve küçük harf, rakam ve özel karakter içermeli." />
      <PasswordField form={form} name="repeat" label="Yeni parola (tekrar)" required autoComplete="new-password"
        rules={{ validate: (value) => value === form.getValues('newPassword') || 'Parolalar eşleşmiyor.' }} />
      <FormActions submitting={submitting} label="Parolayı güncelle" />
    </form>
  )
}

function ProfileForm({ user }: { user: AuthUser }) {
  const { updateUser } = useAuth()
  const { form, onSubmit, submitting } = useApiForm(
    { fullName: user.fullName, email: user.email, currentPassword: '', image: undefined as FileList | undefined },
    async (values) => {
      const result = await api.put<AuthUser>('/account/profile', toFormData(values))
      updateUser({ fullName: result.fullName, email: result.email, profilePhoto: result.profilePhoto })
      form.reset({ fullName: result.fullName, email: result.email, currentPassword: '', image: undefined })
      toast.success('Üyelik bilgileriniz güncellendi.')
    },
  )
  return (
    <form onSubmit={onSubmit} className="space-y-5" noValidate>
      <div className="flex items-center gap-4">
        <Avatar name={user.fullName} photo={user.profilePhoto} size={72} />
        <FileField form={form} name="image" label="Profil fotoğrafı" className="flex-1" />
      </div>
      <TextField form={form} name="fullName" label="Ad soyad" required />
      <TextField form={form} name="email" type="email" label="Email" required />
      <PasswordField form={form} name="currentPassword" label="Mevcut parola" required autoComplete="current-password" hint="Değişikliği onaylamak için gereklidir." />
      <FormActions submitting={submitting} label="Güncelle" />
    </form>
  )
}

function PersonalInformation() {
  const enums = useEnums()
  const { data, isPending, error } = useQuery({ queryKey: ['personal-information'], queryFn: async () => (await api.get<UserDetail | undefined>('/account/personal-information')) ?? null })
  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} />
  if (!data) return <Empty title="Kişisel bilgileriniz henüz girilmemiş" hint="İnsan Kaynakları bilgilerinizi eklediğinde burada görünür." />
  return (
    <Details rows={[
      ['TC Kimlik No', data.identityNumber], ['Telefon', data.phone], ['Doğum tarihi', fmtDate(data.dateOfBirth)], ['Okul', data.school],
      ['Meslek', data.job], ['Pozisyon', data.position], ['Tecrübe', nameOf(enums.experiences, data.experience)], ['Iban', data.iban],
      ['Maaş', fmtMoney(data.salary)], ['İşe giriş', fmtDate(data.startDateOfWork)], ['İşten çıkış', data.endDateOfWork && fmtDate(data.endDateOfWork)],
    ]} />
  )
}

/** Admin'in belirlediği parolayla giren kullanıcı, kendi parolasını belirlemeden uygulamayı kullanamaz. */
export function ForcedPasswordChange() {
  const { user, logout } = useAuth()
  return (
    <div className="flex min-h-dvh items-center justify-center bg-canvas p-4">
      <Card className="w-full max-w-md p-6 sm:p-8">
        <h1 className="text-xl font-semibold tracking-tight">Kendi parolanızı belirleyin</h1>
        <p className="mt-1.5 mb-6 text-sm text-muted">
          Merhaba {user!.fullName}. Parolanız yönetici tarafından belirlendi. Devam etmek için mevcut parolanızı ve kendinize ait yeni bir parola girin.
        </p>
        <ChangePasswordForm />
        <button type="button" className="mt-5 text-sm text-muted hover:text-ink" onClick={() => void logout()}>Çıkış yap</button>
      </Card>
    </div>
  )
}

export function AccountPage() {
  const { user } = useAuth()
  return (
    <div className="mx-auto max-w-3xl">
      <PageHeader title="Hesabım" />
      <Tabs items={[{ to: '/account', label: 'Üyelik bilgilerim' }, { to: '/account/personal', label: 'Kişisel bilgilerim' }, { to: '/account/password', label: 'Parola güncelle' }, { to: '/account/otp', label: 'İki aşamalı doğrulama' }, { to: '/account/sessions', label: 'Oturumlarım' }]} />
      <Card className="p-5 sm:p-6">
        <Routes>
          <Route index element={<ProfileForm user={user!} />} />
          <Route path="personal" element={<PersonalInformation />} />
          <Route path="password" element={<ChangePasswordForm />} />
          <Route path="otp" element={<OtpSettings />} />
          <Route path="sessions" element={<SessionsPanel path="/account/sessions" />} />
          <Route path="*" element={<Navigate to="/account" replace />} />
        </Routes>
      </Card>
    </div>
  )
}
