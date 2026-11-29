import { useEffect, useState, type ReactNode } from 'react'
import { PasswordField, TextField, useApiForm } from '../components/form'
import { Button } from '../components/ui'
import { useAuth } from '../lib/auth'

function Frame({ children }: { children: ReactNode }) {
  useEffect(() => void (document.title = 'Giriş · AKM CRM'), [])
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
  const { form, onSubmit, submitting } = useApiForm({ email: '', password: '', code: '' }, async (values) => {
    const done = await login(values.email, values.password, needsCode ? values.code : undefined)
    if (!done) setNeedsCode(true)
  })
  return (
    <Frame>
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
            <Button type="submit" loading={submitting} className="w-full">Giriş yap</Button>
          </>
        )}
      </form>
    </Frame>
  )
}
