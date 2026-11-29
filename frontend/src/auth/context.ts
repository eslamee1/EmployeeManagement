import { createContext } from 'react';
import type { AuthSession, LoginRequest } from '../types/api';

export interface AuthContextValue {
  session: AuthSession | null;
  isAuthenticated: boolean;
  isHr: boolean;
  hasPermission: (permission: string) => boolean;
  login: (request: LoginRequest) => Promise<AuthSession>;
  logout: () => void;
}

export const AuthContext = createContext<AuthContextValue | null>(null);
