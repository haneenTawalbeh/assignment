
import {
  HttpContextToken,
  HttpErrorResponse,
  HttpInterceptorFn,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';

import { environment } from '../../../environments/environment';
import { getErrorMessage } from '../models/api-response.model';
import { ToastService } from '../services/toast.service';

export const SKIP_ERROR_TOAST = new HttpContextToken<boolean>(() => false);

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const apiBaseUrl = environment.apiUrl.replace(/\/+$/, '');

  const isApiRequest =
    req.url === apiBaseUrl || req.url.startsWith(`${apiBaseUrl}/`);

  if (!isApiRequest) {
    return next(req);
  }

  const toast = inject(ToastService);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        !req.context.get(SKIP_ERROR_TOAST)
      ) {
        if (error.status === 0) {
          toast.error(
            'Cannot reach the server. Please check your connection.',
            'Network error',
          );
        } else if (error.status === 400) {
          toast.error(
            getErrorMessage(
              error,
              'Please check the entered data and try again.',
            ),
            'Validation failed',
          );
        } else if (error.status === 403) {
          toast.error(
            'You do not have permission to do this.',
            'Forbidden',
          );
        } else if (error.status === 409) {
          toast.warning(
            getErrorMessage(
              error,
              'This action conflicts with the current data.',
            ),
            'Conflict',
          );
        } else if (error.status >= 500) {
          toast.error(
            'Something went wrong on the server. Please try again.',
            'Server error',
          );
        } else if (error.status !== 401 && error.status !== 404) {
          toast.error('The request failed. Please try again.');
        }
      }

      return throwError(() => error);
    }),
  );
};
