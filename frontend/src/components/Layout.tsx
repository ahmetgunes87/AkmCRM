import {
  Award, Banknote, FolderOpen, Bell, CalendarDays, CalendarRange, ChartColumn, ChevronDown, ClipboardList, HandCoins, Landmark, LayoutDashboard, LifeBuoy, LogOut,
  Megaphone, Menu, Moon, Package, ReceiptText, ScanLine, ScrollText, ShieldCheck, ShoppingBasket, Sun, UserRound, Users, Vote, WalletCards, X, type LucideIcon,
} from 'lucide-react'
import { Suspense, useEffect, useRef, useState } from 'react'
import { Link, NavLink, Outlet, useLocation } from 'react-router-dom'
import { useAuth, type Permission } from '../lib/auth'
import { CountBadge, NotificationBell, useUnreadCount } from './Notifications'
import { Avatar, cx, IconButton, Spinner } from './ui'

interface Item {
  to: string
  label: string
  icon: LucideIcon
  any?: Permission[] | 'admin'
  end?: boolean
}

const groups: { label?: string; items: Item[] }[] = [
  {
    items: [
      { to: '/', label: 'Kontrol Paneli', icon: LayoutDashboard, end: true },
      { to: '/notifications', label: 'Bildirimler', icon: Bell },
      { to: '/polls', label: 'Anketler', icon: Vote },
      { to: '/tickets', label: 'Destek', icon: LifeBuoy, any: ['Tickets.Read', 'AllTickets.Read'] },
    ],
  },
  {
    label: 'Benim',
    items: [
      { to: '/permits', label: 'İzinlerim', icon: CalendarDays, end: true, any: ['MyPermits.Read'] },
      { to: '/costs', label: 'Masraflarım', icon: ReceiptText, end: true, any: ['MyCosts.Read'] },
      { to: '/advances', label: 'Avanslarım', icon: HandCoins, end: true, any: ['MyAdvances.Read'] },
      { to: '/demands', label: 'Taleplerim', icon: ShoppingBasket, end: true, any: ['MyDemands.Read'] },
    ],
  },
  {
    label: 'Personel',
    items: [
      { to: '/personnel/permits', label: 'Personel İzinleri', icon: CalendarRange, any: ['PersonnelPermits.Read'] },
      { to: '/personnel/costs', label: 'Personel Masrafları', icon: WalletCards, any: ['PersonnelCosts.Read'] },
      { to: '/personnel/advances', label: 'Personel Avansları', icon: Banknote, any: ['PersonnelAdvances.Read'] },
      { to: '/personnel/demands', label: 'Personel Talepleri', icon: ClipboardList, any: ['PersonnelDemands.Read'] },
      { to: '/personnel/files', label: 'Özlük Dosyaları', icon: FolderOpen, any: ['PersonnelFiles.Read'] },
    ],
  },
  {
    label: 'Operasyon',
    items: [
      { to: '/scan-datas', label: 'Tarama Verileri', icon: ScanLine, any: ['ScanDatas.Read', 'AllScanDatas.Read'] },
    ],
  },
  {
    label: 'Yönetim',
    items: [
      { to: '/users', label: 'Kullanıcılar', icon: Users, any: ['Users.Read'] },
      { to: '/roles', label: 'Roller', icon: ShieldCheck, any: 'admin' },
      { to: '/products', label: 'Ürünler', icon: Package, any: ['Products.Read'] },
      { to: '/municipalities', label: 'Belediyeler', icon: Landmark, any: ['Municipalities.Read'] },
      { to: '/announcements', label: 'Duyurular', icon: Megaphone, any: ['Announcements.Read'] },
      { to: '/employees', label: 'Ayın Elemanları', icon: Award, any: ['EmployeesOfTheMonth.Read'] },
      { to: '/collections', label: 'Tahsilat Verileri', icon: ChartColumn, any: ['CollectionDatas.Read'] },
      { to: '/logs', label: 'Loglar', icon: ScrollText, any: ['AuditLogs.Read'] },
    ],
  },
]

