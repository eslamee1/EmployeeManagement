import { useState } from 'react';
import { ApiError } from '../../api/client';
import { deleteEmployee } from '../../api/employees';
import type { Employee } from '../../types/api';

interface DeleteEmployeeDialogProps {
  employee: Employee;
  onDeleted: () => void;
  onCancel: () => void;
}

export function DeleteEmployeeDialog({ employee, onDeleted, onCancel }: DeleteEmployeeDialogProps) {
  const [deleting, setDeleting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleDelete() {
    setDeleting(true);
    setError(null);

    try {
      await deleteEmployee(employee.id);
      onDeleted();
    } catch (caught) {
      setError(
        caught instanceof ApiError
          ? caught.problem?.detail ?? caught.message
          : 'The employee could not be deleted.',
      );
      setDeleting(false);
    }
  }

  return (
    <div>
      {error ? (
        <div className="alert alert-error" role="alert">
          {error}
        </div>
      ) : null}

      <p className="confirm-text">
        Delete <strong>{employee.fullName}</strong>? This permanently removes the employee record
        and cannot be undone.
      </p>

      <div className="form-actions">
        <button type="button" className="button button-ghost" onClick={onCancel} disabled={deleting}>
          Cancel
        </button>
        <button type="button" className="button button-danger" onClick={handleDelete} disabled={deleting}>
          {deleting ? 'Deleting…' : 'Delete employee'}
        </button>
      </div>
    </div>
  );
}
