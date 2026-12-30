import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';
import { AuthService } from '../services/auth.service';

const AUTH_ROUTES = {
  login: '/auth/login',
  changePassword: '/auth/change-password',
} as const;

export const authGuard: CanActivateFn = (_route, state): boolean | UrlTree => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    authService.logout(false);
    return router.createUrlTree([AUTH_ROUTES.login], {
      queryParams: { returnUrl: state.url },
    });
  }

  const isChangePasswordRoute = state.url.startsWith(AUTH_ROUTES.changePassword);
  if (authService.mustChangePassword() && !isChangePasswordRoute) {
    return router.createUrlTree([AUTH_ROUTES.changePassword]);
  }

  return true;
};