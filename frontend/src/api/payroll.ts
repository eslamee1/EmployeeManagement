import { apiRequest } from './client';
import type { Payslip } from '../types/api';

export function fetchPayslip(employeeId: number, month: string): Promise<Payslip> {
  const query = new URLSearchParams({ month });
  return apiRequest<Payslip>(`/api/employees/${employeeId}/payslip?${query.toString()}`);
}
