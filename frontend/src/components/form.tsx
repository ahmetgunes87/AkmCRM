import { ChevronDown, Eye, EyeOff, Paperclip } from 'lucide-react'
import { useEffect, useRef, useState, type ReactNode } from 'react'
import { useForm, type FieldValues, type Path, type RegisterOptions, type UseFormReturn, type DefaultValues } from 'react-hook-form'
import { ApiError } from '../lib/api'
import { showError } from '../lib/queries'
import { Button, cx } from './ui'

const control = 'w-full rounded-lg border border-line bg-surface px-3 text-sm placeholder:text-muted disabled:bg-sunken disabled:text-muted aria-invalid:border-bad'

export interface Option {
  id: number | string
  name: string
}

interface BaseField<T extends FieldValues> {
  form: UseFormReturn<T>
  name: Path<T>
  label: string
  required?: boolean
  hint?: ReactNode
  className?: string
  rules?: RegisterOptions<T, Path<T>>
}

function Shell<T extends FieldValues>({ form, name, label, required, hint, className, children }: BaseField<T> & { children: ReactNode }) {
  const error = form.getFieldState(name, form.formState).error
  return (
    <div className={className}>
      <label htmlFor={name} className="mb-1.5 block text-sm font-medium">
        {label}{required && <span className="text-bad"> *</span>}
      </label>
      {children}
      {error ? <p role="alert" className="mt-1 text-[13px] text-bad-ink">{error.message}</p> : hint && <p className="mt-1 text-[13px] text-muted">{hint}</p>}
    </div>
  )
}

const rulesOf = <T extends FieldValues>({ required, label, rules }: BaseField<T>) =>
  ({ ...(required && { required: `${label} zorunludur.` }), ...rules }) as RegisterOptions<T, Path<T>>

export function TextField<T extends FieldValues>(props: BaseField<T> & {
  type?: 'text' | 'email' | 'number' | 'date' | 'datetime-local'; placeholder?: string; step?: string; autoComplete?: string; onInput?: (value: string) => string
}) {
  const { form, name, type = 'text', placeholder, step, autoComplete, onInput } = props
  const invalid = !!form.getFieldState(name, form.formState).error
  return (
    <Shell {...props}>
      <input
        id={name} type={type} placeholder={placeholder} step={step} autoComplete={autoComplete} aria-invalid={invalid}
        className={cx(control, 'h-10')}
        {...form.register(name, { ...rulesOf(props), ...(type === 'number' && { valueAsNumber: true }) } as RegisterOptions<T, Path<T>>)}
        onInput={onInput && ((event) => (event.currentTarget.value = onInput(event.currentTarget.value)))}
      />
    </Shell>
  )
}

export function PasswordField<T extends FieldValues>(props: BaseField<T> & { autoComplete: string }) {
  const { form, name, autoComplete } = props
  const [visible, setVisible] = useState(false)
  return (
    <Shell {...props}>
      <div className="relative">
        <input id={name} type={visible ? 'text' : 'password'} autoComplete={autoComplete} aria-invalid={!!form.getFieldState(name, form.formState).error} className={cx(control, 'h-10 pr-10')} {...form.register(name, rulesOf(props))} />
        <button type="button" onClick={() => setVisible(!visible)} aria-label={visible ? 'Parolayı gizle' : 'Parolayı göster'} className="absolute inset-y-0 right-0 flex w-10 items-center justify-center text-muted hover:text-ink">
          {visible ? <EyeOff size={17} /> : <Eye size={17} />}
        </button>
      </div>
    </Shell>
  )
}

export function TextArea<T extends FieldValues>(props: BaseField<T> & { rows?: number; placeholder?: string }) {
  const { form, name, rows = 3, placeholder } = props
  return (
    <Shell {...props}>
      <textarea id={name} rows={rows} placeholder={placeholder} aria-invalid={!!form.getFieldState(name, form.formState).error} className={cx(control, 'py-2')} {...form.register(name, rulesOf(props))} />
    </Shell>
  )
}

