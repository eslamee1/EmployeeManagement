import { useState } from 'react';
import type { FormEvent } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { ApiError, normalizeFieldErrors } from '../api/client';
import { useAuth } from '../auth/useAuth';
import type { LoginRequest } from '../types/api';

interface LoginLocationState {
  from?: string;
}

export function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [form, setForm] = useState<LoginRequest>({ username: '', password: '' });
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setFormError(null);

    const errors: Record<string, string> = {};
    if (!form.username.trim()) {
      errors.username = 'Username is required.';
    }
    if (!form.password) {
      errors.password = 'Password is required.';
    }

    if (Object.keys(errors).length > 0) {
      setFieldErrors(errors);
      return;
    }

    setFieldErrors({});
    setSubmitting(true);

    try {
      const session = await login({ username: form.username.trim(), password: form.password });
      const state = location.state as LoginLocationState | null;
      navigate(state?.from ?? (session.roles.includes('HR') ? '/employees' : '/payroll'), { replace: true });
    } catch (error) {
      if (error instanceof ApiError) {
        if (error.status === 401) {
          setFormError('The username or password is incorrect.');
        } else {
          setFieldErrors(normalizeFieldErrors(error.fieldErrors));
          setFormError(error.problem?.detail ?? error.message);
        }
      } else {
        setFormError('Unable to reach the API. Check that the backend is running.');
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="login-page">
      <section className="login-card card card-padded">
        <div className="brand brand-login">
          <span className="brand-mark">HR</span>
          <span>
            <span className="brand-name">PeopleOps</span>
            <span className="brand-subtitle">Employee &amp; payroll</span>
          </span>
        </div>

        <h1>Sign in</h1>
        <p className="page-subtitle">
          Sign in with an HR account to manage employees, or an Employee account to view your own
          payslip.
        </p>

        <form className="form" onSubmit={handleSubmit} noValidate>
          {formError ? (
            <div className="alert alert-error" role="alert">
              {formError}
            </div>
          ) : null}

          <div className="form-field">
            <label htmlFor="username">Username</label>
            <input
              id="username"
              value={form.username}
              onChange={(event) => setForm((current) => ({ ...current, username: event.target.value }))}
              autoComplete="username"
              aria-invalid={Boolean(fieldErrors.username)}
            />
            {fieldErrors.username ? (
              <p className="field-error" role="alert">{fieldErrors.username}</p>
            ) : null}
          </div>

          <div className="form-field">
            <label htmlFor="password">Password</label>
            <input
              id="password"
              type="password"
              value={form.password}
              onChange={(event) => setForm((current) => ({ ...current, password: event.target.value }))}
              autoComplete="current-password"
              aria-invalid={Boolean(fieldErrors.password)}
            />
            {fieldErrors.password ? (
              <p className="field-error" role="alert">{fieldErrors.password}</p>
            ) : null}
          </div>

          <button type="submit" className="button button-primary" disabled={submitting}>
            {submitting ? 'Signing in…' : 'Sign in'}
          </button>
        </form>

        <div className="login-hint">
          <strong>Demo accounts</strong>
          <p><code>hr</code> / <code>Demo.HR.2026!</code> — full access</p>
          <p><code>emp</code> / <code>Demo.Employee.2026!</code> — own payslip only</p>
        </div>
      </section>
    </div>
  );
}
