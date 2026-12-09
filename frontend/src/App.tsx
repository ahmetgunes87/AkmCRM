import { lazy, type ReactNode } from 'react'
import { Link, Route, Routes, useLocation } from 'react-router-dom'
import { Layout } from './components/Layout'
import { Empty, Spinner } from './components/ui'
import { useAuth, type Permission } from './lib/auth'
import { AccountPage as Account, ForcedPasswordChange } from './pages/Account'
import { LoginPage, ResetPasswordPage } from './pages/Login'

const page = <K extends string>(load: () => Promise<Record<K, React.ComponentType>>, name: K) => lazy(async () => ({ default: (await load())[name] }))

const Dashboard = page(() => import('./pages/Dashboard'), 'DashboardPage')
const MyPermits = page(() => import('./pages/Permits'), 'MyPermitsPage')
const PersonnelPermits = page(() => import('./pages/Permits'), 'PersonnelPermitsPage')
const PermitTable = page(() => import('./pages/Permits'), 'PermitTablePage')
const MyCosts = page(() => import('./pages/Costs'), 'MyCostsPage')
const PersonnelCosts = page(() => import('./pages/Costs'), 'PersonnelCostsPage')
const MyAdvances = page(() => import('./pages/Advances'), 'MyAdvancesPage')
const PersonnelAdvances = page(() => import('./pages/Advances'), 'PersonnelAdvancesPage')
const MyDemands = page(() => import('./pages/Demands'), 'MyDemandsPage')
const PersonnelDemands = page(() => import('./pages/Demands'), 'PersonnelDemandsPage')
const PersonnelFiles = page(() => import('./pages/PersonnelFiles'), 'PersonnelFilesPage')
const PersonnelFileDetail = page(() => import('./pages/PersonnelFiles'), 'PersonnelFileDetailPage')
const Products = page(() => import('./pages/Products'), 'ProductsPage')
const Municipalities = page(() => import('./pages/Municipalities'), 'MunicipalitiesPage')
const ScanDatas = page(() => import('./pages/ScanDatas'), 'ScanDatasPage')
const ScanDataForm = page(() => import('./pages/ScanDatas'), 'ScanDataFormPage')
const Roles = page(() => import('./pages/Roles'), 'RolesPage')
const Users = page(() => import('./pages/Users'), 'UsersPage')
const UserEdit = page(() => import('./pages/Users'), 'UserEditPage')
const Announcements = page(() => import('./pages/Announcements'), 'AnnouncementsPage')
const Employees = page(() => import('./pages/MonthlyImages'), 'EmployeesPage')
const Collections = page(() => import('./pages/MonthlyImages'), 'CollectionsPage')
const Tickets = page(() => import('./pages/Tickets'), 'TicketsPage')
const TicketDetail = page(() => import('./pages/Tickets'), 'TicketDetailPage')
const Notifications = page(() => import('./pages/Notifications'), 'NotificationsPage')
const Polls = page(() => import('./pages/Polls'), 'PollsPage')
const Logs = page(() => import('./pages/Logs'), 'LogsPage')


function Guard({ any, children }: { any: Permission[] | 'admin'; children: ReactNode }) {
  const { can, user } = useAuth()
  if (any === 'admin' ? !user?.isAdmin : !can(...any)) return <Empty title="Bu sayfaya erişim yetkiniz yok" hint="Erişmeniz gerekiyorsa sistem yöneticinizle iletişime geçin." />
  return children
}

export function App() {
  const { ready, user } = useAuth()
  const { pathname } = useLocation()
  if (pathname === '/reset-password') return <ResetPasswordPage />
  if (!ready) return <div className="flex min-h-dvh items-center justify-center"><Spinner /></div>
  if (!user) return <LoginPage />
  if (user.mustChangePassword) return <ForcedPasswordChange />

  const guard = (any: Permission[] | 'admin', element: ReactNode) => <Guard any={any}>{element}</Guard>
  return (
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Dashboard />} />
          <Route path="account/*" element={<Account />} />
          <Route path="notifications" element={<Notifications />} />
          <Route path="polls" element={<Polls />} />
          <Route path="permits" element={guard(['MyPermits.Read'], <MyPermits />)} />
          <Route path="costs" element={guard(['MyCosts.Read'], <MyCosts />)} />
          <Route path="advances" element={guard(['MyAdvances.Read'], <MyAdvances />)} />
          <Route path="demands" element={guard(['MyDemands.Read'], <MyDemands />)} />
          <Route path="personnel/permits" element={guard(['PersonnelPermits.Read'], <PersonnelPermits />)} />
          <Route path="personnel/permits/table" element={guard(['PermitTable.Read'], <PermitTable />)} />
          <Route path="personnel/costs" element={guard(['PersonnelCosts.Read'], <PersonnelCosts />)} />
          <Route path="personnel/advances" element={guard(['PersonnelAdvances.Read'], <PersonnelAdvances />)} />
          <Route path="personnel/demands" element={guard(['PersonnelDemands.Read'], <PersonnelDemands />)} />
          <Route path="personnel/files" element={guard(['PersonnelFiles.Read'], <PersonnelFiles />)} />
          <Route path="personnel/files/:userId" element={guard(['PersonnelFiles.Read'], <PersonnelFileDetail />)} />
          <Route path="products" element={guard(['Products.Read'], <Products />)} />
          <Route path="municipalities" element={guard(['Municipalities.Read'], <Municipalities />)} />
          <Route path="scan-datas" element={guard(['ScanDatas.Read', 'AllScanDatas.Read'], <ScanDatas />)} />
          <Route path="scan-datas/:id" element={guard(['ScanDatas.Create', 'ScanDatas.Update', 'AllScanDatas.Update'], <ScanDataForm />)} />
          <Route path="users" element={guard(['Users.Read'], <Users />)} />
          <Route path="users/:id/*" element={guard(['Users.Read'], <UserEdit />)} />
          <Route path="announcements" element={guard(['Announcements.Read'], <Announcements />)} />
          <Route path="employees" element={guard(['EmployeesOfTheMonth.Read'], <Employees />)} />
          <Route path="collections" element={guard(['CollectionDatas.Read'], <Collections />)} />
          <Route path="tickets" element={guard(['Tickets.Read', 'AllTickets.Read'], <Tickets />)} />
          <Route path="tickets/:id" element={guard(['Tickets.Read', 'AllTickets.Read'], <TicketDetail />)} />
          <Route path="logs" element={guard(['AuditLogs.Read'], <Logs />)} />
          <Route path="roles" element={guard('admin', <Roles />)} />
          <Route path="*" element={<Empty title="Sayfa bulunamadı" action={<Link to="/" className="text-sm font-medium text-brand">Kontrol paneline dön</Link>} />} />
        </Route>
      </Routes>
  )
}
