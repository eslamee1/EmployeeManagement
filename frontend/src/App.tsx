import { BrowserRouter, Link, Navigate, Route, Routes } from 'react-router-dom';
import { RequireAuth } from './auth/RequireAuth';
import { Layout } from './components/Layout';
import { EmployeesPage } from './pages/EmployeesPage';
import { LoginPage } from './pages/LoginPage';
import { PayrollPage } from './pages/PayrollPage';

function NotFound() {
  return (
    <div className="page">
      <section className="card card-padded">
        <div className="payroll-placeholder">
          <h1>Page not found</h1>
          <p>The page you requested does not exist.</p>
          <Link className="button button-primary" to="/employees">
            Back to employees
          </Link>
        </div>
      </section>
    </div>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route
          element={
            <RequireAuth>
              <Layout />
            </RequireAuth>
          }
        >
          <Route index element={<Navigate to="/employees" replace />} />
          <Route
            path="employees"
            element={
              <RequireAuth hrOnly>
                <EmployeesPage />
              </RequireAuth>
            }
          />
          <Route path="payroll" element={<PayrollPage />} />
          <Route path="*" element={<NotFound />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