/** Sayısal seçim; boş değer null olarak gönderilir. */
export function SelectField<T extends FieldValues>(props: BaseField<T> & { options: Option[]; placeholder?: string; disabled?: boolean; onChange?: () => void }) {
  const { form, name, options, placeholder = 'Seçiniz', disabled, onChange } = props
  const value = form.watch(name)
  // Seçenekler sonradan yüklendiğinde seçili değerin kaybolmaması için kontrollü kullanılır.
  const field = form.register(name, { ...rulesOf(props), setValueAs: (x: unknown) => (x === '' || x === null || x === undefined ? null : Number(x)) } as RegisterOptions<T, Path<T>>)
  return (
    <Shell {...props}>
      <div className="relative">
        <select
          id={name} disabled={disabled} aria-invalid={!!form.getFieldState(name, form.formState).error}
          className={cx(control, 'h-10 appearance-none pr-9')}
          {...field} value={value ?? ''}
          onChange={(event) => {
            void field.onChange(event)
            onChange?.()
          }}
        >
          <option value="">{placeholder}</option>
          {options.map((option) => <option key={option.id} value={option.id}>{option.name}</option>)}
        </select>
        <ChevronDown size={16} className="pointer-events-none absolute top-1/2 right-3 -translate-y-1/2 text-muted" />
      </div>
    </Shell>
  )
}

/** Onayla / Reddet / Bekliyor seçimi (true / false / null). */
export function DecisionField<T extends FieldValues>(props: BaseField<T> & { approveLabel?: string; pendingLabel?: string }) {
  const { form, name, approveLabel = 'Onayla', pendingLabel = 'Beklet' } = props
  const value = form.watch(name) as boolean | null
  const items: [boolean | null, string, string][] = [
    [null, pendingLabel, 'bg-warn-soft text-warn-ink border-warn'],
    [true, approveLabel, 'bg-good-soft text-good-ink border-good'],
    [false, 'Reddet', 'bg-bad-soft text-bad-ink border-bad'],
  ]
  return (
    <Shell {...props}>
      <div id={name} role="radiogroup" className="grid grid-cols-3 gap-2">
        {items.map(([item, label, active]) => (
          <button key={label} type="button" role="radio" aria-checked={value === item} onClick={() => form.setValue(name, item as never)}
            className={cx('h-10 rounded-lg border text-sm font-medium transition-colors', value === item ? active : 'border-line text-muted hover:bg-sunken')}>
            {label}
          </button>
        ))}
      </div>
    </Shell>
  )
}

export function CheckField<T extends FieldValues>({ form, name, label }: { form: UseFormReturn<T>; name: Path<T>; label: string }) {
  return (
    <label className="inline-flex items-center gap-2.5 text-sm font-medium">
      <input type="checkbox" className="size-4 accent-(--brand)" {...form.register(name)} /> {label}
    </label>
  )
}

export function FileField<T extends FieldValues>(props: BaseField<T> & { accept?: string }) {
  const { form, name, accept = 'image/jpeg,image/png' } = props
  const files = form.watch(name) as FileList | undefined
  return (
    <Shell {...props} hint={props.hint ?? 'JPG veya PNG, en fazla 10 MB'}>
      <label className="flex h-10 items-center gap-2.5 rounded-lg border border-dashed border-line bg-sunken px-3 text-sm has-focus-visible:outline-2 has-focus-visible:outline-brand">
        <Paperclip size={16} className="shrink-0 text-muted" />
        <span className={cx('truncate', !files?.[0] && 'text-muted')}>{files?.[0]?.name ?? 'Dosya seç'}</span>
        <input id={name} type="file" accept={accept} className="sr-only" {...form.register(name, rulesOf(props))} />
      </label>
    </Shell>
  )
}

/** Sunucu doğrulama hatalarını ilgili alanlara yazar. */
export function useApiForm<T extends FieldValues>(defaults: DefaultValues<T>, submit: (values: T) => Promise<unknown>) {
  const form = useForm<T>({ defaultValues: defaults })
  const onSubmit = form.handleSubmit(async (values) => {
    try {
      await submit(values)
    } catch (error) {
      let matched = false
      if (error instanceof ApiError)
        for (const [field, message] of Object.entries(error.fields))
          if (field in form.getValues()) {
            form.setError(field as Path<T>, { message }, { shouldFocus: !matched })
            matched = true
          }
      if (!matched) showError(error)
    }
  })
  return { form, onSubmit, submitting: form.formState.isSubmitting }
}

export function FormActions({ submitting, onCancel, label = 'Kaydet' }: { submitting: boolean; onCancel?: () => void; label?: string }) {
  return (
    <div className="mt-6 flex justify-end gap-2">
      {onCancel && <Button variant="secondary" onClick={onCancel}>Vazgeç</Button>}
      <Button type="submit" loading={submitting}>{label}</Button>
    </div>
  )
}

