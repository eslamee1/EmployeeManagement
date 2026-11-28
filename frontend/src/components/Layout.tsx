import { NavLink, Outlet } from 'react-router-dom';
import { ReceiptIcon, UsersIcon } from './Icons';

export function Layout() {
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
          <NavLink
            to="/employees"
            className={({ isActive }) => (isActive ? 'nav-link is-active' : 'nav-link')}
          >
            <UsersIcon />
            Employees
          </NavLink>
          <NavLink
            to="/payroll"
            className={({ isActive }) => (isActive ? 'nav-link is-active' : 'nav-link')}
          >
            <ReceiptIcon />
            Payslips
          </NavLink>
        </nav>

        <div className="sidebar-footer">
          <p>Assessment build</p>
          <p>ASP.NET Core + React</p>
        </div>
      </aside>

      <main className="main">
        <Outlet />
      </main>
    </div>
  );
}
