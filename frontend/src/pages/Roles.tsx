import { Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { TextArea, TextField, useApiForm } from '../components/form'
import { PermissionMatrix, type PermissionModule } from '../components/PermissionMatrix'
import { Badge, Button, Card, Confirm, ErrorState, IconButton, Modal, PageHeader, Spinner, Table } from '../components/ui'
import { usePermissionCatalog, useRoles, type Role } from '../components/UserPermissions'
import { api } from '../lib/api'
import { useAction } from '../lib/queries'

function RoleForm({ role, catalog, onClose }: { role?: Role; catalog: PermissionModule[]; onClose: () => void }) {
  const [claims, setClaims] = useState(() => new Set(role?.claims))
  const save = useAction((body: object) => (role ? api.put(`/permissions/roles/${role.id}`, body) : api.post('/permissions/roles', body)), {
    invalidate: ['permissions', 'departments', 'me'], success: role ? 'Rol şablonu güncellendi.' : 'Rol eklendi.', onSuccess: onClose, silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm({ name: role?.name ?? '', description: role?.description ?? '' }, (values) => save.mutateAsync({ ...values, claims: [...claims] }))
  return (
    <Modal title={role ? `${role.name} şablonu` : 'Rol ekle'} wide onClose={onClose}>
      <form onSubmit={onSubmit} noValidate>
        <TextField form={form} name="name" label="Rol adı" required className="max-w-sm" />
        <TextArea form={form} name="description" label="Açıklama" rows={3} placeholder="Bu roldekiler neler yapabilir?" rules={{ maxLength: { value: 300, message: 'Açıklama en fazla 300 karakter olabilir.' } }} className="mt-4" />
        {role && role.userCount > 0 && <p className="mt-3 text-sm text-muted">Değişiklik bu roldeki {role.userCount} aktif kullanıcıya hemen yansır. Kullanıcıya özel yetkiler korunur.</p>}
        <div className="-mx-5 mt-4 border-y border-line"><PermissionMatrix modules={catalog} value={claims} onChange={setClaims} /></div>
        <div className="mt-5 flex items-center justify-end gap-2">
          {!claims.size && <span className="mr-2 text-sm text-muted">En az bir yetki seçin.</span>}
          <Button variant="secondary" onClick={onClose}>Vazgeç</Button>
          <Button type="submit" loading={submitting} disabled={!claims.size}>Kaydet</Button>
        </div>
      </form>
    </Modal>
  )
}

export function RolesPage() {
  const catalog = usePermissionCatalog()
  const roles = useRoles()
  const [editing, setEditing] = useState<Role | 'new'>()
  const [deleting, setDeleting] = useState<Role>()
  const remove = useAction((id: number) => api.delete(`/permissions/roles/${id}`), { invalidate: ['permissions', 'departments'], success: 'Rol silindi.', onSuccess: () => setDeleting(undefined) })
  const error = catalog.error ?? roles.error
  const edit = (role: Role) => !role.isAdmin && setEditing(role)
  return (
    <>
      <PageHeader title="Roller" description="Roller standart yetki şablonudur. Kişiye özel yetkiler kullanıcı sayfasındaki Yetkiler sekmesinden verilir."
        actions={<Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Rol ekle</Button>} />
      <Card>
        {error ? <ErrorState error={error} /> : !roles.data || !catalog.data ? <Spinner /> : (
          <Table rows={roles.data} rowKey={(x) => x.id} onRowClick={edit} columns={[
            { header: 'Rol', cell: (x) => (
              <div className="max-w-2xl wrap-anywhere">
                <span className="font-medium">{x.name}</span>
                {x.description && <p className="mt-0.5 text-[13px] text-muted">{x.description}</p>}
              </div>
            ) },
            { header: 'Yetki', className: 'whitespace-nowrap', cell: (x) => (x.isAdmin ? <Badge tone="brand">Tam yetki</Badge> : `${x.claims.length} işlem`) },
            { header: 'Aktif kullanıcı', align: 'right', cell: (x) => x.userCount },
            { header: '', align: 'right', cell: (x) => !x.isAdmin && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton> },
          ]} />
        )}
      </Card>
      {editing && catalog.data && <RoleForm role={editing === 'new' ? undefined : editing} catalog={catalog.data} onClose={() => setEditing(undefined)} />}
      {deleting && <Confirm title="Rolü sil" message={`${deleting.name} rolü silinecek. Kullanıcılara atanmış roller silinemez.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
