import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useDeferredValue, useState } from 'react'
import { toast } from 'sonner'
import { api, ApiError, type Page, type Params } from './api'

export interface LookupItem {
  id: number
  name: string
}
export interface UserLookup {
  id: number
  fullName: string
  isActive: boolean
}
export interface Enums {
  permitTypes: LookupItem[]
  costTypes: LookupItem[]
  vatRates: LookupItem[]
  tagColors: LookupItem[]
  experiences: LookupItem[]
  dataTypes: LookupItem[]
  months: LookupItem[]
  priorities: LookupItem[]
  personnelDocumentTypes: LookupItem[]
}

const static_ = { staleTime: 60 * 60_000 }
const emptyEnums: Enums = {
  permitTypes: [], costTypes: [], vatRates: [], tagColors: [], experiences: [], dataTypes: [], months: [],
  priorities: [], personnelDocumentTypes: [],
}

export const useEnums = () => useQuery({ queryKey: ['enums'], queryFn: () => api.get<Enums>('/lookups/enums'), ...static_ }).data ?? emptyEnums
export const nameOf = (items: LookupItem[], id?: number | null) => items.find((x) => x.id === id)?.name ?? '-'

export const useCities = () => useQuery({ queryKey: ['cities'], queryFn: () => api.get<LookupItem[]>('/lookups/cities'), ...static_ }).data ?? []
/** Belediye tanımlarken kullanılan tüm iller. */
export const useAllCities = () => useQuery({ queryKey: ['cities', 'all'], queryFn: () => api.get<LookupItem[]>('/lookups/cities', { all: true }), ...static_ }).data ?? []
export const useMunicipalities = (enabled = true) =>
  useQuery({ queryKey: ['municipalities', 'lookup'], queryFn: () => api.get<{ townId: number; name: string; status: boolean }[]>('/lookups/municipalities'), enabled, staleTime: 5 * 60_000 }).data ?? []
export const useTowns = (cityId: number) =>
  useQuery({ queryKey: ['towns', cityId], queryFn: () => api.get<LookupItem[]>(`/lookups/cities/${cityId}/towns`), enabled: cityId > 0, ...static_ }).data ?? []
export const useDistricts = (townId: number) =>
  useQuery({ queryKey: ['districts', townId], queryFn: () => api.get<LookupItem[]>(`/lookups/towns/${townId}/districts`), enabled: townId > 0, ...static_ }).data ?? []
export const useDepartments = () => useQuery({ queryKey: ['departments'], queryFn: () => api.get<LookupItem[]>('/lookups/departments'), ...static_ }).data ?? []
export const useActiveProducts = () => useQuery({ queryKey: ['products', 'active'], queryFn: () => api.get<LookupItem[]>('/products/active') }).data ?? []
export const useUserLookup = (params: Params = {}, enabled = true) =>
  useQuery({ queryKey: ['user-lookup', params], queryFn: () => api.get<UserLookup[]>('/users/lookup', params), enabled, staleTime: 5 * 60_000 }).data ?? []

/** Sayfalı, aranabilir liste durumu. Filtre değişince ilk sayfaya döner. */
export function useList<T>(resource: string, path: string, initial: Params = {}) {
  const [pageIndex, setPageIndex] = useState(0)
  const [search, setSearch] = useState('')
  const [filters, setFilterState] = useState<Params>(initial)
  const deferredSearch = useDeferredValue(search.trim())
  const params: Params = { ...filters, search: deferredSearch, pageIndex, pageSize: 25 }
  const query = useQuery({
    queryKey: [resource, path, params],
    queryFn: () => api.get<Page<T>>(path, params),
    placeholderData: keepPreviousData,
  })
  return {
    query,
    page: query.data,
    pageIndex,
    setPageIndex,
    search,
    setSearch: (value: string) => {
      setSearch(value)
      setPageIndex(0)
    },
    filters,
    setFilters: (patch: Params) => {
      setFilterState((current) => ({ ...current, ...patch }))
      setPageIndex(0)
    },
    /** Dışa aktarım için sayfalamasız parametreler. */
    exportParams: { ...filters, search: deferredSearch } as Params,
  }
}
export type ListState<T> = ReturnType<typeof useList<T>>

export const showError = (error: unknown) => void toast.error(error instanceof ApiError ? error.message : 'Beklenmeyen bir hata oluştu.')

/** Başarılı olduğunda ilgili kaynakları tazeler ve bildirim gösterir. */
export function useAction<V = void, R = unknown>(
  run: (variables: V) => Promise<R>,
  options: { invalidate?: string[]; success?: string; onSuccess?: (result: R) => void; silentError?: boolean },
) {
  const client = useQueryClient()
  const refresh = () => {
    for (const key of [...(options.invalidate ?? []), 'dashboard']) void client.invalidateQueries({ queryKey: [key] })
  }
  return useMutation({
    mutationFn: run,
    onSuccess: (result) => {
      refresh()
      if (options.success) toast.success(options.success)
      options.onSuccess?.(result)
    },
    onError: (error) => {
      // Kayıt başkası tarafından değiştirilmiş: yeniden açıldığında güncel hali görünsün.
      if (error instanceof ApiError && error.status === 409) refresh()
      if (!options.silentError) showError(error)
    },
  })
}
