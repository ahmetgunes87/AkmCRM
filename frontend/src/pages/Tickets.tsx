import { useQuery } from '@tanstack/react-query'
import { ArrowLeft, CircleCheck, Plus, RotateCcw, SendHorizontal, Trash2 } from 'lucide-react'
import { useEffect, useRef, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { FormActions, SelectField, TextArea, TextField, useApiForm } from '../components/form'
import { Avatar, Badge, Button, Card, Confirm, cx, ErrorState, IconButton, ListCard, Modal, PageHeader, Spinner, type Column, type Tone } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDateTime } from '../lib/format'
import { nameOf, useAction, useDepartments, useEnums, useList, useUserLookup } from '../lib/queries'

interface Ticket {
  id: number
  department: string | null
  appointedUserFullName: string | null
  requestUserId: number
  requestUserFullName: string
  ticketDate: string
  priority: number
  subject: string
  status: number
  messageCount: number
  lastMessageUserId: number | null
}
interface Message {
  id: number
  userId: number
  userFullName: string
  profilePhoto: string | null
  message: string
  messageDate: string
}

const OPEN = 1
const priorityTone: Record<number, Tone> = { 1: 'neutral', 2: 'info', 3: 'bad' }

function TicketStatus({ ticket }: { ticket: Ticket }) {
  if (ticket.status !== OPEN) return <Badge tone="good">Tamamlandı</Badge>
  return ticket.lastMessageUserId && ticket.lastMessageUserId !== ticket.requestUserId ? <Badge tone="info">Cevaplandı</Badge> : <Badge tone="warn">Açık</Badge>
}

function CreateTicket({ onClose }: { onClose: () => void }) {
  const { user } = useAuth()
  const navigate = useNavigate()
  const enums = useEnums()
  const departments = useDepartments()
  const users = useUserLookup({ activeOnly: true })
  const [target, setTarget] = useState<'department' | 'user'>('department')
  const save = useAction((body: object) => api.post<number>('/tickets', body), { invalidate: ['tickets'], success: 'Destek talebiniz açıldı.', onSuccess: (id) => navigate(`/tickets/${id}`), silentError: true })
  const { form, onSubmit, submitting } = useApiForm(
    { roleId: null as number | null, appointedUserId: null as number | null, priority: null as number | null, subject: '', message: '' },
    (values) => save.mutateAsync({ ...values, roleId: target === 'department' ? values.roleId : null, appointedUserId: target === 'user' ? values.appointedUserId : null }),
  )
  return (
    <Modal title="Destek talep et" onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <div role="radiogroup" aria-label="Talep hedefi" className="grid grid-cols-2 gap-1 rounded-lg bg-sunken p-1">
          {([['department', 'Departman'], ['user', 'Kullanıcı']] as const).map(([value, label]) => (
            <button key={value} type="button" role="radio" aria-checked={target === value} onClick={() => setTarget(value)}
              className={cx('h-9 rounded-md text-sm font-medium', target === value ? 'bg-surface shadow-sm' : 'text-muted')}>{label}</button>
          ))}
        </div>
        {target === 'department'
          ? <SelectField key="d" form={form} name="roleId" label="Departman" options={departments} />
          : <SelectField key="u" form={form} name="appointedUserId" label="Kullanıcı" options={users.filter((x) => x.id !== user!.id).map((x) => ({ id: x.id, name: x.fullName }))} />}
        <TextField form={form} name="subject" label="Konu" required />
        <SelectField form={form} name="priority" label="Öncelik" required options={enums.priorities} />
        <TextArea form={form} name="message" label="Mesaj" rows={4} required />
        <FormActions submitting={submitting} onCancel={onClose} label="Talebi gönder" />
      </form>
    </Modal>
  )
}

export function TicketsPage() {
  const { can } = useAuth()
  const [params, setParams] = useSearchParams()
  const all = can('AllTickets.Read')
  const scopes: [string, string][] = [['Mine', 'Taleplerim'], ['Appointed', 'Bana atananlar'], ['Department', 'Departman destekleri'], ...(all ? [['All', 'Personel destekleri'] as [string, string]] : [])]
  const scope = scopes.find(([value]) => value === params.get('scope'))?.[0] ?? 'Mine'
  const [creating, setCreating] = useState(false)
  return (
    <>
      <PageHeader title="Destek" description="Departman veya kullanıcı seçerek destek talebi açabilir, yazışmaları buradan sürdürebilirsiniz." actions={can('Tickets.Create') && <Button icon={<Plus size={17} />} onClick={() => setCreating(true)}>Destek talep et</Button>} />
      <div role="tablist" className="mb-5 flex gap-1 overflow-x-auto border-b border-line">
        {scopes.map(([value, label]) => (
          <button key={value} type="button" role="tab" aria-selected={scope === value} onClick={() => setParams(value === 'Mine' ? {} : { scope: value })}
            className={cx('-mb-px border-b-2 px-3.5 py-2.5 text-sm font-medium whitespace-nowrap', scope === value ? 'border-brand text-brand' : 'border-transparent text-muted hover:text-ink')}>{label}</button>
        ))}
      </div>
      <TicketList key={scope} scope={scope} />
      {creating && <CreateTicket onClose={() => setCreating(false)} />}
    </>
  )
}

