export interface ApiErrorResponse {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

export function getErrorMessage(
  error: { error?: unknown },
  fallback = 'Something went wrong.'
): string {
  const body = error.error;

  if (typeof body === 'string') {
    return body.trim() || fallback;
  }

  if (body && typeof body === 'object') {
    const response = body as ApiErrorResponse;

    const validationErrors = Object.values(response.errors ?? {}).flat();

    if (validationErrors.length > 0) {
      return validationErrors.join(' ');
    }

    return response.detail || response.title || fallback;
  }

  return fallback;
}