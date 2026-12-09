import { MailCheck, TriangleAlert } from 'lucide-react'
import { useEffect, useState, type ReactNode } from 'react'
import { useNavigate } from 'react-router-dom'
import { toast } from 'sonner'
import { CheckField, PasswordField, TextField, useApiForm } from '../components/form'
import { Button, Spinner } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'

function Frame({ title, children }: { title: string; children: ReactNode }) {
  useEffect(() => void (document.title = `${title} · AKM CRM`), [title])
  return (
    <div className="grid min-h-dvh lg:grid-cols-[minmax(26rem,5fr)_7fr]">
      <div className="flex flex-col justify-center bg-surface px-6 py-10 sm:px-14">
        <div className="mx-auto w-full max-w-sm">{children}</div>
      </div>
      <div className="relative hidden overflow-hidden bg-rail lg:block">
        <Shaft />
        <div className="absolute bottom-0 left-0 max-w-96 p-12 text-white">
          <img src="/logo.png" alt="" className="mb-6 size-12" />
          <p className="text-3xl leading-snug font-semibold tracking-tight">Saha taramasından personel süreçlerine, tüm iş tek ekranda.</p>
        </div>
      </div>
    </div>
  )
}

/** Asansör kuyusu ve muayene etiketi renkleri (yeşil, mavi, sarı, kırmızı). */
function Shaft() {
  const cabins = [
    { x: 420, y: 110, color: '#2f9e54' },
    { x: 540, y: 300, color: '#2f74c0' },
    { x: 660, y: 190, color: '#e3b02b' },
    { x: 780, y: 420, color: '#cf4040' },
  ]
  return (
    <svg aria-hidden viewBox="0 0 900 900" preserveAspectRatio="xMidYMid slice" className="absolute inset-0 size-full">
      {Array.from({ length: 11 }, (_, i) => <line key={i} x1="380" x2="900" y1={i * 90 + 20} y2={i * 90 + 20} stroke="#1d4049" />)}
      {cabins.map(({ x, y, color }) => (
        <g key={x}>
          <rect x={x - 40} y="-10" width="96" height="920" fill="none" stroke="#1d4049" strokeWidth="2" />
          <line x1={x + 8} x2={x + 8} y1="-10" y2={y} stroke="#4a6f78" strokeWidth="2" />
          <rect x={x - 28} y={y} width="72" height="96" rx="4" fill="#173d46" stroke="#4a6f78" strokeWidth="2" />
          <line x1={x + 8} x2={x + 8} y1={y + 8} y2={y + 88} stroke="#4a6f78" />
          <rect x={x - 8} y={y - 22} width="32" height="14" rx="3" fill={color} />
        </g>
      ))}
    </svg>
  )
}

export function LoginPage() {
  const { login } = useAuth()
  const [needsCode, setNeedsCode] = useState(false)
  const [forgot, setForgot] = useState(false)
  const { form, onSubmit, submitting } = useApiForm({ email: '', password: '', code: '', rememberMe: false }, async (values) => {
    const done = await login(values.email, values.password, values.rememberMe, needsCode ? values.code : undefined)
    if (!done) setNeedsCode(true)
  })
  if (forgot) return <ForgotPassword email={form.getValues('email')} onBack={() => setForgot(false)} />
  return (
    <Frame title="Giriş">
      <h1 className="text-3xl font-semibold tracking-tight">Giriş yap</h1>
      <p className="mt-2 text-sm text-muted">AKM Teknik Muayene çalışan portalı</p>
      <form onSubmit={onSubmit} className="mt-8 space-y-5" noValidate>
        {needsCode ? (
          <>
            <TextField form={form} name="code" label="Doğrulama kodu" required autoComplete="one-time-code" hint="Doğrulama uygulamanızdaki 6 haneli kod" onInput={(x) => x.replace(/\D/g, '').slice(0, 6)} />
            <Button type="submit" loading={submitting} className="w-full">Doğrula</Button>
            <Button variant="ghost" className="w-full" onClick={() => { setNeedsCode(false); form.reset() }}>Geri dön</Button>
          </>
        ) : (
          <>
            <TextField form={form} name="email" type="email" label="Email" required autoComplete="username" />
            <PasswordField form={form} name="password" label="Parola" required autoComplete="current-password" />
            <div className="flex flex-wrap items-center justify-between gap-3">
              <CheckField form={form} name="rememberMe" label="Beni hatırla" />
              <button type="button" onClick={() => setForgot(true)} className="text-sm font-medium text-brand hover:underline">Şifremi unuttum</button>
            </div>
            <Button type="submit" loading={submitting} className="w-full">Giriş yap</Button>
          </>
        )}
      </form>
    </Frame>
  )
}

