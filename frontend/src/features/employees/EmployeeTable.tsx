import { Link } from 'react-router-dom';
import { StatusBadge } from '../../components/StatusBadge';
import type { Employee } from '../../types/api';
import { formatDate, formatMoney } from '../../utils/format';

interface EmployeeTableProps {
  employees: Employee[];
  onEdit: (employee: Employee) => void;
  onDelete: (employee: Employee) => void;
}

export function EmployeeTable({ employees, onEdit, onDelete }: EmployeeTableProps) {
  return (
    <div className="table-wrapper">
      <table className="data-table">
        <thead>
          <tr>
            <th scope="col">Employee</th>
            <th scope="col">Job title</th>
            <th scope="col">Department</th>
            <th scope="col">Hire date</th>
            <th scope="col" className="align-right">Base salary</th>
            <th scope="col">Status</th>
            <th scope="col" className="align-right">Actions</th>
          </tr>
        </thead>
        <tbody>
          {employees.map((employee) => (
            <tr key={employee.id}>
              <td>
                <div className="person-cell">
                  <span className="avatar" aria-hidden="true">
                    {employee.fullName.charAt(0).toUpperCase()}
                  </span>
                  <span>
                    <span className="person-name">{employee.fullName}</span>
                    <span className="person-email">{employee.email}</span>
                  </span>
                </div>
              </td>
              <td>{employee.jobTitle}</td>
              <td>{employee.department}</td>
              <td>{formatDate(employee.hireDate)}</td>
              <td className="align-right tabular">{formatMoney(employee.baseMonthlySalary)}</td>
              <td>
                <StatusBadge status={employee.status} />
              </td>
              <td>
                <div className="row-actions">
                  <Link
                    className="button button-ghost button-small"
                    to={`/payroll?employeeId=${employee.id}`}
                  >
                    Payslip
                  </Link>
                  <button
                    type="button"
                    className="button button-ghost button-small"
                    onClick={() => onEdit(employee)}
                  >
                    Edit
                  </button>
                  <button
                    type="button"
                    className="button button-ghost button-small button-danger-text"
                    onClick={() => onDelete(employee)}
                  >
                    Delete
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
