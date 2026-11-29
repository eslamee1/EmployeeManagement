import { useCallback, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { login as loginRequest } from '../api/auth';
import type { AuthSession, LoginRequest } from '../types/api';
import { AuthContext } from './context';
import type { AuthContextValue } from './context';
import { getToken, setToken } from './token';

const SESSION_KEY = 'employee-management.session';

function readSession(): AuthSession | null {
  try {
    const raw = localStorage.getItem(SESSION_KEY);
    if (!raw || !getToken()) {
      return null;
    }

    const parsed = JSON.parse(raw) as AuthSession;
    return parsed.token && Array.isArray(parsed.roles) ? parsed : null;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthSession | null>(readSession);

  const logout = useCallback(() => {
    setToken(null);
    try {
      localStorage.removeItem(SESSION_KEY);
    } catch {
      return;
    }
    setSession(null);
  }, []);

  useEffect(() => {
    const handleExpiry = () => {
      try {
        localStorage.removeItem(SESSION_KEY);
      } catch {
        return;
      }
      setSession(null);
    };

    window.addEventListener('auth:expired', handleExpiry);
    return () => window.removeEventListener('auth:expired', handleExpiry);
  }, []);

  const login = useCallback(async (request: LoginRequest) => {
    const result = await loginRequest(request);
    setToken(result.token);
    try {
      localStorage.setItem(SESSION_KEY, JSON.stringify(result));
    } catch {
      return result;
    }
    setSession(result);
    return result;
  }, []);

  const hasPermission = useCallback(
    (permission: string) => session?.permissions.includes(permission) ?? false,
    [session],
  );

  const value = useMemo<AuthContextValue>(
    () => ({
      session,
      isAuthenticated: session !== null,
      isHr: session?.roles.includes('HR') ?? false,
      hasPermission,
      login,
      logout,
    }),
    [session, login, logout, hasPermission],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
