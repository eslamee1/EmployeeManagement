import type { EmployeeStatus } from '../types/api';

export function StatusBadge({ status }: { status: EmployeeStatus }) {
  return (
    <span className={status === 'Active' ? 'badge badge-active' : 'badge badge-inactive'}>
      <span className="badge-dot" aria-hidden="true" />
      {status}
    </span>
  );
}
