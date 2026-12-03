import { useQuery } from '@tanstack/react-query'
import { Check, Pencil, Plus, Trash2, Users, X } from 'lucide-react'
import { useState } from 'react'
import { useFieldArray } from 'react-hook-form'
import { Link } from 'react-router-dom'
import { useBulkStatus } from '../components/BulkStatus'
import { CheckField, FilterSelect, FormActions, TextArea, TextField, useApiForm } from '../components/form'
import { Avatar, Badge, Button, Card, Confirm, cx, ErrorState, IconButton, ListCard, Modal, PageHeader, Spinner } from '../components/ui'
import { api } from '../lib/api'
import { useAuth } from '../lib/auth'
import { fmtDate, fmtDateTime, toDateInput } from '../lib/format'
import { useAction, useList } from '../lib/queries'

interface PollListItem {
  id: number
  question: string
  multipleChoice: boolean
  isActive: boolean
  endDate: string | null
  isOpen: boolean
  voterCount: number
  hasVoted: boolean
  createUserFullName: string
  createdDate: string
}

interface PollOption { id: number; text: string; voteCount: number | null }

export interface Poll {
  id: number
  question: string
  explanation: string | null
  multipleChoice: boolean
  isActive: boolean
  endDate: string | null
  isOpen: boolean
  voterCount: number | null
  resultsVisible: boolean
  myOptionIds: number[]
  options: PollOption[]
  createUserFullName: string
  createdDate: string
  updateUserFullName: string | null
  updatedDate: string | null
  version: string | null
}

interface Person { userId: number; fullName: string; profilePhoto: string | null }
interface PollVotes { voters: (Person & { optionIds: number[]; date: string })[]; nonVoters: Person[] }

const statusOptions = [{ id: 'open', name: 'Oylamaya açık' }, { id: 'closed', name: 'Kapanmış' }]

const PollStatus = ({ isOpen }: { isOpen: boolean }) => (isOpen ? <Badge tone="good">Oylamaya açık</Badge> : <Badge>Kapandı</Badge>)

const percent = (count: number, total: number) => (total ? Math.round((count / total) * 100) : 0)