function TicketList({ scope }: { scope: string }) {
  const { user, can } = useAuth()
  const navigate = useNavigate()
  const enums = useEnums()
  const list = useList<Ticket>('tickets', '/tickets', { scope })
  const [deleting, setDeleting] = useState<Ticket>()
  const remove = useAction((id: number) => api.delete(`/tickets/${id}`), { invalidate: ['tickets'], success: 'Destek talebi silindi.', onSuccess: () => setDeleting(undefined) })
  const columns: Column<Ticket>[] = [
    { header: 'Konu', cell: (x) => <><span className="block font-medium">{x.subject}</span><span className="text-[13px] text-muted">{x.messageCount} mesaj</span></> },
    scope === 'Mine' ? { header: 'Destek istenen', cell: (x) => x.department ?? x.appointedUserFullName ?? '-' } : { header: 'Talep eden', cell: (x) => x.requestUserFullName },
    ...(scope === 'All' ? [{ header: 'Destek istenen', cell: (x: Ticket) => x.department ?? x.appointedUserFullName ?? '-' }] : []),
    { header: 'Tarih', cell: (x) => fmtDateTime(x.ticketDate), className: 'whitespace-nowrap tabular-nums' },
    { header: 'Öncelik', cell: (x) => <Badge tone={priorityTone[x.priority]}>{nameOf(enums.priorities, x.priority)}</Badge> },
    { header: 'Durum', cell: (x) => <TicketStatus ticket={x} /> },
    { header: '', align: 'right', cell: (x) => ((x.requestUserId === user!.id && can('Tickets.Delete')) || can('AllTickets.Delete')) && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> },
  ]
  return (
    <>
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={(x) => navigate(`/tickets/${x.id}`)} empty="Destek talebi yok" columns={columns} />
      {deleting && <Confirm title="Destek talebini sil" message={`"${deleting.subject}" talebi silinecek. Yanıtlanmış talepler silinemez.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

export function TicketDetailPage() {
  const id = Number(useParams().id)
  const { user, can } = useAuth()
  const enums = useEnums()
  const { data, error, isPending } = useQuery({
    queryKey: ['tickets', 'detail', id], queryFn: () => api.get<{ ticket: Ticket; messages: Message[] }>(`/tickets/${id}`), refetchInterval: 20_000,
  })
  const toggle = useAction(() => api.put(`/tickets/${id}/status`), { invalidate: ['tickets'], success: 'Durum güncellendi.' })
  const send = useAction((message: string) => api.post(`/tickets/${id}/messages`, { message }), { invalidate: ['tickets'], onSuccess: () => setText('') })
  const [text, setText] = useState('')
  const end = useRef<HTMLDivElement>(null)
  const count = data?.messages.length
  useEffect(() => {
    end.current?.scrollIntoView({ block: 'nearest' })
  }, [count])

  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} />
  const { ticket, messages } = data
  const open = ticket.status === OPEN
  const submit = () => text.trim() && !send.isPending && send.mutate(text.trim())
  return (
    <div className="mx-auto max-w-4xl">
      <Link to="/tickets" className="mb-3 inline-flex items-center gap-1.5 text-sm text-muted hover:text-ink"><ArrowLeft size={16} /> Destek</Link>
      <PageHeader title={ticket.subject} description={`${ticket.requestUserFullName} → ${ticket.department ?? ticket.appointedUserFullName ?? '-'}, ${fmtDateTime(ticket.ticketDate)}`}
        actions={
          <span className="flex items-center gap-2">
            <Badge tone={priorityTone[ticket.priority]}>{nameOf(enums.priorities, ticket.priority)} öncelik</Badge><TicketStatus ticket={ticket} />
            {((ticket.requestUserId === user!.id && can('Tickets.Update')) || can('AllTickets.Update')) && (
              <Button variant="secondary" size="sm" loading={toggle.isPending} icon={open ? <CircleCheck size={16} /> : <RotateCcw size={16} />} onClick={() => toggle.mutate()}>{open ? 'Tamamla' : 'Yeniden aç'}</Button>
            )}
          </span>
        } />
      <Card>
        <div className="max-h-[55dvh] space-y-5 overflow-y-auto p-5">
          {messages.map((item) => {
            const mine = item.userId === user!.id
            return (
              <div key={item.id} className={cx('flex gap-3', mine && 'flex-row-reverse')}>
                <Avatar name={item.userFullName} photo={item.profilePhoto} />
                <div className={cx('max-w-[80%]', mine && 'text-right')}>
                  <p className="mb-1 text-[13px] text-muted"><span className="font-medium text-ink">{item.userFullName}</span> {fmtDateTime(item.messageDate)}</p>
                  <p className={cx('inline-block rounded-xl px-4 py-2.5 text-left text-sm leading-relaxed break-words whitespace-pre-line', mine ? 'bg-brand text-on-brand' : 'bg-sunken')}>{item.message}</p>
                </div>
              </div>
            )
          })}
          <div ref={end} />
        </div>
        <div className="border-t border-line p-4">
          {open && !can('Tickets.Update', 'AllTickets.Update') ? <p className="text-center text-sm text-muted">Mesaj yazma yetkiniz yok.</p> : open ? (
            <form className="flex items-end gap-2" onSubmit={(event) => { event.preventDefault(); submit() }}>
              <textarea value={text} onChange={(event) => setText(event.target.value)} rows={2} placeholder="Mesajınızı yazın" aria-label="Mesaj" maxLength={4000}
                onKeyDown={(event) => { if (event.key === 'Enter' && (event.ctrlKey || event.metaKey)) submit() }}
                className="min-h-10 flex-1 rounded-lg border border-line bg-surface px-3 py-2 text-sm placeholder:text-muted" />
              <Button type="submit" loading={send.isPending} disabled={!text.trim()} icon={<SendHorizontal size={16} />}>Gönder</Button>
            </form>
          ) : <p className="text-center text-sm text-muted">Bu talep tamamlandı. Yazışmaya devam etmek için yeniden açılması gerekir.</p>}
        </div>
      </Card>
    </div>
  )
}
