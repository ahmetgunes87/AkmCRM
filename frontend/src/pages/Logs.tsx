import { ListCard, PageHeader } from '../components/ui'
import { fmtDateTime } from '../lib/format'
import { useList } from '../lib/queries'

interface Log {
  id: number
  userFullName: string
  text: string
  date: string
}

export function LogsPage() {
  const list = useList<Log>('audit-logs', '/audit-logs')
  return (
    <>
      <PageHeader title="Loglar" description="Son 30 günün kullanıcı hareketleri." />
      <ListCard list={list} rowKey={(x) => x.id} empty="Kayıt yok" columns={[
        { header: 'Tarih', cell: (x) => fmtDateTime(x.date), className: 'w-44 whitespace-nowrap tabular-nums text-muted' },
        { header: 'Kullanıcı', cell: (x) => <span className="font-medium whitespace-nowrap">{x.userFullName}</span> },
        { header: 'Hareket', cell: (x) => x.text },
      ]} />
    </>
  )
}