/** Oy verme ve sonuçlar; kontrol panelinde ve anket ayrıntısında kullanılır. */
export function PollVoting({ poll }: { poll: Poll }) {
  const voted = poll.myOptionIds.length > 0
  const [changing, setChanging] = useState(false)
  const [selected, setSelected] = useState<number[]>(poll.myOptionIds)
  const vote = useAction((optionIds: number[]) => api.post(`/polls/${poll.id}/vote`, { optionIds }), {
    invalidate: ['polls'], success: voted ? 'Oyunuz güncellendi.' : 'Oyunuz kaydedildi.', onSuccess: () => setChanging(false),
  })
  const voting = poll.isOpen && (!voted || changing)
  const toggle = (id: number) => setSelected((current) => (poll.multipleChoice ? (current.includes(id) ? current.filter((x) => x !== id) : [...current, id]) : [id]))
  // Sonuçlarda yüzdeler oy veren kişi sayısına göre hesaplanır (çoklu seçimde toplam %100'ü geçebilir).
  const total = poll.voterCount ?? 0

  return (
    <div>
      {poll.explanation && <p className="mb-4 text-sm leading-relaxed whitespace-pre-line text-muted">{poll.explanation}</p>}
      {voting ? (
        <form onSubmit={(event) => { event.preventDefault(); vote.mutate(selected) }}>
          <fieldset>
            <legend className="mb-2 text-sm text-muted">{poll.multipleChoice ? 'Birden fazla seçenek işaretleyebilirsiniz.' : 'Bir seçenek işaretleyin.'}</legend>
            <div className="space-y-2">
              {poll.options.map((option) => (
                <label key={option.id} className={cx('flex cursor-pointer items-center gap-3 rounded-lg border px-3.5 py-2.5 text-sm', selected.includes(option.id) ? 'border-brand bg-brand-soft' : 'border-line hover:bg-sunken')}>
                  <input type={poll.multipleChoice ? 'checkbox' : 'radio'} name={`poll-${poll.id}`} checked={selected.includes(option.id)} onChange={() => toggle(option.id)} className="size-4 accent-(--brand)" />
                  <span className="min-w-0 break-words">{option.text}</span>
                </label>
              ))}
            </div>
          </fieldset>
          <div className="mt-4 flex flex-wrap justify-end gap-2">
            {changing && <Button variant="secondary" onClick={() => { setChanging(false); setSelected(poll.myOptionIds) }}>Vazgeç</Button>}
            <Button type="submit" loading={vote.isPending} disabled={selected.length === 0}>{voted ? 'Oyumu güncelle' : 'Oy ver'}</Button>
          </div>
        </form>
      ) : poll.resultsVisible ? (
        <>
          <ul className="space-y-3">
            {poll.options.map((option) => {
              const count = option.voteCount ?? 0
              const mine = poll.myOptionIds.includes(option.id)
              return (
                <li key={option.id}>
                  <div className="mb-1 flex items-baseline justify-between gap-3 text-sm">
                    <span className={cx('flex min-w-0 items-center gap-1.5 break-words', mine && 'font-medium')}>{mine && <Check size={15} className="shrink-0 text-brand" aria-label="Sizin seçiminiz" />}{option.text}</span>
                    <span className="shrink-0 text-muted tabular-nums">{count} oy · %{percent(count, total)}</span>
                  </div>
                  <div className="h-2 overflow-hidden rounded-full bg-sunken" role="presentation">
                    <div className={cx('h-full rounded-full', mine ? 'bg-brand' : 'bg-brand/45')} style={{ width: `${percent(count, total)}%` }} />
                  </div>
                </li>
              )
            })}
          </ul>
          {poll.isOpen && voted && <div className="mt-4 flex justify-end"><Button variant="secondary" onClick={() => setChanging(true)}>Oyumu değiştir</Button></div>}
        </>
      ) : (
        <p className="text-sm text-muted">Sonuçlar oy verdikten sonra görünür.</p>
      )}
      <p className="mt-4 text-xs text-muted">
        {[poll.voterCount !== null && `${poll.voterCount} kişi oy verdi`, poll.multipleChoice && 'Çoklu seçim', poll.endDate && `Son gün: ${fmtDate(poll.endDate)}`, !poll.isOpen && 'Oylama kapandı'].filter(Boolean).join(' · ')}
      </p>
    </div>
  )
}

/** Kontrol paneli: oylamaya açık en son anket. Yoksa hiçbir şey göstermez. */
export function LatestPollCard({ className }: { className?: string }) {
  // Açık anket yoksa sunucu 204 döner; React Query undefined kabul etmediği için null'a çevrilir.
  const { data } = useQuery({ queryKey: ['polls', 'latest'], queryFn: async () => (await api.get<Poll | undefined>('/polls/latest')) ?? null })
  if (!data) return null
  return (
    <Card title="Anket" action={<Link to="/polls" className="text-sm font-medium text-brand hover:underline">Tüm anketler</Link>} className={className}>
      <div className="max-w-3xl p-5">
        <h3 className="mb-3 text-base font-semibold break-words">{data.question}</h3>
        <PollVoting key={`${data.id}-${data.myOptionIds.join()}`} poll={data} />
      </div>
    </Card>
  )
}

function VotersPanel({ poll }: { poll: Poll }) {
  const { data, error, isPending } = useQuery({ queryKey: ['polls', poll.id, 'votes'], queryFn: () => api.get<PollVotes>(`/polls/${poll.id}/votes`) })
  if (isPending) return <Spinner />
  if (error) return <ErrorState error={error} />
  const People = ({ people }: { people: Person[] }) =>
    people.length ? (
      <ul className="flex flex-wrap gap-2">
        {people.map((x) => <li key={x.userId} className="flex items-center gap-2 rounded-full border border-line py-1 pr-3 pl-1 text-sm"><Avatar name={x.fullName} photo={x.profilePhoto} size={24} />{x.fullName}</li>)}
      </ul>
    ) : <p className="text-sm text-muted">Kimse yok</p>
  return (
    <div className="space-y-5">
      {poll.options.map((option) => {
        const people = data.voters.filter((x) => x.optionIds.includes(option.id))
        return (
          <section key={option.id}>
            <h4 className="mb-2 text-sm font-medium break-words">{option.text} <span className="font-normal text-muted">({people.length})</span></h4>
            <People people={people} />
          </section>
        )
      })}
      <section className="border-t border-line pt-4">
        <h4 className="mb-2 text-sm font-medium">Oy vermeyen aktif kullanıcılar <span className="font-normal text-muted">({data.nonVoters.length})</span></h4>
        <People people={data.nonVoters} />
      </section>
    </div>
  )
}

