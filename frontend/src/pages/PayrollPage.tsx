import { useEffect, useMemo, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { ApiError } from '../api/client';
import { fetchEmployees } from '../api/employees';
import { fetchPayslip } from '../api/payroll';
import { useAuth } from '../auth/useAuth';
import { ErrorAlert } from '../components/ErrorAlert';
import { Spinner } from '../components/Spinner';
import { PayslipView } from '../features/payroll/PayslipView';
import type { Employee, Payslip } from '../types/api';
import { currentMonth, formatMonth } from '../utils/format';

const monthPattern = /^\d{4}-(0[1-9]|1[0-2])$/;

interface PayslipError {
  title: string;
  message: string;
  traceId?: string;
}

export function PayrollPage() {
  const [searchParams] = useSearchParams();
  const { isHr, session } = useAuth();
  const requestedEmployeeId = Number(searchParams.get('employeeId'));
  const ownEmployeeId = session?.employeeId ?? null;

  const [employees, setEmployees] = useState<Employee[]>([]);
  const [employeesLoading, setEmployeesLoading] = useState(isHr);
  const [employeesError, setEmployeesError] = useState<string | null>(null);

  const [selectedId, setSelectedId] = useState<number | ''>(isHr ? '' : (ownEmployeeId ?? ''));
  const [month, setMonth] = useState(currentMonth());

  const [payslip, setPayslip] = useState<Payslip | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<PayslipError | null>(null);
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});

  useEffect(() => {
    if (!isHr) {
      setSelectedId(ownEmployeeId ?? '');
      return;
    }

    let cancelled = false;
    setEmployeesLoading(true);

    fetchEmployees({ pageNumber: 1, pageSize: 100 })
      .then((result) => {
        if (cancelled) {
          return;
        }

        setEmployees(result.items);

        const preferred = result.items.find((employee) => employee.id === requestedEmployeeId);
        setSelectedId(preferred?.id ?? result.items[0]?.id ?? '');
      })
      .catch((caught: unknown) => {
        if (!cancelled) {
          setEmployeesError(
            caught instanceof ApiError
              ? caught.problem?.detail ?? caught.message
              : 'Employees could not be loaded.',
          );
        }
      })
      .finally(() => {
        if (!cancelled) {
          setEmployeesLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [isHr, ownEmployeeId, requestedEmployeeId]);

  const selectedEmployee = useMemo(
    () => employees.find((employee) => employee.id === selectedId) ?? null,
    [employees, selectedId],
  );

  async function handleGenerate() {
    setError(null);
    setFieldErrors({});

    const targetId = isHr ? selectedId : ownEmployeeId;

    if (targetId === '' || targetId === null) {
      setFieldErrors({ employeeId: 'Select an employee first.' });
      return;
    }

    if (!monthPattern.test(month)) {
      setFieldErrors({ month: 'Choose a valid payroll month.' });
      return;
    }

    setLoading(true);

    try {
      const result = await fetchPayslip(targetId, month);
      setPayslip(result);
    } catch (caught) {
      setPayslip(null);

      if (caught instanceof ApiError) {
        setError({
          title: caught.problem?.title ?? 'Payslip unavailable',
          message: caught.problem?.detail ?? caught.message,
          traceId: caught.problem?.traceId,
        });
      } else {
        setError({
          title: 'Payslip unavailable',
          message: 'An unexpected error occurred. Please try again.',
        });
      }
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="page">
      <header className="page-header">
        <div>
          <p className="eyebrow">Payroll</p>
          <h1>{isHr ? 'Payslips' : 'My payslip'}</h1>
          <p className="page-subtitle">
            Generate a monthly payslip from the configured tax brackets, insurance rate and
            allowances.
          </p>
        </div>
      </header>

      <section className="card card-padded">
        {employeesLoading ? (
          <Spinner label="Loading employees…" />
        ) : employeesError ? (
          <ErrorAlert title="Could not load employees" message={employeesError} />
        ) : (
          <div className="payroll-form">
            {isHr ? (
              <div className="form-field">
                <label htmlFor="employee">Employee</label>
                <select
                  id="employee"
                  value={selectedId}
                  onChange={(event) => {
                    setSelectedId(event.target.value ? Number(event.target.value) : '');
                    setPayslip(null);
                    setError(null);
                  }}
                  aria-invalid={Boolean(fieldErrors.employeeId)}
                >
                  {employees.length === 0 ? <option value="">No employees available</option> : null}
                  {employees.map((employee) => (
                    <option key={employee.id} value={employee.id}>
                      {employee.fullName} — {employee.department} ({employee.status})
                    </option>
                  ))}
                </select>
                {fieldErrors.employeeId ? (
                  <p className="field-error" role="alert">{fieldErrors.employeeId}</p>
                ) : null}
              </div>
            ) : (
              <div className="form-field">
                <label htmlFor="employee">Employee</label>
                <input id="employee" value={session?.username ?? ''} readOnly />
                <p className="field-hint">Your account is linked to employee #{ownEmployeeId ?? '—'}.</p>
              </div>
            )}

            <div className="form-field">
              <label htmlFor="month">Payroll month</label>
              <input
                id="month"
                type="month"
                value={month}
                onChange={(event) => {
                  setMonth(event.target.value);
                  setPayslip(null);
                  setError(null);
                }}
                aria-invalid={Boolean(fieldErrors.month)}
              />
              {fieldErrors.month ? (
                <p className="field-error" role="alert">{fieldErrors.month}</p>
              ) : null}
            </div>

            <button
              type="button"
              className="button button-primary"
              onClick={handleGenerate}
              disabled={loading || selectedId === ''}
            >
              {loading ? 'Calculating…' : 'Generate payslip'}
            </button>
          </div>
        )}

        {isHr && selectedEmployee?.status === 'Inactive' ? (
          <p className="inline-hint">
            This employee is inactive. The API rejects payslip generation for inactive employees
            until they are reactivated.
          </p>
        ) : null}
      </section>

      <div className="payroll-content">
        {loading ? <Spinner label={`Calculating payslip for ${formatMonth(month)}…`} /> : null}

        {!loading && error ? (
          <ErrorAlert title={error.title} message={error.message} traceId={error.traceId} />
        ) : null}

        {!loading && payslip ? <PayslipView payslip={payslip} /> : null}

        {!loading && !error && !payslip ? (
          <section className="card card-padded">
            <div className="payroll-placeholder">
              <span aria-hidden="true">🧾</span>
              <h2>No payslip generated yet</h2>
              <p>
                {isHr
                  ? 'Select an employee and a month, then generate the payslip. The detailed breakdown will show gross salary, progressive tax per bracket, social insurance and the final net amount.'
                  : 'Choose a month and generate your payslip. The detailed breakdown shows gross salary, progressive tax per bracket, social insurance and the final net amount.'}
              </p>
            </div>
          </section>
        ) : null}

        {!loading && !payslip && !error ? (
          <aside className="info-panel">
            <h3>How the calculation works</h3>
            <ol>
              <li>Gross = base salary + fixed monthly allowances.</li>
              <li>Income tax is progressive: each rate applies only to its bracket slice.</li>
              <li>Social insurance = base salary × configured rate, limited by the optional cap.</li>
              <li>Net = gross − income tax − social insurance − other deductions.</li>
            </ol>
            <p>
              Every figure on this screen comes from the API response. The UI never calculates
              payroll amounts.
            </p>
          </aside>
        ) : null}
      </div>
    </div>
  );
}
