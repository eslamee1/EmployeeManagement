import { apiRequest } from './client';
import type { CreateUserRequest, PermissionDto, RoleDto, UpdateUserRequest, UserActivityLog, UserDetail, UserListItem } from '../types/api';

export const fetchUsers = () => apiRequest<UserListItem[]>('/api/admin/users');
export const fetchUser = (id: number) => apiRequest<UserDetail>(`/api/admin/users/${id}`);
export const createUser = (input: CreateUserRequest) =>
  apiRequest<UserDetail>('/api/admin/users', { method: 'POST', body: JSON.stringify(input) });
export const updateUser = (id: number, input: UpdateUserRequest) =>
  apiRequest<UserDetail>(`/api/admin/users/${id}`, { method: 'PUT', body: JSON.stringify(input) });
export const fetchRoles = () => apiRequest<RoleDto[]>('/api/admin/roles');
export const fetchPermissions = () => apiRequest<PermissionDto[]>('/api/admin/permissions');
export const fetchActivity = (take = 100) => apiRequest<UserActivityLog[]>(`/api/admin/activity?take=${take}`);
