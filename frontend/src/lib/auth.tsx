import { useQuery, useQueryClient } from '@tanstack/react-query'
import { createContext, use, useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { api, refreshSession, setAccessToken, setSessionLostHandler, type AuthResponse, type AuthUser } from './api'

/** "PersonnelCosts.Read" gibi; sunucudaki PermissionCatalog ile aynı anahtarlar kullanılır. */
export type Permission = `${string}.${'Read' | 'Create' | 'Update' | 'Delete'}`

interface AuthState {
  ready: boolean
  user: AuthUser | null
  /** Doğrulama kodu gerekiyorsa false döner. */
  login: (email: string, password: string, rememberMe: boolean, code?: string) => Promise<boolean>
  logout: () => Promise<void>
  updateUser: (patch: Partial<AuthUser>) => void
  /** Verilen yetkilerden en az birine sahip mi? Admin her şeye yetkilidir. */
  can: (...permissions: Permission[]) => boolean
}

const AuthContext = createContext<AuthState>(null!)
export const useAuth = () => use(AuthContext)

export function AuthProvider({ children }: { children: ReactNode }) {
  const queryClient = useQueryClient()
  const [ready, setReady] = useState(false)
  const [user, setUser] = useState<AuthUser | null>(null)

  const apply = useCallback((result: AuthResponse | null) => {
    setAccessToken(result?.accessToken.token ?? null)
    setUser(result?.user ?? null)
  }, [])

  const clear = useCallback(() => {
    apply(null)
    queryClient.clear()
  }, [apply, queryClient])

  useEffect(() => {
    setSessionLostHandler(clear)
    refreshSession().then((result) => {
      apply(result)
      setReady(true)
    })
  }, [apply, clear])

  // Admin yetkiyi değiştirdiğinde menü, sekmeye dönünce veya en geç bir dakikada güncellenir.
  const me = useQuery({
    queryKey: ['me', user?.id], queryFn: () => api.get<AuthUser>('/account/me'), enabled: !!user, staleTime: 30_000, refetchInterval: 60_000, refetchOnWindowFocus: true,
  })
  useEffect(() => {
    if (me.data) setUser((current) => (current?.id === me.data.id ? me.data : current))
  }, [me.data])

  const value = useMemo<AuthState>(
    () => ({
      ready,
      user,
      login: async (email, password, rememberMe, code) => {
        const result = await api.post<AuthResponse | { requiresCode: true }>('/auth/login', { email, password, rememberMe, authenticatorCode: code })
        if ('requiresCode' in result) return false
        queryClient.clear()
        apply(result)
        return true
      },
      logout: async () => {
        await api.post('/auth/logout').catch(() => {})
        clear()
      },
      updateUser: (patch) => setUser((current) => (current ? { ...current, ...patch } : current)),
      can: (...permissions) => !!user && (user.isAdmin || permissions.some((x) => user.permissions.includes(x))),
    }),
    [ready, user, apply, clear, queryClient],
  )
  return <AuthContext value={value}>{children}</AuthContext>
}