function Sidebar() {
  const { can, user } = useAuth()
  const unread = useUnreadCount()
  return (
    <div className="flex h-full flex-col bg-rail text-slate-200">
      <Link to="/" className="flex h-16 shrink-0 items-center gap-3 px-5">
        <img src="/logo.png" alt="" className="size-8" />
        <span className="text-lg font-semibold tracking-tight text-white">Akm Teknik</span>
      </Link>
      <nav className="flex-1 overflow-y-auto px-3 pb-6 [scrollbar-color:#1d4049_transparent]">
        {groups.map((group, i) => {
          const items = group.items.filter((item) => !item.any || (item.any === 'admin' ? user?.isAdmin : can(...item.any)))
          if (!items.length) return null
          return (
            <div key={i} className="mb-1 border-t border-rail-line pt-3 first:border-0 first:pt-1">
              {group.label && <p className="px-3 pb-1.5 text-[13px] text-slate-400">{group.label}</p>}
              {items.map(({ to, label, icon: Icon, end }) => (
                <NavLink key={to} to={to} end={end}
                  className={({ isActive }) => cx('mb-0.5 flex h-10 items-center gap-3 rounded-lg px-3 text-sm transition-colors', isActive ? 'bg-white/12 font-medium text-white' : 'text-slate-300 hover:bg-white/6 hover:text-white')}>
                  <Icon size={18} strokeWidth={1.75} /> {label}
                  {to === '/notifications' && <CountBadge count={unread} className="ml-auto" />}
                </NavLink>
              ))}
            </div>
          )
        })}
      </nav>
    </div>
  )
}

function ThemeToggle() {
  const [dark, setDark] = useState(() => document.documentElement.classList.contains('dark'))
  return (
    <IconButton label={dark ? 'Açık temaya geç' : 'Koyu temaya geç'} onClick={() => {
      document.documentElement.classList.toggle('dark', !dark)
      localStorage.setItem('theme', dark ? 'light' : 'dark')
      setDark(!dark)
    }}>
      {dark ? <Sun size={19} /> : <Moon size={19} />}
    </IconButton>
  )
}

function UserMenu() {
  const { user, logout } = useAuth()
  const [open, setOpen] = useState(false)
  const root = useRef<HTMLDivElement>(null)
  useEffect(() => {
    if (!open) return
    const close = (event: PointerEvent) => !root.current?.contains(event.target as Node) && setOpen(false)
    document.addEventListener('pointerdown', close)
    return () => document.removeEventListener('pointerdown', close)
  }, [open])
  if (!user) return null
  const item = 'flex h-10 w-full items-center gap-3 rounded-lg px-3 text-sm hover:bg-sunken'
  return (
    <div ref={root} className="relative">
      <button type="button" aria-expanded={open} onClick={() => setOpen(!open)} className="flex items-center gap-2.5 rounded-lg py-1 pr-2 pl-1 hover:bg-sunken">
        <Avatar name={user.fullName} photo={user.profilePhoto} size={34} />
        <span className="hidden text-left text-sm leading-tight sm:block">
          <span className="block font-medium">{user.fullName}</span>
          <span className="block text-[13px] text-muted">{user.roles.join(', ')}</span>
        </span>
        <ChevronDown size={15} className="text-muted" />
      </button>
      {open && (
        <div className="absolute right-0 z-30 mt-1 w-56 rounded-xl border border-line bg-surface p-1 shadow-xl">
          <Link to="/account" className={item} onClick={() => setOpen(false)}><UserRound size={17} /> Hesabım</Link>
          <button type="button" className={item} onClick={() => void logout()}><LogOut size={17} /> Oturumu kapat</button>
        </div>
      )}
    </div>
  )
}

export function Layout() {
  const [open, setOpen] = useState(false)
  const { pathname } = useLocation()
  useEffect(() => setOpen(false), [pathname])
  return (
    <div className="min-h-dvh lg:pl-64">
      <aside className="fixed inset-y-0 left-0 z-30 hidden w-64 lg:block"><Sidebar /></aside>
      {open && (
        <div className="fixed inset-0 z-40 lg:hidden">
          <button type="button" aria-label="Menüyü kapat" className="absolute inset-0 bg-black/50" onClick={() => setOpen(false)} />
          <div className="absolute inset-y-0 left-0 w-72 max-w-[85vw]">
            <Sidebar />
            <button type="button" aria-label="Menüyü kapat" onClick={() => setOpen(false)} className="absolute top-4 right-3 p-1 text-slate-300"><X size={20} /></button>
          </div>
        </div>
      )}
      <header className="sticky top-0 z-20 flex h-16 items-center justify-between gap-2 border-b border-line bg-surface px-4 sm:px-6">
        <IconButton label="Menüyü aç" className="lg:invisible" onClick={() => setOpen(true)}><Menu size={20} /></IconButton>
        <div className="flex items-center gap-1"><ThemeToggle /><NotificationBell /><UserMenu /></div>
      </header>
      <main className="mx-auto max-w-[1400px] px-4 py-6 sm:px-6"><Suspense fallback={<Spinner />}><Outlet /></Suspense></main>
    </div>
  )
}
