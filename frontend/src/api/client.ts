import type { ProblemDetails } from '../types/api';

const configuredBaseUrl = import.meta.env.VITE_API_BASE_URL as string | undefined;

export const API_BASE_URL = (configuredBaseUrl ?? 'http://localhost:5080').replace(/\/+$/, '');

/**
 * Typed wrapper around a failed API call. It keeps the RFC 7807 payload so screens can render
 * both field-level validation errors and general messages without parsing strings.
 */
export class ApiError extends Error {
  readonly status: number;
  readonly problem: ProblemDetails | null;

  constructor(status: number, problem: ProblemDetails | null, message: string) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.problem = problem;
  }

  get fieldErrors(): Record<string, string[]> {
    return this.problem?.errors ?? {};
  }
}

export async function apiRequest<T>(path: string, init: RequestInit = {}): Promise<T> {
  let response: Response;

  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...init,
      headers: {
        Accept: 'application/json',
        ...(init.body ? { 'Content-Type': 'application/json' } : {}),
        ...init.headers,
      },
    });
  } catch {
    throw new ApiError(0, null, 'Unable to reach the API. Check that the backend is running.');
  }

  if (response.status === 204) {
    return undefined as T;
  }

  const text = await response.text();
  let payload: unknown = null;

  if (text) {
    try {
      payload = JSON.parse(text);
    } catch {
      payload = null;
    }
  }

  if (!response.ok) {
    const problem = payload as ProblemDetails | null;
    throw new ApiError(
      response.status,
      problem,
      problem?.title ?? `The request failed with status ${response.status}.`,
    );
  }

  return payload as T;
}

/** Maps server field keys ("FullName", "request.fullName", "$.status") to a simple lowercase name. */
export function normalizeFieldErrors(
  errors: Record<string, string[]>,
): Record<string, string> {
  const normalized: Record<string, string> = {};

  for (const [key, messages] of Object.entries(errors)) {
    if (!messages.length) {
      continue;
    }

    const segments = key.split('.');
    const name = (segments[segments.length - 1] ?? key).replace(/^\$/, '').toLowerCase();

    if (!normalized[name]) {
      normalized[name] = messages[0];
    }
  }

  return normalized;
}
