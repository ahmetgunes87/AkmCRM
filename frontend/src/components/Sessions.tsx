import { useQuery } from '@tanstack/react-query'
import { LogOut, Monitor, Smartphone } from 'lucide-react'
import { useState } from 'react'
import { toast } from 'sonner'
import { api } from '../lib/api'
import { fmtDateTime } from '../lib/format'
import { useAction } from '../lib/queries'
import { Badge, Button, Confirm, Empty, ErrorState, Spinner } from './ui'

interface Session {
  id: string
  device: string
  isMobile: boolean
  ip: string | null
  startedDate: string
  lastActiveDate: string
  isPersistent: boolean
  isCurrent: boolean
}

/**
 * Açık oturumlar ve kapatma. `admin`: Admin'in kullanıcı sayfası (tüm oturumları kapatabilir);
 * değilse kişinin kendi hesabı (bu cihaz dışındakileri kapatabilir).
 */
export function SessionsPanel({ path, admin }: { path: string; admin?: boolean }) {
  const key = ['sessions', path]
  const { data, error, isPending } = useQuery({ queryKey: key, queryFn: () => api.get<Session[]>(path) })
  const [closing, setClosing] = useState<Session | 'all'>()
  const revoke = useAction((target: Session | 'all') => api.delete<number>(target === 'all' ? path : `${path}/${target.id}`), {
    invalidate: ['sessions'],
    onSuccess: (count) => {
      toast.success(count ? `${count} oturum kapatıldı.` : 'Kapatılacak oturum kalmamış.')
      setClosing(undefined)
    },
  })
  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} />
  const others = data.filter((x) => !x.isCurrent)
  const canCloseAll = admin ? data.length > 0 : others.length > 0
  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center gap-3">
        <p className="min-w-0 flex-1 text-sm text-muted">
          {admin
            ? 'Bu kullanıcının açık oturumları. Kapatılan oturum hemen sonlanır; kullanıcı o cihazda yeniden giriş yapmalıdır.'
            : 'Hesabınızın açık olduğu cihazlar. Tanımadığınız bir oturum görürseniz kapatın ve parolanızı değiştirin.'}
        </p>
        {canCloseAll && (
          <Button variant="secondary" size="sm" icon={<LogOut size={15} />} onClick={() => setClosing('all')}>
            {admin ? 'Tüm oturumları kapat' : 'Diğer tüm oturumları kapat'}
          </Button>
        )}
      </div>
      {!data.length ? <Empty title="Açık oturum yok" /> : (
        <ul className="divide-y divide-line rounded-lg border border-line">
          {data.map((x) => (
            <li key={x.id} className="flex flex-wrap items-center gap-3 px-4 py-3">
              <span className="inline-flex size-10 shrink-0 items-center justify-center rounded-lg bg-sunken text-muted">
                {x.isMobile ? <Smartphone size={19} /> : <Monitor size={19} />}
              </span>
              <span className="min-w-0 flex-1">
                <span className="flex flex-wrap items-center gap-2 font-medium">
                  {x.device}
                  {x.isCurrent && <Badge tone="good">Bu cihaz</Badge>}
                  {!x.isPersistent && <Badge>Tarayıcı oturumu</Badge>}
                </span>
                <span className="block text-[13px] text-muted tabular-nums">
                  {x.ip ? `${x.ip} · ` : ''}Giriş: {fmtDateTime(x.startedDate)} · Son etkinlik: {fmtDateTime(x.lastActiveDate)}
                </span>
              </span>
              {!x.isCurrent && <Button variant="ghost" size="sm" onClick={() => setClosing(x)}>Oturumu kapat</Button>}
            </li>
          ))}
        </ul>
      )}
      <p className="text-[13px] text-muted">
        "Beni hatırla" seçilmeden açılan tarayıcı oturumları, tarayıcı kapansa da en geç 12 saat sonra listeden düşer.
      </p>
      {closing && (
        <Confirm
          title={closing === 'all' ? (admin ? 'Tüm oturumları kapat' : 'Diğer tüm oturumları kapat') : 'Oturumu kapat'}
          message={closing === 'all'
            ? (admin ? `Kullanıcının ${data.length} açık oturumu kapatılacak.` : `Bu cihaz dışındaki ${others.length} oturum kapatılacak.`)
            : `${closing.device} oturumu kapatılacak.`}
          confirmLabel={closing === 'all' ? 'Tümünü kapat' : 'Oturumu kapat'} loading={revoke.isPending} onConfirm={() => revoke.mutate(closing)} onClose={() => setClosing(undefined)}
        />
      )}
    </div>
  )
}
