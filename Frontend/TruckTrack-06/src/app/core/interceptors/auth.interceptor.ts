
import {
  HttpErrorResponse,
  HttpInterceptorFn,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';

let isHandling401 = false;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const apiBaseUrl = environment.apiUrl.replace(/\/+$/, '');
  const cleanUrl = req.url.split('?')[0].toLowerCase();

  const isApiRequest =
    req.url === apiBaseUrl || req.url.startsWith(`${apiBaseUrl}/`);

  const isLoginRequest =
    cleanUrl === `${apiBaseUrl}/auth/login`.toLowerCase();

  if (!isApiRequest || isLoginRequest) {
    return next(req);
  }

  const token = authService.token();

  const authReq = token
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`,
        },
      })
    : req;

  return next(authReq).pipe(
    catchError((error: unknown) => {
      const status =
        error instanceof HttpErrorResponse
          ? error.status
          : (error as { status?: number })?.status;

      if (
        status === 401 &&
        !router.url.startsWith('/auth/login') &&
        !isHandling401
      ) {
        isHandling401 = true;
        const returnUrl = router.url;

        authService.logout(false);

        void router
          .navigate(['/auth/login'], {
            queryParams: { returnUrl },
          })
          .finally(() => {
            isHandling401 = false;
          });
      }

      return throwError(() => error);
    }),
  );
};
