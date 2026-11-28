import { useCallback, useEffect, useState } from 'react';
import { ApiError } from '../api/client';
import { fetchDepartments, fetchEmployees } from '../api/employees';
import { EmptyState } from '../components/EmptyState';
import { ErrorAlert } from '../components/ErrorAlert';
import { Modal } from '../components/Modal';
import { Pagination } from '../components/Pagination';
import { SearchIcon } from '../components/Icons';
import { Spinner } from '../components/Spinner';
import { DeleteEmployeeDialog } from '../features/employees/DeleteEmployeeDialog';
import { EmployeeForm } from '../features/employees/EmployeeForm';
import { EmployeeTable } from '../features/employees/EmployeeTable';
import { useDebouncedValue } from '../hooks/useDebouncedValue';
import type { Employee, EmployeeStatus, PagedResult } from '../types/api';

const PAGE_SIZE = 10;

export function EmployeesPage() {
  const [searchInput, setSearchInput] = useState('');
  const search = useDebouncedValue(searchInput);
  const [department, setDepartment] = useState('');
  const [status, setStatus] = useState<EmployeeStatus | ''>('');
  const [page, setPage] = useState(1);

  const [data, setData] = useState<PagedResult<Employee> | null>(null);
  const [departments, setDepartments] = useState<string[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [reloadKey, setReloadKey] = useState(0);

  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<Employee | null>(null);
  const [deleting, setDeleting] = useState<Employee | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const reload = useCallback(() => setReloadKey((key) => key + 1), []);

  useEffect(() => {
    fetchDepartments()
      .then(setDepartments)
      .catch(() => setDepartments([]));
  }, [reloadKey]);

  useEffect(() => {
    let cancelled = false;

    setLoading(true);
    setError(null);

    fetchEmployees({ pageNumber: page, pageSize: PAGE_SIZE, search, department, status })
      .then((result) => {
        if (!cancelled) {
          setData(result);
        }
      })
      .catch((caught: unknown) => {
        if (cancelled) {
          return;
        }

        setError(
          caught instanceof ApiError
            ? caught.problem?.detail ?? caught.message
            : 'Employees could not be loaded.',
        );
      })
      .finally(() => {
        if (!cancelled) {
          setLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [page, search, department, status, reloadKey]);

  const hasFilters = Boolean(search.trim() || department || status);

  function clearFilters() {
    setSearchInput('');
    setDepartment('');
    setStatus('');
    setPage(1);
  }

  function handleSaved(employee: Employee, mode: 'created' | 'updated') {
    setFormOpen(false);
    setEditing(null);
    setNotice(
      mode === 'created'
        ? `${employee.fullName} was created.`
        : `${employee.fullName} was updated.`,
    );
    reload();
  }

  function handleDeleted() {
    const name = deleting?.fullName ?? 'Employee';
    setDeleting(null);
    setNotice(`${name} was deleted.`);

    if (data && data.items.length === 1 && page > 1) {
      setPage((current) => current - 1);
    } else {
      reload();
    }
  }

  return (
    <div className="page">
      <header className="page-header">
        <div>
          <p className="eyebrow">People directory</p>
          <h1>Employees</h1>
          <p className="page-subtitle">
            {data ? `${data.totalCount} employee${data.totalCount === 1 ? '' : 's'} in the directory` : 'Loading directory…'}
          </p>
        </div>
        <button
          type="button"
          className="button button-primary"
          onClick={() => {
            setEditing(null);
            setFormOpen(true);
          }}
        >
          + Add employee
        </button>
      </header>

      {notice ? (
        <div className="alert alert-success" role="status">
          <span>{notice}</span>
          <button type="button" className="icon-button" onClick={() => setNotice(null)} aria-label="Dismiss">
            ×
          </button>
        </div>
      ) : null}

      <section className="toolbar" aria-label="Employee filters">
        <div className="search-field">
          <SearchIcon />
          <input
            type="search"
            placeholder="Search by employee name"
            value={searchInput}
            onChange={(event) => {
              setSearchInput(event.target.value);
              setPage(1);
            }}
            aria-label="Search employees by name"
          />
        </div>

        <select
          value={department}
          onChange={(event) => {
            setDepartment(event.target.value);
            setPage(1);
          }}
          aria-label="Filter by department"
        >
          <option value="">All departments</option>
          {departments.map((option) => (
            <option key={option} value={option}>
              {option}
            </option>
          ))}
        </select>

        <select
          value={status}
          onChange={(event) => {
            setStatus(event.target.value as EmployeeStatus | '');
            setPage(1);
          }}
          aria-label="Filter by status"
        >
          <option value="">All statuses</option>
          <option value="Active">Active</option>
          <option value="Inactive">Inactive</option>
        </select>

        {hasFilters ? (
          <button type="button" className="button button-ghost" onClick={clearFilters}>
            Clear filters
          </button>
        ) : null}
      </section>

      <section className="card">
        {loading ? (
          <Spinner label="Loading employees…" />
        ) : error ? (
          <ErrorAlert title="Could not load employees" message={error} onRetry={reload} />
        ) : data && data.items.length > 0 ? (
          <>
            <EmployeeTable
              employees={data.items}
              onEdit={(employee) => {
                setEditing(employee);
                setFormOpen(true);
              }}
              onDelete={setDeleting}
            />
            <Pagination
              pageNumber={data.pageNumber}
              pageSize={data.pageSize}
              totalCount={data.totalCount}
              totalPages={data.totalPages}
              onPageChange={setPage}
            />
          </>
        ) : hasFilters ? (
          <EmptyState
            title="No employees match these filters"
            message="Try a different name, department or status."
            action={
              <button type="button" className="button button-ghost" onClick={clearFilters}>
                Clear filters
              </button>
            }
          />
        ) : (
          <EmptyState
            title="No employees yet"
            message="Create the first employee to start building the payroll."
            action={
              <button
                type="button"
                className="button button-primary"
                onClick={() => {
                  setEditing(null);
                  setFormOpen(true);
                }}
              >
                + Add employee
              </button>
            }
          />
        )}
      </section>

      {formOpen ? (
        <Modal
          title={editing ? 'Edit employee' : 'New employee'}
          subtitle={editing ? `Update ${editing.fullName}'s record.` : 'All fields are required.'}
          onClose={() => {
            setFormOpen(false);
            setEditing(null);
          }}
          size="wide"
        >
          <EmployeeForm
            employee={editing}
            departments={departments}
            onSaved={handleSaved}
            onCancel={() => {
              setFormOpen(false);
              setEditing(null);
            }}
          />
        </Modal>
      ) : null}

      {deleting ? (
        <Modal
          title="Delete employee"
          subtitle="This action is permanent."
          onClose={() => setDeleting(null)}
        >
          <DeleteEmployeeDialog
            employee={deleting}
            onDeleted={handleDeleted}
            onCancel={() => setDeleting(null)}
          />
        </Modal>
      ) : null}
    </div>
  );
}