function ForgotPassword({ email, onBack }: { email: string; onBack: () => void }) {
  const [sentTo, setSentTo] = useState<string>()
  const { form, onSubmit, submitting } = useApiForm({ email }, async (values) => {
    await api.post('/auth/forgot-password', values)
    setSentTo(values.email)
  })
  if (sentTo)
    return (
      <Frame title="Şifremi unuttum">
        <MailCheck size={32} className="mb-4 text-brand" strokeWidth={1.5} />
        <h1 className="text-2xl font-semibold tracking-tight">E-postanızı kontrol edin</h1>
        <p className="mt-2 mb-6 text-sm text-muted">
          <span className="font-medium text-ink">{sentTo}</span> adresine kayıtlı bir hesap varsa parola belirleme bağlantısı gönderildi. Bağlantı 30 dakika geçerlidir. Gelmediyse istenmeyen klasörüne bakın.
        </p>
        <Button variant="secondary" className="w-full" onClick={onBack}>Girişe dön</Button>
      </Frame>
    )
  return (
    <Frame title="Şifremi unuttum">
      <h1 className="text-2xl font-semibold tracking-tight">Şifremi unuttum</h1>
      <p className="mt-2 text-sm text-muted">Email adresinizi yazın, yeni parola belirleme bağlantısını gönderelim.</p>
      <form onSubmit={onSubmit} className="mt-8 space-y-5" noValidate>
        <TextField form={form} name="email" type="email" label="Email" required autoComplete="username" />
        <Button type="submit" loading={submitting} className="w-full">Bağlantı gönder</Button>
        <Button variant="ghost" className="w-full" onClick={onBack}>Girişe dön</Button>
      </form>
    </Frame>
  )
}

/** E-postadaki bağlantının açtığı ekran: /reset-password#token=... */
export function ResetPasswordPage() {
  const navigate = useNavigate()
  const { logout } = useAuth()
  const [token] = useState(() => new URLSearchParams(location.hash.slice(1)).get('token') ?? '')
  const [valid, setValid] = useState<boolean>()
  useEffect(() => {
    // Jeton adres çubuğunda ve geçmişte kalmasın.
    history.replaceState(history.state, '', location.pathname)
    if (!token) setValid(false)
    else api.post<boolean>('/auth/reset-password/validate', { token }).then(setValid, () => setValid(false))
  }, [token])
  const { form, onSubmit, submitting } = useApiForm({ newPassword: '', repeat: '' }, async (values) => {
    await api.post('/auth/reset-password', { token, newPassword: values.newPassword })
    await logout()
    toast.success('Parolanız güncellendi. Yeni parolanızla giriş yapın.')
    navigate('/', { replace: true })
  })
  if (valid === undefined) return <Frame title="Yeni parola"><Spinner /></Frame>
  if (!valid)
    return (
      <Frame title="Yeni parola">
        <TriangleAlert size={32} className="mb-4 text-bad" strokeWidth={1.5} />
        <h1 className="text-2xl font-semibold tracking-tight">Bağlantı geçersiz</h1>
        <p className="mt-2 mb-6 text-sm text-muted">Bağlantının süresi dolmuş veya daha önce kullanılmış. Giriş ekranındaki "Şifremi unuttum" seçeneğiyle yeni bir bağlantı isteyin.</p>
        <Button className="w-full" onClick={() => navigate('/', { replace: true })}>Girişe dön</Button>
      </Frame>
    )
  return (
    <Frame title="Yeni parola">
      <h1 className="text-2xl font-semibold tracking-tight">Yeni parola belirleyin</h1>
      <p className="mt-2 text-sm text-muted">Kaydettiğinizde diğer cihazlardaki oturumlarınız kapatılır.</p>
      <form onSubmit={onSubmit} className="mt-8 space-y-5" noValidate>
        <PasswordField form={form} name="newPassword" label="Yeni parola" required autoComplete="new-password" hint="En az 10 karakter; büyük ve küçük harf, rakam ve özel karakter içermeli." />
        <PasswordField form={form} name="repeat" label="Yeni parola (tekrar)" required autoComplete="new-password" rules={{ validate: (value) => value === form.getValues('newPassword') || 'Parolalar eşleşmiyor.' }} />
        <Button type="submit" loading={submitting} className="w-full">Parolayı kaydet</Button>
      </form>
    </Frame>
  )
}
