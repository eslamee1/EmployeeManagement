export type EmployeeStatus = 'Active' | 'Inactive';

export type UserRole = 'HR' | 'Employee';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthSession {
  token: string;
  tokenType: string;
  expiresAt: string;
  username: string;
  role: UserRole;
  employeeId: number | null;
}

export interface Employee {
  id: number;
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseMonthlySalary: number;
  status: EmployeeStatus;
}

export interface EmployeeInput {
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseMonthlySalary: number;
  status: EmployeeStatus;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface ProblemDetails {
  type?: string | null;
  title?: string | null;
  status?: number | null;
  detail?: string | null;
  instance?: string | null;
  traceId?: string;
  errors?: Record<string, string[]>;
}

export interface PayrollComponent {
  code: string;
  description: string;
  amount: number;
}

export interface TaxBracketBreakdown {
  label: string;
  fromAmount: number;
  toAmount: number | null;
  rate: number;
  taxableAmount: number;
  taxAmount: number;
}

export interface Payslip {
  employeeId: number;
  employeeName: string;
  department: string;
  payrollMonth: string;
  baseSalary: number;
  allowances: PayrollComponent[];
  totalAllowances: number;
  grossSalary: number;
  taxableIncome: number;
  taxBreakdown: TaxBracketBreakdown[];
  totalIncomeTax: number;
  insuranceRate: number;
  insuranceBasis: number;
  insuranceCap: number | null;
  insuranceCapReached: boolean;
  socialInsurance: number;
  otherDeductions: PayrollComponent[];
  totalOtherDeductions: number;
  netSalary: number;
}

export interface EmployeeFilters {
  pageNumber: number;
  pageSize: number;
  search?: string;
  department?: string;
  status?: EmployeeStatus | '';
}
