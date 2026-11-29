export type EmployeeStatus = 'Active' | 'Inactive';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthSession {
  token: string;
  tokenType: string;
  expiresAt: string;
  userId: number;
  username: string;
  displayName: string;
  roles: string[];
  permissions: string[];
  employeeId: number | null;
}

export interface PermissionDto {
  id: number;
  code: string;
  name: string;
  description: string;
  module: string;
}

export interface RoleDto {
  id: number;
  name: string;
  description: string;
  isSystem: boolean;
  permissions: PermissionDto[];
}

export interface UserListItem {
  id: number;
  username: string;
  displayName: string;
  isActive: boolean;
  employeeId: number | null;
  roles: string[];
  createdAtUtc: string;
}

export interface UserDetail extends UserListItem {
  permissions: string[];
  updatedAtUtc: string;
  roleDetails?: RoleDto[];
}

export interface CreateUserRequest {
  username: string;
  displayName: string;
  password: string;
  isActive: boolean;
  employeeId: number | null;
  roleIds: number[];
}

export interface UpdateUserRequest {
  username: string;
  displayName: string;
  isActive: boolean;
  employeeId: number | null;
  roleIds: number[];
  newPassword?: string | null;
}

export interface UserActivityLog {
  id: number;
  userId: number | null;
  username: string;
  action: string;
  entityType: string;
  entityId: string;
  details: string;
  createdAtUtc: string;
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
