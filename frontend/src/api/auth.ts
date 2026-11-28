import { apiRequest } from './client';
import type { AuthSession, LoginRequest } from '../types/api';

export function login(request: LoginRequest): Promise<AuthSession> {
  return apiRequest<AuthSession>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify(request),
  });
}
