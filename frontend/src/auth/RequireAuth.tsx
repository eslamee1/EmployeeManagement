import type { ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from './useAuth';

interface RequireAuthProps {
  children: ReactNode;
  hrOnly?: boolean;
}

export function RequireAuth({ children, hrOnly = false }: RequireAuthProps) {
  const { isAuthenticated, isHr } = useAuth();
  const location = useLocation();

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location.pathname }} replace />;
  }

  if (hrOnly && !isHr) {
    return <Navigate to="/payroll" replace />;
  }

  return <>{children}</>;
}
