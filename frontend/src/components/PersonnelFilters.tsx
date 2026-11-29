import { Download } from 'lucide-react'
import { useState, type ReactNode } from 'react'
import { download } from '../lib/api'
import { showError, useUserLookup, type ListState } from '../lib/queries'
import { DateRange, FilterSelect, MultiSelect, statusOptions } from './form'
import { Button } from './ui'

/** Personel listelerinin ortak filtreleri ve Excel dışa aktarımı. */
export function PersonnelFilters<T>({ list, exportPath, fileName, children }: { list: ListState<T>; exportPath: string; fileName: string; children?: ReactNode }) {
  const users = useUserLookup()
  const { filters, setFilters } = list
  return (
    <>
      {children}
      <MultiSelect label="Personel" options={users.map((x) => ({ id: x.id, name: x.fullName, muted: !x.isActive }))} value={(filters.userIds as number[]) ?? []} onChange={(userIds) => setFilters({ userIds })} />
      <FilterSelect label="Tüm durumlar" options={statusOptions} value={(filters.status as string) ?? ''} onChange={(status) => setFilters({ status })} />
      <DateRange start={(filters.startDate as string) ?? ''} end={(filters.endDate as string) ?? ''} onChange={(startDate, endDate) => setFilters({ startDate, endDate })} />
      <ExportButton path={exportPath} fileName={fileName} list={list} />
    </>
  )
}

export function ExportButton<T>({ path, fileName, list }: { path: string; fileName: string; list: ListState<T> }) {
  const [busy, setBusy] = useState(false)
  return (
    <Button variant="secondary" loading={busy} icon={<Download size={16} />} className="sm:ml-auto" onClick={async () => {
      setBusy(true)
      try {
        await download(path, list.exportParams, fileName)
      } catch (error) {
        showError(error)
      } finally {
        setBusy(false)
      }
    }}>Excel</Button>
  )
}