function PollDetail({ id, onClose }: { id: number; onClose: () => void }) {
  const { can } = useAuth()
  const { data, error, isPending } = useQuery({ queryKey: ['polls', id], queryFn: () => api.get<Poll>(`/polls/${id}`) })
  const [voters, setVoters] = useState(false)
  return (
    <Modal title={data ? <span className="flex flex-wrap items-center gap-3 break-words">{data.question} <PollStatus isOpen={data.isOpen} /></span> : 'Anket'} wide onClose={onClose}>
      {isPending ? <Spinner /> : error ? <ErrorState error={error} /> : (
        <>
          <PollVoting key={data.myOptionIds.join()} poll={data} />
          <p className="mt-1 text-xs text-muted">Oluşturan: {data.createUserFullName}, {fmtDateTime(data.createdDate)}</p>
          {can('PollVotes.Read') && (
            <div className="mt-5 border-t border-line pt-5">
              {voters ? <VotersPanel poll={data} /> : <Button variant="secondary" icon={<Users size={17} />} onClick={() => setVoters(true)}>Kim neye oy verdi</Button>}
            </div>
          )}
        </>
      )}
    </Modal>
  )
}

interface FormValues {
  question: string
  explanation: string
  multipleChoice: boolean
  isActive: boolean
  endDate: string
  options: { id: number; text: string; voteCount: number }[]
}

