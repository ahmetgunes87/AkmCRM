import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { api } from '../lib/api'
import { useAction } from '../lib/queries'
import { PermissionMatrix, type PermissionModule } from './PermissionMatrix'
import { Badge, Button, Card, Confirm, ErrorState, Spinner } from './ui'

export interface Role {
  id: number
  name: string
  description: string
  isAdmin: boolean
  userCount: number
  claims: string[]
}
interface UserPermissions {
  roleIds: number[]
  overrides: { claim: string; isGranted: boolean }[]
}

export const usePermissionCatalog = () => useQuery({ queryKey: ['permissions', 'catalog'], queryFn: () => api.get<PermissionModule[]>('/permissions/catalog'), staleTime: Infinity })
export const useRoles = () => useQuery({ queryKey: ['permissions', 'roles'], queryFn: () => api.get<Role[]>('/permissions/roles') })

const templateOf = (roles: Role[], ids: number[]) => new Set(roles.filter((x) => ids.includes(x.id)).flatMap((x) => x.claims))

function Editor({ userId, catalog, roles, saved }: { userId: number; catalog: PermissionModule[]; roles: Role[]; saved: UserPermissions }) {
  const [roleIds, setRoleIds] = useState(saved.roleIds)
  const [claims, setClaims] = useState(() => {
    const result = templateOf(roles, saved.roleIds)
    for (const x of saved.overrides) result[x.isGranted ? 'add' : 'delete'](x.claim)
    return result
  })
  const save = useAction(() => api.put(`/permissions/users/${userId}`, { roleIds, claims: [...claims] }), { invalidate: ['permissions', 'users', 'user-lookup', 'me'], success: 'Yetkiler güncellendi.' })
  const template = templateOf(roles, roleIds)
  const isAdmin = roles.some((x) => x.isAdmin && roleIds.includes(x.id))
  const differences = [...claims].filter((x) => !template.has(x)).length + [...template].filter((x) => !claims.has(x)).length

  /** Rol değişince kullanıcıya özel ekleme ve kaldırmalar korunur. */
  const changeRoles = (ids: number[]) => {
    const next = templateOf(roles, ids)
    for (const x of claims) if (!template.has(x)) next.add(x)
    for (const x of template) if (!claims.has(x)) next.delete(x)
    setRoleIds(ids)
    setClaims(next)
  }

  return (
    <div className="space-y-5">
      <Card title="Roller">
        <div className="grid gap-2 p-5 sm:grid-cols-2 lg:grid-cols-3">
          {roles.map((role) => (
            <label key={role.id} className="flex items-start gap-3 rounded-lg border border-line px-4 py-3 text-sm has-checked:border-brand has-checked:bg-brand-soft">
              <input type="checkbox" className="mt-0.5 size-4 shrink-0 accent-(--brand)" checked={roleIds.includes(role.id)} onChange={(event) => changeRoles(event.target.checked ? [...roleIds, role.id] : roleIds.filter((x) => x !== role.id))} />
              <span className="min-w-0 wrap-anywhere">
                <span className="font-medium">{role.name}</span>
                {role.description && <span className="mt-0.5 block text-[13px] text-muted">{role.description}</span>}
              </span>
            </label>
          ))}
        </div>
      </Card>
      <Card title="Modül yetkileri" action={!isAdmin && differences > 0 && (
        <span className="flex items-center gap-3"><Badge tone="info">{differences} özel yetki</Badge><Button size="sm" variant="secondary" onClick={() => setClaims(template)}>Şablona döndür</Button></span>
      )}>
        {isAdmin ? <p className="p-5 text-sm text-muted">Admin rolü tüm modüllerde tam yetkilidir.</p> : (
          <>
            <p className="px-5 pt-4 pb-1 text-sm text-muted">Rollerden gelen yetkiler işaretlidir. Yaptığınız değişiklikler yalnızca bu kullanıcıya uygulanır.</p>
            <PermissionMatrix modules={catalog} value={claims} template={template} onChange={setClaims} />
          </>
        )}
      </Card>
      <div className="sticky bottom-0 flex items-center justify-end gap-3 border-t border-line bg-canvas py-3">
        {!roleIds.length && <span className="text-sm text-muted">En az bir rol seçin.</span>}
        <Button disabled={!roleIds.length} loading={save.isPending} onClick={() => save.mutate()}>Yetkileri kaydet</Button>
      </div>
    </div>
  )
}

function ResetOtp({ userId }: { userId: number }) {
  const [open, setOpen] = useState(false)
  const reset = useAction(() => api.delete(`/permissions/users/${userId}/otp`), { success: 'İki aşamalı doğrulama sıfırlandı.', onSuccess: () => setOpen(false) })
  return (
    <Card title="İki aşamalı doğrulama" className="mb-5" action={<Button size="sm" variant="secondary" onClick={() => setOpen(true)}>Sıfırla</Button>}>
      <p className="px-5 py-4 text-sm text-muted">Kullanıcı telefonunu kaybettiyse sıfırlayın; parolasıyla girip yeniden kurabilir.</p>
      {open && <Confirm title="Doğrulamayı sıfırla" message="Kullanıcının iki aşamalı doğrulaması kapatılacak ve oturumları sonlandırılacak." confirmLabel="Sıfırla" loading={reset.isPending} onConfirm={() => reset.mutate()} onClose={() => setOpen(false)} />}
    </Card>
  )
}

export function UserPermissionsPanel({ userId }: { userId: number }) {
  const catalog = usePermissionCatalog()
  const roles = useRoles()
  const saved = useQuery({ queryKey: ['permissions', 'user', userId], queryFn: () => api.get<UserPermissions>(`/permissions/users/${userId}`), gcTime: 0 })
  const error = catalog.error ?? roles.error ?? saved.error
  if (error) return <ErrorState error={error} />
  if (!catalog.data || !roles.data || !saved.data) return <Spinner />
  return <><ResetOtp userId={userId} /><Editor key={saved.dataUpdatedAt} userId={userId} catalog={catalog.data} roles={roles.data} saved={saved.data} /></>
}
