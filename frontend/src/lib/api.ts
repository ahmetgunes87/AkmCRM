export class ApiError extends Error {
  status: number
  fields: Record<string, string>
  constructor(status: number, message: string, fields: Record<string, string> = {}) {
    super(message)
    this.status = status
    this.fields = fields
  }
}

export interface AuthUser {
  id: number
  fullName: string
  email: string
  profilePhoto: string | null
  isAdmin: boolean
  otpEnabled: boolean
  roles: string[]
  permissions: string[]
  /** Parolayı Admin belirledi: kullanıcı kendi parolasını belirleyene kadar başka ekran açılmaz. */
  mustChangePassword: boolean
}

export interface AuthResponse {
  accessToken: { token: string; expirationDate: string }
  user: AuthUser
}

export interface Page<T> {
  items: T[]
  index: number
  size: number
  count: number
  pages: number
  hasPrevious: boolean
  hasNext: boolean
}

type ParamValue = string | number | boolean | null | undefined
export type Params = Record<string, ParamValue | ParamValue[]>

let accessToken: string | null = null
let onSessionLost: () => void = () => {}

export const setAccessToken = (token: string | null) => void (accessToken = token)
export const setSessionLostHandler = (handler: () => void) => void (onSessionLost = handler)

export function toQuery(params: Params = {}): string {
  const query = new URLSearchParams()
  for (const [key, value] of Object.entries(params))
    for (const item of Array.isArray(value) ? value : [value])
      if (item !== undefined && item !== null && item !== '') query.append(key, String(item))
  const text = query.toString()
  return text ? `?${text}` : ''
}

let refreshing: Promise<AuthResponse | null> | null = null

/** Yenileme çerezi tek kullanımlıktır; sekmeler arasında kilitle sıralanır. */
export function refreshSession(): Promise<AuthResponse | null> {
  const run = async () => {
    const response = await fetch('/api/auth/refresh', { method: 'POST' })
    if (!response.ok) return null
    const result = (await response.json()) as AuthResponse
    accessToken = result.accessToken.token
    return result
  }
  refreshing ??= (navigator.locks ? navigator.locks.request('akm-refresh', run) : run())
    .catch(() => null)
    .finally(() => (refreshing = null))
  return refreshing
}

async function toError(response: Response): Promise<ApiError> {
  if (response.status === 429) return new ApiError(429, 'Çok fazla deneme yaptınız. Lütfen bir dakika sonra tekrar deneyin.')
  let body: any = null
  try {
    body = await response.json()
  } catch {
    /* gövde yok */
  }
  const fields: Record<string, string> = {}
  const raw = body?.Errors ?? body?.errors
  if (Array.isArray(raw))
    for (const item of raw) {
      const name: string = item.Property ?? item.property ?? ''
      const last = name.split('.').pop() ?? ''
      fields[last.charAt(0).toLowerCase() + last.slice(1)] = (item.Errors ?? item.errors ?? []).join(' ')
    }
  const message =
    Object.values(fields)[0] ??
    (response.status >= 500 ? 'Sunucuda beklenmeyen bir hata oluştu.' : (body?.detail ?? body?.Detail ?? 'İşlem tamamlanamadı.'))
  return new ApiError(response.status, message, fields)
}

async function send(method: string, path: string, body?: unknown, retry = true): Promise<Response> {
  const headers: Record<string, string> = {}
  if (accessToken) headers.Authorization = `Bearer ${accessToken}`
  let payload: BodyInit | undefined
  if (body instanceof FormData) payload = body
  else if (body !== undefined) {
    headers['Content-Type'] = 'application/json'
    payload = JSON.stringify(body)
  }
  let response: Response
  try {
    response = await fetch(`/api${path}`, { method, headers, body: payload })
  } catch {
    throw new ApiError(0, 'Sunucuya ulaşılamadı. Bağlantınızı kontrol edin.')
  }
  if (response.status === 401 && retry && !path.startsWith('/auth/')) {
    if (await refreshSession()) return send(method, path, body, false)
    onSessionLost()
  }
  if (!response.ok) throw await toError(response)
  return response
}

async function json<T>(method: string, path: string, body?: unknown): Promise<T> {
  const response = await send(method, path, body)
  return (response.status === 204 ? undefined : await response.json()) as T
}

export const api = {
  get: <T>(path: string, params?: Params) => json<T>('GET', path + toQuery(params)),
  post: <T = unknown>(path: string, body?: unknown) => json<T>('POST', path, body),
  put: <T = unknown>(path: string, body?: unknown) => json<T>('PUT', path, body),
  delete: <T = void>(path: string) => json<T>('DELETE', path),
  blob: async (path: string) => (await send('GET', path)).blob(),
}

export async function download(path: string, params: Params, fileName: string) {
  const url = URL.createObjectURL(await api.blob(path + toQuery(params)))
  const link = document.createElement('a')
  link.href = url
  link.download = fileName
  link.click()
  setTimeout(() => URL.revokeObjectURL(url), 10_000)
}

/** Korumalı dosyayı yeni sekmede açar. */
export async function openFile(path: string) {
  // Pencere, açılır pencere engeline takılmamak için tıklama anında açılır.
  const tab = window.open('', '_blank')
  try {
    const url = URL.createObjectURL(await api.blob(`/files/${path}`))
    if (tab) tab.location.href = url
  } catch (error) {
    tab?.close()
    throw error
  }
}

/** Dosya içeren formlar için; tek dosyalı FileList değerlerini açar. */
export function toFormData(values: Record<string, unknown>): FormData {
  const form = new FormData()
  for (const [key, value] of Object.entries(values)) {
    if (value === undefined || value === null || value === '') continue
    if (value instanceof FileList) {
      if (value[0]) form.append(key, value[0])
    } else form.append(key, String(value))
  }
  return form
}
