import { HttpErrorResponse } from '@angular/common/http';

export function apiErrorMessage(error: unknown, fallback: string): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  if (error.status === 0) {
    return 'Cannot reach the API. Is the backend running?';
  }

  const body = error.error;

  if (body && typeof body === 'object') {
    const validationErrors = (body as { errors?: Record<string, string[]> }).errors;

    if (validationErrors) {
      const messages = Object.values(validationErrors).flat();

      if (messages.length > 0) {
        return messages.join(' ');
      }
    }

    const problem = body as { detail?: string; title?: string };

    if (problem.detail) {
      return problem.detail;
    }

    if (problem.title) {
      return problem.title;
    }
  }

  return fallback;
}
