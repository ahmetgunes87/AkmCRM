import { useQuery } from '@tanstack/react-query'
import { Pencil, Plus, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { CheckField, FormActions, TextField, useApiForm } from '../components/form'
import { Badge, Button, Card, Confirm, Empty, ErrorState, IconButton, Modal, PageHeader, Spinner, Table } from '../components/ui'
import { api } from '../lib/api'
import { fmtNumber } from '../lib/format'
import { useAuth } from '../lib/auth'
import { useAction } from '../lib/queries'

interface Product {
  id: number
  productName: string
  stock: number
  order: number
  status: boolean
}

function ProductForm({ product, onClose }: { product?: Product; onClose: () => void }) {
  const save = useAction((body: object) => (product ? api.put(`/products/${product.id}`, body) : api.post('/products', body)), {
    invalidate: ['products'], success: product ? 'Ürün güncellendi.' : 'Ürün eklendi.', onSuccess: onClose, silentError: true,
  })
  const { form, onSubmit, submitting } = useApiForm(
    { productName: product?.productName ?? '', stock: product?.stock ?? 0, order: product?.order ?? 1, status: product?.status ?? true }, (values) => save.mutateAsync(values))
  return (
    <Modal title={product ? 'Ürünü düzenle' : 'Ürün ekle'} onClose={onClose}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <TextField form={form} name="productName" label="Ürün adı" required />
        <TextField form={form} name="stock" type="number" label="Stok miktarı" required />
        {product && <TextField form={form} name="order" type="number" label="Sıra" required />}
        <CheckField form={form} name="status" label="Talep edilebilir" />
        <FormActions submitting={submitting} onCancel={onClose} />
      </form>
    </Modal>
  )
}

export function ProductsPage() {
  const { can } = useAuth()
  const { data, error, isPending } = useQuery({ queryKey: ['products', 'all'], queryFn: () => api.get<Product[]>('/products') })
  const [editing, setEditing] = useState<Product | 'new'>()
  const [deleting, setDeleting] = useState<Product>()
  const remove = useAction((id: number) => api.delete(`/products/${id}`), { invalidate: ['products'], success: 'Ürün silindi.', onSuccess: () => setDeleting(undefined) })
  return (
    <>
      <PageHeader title="Ürünler" description="Personelin talep edebileceği ürünler ve stok miktarları." actions={can('Products.Create') && <Button icon={<Plus size={17} />} onClick={() => setEditing('new')}>Ürün ekle</Button>} />
      <Card>
        {isPending ? <Spinner /> : error ? <ErrorState error={error} /> : !data.length ? <Empty title="Henüz ürün yok" /> : (
          <Table rows={data} rowKey={(x) => x.id} onRowClick={can('Products.Update') ? setEditing : undefined} columns={[
            { header: 'Sıra', cell: (x) => x.order, className: 'w-20 tabular-nums text-muted' },
            { header: 'Ürün adı', cell: (x) => <span className="font-medium">{x.productName}</span> },
            { header: 'Stok', align: 'right', cell: (x) => <span className={x.stock === 0 ? 'font-medium text-bad-ink' : ''}>{fmtNumber(x.stock)}</span> },
            { header: 'Durum', cell: (x) => (x.status ? <Badge tone="good">Aktif</Badge> : <Badge>Pasif</Badge>) },
            {
              header: '', align: 'right', className: 'whitespace-nowrap', cell: (x) => (
                <>
                  {can('Products.Update') && <IconButton label="Düzenle" onClick={() => setEditing(x)}><Pencil size={17} /></IconButton>}
                  {can('Products.Delete') && <IconButton label="Sil" onClick={() => setDeleting(x)}><Trash2 size={17} /></IconButton>}
                </>
              ),
            },
          ]} />
        )}
      </Card>
      {editing && <ProductForm product={editing === 'new' ? undefined : editing} onClose={() => setEditing(undefined)} />}
      {deleting && <Confirm title="Ürünü sil" message={`${deleting.productName} silinecek. Geçmiş taleplerde adı görünmeye devam eder.`} loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(undefined)} />}
    </>
  )
}