function PollForm({ poll, onClose }: { poll?: Poll; onClose: () => void }) {
  const save = useAction((body: object) => (poll ? api.put(`/polls/${poll.id}`, body) : api.post('/polls', body)), {
    invalidate: ['polls'], success: poll ? 'Anket güncellendi.' : 'Anket eklendi.', onSuccess: onClose, silentError: true,
  })
  const hasVotes = (poll?.voterCount ?? 0) > 0
  const { form, onSubmit, submitting } = useApiForm<FormValues>(
    {
      question: poll?.question ?? '', explanation: poll?.explanation ?? '', multipleChoice: poll?.multipleChoice ?? false, isActive: poll?.isActive ?? true,
      endDate: toDateInput(poll?.endDate),
      options: poll ? poll.options.map((x) => ({ id: x.id, text: x.text, voteCount: x.voteCount ?? 0 })) : [{ id: 0, text: '', voteCount: 0 }, { id: 0, text: '', voteCount: 0 }],
    },
    (values) => save.mutateAsync({
      ...values, endDate: values.endDate || null, version: poll?.version,
      options: values.options.map((x) => ({ id: x.id, text: x.text })),
    }),
  )
  const { fields, append, remove } = useFieldArray({ control: form.control, name: 'options' })
  const optionsError = form.formState.errors.options?.message ?? form.formState.errors.options?.root?.message
  return (
    <Modal title={poll ? 'Anketi düzenle' : 'Anket ekle'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <TextField form={form} name="question" label="Soru" required />
        <TextArea form={form} name="explanation" label="Açıklama" rows={3} />
        <fieldset>
          <legend className="mb-1.5 text-sm font-medium">Seçenekler <span className="text-bad">*</span></legend>
          <div className="space-y-2">
            {fields.map((field, i) => (
              <div key={field.id} className="flex items-start gap-2">
                <div className="flex-1">
                  <TextField form={form} name={`options.${i}.text`} label={`${i + 1}. seçenek`} required />
                </div>
                <IconButton label={field.voteCount > 0 ? 'Oy almış seçenek silinemez' : `${i + 1}. seçeneği kaldır`} className="mt-7" disabled={fields.length <= 2 || field.voteCount > 0} onClick={() => remove(i)}><X size={17} /></IconButton>
              </div>
            ))}
          </div>
          {optionsError && <p className="mt-1.5 text-sm text-bad">{optionsError}</p>}
          {fields.length < 10 && <Button variant="secondary" icon={<Plus size={17} />} className="mt-2" onClick={() => append({ id: 0, text: '', voteCount: 0 })}>Seçenek ekle</Button>}
        </fieldset>
        <div>
          <CheckField form={form} name="multipleChoice" label="Birden fazla seçenek işaretlenebilsin" />
          {hasVotes && <p className="mt-1 text-xs text-muted">Oy verilmiş anketin seçim türü değiştirilemez.</p>}
        </div>
        <CheckField form={form} name="isActive" label="Oylamaya açık" />
        <TextField form={form} name="endDate" type="date" label="Son oy günü" hint="Boş bırakırsanız siz kapatana kadar açık kalır." />
        <FormActions submitting={submitting} onCancel={onClose} />
      </form>
    </Modal>
  )
}

export function PollsPage() {
  const { can } = useAuth()
  const list = useList<PollListItem>('polls', '/polls')
  const [selected, setSelected] = useState<number>()
  const [editing, setEditing] = useState<number | 'new'>()
  const [deleting, setDeleting] = useState<PollListItem>()
  const bulk = useBulkStatus<PollListItem>({
    path: '/polls', invalidate: ['polls'], noun: 'anket', enabled: can('Polls.Update'),
    active: 'Oylamaya aç', passive: 'Oylamayı kapat', done: ['oylamaya açıldı', 'oylamaya kapatıldı'],
  })
  const remove = useAction((id: number) => api.delete(`/polls/${id}`), { invalidate: ['polls'], success: 'Anket silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Anketler" description="Açık anketlere oy verebilir, kapanmış anketlerin sonuçlarını görebilirsiniz."
        actions={can('Polls.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Anket ekle</Button>} />
      <ListCard list={list} rowKey={(x) => x.id} onRowClick={(x) => setSelected(x.id)} empty="Henüz anket yok" selection={bulk.selection} bar={bulk.bar}
        toolbar={<FilterSelect label="Tüm anketler" value={String(list.filters.status ?? '')} options={statusOptions} onChange={(status) => list.setFilters({ status })} />}
        columns={[
          { header: 'Soru', cell: (x) => <span className="font-medium break-words">{x.question}</span> },
          { header: 'Durum', cell: (x) => <span className="flex flex-wrap gap-1.5">{x.isOpen || !x.isActive ? <PollStatus isOpen={x.isOpen} /> : <Badge tone="warn">Süresi doldu</Badge>}{x.hasVoted && <Badge tone="info">Oy verdiniz</Badge>}</span> },
          { header: 'Katılım', align: 'right', cell: (x) => `${x.voterCount} kişi`, className: 'whitespace-nowrap tabular-nums' },
          { header: 'Son gün', cell: (x) => (x.endDate ? fmtDate(x.endDate) : '-'), className: 'whitespace-nowrap tabular-nums' },
          { header: 'Oluşturan', cell: (x) => x.createUserFullName },
          {
            header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
              <>
                {can('Polls.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x.id)}><Pencil size={17} /></IconButton>}
                {can('Polls.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
              </>
            ),
          },
        ]} />
      {selected && <PollDetail id={selected} onClose={() => setSelected(undefined)} />}
      {editing === 'new' && <PollForm onClose={() => setEditing(undefined)} />}
      {typeof editing === 'number' && <EditPoll id={editing} onClose={() => setEditing(undefined)} />}
      {deleting && <Confirm title="Anketi sil" message={`"${deleting.question}" anketi ve verilen ${deleting.voterCount} oy silinecek.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}

/** Düzenleme formu güncel seçenekler ve oy sayılarıyla açılır. */
function EditPoll({ id, onClose }: { id: number; onClose: () => void }) {
  const { data, error } = useQuery({ queryKey: ['polls', id], queryFn: () => api.get<Poll>(`/polls/${id}`) })
  if (error) return <Modal title="Anketi düzenle" onClose={onClose}><ErrorState error={error} /></Modal>
  if (!data) return <Modal title="Anketi düzenle" onClose={onClose}><Spinner /></Modal>
  return <PollForm poll={data} onClose={onClose} />
}
