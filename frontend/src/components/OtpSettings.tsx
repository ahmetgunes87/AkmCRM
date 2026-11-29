import { QRCodeSVG } from 'qrcode.react'
import { useState } from 'react'
import { toast } from 'sonner'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { useAction } from '../lib/queries'
import { FormActions, PasswordField, TextField, useApiForm } from './form'
import { Badge, Button } from './ui'

export function OtpSettings() {
  const { user, updateUser } = useAuth()
  const [setup, setSetup] = useState<{ secret: string; uri: string }>()
  const start = useAction(() => api.post<{ secret: string; uri: string }>('/account/otp/start'), { onSuccess: setSetup })
  const verify = useApiForm({ code: '' }, async (values) => {
    await api.post('/account/otp/verify', { code: values.code.trim() })
    updateUser({ otpEnabled: true })
    setSetup(undefined)
    toast.success('İki aşamalı doğrulama açıldı.')
  })
  const disable = useApiForm({ currentPassword: '' }, async (values) => {
    await api.post('/account/otp/disable', values)
    updateUser({ otpEnabled: false })
    toast.success('İki aşamalı doğrulama kapatıldı.')
  })

  if (user!.otpEnabled)
    return (
      <form onSubmit={disable.onSubmit} className="space-y-5" noValidate>
        <p className="flex items-center gap-3 text-sm"><Badge tone="good">Açık</Badge> Girişte doğrulama uygulamanızdaki kod istenir.</p>
        <PasswordField form={disable.form} name="currentPassword" label="Kapatmak için mevcut parola" required autoComplete="current-password" />
        <FormActions submitting={disable.submitting} label="Doğrulamayı kapat" />
      </form>
    )
  if (!setup)
    return (
      <div className="space-y-4">
        <p className="flex items-center gap-3 text-sm"><Badge>Kapalı</Badge> Parolanız çalınsa bile hesabınızı korur.</p>
        <p className="text-sm text-muted">Telefonunuza Google Authenticator veya Microsoft Authenticator gibi bir doğrulama uygulaması kurmanız gerekir.</p>
        <Button loading={start.isPending} onClick={() => start.mutate()}>Kurulumu başlat</Button>
      </div>
    )
  return (
    <form onSubmit={verify.onSubmit} className="space-y-5" noValidate>
      <p className="text-sm">1. Doğrulama uygulamasıyla kodu okutun.</p>
      <div className="flex flex-wrap items-center gap-5">
        <span className="rounded-xl bg-white p-3"><QRCodeSVG value={setup.uri} size={160} /></span>
        <p className="text-sm text-muted">Okutamıyorsanız bu anahtarı elle girin:<br /><code className="mt-1 block font-semibold tracking-wider break-all text-ink select-all">{setup.secret}</code></p>
      </div>
      <TextField form={verify.form} name="code" label="2. Uygulamadaki 6 haneli kod" required autoComplete="one-time-code" onInput={(x) => x.replace(/\D/g, '').slice(0, 6)} className="max-w-xs" />
      <FormActions submitting={verify.submitting} onCancel={() => setSetup(undefined)} label="Doğrula ve aç" />
    </form>
  )
}