/* ---------- Filtreler ---------- */

export interface MultiOption extends Option {
  muted?: boolean
}

export function MultiSelect({ label, options, value, onChange }: { label: string; options: MultiOption[]; value: number[]; onChange: (value: number[]) => void }) {
  const [open, setOpen] = useState(false)
  const [term, setTerm] = useState('')
  const root = useRef<HTMLDivElement>(null)
  useEffect(() => {
    if (!open) return
    const close = (event: Event) => {
      if (event instanceof KeyboardEvent ? event.key === 'Escape' : !root.current?.contains(event.target as Node)) setOpen(false)
    }
    document.addEventListener('pointerdown', close)
    document.addEventListener('keydown', close)
    return () => {
      document.removeEventListener('pointerdown', close)
      document.removeEventListener('keydown', close)
    }
  }, [open])
  const lower = term.toLocaleLowerCase('tr')
  const visible = options.filter((x) => x.name.toLocaleLowerCase('tr').includes(lower))
  return (
    <div ref={root} className="relative">
      <button type="button" aria-expanded={open} onClick={() => setOpen(!open)}
        className={cx('flex h-10 items-center gap-2 rounded-lg border px-3 text-sm', value.length ? 'border-brand bg-brand-soft text-brand-strong' : 'border-line bg-surface')}>
        {label}{value.length > 0 && <span className="rounded bg-brand px-1.5 text-xs font-semibold text-on-brand">{value.length}</span>}
        <ChevronDown size={15} />
      </button>
      {open && (
        <div className="absolute left-0 z-20 mt-1 w-72 max-w-[calc(100vw-2rem)] rounded-xl border border-line bg-surface shadow-xl">
          {options.length > 8 && (
            <div className="border-b border-line p-2">
              <input autoFocus value={term} onChange={(event) => setTerm(event.target.value)} placeholder="Listede ara" aria-label="Listede ara" className={cx(control, 'h-9')} />
            </div>
          )}
          <div className="max-h-64 overflow-y-auto p-1">
            {visible.map((option) => (
              <label key={option.id} className={cx('flex items-center gap-2.5 rounded-lg px-2.5 py-1.5 text-sm hover:bg-sunken', option.muted && 'text-muted line-through')}>
                <input type="checkbox" className="size-4 accent-(--brand)" checked={value.includes(Number(option.id))}
                  onChange={(event) => onChange(event.target.checked ? [...value, Number(option.id)] : value.filter((x) => x !== option.id))} />
                {option.name}
              </label>
            ))}
            {!visible.length && <p className="px-3 py-4 text-sm text-muted">Sonuç yok</p>}
          </div>
          {value.length > 0 && (
            <div className="border-t border-line p-2"><Button variant="ghost" size="sm" onClick={() => onChange([])}>Temizle</Button></div>
          )}
        </div>
      )}
    </div>
  )
}

export function FilterSelect({ label, value, options, onChange }: { label: string; value: string; options: Option[]; onChange: (value: string) => void }) {
  return (
    <div className="relative">
      <select aria-label={label} value={value} onChange={(event) => onChange(event.target.value)} className={cx(control, 'h-10 w-auto appearance-none pr-9')}>
        <option value="">{label}</option>
        {options.map((option) => <option key={option.id} value={option.id}>{option.name}</option>)}
      </select>
      <ChevronDown size={15} className="pointer-events-none absolute top-1/2 right-3 -translate-y-1/2 text-muted" />
    </div>
  )
}

export function DateRange({ start, end, onChange }: { start: string; end: string; onChange: (start: string, end: string) => void }) {
  return (
    <div className="flex items-center gap-1.5 text-sm text-muted">
      <input type="date" aria-label="Başlangıç tarihi" value={start} max={end || undefined} onChange={(event) => onChange(event.target.value, end)} className={cx(control, 'h-10 w-36')} />
      <span aria-hidden>–</span>
      <input type="date" aria-label="Bitiş tarihi" value={end} min={start || undefined} onChange={(event) => onChange(start, event.target.value)} className={cx(control, 'h-10 w-36')} />
    </div>
  )
}

export const statusOptions: Option[] = [
  { id: 'pending', name: 'Bekleyen' },
  { id: 'approved', name: 'Onaylanan' },
  { id: 'rejected', name: 'Reddedilen' },
]
