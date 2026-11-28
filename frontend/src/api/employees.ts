import { apiRequest } from './client';
import type {
  Employee,
  EmployeeFilters,
  EmployeeInput,
  PagedResult,
} from '../types/api';

export function fetchEmployees(filters: EmployeeFilters): Promise<PagedResult<Employee>> {
  const params = new URLSearchParams({
    pageNumber: String(filters.pageNumber),
    pageSize: String(filters.pageSize),
  });

  if (filters.search?.trim()) {
    params.set('search', filters.search.trim());
  }

  if (filters.department?.trim()) {
    params.set('department', filters.department.trim());
  }

  if (filters.status) {
    params.set('status', filters.status);
  }

  return apiRequest<PagedResult<Employee>>(`/api/employees?${params.toString()}`);
}

export function fetchEmployee(id: number): Promise<Employee> {
  return apiRequest<Employee>(`/api/employees/${id}`);
}

export function fetchDepartments(): Promise<string[]> {
  return apiRequest<string[]>('/api/employees/departments');
}

export function createEmployee(input: EmployeeInput): Promise<Employee> {
  return apiRequest<Employee>('/api/employees', {
    method: 'POST',
    body: JSON.stringify(input),
  });
}

export function updateEmployee(id: number, input: EmployeeInput): Promise<Employee> {
  return apiRequest<Employee>(`/api/employees/${id}`, {
    method: 'PUT',
    body: JSON.stringify(input),
  });
}

export function deleteEmployee(id: number): Promise<void> {
  return apiRequest<void>(`/api/employees/${id}`, { method: 'DELETE' });
}
