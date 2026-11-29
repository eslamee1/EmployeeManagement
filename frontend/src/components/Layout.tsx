import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';
import { ReceiptIcon, UsersIcon } from './Icons';

export function Layout() {
  const { session, isHr, logout } = useAuth();

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-mark">HR</span>
          <span>
            <span className="brand-name">PeopleOps</span>
            <span className="brand-subtitle">Employee &amp; payroll</span>
          </span>
        </div>

        <nav className="nav" aria-label="Main navigation">
          {isHr ? (
            <NavLink
              to="/employees"
              className={({ isActive }) => (isActive ? 'nav-link is-active' : 'nav-link')}
            >
              <UsersIcon />
              Employees
            </NavLink>
          ) : null}
          <NavLink
            to="/payroll"
            className={({ isActive }) => (isActive ? 'nav-link is-active' : 'nav-link')}
          >
            <ReceiptIcon />
            {isHr ? 'Payslips' : 'My payslip'}
          </NavLink>
          {isHr ? (
            <NavLink
              to="/admin/users"
              className={({ isActive }) => (isActive ? 'nav-link is-active' : 'nav-link')}
            >
              <UsersIcon />
              Admin
            </NavLink>
          ) : null}
        </nav>

        <div className="sidebar-footer">
          <div className="user-card">
            <span className="user-avatar" aria-hidden="true">
              {session?.username.slice(0, 2).toUpperCase() ?? '??'}
            </span>
            <span>
              <span className="user-name">{session?.displayName ?? session?.username}</span>
              <span className="user-role">{session?.roles.join(', ')}</span>
            </span>
          </div>
          <button type="button" className="button button-ghost button-small" onClick={logout}>
            Sign out
          </button>
        </div>
      </aside>

      <main className="main">
        <Outlet />
      </main>
    </div>
  );
}
