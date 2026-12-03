import { useQuery } from '@tanstack/react-query'
import { Cake, PartyPopper } from 'lucide-react'
import { useState } from 'react'
import { Link } from 'react-router-dom'
import { AuthImage, Badge, Card, Details, Empty, ErrorState, Modal, PageHeader, Spinner, Table } from '../components/ui'
import { PermitBar } from '../components/PermitBar'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, fmtNumber, months } from '../lib/format'
import { nameOf, useEnums } from '../lib/queries'
import type { Announcement } from './Announcements'
import { LatestPollCard } from './Polls'
import type { PermitSummary } from './Permits'

interface Dashboard {
  totals: { scanDataCount: number; elevatorCount: number; activeUserCount: number } | null
  periodYear: number
  periodMonth: number
  employees: { id: number; fullName: string; image: string }[]
  cityDataImage: string | null
  cashDataImage: string | null
  announcements: Announcement[]
  permits: { id: number; fullName: string; permitType: number; startDate: string; endDate: string; isOnLeave: boolean }[]
  specialDays: { fullName: string; kind: 'birthday' | 'anniversary'; day: number; month: number; years: number | null }[]
}

function ZoomImage({ path, alt }: { path: string; alt: string }) {
  const [open, setOpen] = useState(false)
  return (
    <>
      <button type="button" onClick={() => setOpen(true)} className="block w-full overflow-hidden rounded-lg" aria-label={`${alt} görselini büyüt`}>
        <AuthImage path={path} alt={alt} className="h-56 w-full object-cover" />
      </button>
      {open && <Modal title={alt} wide onClose={() => setOpen(false)}><AuthImage path={path} alt={alt} className="mx-auto max-h-[75dvh] min-h-40 max-w-full object-contain" /></Modal>}
    </>
  )
}

