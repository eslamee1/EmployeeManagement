import { useState } from 'react';
import type { FormEvent } from 'react';
import { ApiError, normalizeFieldErrors } from '../../api/client';
import { createEmployee, updateEmployee } from '../../api/employees';
import { FormField } from '../../components/FormField';
import type { Employee, EmployeeInput, EmployeeStatus } from '../../types/api';
import { todayIso } from '../../utils/format';

interface EmployeeFormProps {
  employee: Employee | null;
  departments: string[];
  onSaved: (employee: Employee, mode: 'created' | 'updated') => void;
  onCancel: () => void;
}

interface FormState {
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseMonthlySalary: string;
  status: EmployeeStatus;
}

const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
const fullNamePattern = /^[\p{L}][-\p{L}']*(?: [\p{L}][-\p{L}']*)+$/u;
const jobTitlePattern = /^[-\p{L}\p{N}&.,/+][\p{L}\p{N}&.,/+ ]*$/u;
const departmentPattern = /^[\p{L}][-\p{L}&' ]*$/u;

export function EmployeeForm({ employee, departments, onSaved, onCancel }: EmployeeFormProps) {
  const [form, setForm] = useState<FormState>(() => ({
    fullName: employee?.fullName ?? '',
    email: employee?.email ?? '',
    jobTitle: employee?.jobTitle ?? '',
    department: employee?.department ?? '',
    hireDate: employee?.hireDate ?? '',
    baseMonthlySalary: employee ? String(employee.baseMonthlySalary) : '',
    status: employee?.status ?? 'Active',
  }));

  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  function update<K extends keyof FormState>(field: K, value: FormState[K]) {
    setForm((current) => ({ ...current, [field]: value }));
    setFieldErrors((current) => {
      const key = field.toLowerCase();
      if (!current[key]) {
        return current;
      }
      const next = { ...current };
      delete next[key];
      return next;
    });
  }

  function validate(): Record<string, string> {
    const errors: Record<string, string> = {};

    const fullName = form.fullName.trim();
    if (!fullName) {
      errors.fullname = 'Full name is required.';
    } else if (fullName.length < 3) {
      errors.fullname = 'Full name must contain at least 3 characters.';
    } else if (fullName.length > 100) {
      errors.fullname = 'Full name must not exceed 100 characters.';
    } else if (!fullNamePattern.test(fullName)) {
      errors.fullname = 'Use at least two words of letters separated by a single space.';
    }

    const email = form.email.trim();
    if (!email) {
      errors.email = 'Email is required.';
    } else if (email.length > 254 || !emailPattern.test(email) || email.includes('..')) {
      errors.email = 'Enter a valid email address (maximum 254 characters).';
    }

    const jobTitle = form.jobTitle.trim();
    if (!jobTitle) {
      errors.jobtitle = 'Job title is required.';
    } else if (jobTitle.length < 2) {
      errors.jobtitle = 'Job title must contain at least 2 characters.';
    } else if (jobTitle.length > 100) {
      errors.jobtitle = 'Job title must not exceed 100 characters.';
    } else if (!jobTitlePattern.test(jobTitle)) {
      errors.jobtitle = 'Job title contains unsupported characters.';
    }

    const department = form.department.trim();
    if (!department) {
      errors.department = 'Department is required.';
    } else if (department.length < 2) {
      errors.department = 'Department must contain at least 2 characters.';
    } else if (department.length > 100) {
      errors.department = 'Department must not exceed 100 characters.';
    } else if (!departmentPattern.test(department)) {
      errors.department = 'Department contains unsupported characters.';
    }

    if (!form.hireDate) {
      errors.hiredate = 'Hire date is required.';
    } else if (form.hireDate > todayIso()) {
      errors.hiredate = 'Hire date cannot be in the future.';
    } else if (form.hireDate < '1900-01-01') {
      errors.hiredate = 'Hire date cannot be before 1900-01-01.';
    }

    if (!form.baseMonthlySalary.trim()) {
      errors.basemonthlysalary = 'Base monthly salary is required.';
    } else if (!/^\d+(\.\d{1,2})?$/.test(form.baseMonthlySalary.trim())) {
      errors.basemonthlysalary = 'Enter a positive amount with at most two decimals.';
    } else if (Number(form.baseMonthlySalary) <= 0) {
      errors.basemonthlysalary = 'Base monthly salary must be greater than zero.';
    } else if (Number(form.baseMonthlySalary) > 1_000_000_000) {
      errors.basemonthlysalary = 'Base monthly salary must not exceed 1,000,000,000.';
    }

    return errors;
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const clientErrors = validate();
    if (Object.keys(clientErrors).length > 0) {
      setFieldErrors(clientErrors);
      setFormError('Please fix the highlighted fields.');
      return;
    }

    const input: EmployeeInput = {
      fullName: form.fullName.trim(),
      email: form.email.trim(),
      jobTitle: form.jobTitle.trim(),
      department: form.department.trim(),
      hireDate: form.hireDate,
      baseMonthlySalary: Number(form.baseMonthlySalary),
      status: form.status,
    };

    setSubmitting(true);
    setFormError(null);
    setFieldErrors({});

    try {
      const saved = employee
        ? await updateEmployee(employee.id, input)
        : await createEmployee(input);

      onSaved(saved, employee ? 'updated' : 'created');
    } catch (error) {
      if (error instanceof ApiError) {
        const serverFieldErrors = normalizeFieldErrors(error.fieldErrors);

        if (Object.keys(serverFieldErrors).length > 0) {
          setFieldErrors(serverFieldErrors);
          setFormError('The server rejected some fields. Please review them.');
        } else {
          setFormError(error.problem?.detail ?? error.message);
        }
      } else {
        setFormError('An unexpected error occurred. Please try again.');
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit} noValidate>
      {formError ? (
        <div className="alert alert-error" role="alert">
          {formError}
        </div>
      ) : null}

      <div className="form-grid">
        <FormField label="Full name" htmlFor="fullName" required error={fieldErrors.fullname}>
          <input
            id="fullName"
            value={form.fullName}
            onChange={(event) => update('fullName', event.target.value)}
            maxLength={100}
            autoComplete="name"
            aria-invalid={Boolean(fieldErrors.fullname)}
          />
        </FormField>

        <FormField label="Email" htmlFor="email" required error={fieldErrors.email}>
          <input
            id="email"
            type="email"
            value={form.email}
            onChange={(event) => update('email', event.target.value)}
            maxLength={254}
            autoComplete="email"
            aria-invalid={Boolean(fieldErrors.email)}
          />
        </FormField>

        <FormField label="Job title" htmlFor="jobTitle" required error={fieldErrors.jobtitle}>
          <input
            id="jobTitle"
            value={form.jobTitle}
            onChange={(event) => update('jobTitle', event.target.value)}
            maxLength={100}
            aria-invalid={Boolean(fieldErrors.jobtitle)}
          />
        </FormField>

        <FormField
          label="Department"
          htmlFor="department"
          required
          error={fieldErrors.department}
          hint="Pick an existing department or type a new one."
        >
          <input
            id="department"
            list="department-options"
            value={form.department}
            onChange={(event) => update('department', event.target.value)}
            maxLength={100}
            aria-invalid={Boolean(fieldErrors.department)}
          />
          <datalist id="department-options">
            {departments.map((department) => (
              <option key={department} value={department} />
            ))}
          </datalist>
        </FormField>

        <FormField label="Hire date" htmlFor="hireDate" required error={fieldErrors.hiredate}>
          <input
            id="hireDate"
            type="date"
            value={form.hireDate}
            max={todayIso()}
            onChange={(event) => update('hireDate', event.target.value)}
            aria-invalid={Boolean(fieldErrors.hiredate)}
          />
        </FormField>

        <FormField
          label="Base monthly salary"
          htmlFor="baseMonthlySalary"
          required
          error={fieldErrors.basemonthlysalary}
        >
          <input
            id="baseMonthlySalary"
            type="number"
            inputMode="decimal"
            min="0.01"
            step="0.01"
            value={form.baseMonthlySalary}
            onChange={(event) => update('baseMonthlySalary', event.target.value)}
            aria-invalid={Boolean(fieldErrors.basemonthlysalary)}
          />
        </FormField>

        <FormField label="Status" htmlFor="status" required error={fieldErrors.status}>
          <select
            id="status"
            value={form.status}
            onChange={(event) => update('status', event.target.value as EmployeeStatus)}
          >
            <option value="Active">Active</option>
            <option value="Inactive">Inactive</option>
          </select>
        </FormField>
      </div>

      <div className="form-actions">
        <button type="button" className="button button-ghost" onClick={onCancel} disabled={submitting}>
          Cancel
        </button>
        <button type="submit" className="button button-primary" disabled={submitting}>
          {submitting ? 'Saving…' : employee ? 'Save changes' : 'Create employee'}
        </button>
      </div>
    </form>
  );
}
