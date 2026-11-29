import { Minus, Plus } from 'lucide-react'
import { Fragment } from 'react'
import { cx } from './ui'

export interface PermissionModule {
  key: string
  label: string
  group: string
  actions: string[]
}

export const actionLabels = [['Read', 'Okuma'], ['Create', 'Ekleme'], ['Update', 'Güncelleme'], ['Delete', 'Silme']] as const

/**
 * Modül ve işlem ızgarası. template verilirse şablondan farklar işaretlenir.
 * Ekleme, güncelleme veya silme verildiğinde okuma da verilir; okuma kaldırılınca diğerleri de kalkar.
 */
export function PermissionMatrix({ modules, value, template, disabled, onChange }: {
  modules: PermissionModule[]; value: Set<string>; template?: Set<string>; disabled?: boolean; onChange: (value: Set<string>) => void
}) {
  const set = (module: PermissionModule, actions: string[], checked: boolean) => {
    const next = new Set(value)
    const has = (action: string) => module.actions.includes(action)
    for (const action of actions) next[checked ? 'add' : 'delete'](`${module.key}.${action}`)
    if (checked && has('Read') && actions.length) next.add(`${module.key}.Read`)
    if (!checked && actions.includes('Read')) for (const action of module.actions) next.delete(`${module.key}.${action}`)
    onChange(next)
  }
  const groups = [...new Set(modules.map((x) => x.group))]
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-sm max-md:min-w-[38rem]">
        <thead>
          <tr className="border-b border-line bg-sunken text-[13px] text-muted">
            <th scope="col" className="px-5 py-2.5 text-left font-medium">Modül</th>
            {actionLabels.map(([key, label]) => <th key={key} scope="col" className="w-28 px-2 py-2.5 text-center font-medium">{label}</th>)}
            <th scope="col" className="w-20 px-2 py-2.5 text-center font-medium">Tümü</th>
          </tr>
        </thead>
        <tbody>
          {groups.map((group) => (
            <Fragment key={group}>
              <tr><th scope="rowgroup" colSpan={6} className="border-b border-line px-5 pt-5 pb-2 text-left font-semibold">{group}</th></tr>
              {modules.filter((x) => x.group === group).map((module) => {
                const all = module.actions.every((x) => value.has(`${module.key}.${x}`))
                return (
                  <tr key={module.key} className="border-b border-line last:border-0">
                    <th scope="row" className="px-5 py-2.5 text-left font-normal">{module.label}</th>
                    {actionLabels.map(([action, label]) => {
                      const claim = `${module.key}.${action}`
                      if (!module.actions.includes(action)) return <td key={action} className="text-center text-muted" title="Bu modülde bu işlem yok">–</td>
                      const checked = value.has(claim)
                      const changed = template && checked !== template.has(claim)
                      return (
                        <td key={action} className="px-2 py-1 text-center">
                          <label title={changed ? (checked ? 'Rol şablonuna ek olarak verildi' : 'Rol şablonundan kaldırıldı') : undefined}
                            className={cx('relative inline-flex size-9 items-center justify-center rounded-lg', changed && (checked ? 'bg-good-soft' : 'bg-bad-soft'))}>
                            <input type="checkbox" aria-label={`${module.label}: ${label}`} checked={checked} disabled={disabled} className="size-4 accent-(--brand)" onChange={(event) => set(module, [action], event.target.checked)} />
                            {changed && <span className={cx('absolute -top-0.5 -right-0.5', checked ? 'text-good-ink' : 'text-bad-ink')}>{checked ? <Plus size={12} strokeWidth={3} /> : <Minus size={12} strokeWidth={3} />}</span>}
                          </label>
                        </td>
                      )
                    })}
                    <td className="text-center">
                      <input type="checkbox" aria-label={`${module.label}: tümü`} checked={all} disabled={disabled} className="size-4 accent-(--brand)" onChange={(event) => set(module, module.actions, event.target.checked)} />
                    </td>
                  </tr>
                )
              })}
            </Fragment>
          ))}
        </tbody>
      </table>
    </div>
  )
}