export function DashboardPage() {
  const { user, can } = useAuth()
  const showPermits = can('MyPermits.Read')
  const enums = useEnums()
  const { data, isPending, error, refetch } = useQuery({ queryKey: ['dashboard'], queryFn: () => api.get<Dashboard>('/dashboard') })
  const summary = useQuery({ queryKey: ['permits', 'summary'], queryFn: () => api.get<PermitSummary>('/permits/summary'), enabled: showPermits })
  const [announcement, setAnnouncement] = useState<Announcement>()

  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} onRetry={() => void refetch()} />
  const period = `${months[data.periodMonth - 1]} ${data.periodYear}`

  return (
    <>
      <PageHeader title={`Merhaba, ${user!.fullName.split(' ')[0]}`} description={new Intl.DateTimeFormat('tr-TR', { dateStyle: 'full' }).format(new Date())} />

      {data.totals && (
        <dl className="mb-5 grid divide-line rounded-xl border border-line bg-surface max-sm:divide-y sm:grid-cols-3 sm:divide-x">
          {([['Tarama verisi', data.totals.scanDataCount], ['Taranan asansör', data.totals.elevatorCount], ['Aktif kullanıcı', data.totals.activeUserCount]] as const).map(([label, value]) => (
            <div key={label} className="px-6 py-5">
              <dt className="text-sm text-muted">{label}</dt>
              <dd className="mt-1 text-3xl font-semibold tracking-tight">{fmtNumber(value)}</dd>
            </div>
          ))}
        </dl>
      )}

      <div className="grid gap-5 lg:grid-cols-3">
        <LatestPollCard className="lg:col-span-3" />
        <Card title="Duyurular" className={showPermits ? 'lg:col-span-2' : 'lg:col-span-3'}>
          {data.announcements.length ? (
            <ul className="max-h-80 divide-y divide-line overflow-y-auto">
              {data.announcements.map((item) => (
                <li key={item.id}>
                  <button type="button" onClick={() => setAnnouncement(item)} className="flex w-full items-baseline justify-between gap-4 px-5 py-3.5 text-left hover:bg-sunken">
                    <span className="min-w-0">
                      <span className="block font-medium">{item.title}</span>
                      {item.explanation && <span className="mt-0.5 block truncate text-sm text-muted">{item.explanation}</span>}
                    </span>
                    <time className="shrink-0 text-[13px] text-muted tabular-nums">{fmtDate(item.date)}</time>
                  </button>
                </li>
              ))}
            </ul>
          ) : <Empty title="Yayında duyuru yok" />}
        </Card>

        {showPermits && <Card title="İzinlerim" action={<Link to="/permits" className="text-sm font-medium text-brand hover:underline">Tümü</Link>}>
          <div className="p-5">
            {summary.data ? (
              <>
                <p className="text-sm text-muted">Kalan yıllık izin</p>
                <p className="mt-1 mb-6 text-4xl font-semibold tracking-tight">{summary.data.remainingAnnualLeaveDays} <span className="text-lg font-normal text-muted">gün</span></p>
                <PermitBar {...summary.data} />
              </>
            ) : summary.error ? <ErrorState error={summary.error} /> : <Spinner />}
          </div>
        </Card>}

        <Card title="İzinli ve izni yaklaşan personel" className="lg:col-span-2">
          {data.permits.length ? (
            <div className="max-h-96 overflow-y-auto">
              <Table rows={data.permits} rowKey={(x) => x.id} columns={[
                { header: 'Ad soyad', cell: (x) => <span className="font-medium">{x.fullName}</span> },
                { header: 'İzin tipi', cell: (x) => nameOf(enums.permitTypes, x.permitType) },
                { header: 'Başlangıç', cell: (x) => fmtDateTime(x.startDate), className: 'whitespace-nowrap tabular-nums' },
                { header: 'Bitiş', cell: (x) => fmtDateTime(x.endDate), className: 'whitespace-nowrap tabular-nums' },
                { header: 'Durum', cell: (x) => (x.isOnLeave ? <Badge tone="info">İzinli</Badge> : <Badge tone="warn">Yaklaşıyor</Badge>) },
              ]} />
            </div>
          ) : <Empty title="İzinli personel yok" />}
        </Card>

        <Card title="Bu ayın özel günleri">
          {data.specialDays.length ? (
            <ul className="max-h-96 divide-y divide-line overflow-y-auto">
              {data.specialDays.map((item, i) => (
                <li key={i} className="flex items-center gap-3 px-5 py-3">
                  <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-brand-soft text-brand-strong">{item.kind === 'birthday' ? <Cake size={17} /> : <PartyPopper size={17} />}</span>
                  <span className="min-w-0 flex-1 text-sm">
                    <span className="block font-medium">{item.fullName}</span>
                    <span className="text-muted">{item.kind === 'birthday' ? 'Doğum günün kutlu olsun!' : item.years ? `${item.years} yıldır bizimlesin!` : 'Aramıza hoş geldin!'}</span>
                  </span>
                  <span className="text-[13px] whitespace-nowrap text-muted">{item.day} {months[item.month - 1]}</span>
                </li>
              ))}
            </ul>
          ) : <Empty title="Bu ay özel gün yok" />}
        </Card>

        <Card title={`${period} ayın ${data.employees.length > 1 ? 'elemanları' : 'elemanı'}`}>
          {data.employees.length ? (
            <div className="space-y-4 p-5">
              {data.employees.map((item) => <div key={item.id}><ZoomImage path={`employes/${item.image}`} alt={item.fullName} /><p className="mt-2 font-medium">{item.fullName}</p></div>)}
            </div>
          ) : <Empty title="Henüz seçilmedi" />}
        </Card>
        {([['İl tahsilat başarı listesi', data.cityDataImage], ['Elden tahsilat başarı listesi', data.cashDataImage]] as const).map(([title, image]) => (
          <Card key={title} title={title}>{image ? <div className="p-5"><ZoomImage path={`datas/${image}`} alt={`${title}, ${period}`} /></div> : <Empty title={`${period} listesi eklenmedi`} />}</Card>
        ))}
      </div>

      {announcement && (
        <Modal title={announcement.title} wide onClose={() => setAnnouncement(undefined)}>
          {announcement.image && <AuthImage path={`announcements/${announcement.image}`} alt="" className="mb-4 max-h-96 min-h-32 w-full rounded-lg object-contain" />}
          {announcement.explanation && <p className="mb-4 leading-relaxed whitespace-pre-line">{announcement.explanation}</p>}
          <Details rows={[['Tarih', fmtDate(announcement.date)], ['Ekleyen', announcement.createUserFullName]]} />
        </Modal>
      )}
    </>
  )
}
